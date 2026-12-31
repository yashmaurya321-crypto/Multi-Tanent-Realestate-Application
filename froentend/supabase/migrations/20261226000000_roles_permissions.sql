begin;

alter table public.tenants add column suspended_at timestamptz;
alter table public.customers add column created_by uuid references public.members(id) on delete set null;
create unique index members_one_active on public.members (user_id) where is_active;

create table public.invitations (
  id              uuid primary key default gen_random_uuid(),
  tenant_id       uuid not null references public.tenants(id) on delete cascade,
  organization_id uuid not null,
  email           text not null check (email = lower(trim(email))),
  role            text not null check (role in ('admin','broker','employee')),
  commission_pct  numeric(5,2) not null default 0 check (commission_pct between 0 and 100),
  expires_at      timestamptz not null default now() + interval '7 days',
  accepted_at     timestamptz,
  created_at      timestamptz not null default now(),
  foreign key (tenant_id, organization_id)
    references public.organizations (tenant_id, id) on delete cascade
);
create unique index invitations_pending on public.invitations (tenant_id, email) where accepted_at is null;

create function private.is_saas_admin() returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.profiles where id = auth.uid() and role = 'admin');
$$;

create or replace function private.me(org uuid) returns public.members
language sql stable security definer set search_path = '' as $$
  select m.* from public.members m
  join public.organizations o on o.tenant_id = m.tenant_id
  join public.tenants t on t.id = o.tenant_id
  where o.id = org and m.user_id = auth.uid() and m.is_active and t.suspended_at is null
    and (m.organization_id is null or m.organization_id = org);
$$;

create function private.can_manage(tenant uuid, org uuid, target_role text) returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.members m
    join public.tenants t on t.id = m.tenant_id
    where m.tenant_id = tenant and m.user_id = auth.uid() and m.is_active
      and t.suspended_at is null
      and ((m.role = 'owner' and target_role in ('admin','broker','employee'))
        or (m.role = 'admin' and m.organization_id = org
            and target_role in ('broker','employee'))));
$$;

create function private.has_lead_for(org uuid, customer uuid) returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.leads l
    where l.organization_id = org and l.customer_id = customer
      and l.assigned_to = (private.me(org)).id);
$$;

create function private.set_created_by() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if tg_op = 'UPDATE' then
    if new.created_by is not null then new.created_by := old.created_by; end if;
  elsif auth.uid() is not null then
    new.created_by := (private.me(new.organization_id)).id;
  end if;
  return new;
end $$;
create trigger created_by before insert or update on public.customers
  for each row execute function private.set_created_by();

create or replace function private.check_assignee() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if new.assigned_to is not null
     and (tg_op = 'INSERT' or new.assigned_to is distinct from old.assigned_to)
     and not exists (
    select 1 from public.members m
    join public.organizations o on o.tenant_id = m.tenant_id
    where m.id = new.assigned_to and o.id = new.organization_id and m.is_active
      and (m.organization_id is null or m.organization_id = o.id)) then
    raise exception 'Assignee does not belong to this organization';
  end if;
  return new;
end $$;

drop policy org_all on public.customers;
create policy org_all on public.customers for all to authenticated
  using ((private.me(organization_id)).role <> 'broker'
         or created_by = (private.me(organization_id)).id
         or private.has_lead_for(organization_id, id))
  with check ((private.me(organization_id)).role <> 'broker'
         or created_by = (private.me(organization_id)).id
         or private.has_lead_for(organization_id, id));

drop policy org_all on public.interactions;
create policy org_all on public.interactions for all to authenticated
  using ((private.me(organization_id)).id is not null
         and exists (select 1 from public.customers c where c.id = customer_id))
  with check ((private.me(organization_id)).id is not null
         and exists (select 1 from public.customers c where c.id = customer_id));

create policy broker_link on public.leads as restrictive for insert to authenticated
  with check ((private.me(organization_id)).role <> 'broker'
    or exists (select 1 from public.customers c where c.id = customer_id));
