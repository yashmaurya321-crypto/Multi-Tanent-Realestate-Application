begin;

alter table public.members drop constraint members_tenant_id_user_id_key;
alter table public.members add constraint members_tenant_user_org_key
  unique nulls not distinct (tenant_id, user_id, organization_id);

drop index public.members_one_active;
create function private.one_agency() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if not new.is_active then return new; end if;
  perform pg_advisory_xact_lock(hashtextextended('onboard:' || new.user_id::text, 0));
  if exists (select 1 from public.members m
             where m.user_id = new.user_id and m.id <> new.id and m.is_active
               and (m.tenant_id <> new.tenant_id
                 or m.organization_id is null or new.organization_id is null)) then
    raise exception 'This person already belongs to an agency' using errcode = '23505';
  end if;
  return new;
end $$;
create trigger one_agency before insert or update of is_active, organization_id, tenant_id, user_id
  on public.members for each row execute function private.one_agency();

drop index public.invitations_pending;
create unique index invitations_pending on public.invitations (tenant_id, organization_id, email)
  where accepted_at is null;

create or replace function public.accept_invitation(invitation_id uuid) returns void
language plpgsql security definer set search_path = '' as $$
declare
  inv public.invitations;
begin
  select i.* into inv from public.invitations i
  where i.id = invitation_id
    and i.id in (select p.id from public.my_invitations() p)
  for update;
  if not found or inv.accepted_at is not null then
    raise exception 'Invitation not found' using errcode = 'P0002';
  end if;

  perform pg_advisory_xact_lock(hashtextextended('onboard:' || auth.uid()::text, 0));
  if exists (select 1 from public.members m
             where m.user_id = auth.uid()
               and (m.role = 'owner'
                 or (m.is_active and (m.tenant_id <> inv.tenant_id
                                   or m.organization_id = inv.organization_id)))) then
    raise exception 'You already belong to an agency' using errcode = '23505';
  end if;

  insert into public.members (tenant_id, organization_id, user_id, role, commission_pct)
  values (inv.tenant_id, inv.organization_id, auth.uid(), inv.role, inv.commission_pct)
  on conflict (tenant_id, user_id, organization_id) do update
    set role = excluded.role, commission_pct = excluded.commission_pct, is_active = true;
  update public.invitations set accepted_at = now() where id = inv.id;
end $$;

create or replace function private.limit_members() returns trigger
language plpgsql security definer set search_path = '' as $$
declare cap integer;
begin
  if not new.is_active then return new; end if;
  if tg_op = 'UPDATE' then
    if old.is_active then return new; end if;
  end if;
  perform pg_advisory_xact_lock(hashtextextended('limit:' || new.tenant_id::text, 0));
  cap := (private.plan_of(new.tenant_id)).max_users;
  if cap is not null and (select count(distinct m.user_id) from public.members m
      where m.tenant_id = new.tenant_id and m.is_active and m.user_id <> new.user_id) >= cap then
    raise exception 'Your plan allows % users. Upgrade to add more.', cap using errcode = 'PL001';
  end if;
  return new;
end $$;

create or replace function private.limit_invitations() returns trigger
language plpgsql security definer set search_path = '' as $$
declare cap integer;
begin
  perform pg_advisory_xact_lock(hashtextextended('limit:' || new.tenant_id::text, 0));
  cap := (private.plan_of(new.tenant_id)).max_users;
  if cap is not null and (select count(*) from (
        select coalesce(lower(p.email), p.id::text) as seat
          from public.members m join public.profiles p on p.id = m.user_id
         where m.tenant_id = new.tenant_id and m.is_active
        union
        select i.email from public.invitations i
         where i.tenant_id = new.tenant_id and i.accepted_at is null and i.expires_at > now()
      ) s where s.seat <> new.email) >= cap then
    raise exception 'Your plan allows % users, counting open invitations. Upgrade to add more.', cap
      using errcode = 'PL001';
  end if;
  return new;
end $$;

commit;
