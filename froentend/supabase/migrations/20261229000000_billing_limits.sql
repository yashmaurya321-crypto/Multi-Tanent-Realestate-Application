begin;

create table public.plans (
  code               text primary key,
  name               text not null,
  monthly_paise      bigint,
  yearly_paise       bigint,
  max_users          integer,
  max_listings       integer,
  broker_commissions boolean not null,
  reports            boolean not null
);
insert into public.plans values
  ('starter',    'Starter',     99900,  999000,    3,  100, false, false),
  ('growth',     'Growth',     249900, 2499000,   15, null, true,  true),
  ('enterprise', 'Enterprise',   null,    null, null, null, true,  true);

alter table public.plans enable row level security;
revoke all on public.plans from anon, authenticated;
grant select on public.plans to authenticated;
grant all on public.plans to service_role;
create policy read on public.plans for select to authenticated using (true);

alter table public.tenants
  add column plan_code               text references public.plans(code),
  add column billing_cycle           text check (billing_cycle in ('monthly','yearly')),
  add column cancel_at_period_end    boolean not null default false,
  add column pending_subscription_id text unique;

create table public.billing_events (
  event_id    text primary key,
  type        text not null,
  received_at timestamptz not null default now()
);
alter table public.billing_events enable row level security;
revoke all on public.billing_events from anon, authenticated;
grant all on public.billing_events to service_role;

create or replace function private.is_paid(org uuid) returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.organizations o
    join public.tenants t on t.id = o.tenant_id
    where o.id = org and (t.trial_ends_at > now()
      or t.current_period_end + interval '3 days' > now()
      or (t.subscription_status = 'authenticated' and t.trial_ends_at + interval '3 days' > now())));
$$;

create function private.plan_of(tenant uuid) returns public.plans
language sql stable security definer set search_path = '' as $$
  select p.* from public.tenants t join public.plans p on p.code = case
      when t.plan_code is not null and t.current_period_end + interval '3 days' > now() then t.plan_code
      when t.trial_ends_at > now() then 'growth'
      else coalesce(t.plan_code, 'starter')
    end
  where t.id = tenant;
$$;

create function private.limit_listings() returns trigger
language plpgsql security definer set search_path = '' as $$
declare
  tenant uuid;
  cap integer;
begin
  select tenant_id into tenant from public.organizations where id = new.organization_id;
  perform pg_advisory_xact_lock(hashtextextended('limit:' || tenant::text, 0));
  cap := (private.plan_of(tenant)).max_listings;
  if cap is not null and (select count(*) from public.properties p
      join public.organizations o on o.id = p.organization_id
      where o.tenant_id = tenant) >= cap then
    raise exception 'Your plan allows % property listings. Upgrade to add more.', cap
      using errcode = 'PL001';
  end if;
  return new;
end $$;
create trigger plan_limit before insert on public.properties
  for each row execute function private.limit_listings();

create function private.limit_members() returns trigger
language plpgsql security definer set search_path = '' as $$
declare cap integer;
begin
  if not new.is_active then return new; end if;
  if tg_op = 'UPDATE' then
    if old.is_active then return new; end if;
  end if;
  perform pg_advisory_xact_lock(hashtextextended('limit:' || new.tenant_id::text, 0));
  cap := (private.plan_of(new.tenant_id)).max_users;
  if cap is not null and (select count(*) from public.members m
      where m.tenant_id = new.tenant_id and m.is_active and m.user_id <> new.user_id) >= cap then
    raise exception 'Your plan allows % users. Upgrade to add more.', cap using errcode = 'PL001';
  end if;
  return new;
end $$;
create trigger plan_limit before insert or update of is_active on public.members
  for each row execute function private.limit_members();

create function private.limit_invitations() returns trigger
language plpgsql security definer set search_path = '' as $$
declare cap integer;
begin
  perform pg_advisory_xact_lock(hashtextextended('limit:' || new.tenant_id::text, 0));
  cap := (private.plan_of(new.tenant_id)).max_users;
  if cap is not null and
      (select count(*) from public.members m where m.tenant_id = new.tenant_id and m.is_active)
    + (select count(*) from public.invitations i where i.tenant_id = new.tenant_id
         and i.accepted_at is null and i.expires_at > now() and i.email <> new.email) >= cap then
    raise exception 'Your plan allows % users, counting open invitations. Upgrade to add more.', cap
      using errcode = 'PL001';
  end if;
  return new;
end $$;
create trigger plan_limit before insert on public.invitations
  for each row execute function private.limit_invitations();

commit;