create policy broker_link_edit on public.leads as restrictive for update to authenticated
  using (true)
  with check ((private.me(organization_id)).role <> 'broker'
    or exists (select 1 from public.customers c where c.id = customer_id));
create policy broker_link on public.site_visits as restrictive for insert to authenticated
  with check ((private.me(organization_id)).role <> 'broker'
    or exists (select 1 from public.leads l where l.id = lead_id));
create policy broker_link_edit on public.site_visits as restrictive for update to authenticated
  using (true)
  with check ((private.me(organization_id)).role <> 'broker'
    or exists (select 1 from public.leads l where l.id = lead_id));

create policy admin_delete on public.properties as restrictive for delete to authenticated
  using ((private.me(organization_id)).role in ('owner','admin'));

drop policy self on public.members;
create policy self on public.members for select to authenticated using (
  user_id = auth.uid()
  or (organization_id is not null and (private.me(organization_id)).role <> 'broker'));

grant update (role, organization_id, commission_pct, is_active) on public.members to authenticated;
create policy manage on public.members for update to authenticated
  using (user_id <> auth.uid() and private.can_manage(tenant_id, organization_id, role))
  with check (user_id <> auth.uid() and private.can_manage(tenant_id, organization_id, role));

alter table public.invitations enable row level security;
revoke all on public.invitations from anon, authenticated;
grant select, delete on public.invitations to authenticated;
grant insert (tenant_id, organization_id, email, role, commission_pct) on public.invitations to authenticated;
grant all on public.invitations to service_role;
create policy manage_read on public.invitations for select to authenticated
  using (private.can_manage(tenant_id, organization_id, role));
create policy manage_add on public.invitations for insert to authenticated
  with check (private.can_manage(tenant_id, organization_id, role) and private.is_paid(organization_id));
create policy manage_remove on public.invitations for delete to authenticated
  using (private.can_manage(tenant_id, organization_id, role));

create function public.my_invitations()
returns table (id uuid, agency_name text, organization_name text, role text, expires_at timestamptz)
language sql stable security definer set search_path = '' as $$
  select i.id, t.name, o.name, i.role, i.expires_at
  from public.invitations i
  join public.tenants t on t.id = i.tenant_id
  join public.organizations o on o.id = i.organization_id
  join auth.users u on lower(u.email) = i.email
  where u.id = auth.uid() and u.email_confirmed_at is not null
    and i.accepted_at is null and i.expires_at > now() and t.suspended_at is null;
$$;

create function public.accept_invitation(invitation_id uuid) returns void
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
  if exists (select 1 from public.members
             where user_id = auth.uid() and (is_active or role = 'owner')) then
    raise exception 'You already belong to an agency' using errcode = '23505';
  end if;

  insert into public.members (tenant_id, organization_id, user_id, role, commission_pct)
  values (inv.tenant_id, inv.organization_id, auth.uid(), inv.role, inv.commission_pct)
  on conflict (tenant_id, user_id) do update
    set organization_id = excluded.organization_id, role = excluded.role,
        commission_pct = excluded.commission_pct, is_active = true;
  update public.invitations set accepted_at = now() where id = inv.id;
end $$;
revoke all on function public.my_invitations(), public.accept_invitation(uuid) from public, anon;
grant execute on function public.my_invitations(), public.accept_invitation(uuid) to authenticated;

drop policy read on public.tenants;
create policy read on public.tenants for select to authenticated using (
  private.is_saas_admin() or exists (select 1 from public.members m
    where m.tenant_id = tenants.id and m.user_id = auth.uid()
      and m.role = 'owner' and m.is_active));
grant update (suspended_at) on public.tenants to authenticated;
create policy saas_suspend on public.tenants for update to authenticated
  using (private.is_saas_admin()) with check (private.is_saas_admin());
create policy saas_read on public.organizations for select to authenticated using (private.is_saas_admin());
create policy saas_read on public.members for select to authenticated using (private.is_saas_admin());
create policy saas_read on public.billing_payments for select to authenticated using (private.is_saas_admin());
create policy saas_read on public.profiles for select to authenticated using (private.is_saas_admin());

commit;
