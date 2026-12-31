begin;

create unique index members_one_owned on public.members (user_id) where role = 'owner';

create or replace function private.one_agency() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if not new.is_active then return new; end if;
  perform pg_advisory_xact_lock(hashtextextended('onboard:' || new.user_id::text, 0));
  if exists (select 1 from public.members m
             where m.user_id = new.user_id and m.id <> new.id and m.is_active
               and case when (m.role = 'owner') = (new.role = 'owner')
                     then m.role = 'owner' or m.tenant_id <> new.tenant_id
                     else m.tenant_id = new.tenant_id end) then
    raise exception 'This person already belongs to an agency' using errcode = '23505';
  end if;
  return new;
end $$;

create or replace function public.create_agency(
  agency_name text, org_name text, org_city text default null, org_phone text default null)
returns uuid
language plpgsql security definer set search_path = '' as $$
declare
  uid uuid := auth.uid();
  new_tenant uuid;
begin
  if uid is null then
    raise exception 'Not signed in' using errcode = '28000';
  end if;
  if coalesce(length(trim(agency_name)), 0) not between 2 and 120
     or coalesce(length(trim(org_name)), 0) not between 2 and 120 then
    raise exception 'Names must be 2 to 120 characters' using errcode = '23514';
  end if;

  perform pg_advisory_xact_lock(hashtextextended('onboard:' || uid::text, 0));

  if exists (select 1 from public.members where user_id = uid and role = 'owner') then
    raise exception 'You already own an agency' using errcode = '23505';
  end if;

  insert into public.tenants (name) values (trim(agency_name))
  returning id into new_tenant;

  insert into public.organizations (tenant_id, name, city, phone)
  values (new_tenant, trim(org_name), org_city, org_phone);

  insert into public.members (tenant_id, organization_id, user_id, role)
  values (new_tenant, null, uid, 'owner');

  return new_tenant;
end $$;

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
               and case when m.role = 'owner' then m.tenant_id = inv.tenant_id
                     else m.is_active and (m.tenant_id <> inv.tenant_id
                                        or m.organization_id = inv.organization_id) end) then
    raise exception 'You already work for an agency' using errcode = '23505';
  end if;

  insert into public.members (tenant_id, organization_id, user_id, role, commission_pct)
  values (inv.tenant_id, inv.organization_id, auth.uid(), inv.role, inv.commission_pct)
  on conflict (tenant_id, user_id, organization_id) do update
    set role = excluded.role, commission_pct = excluded.commission_pct, is_active = true;
  update public.invitations set accepted_at = now() where id = inv.id;
end $$;

create function private.keep_organization() returns trigger
language plpgsql set search_path = '' as $$
begin
  raise exception 'Records cannot be moved to another organization' using errcode = '42501';
end $$;
do $$
declare t text;
begin
  foreach t in array array['properties','customers','leads','interactions',
                           'site_visits','deals','deal_payments'] loop
    execute format('create trigger keep_organization before update on public.%I for each row
      when (new.organization_id is distinct from old.organization_id)
      execute function private.keep_organization()', t);
  end loop;
end $$;

commit;
