begin;
create schema if not exists private;

insert into public.profiles (id, full_name, email)
select id, raw_user_meta_data ->> 'full_name', email from auth.users
on conflict (id) do nothing;

drop policy "Users can update own profile" on public.profiles;
create policy "Users can update own profile" on public.profiles
  for update to authenticated using (auth.uid() = id) with check (auth.uid() = id);
revoke all on public.profiles from anon, authenticated;
grant select on public.profiles to authenticated;
grant update (full_name) on public.profiles to authenticated;
grant all on public.profiles to service_role;

create table public.tenants (
  id                       uuid primary key default gen_random_uuid(),
  name                     text not null,
  razorpay_customer_id     text,
  razorpay_subscription_id text unique,
  razorpay_plan_id         text,
  subscription_status      text not null default 'trial',
  trial_ends_at            timestamptz not null default now() + interval '14 days',
  current_period_end       timestamptz,
  created_at               timestamptz not null default now()
);

create table public.organizations (
  id         uuid primary key default gen_random_uuid(),
  tenant_id  uuid not null references public.tenants(id) on delete cascade,
  name       text not null,
  city       text,
  phone      text,
  created_at timestamptz not null default now(),
  unique (tenant_id, id)
);

create table public.members (
  id              uuid primary key default gen_random_uuid(),
  tenant_id       uuid not null references public.tenants(id) on delete cascade,
  organization_id uuid,
  user_id         uuid not null references public.profiles(id) on delete cascade,
  role            text not null check (role in ('owner','admin','broker','employee')),
  commission_pct  numeric(5,2) not null default 0 check (commission_pct between 0 and 100),
  is_active       boolean not null default true,
  unique (tenant_id, user_id),
  check (role = 'owner' or organization_id is not null),
  foreign key (tenant_id, organization_id)
    references public.organizations (tenant_id, id) on delete cascade
);

create table public.billing_payments (
  razorpay_payment_id text primary key,
  tenant_id           uuid not null references public.tenants(id) on delete cascade,
  amount_paise        bigint not null,
  status              text not null,
  paid_at             timestamptz not null default now()
);

create table public.properties (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  title           text not null,
  category        text not null check (category in ('residential','commercial')),
  listing_type    text not null check (listing_type in ('sale','rent')),
  status          text not null default 'available'
                  check (status in ('available','on_hold','sold','rented')),
  price           numeric(14,2) not null check (price >= 0),
  city            text not null,
  address         text,
  area_sqft       numeric(10,2),
  bedrooms        smallint,
  description     text,
  amenities       text[] not null default '{}',
  images          text[] not null default '{}',
  created_at      timestamptz not null default now(),
  unique (organization_id, id)
);

create table public.customers (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  name            text not null,
  phone           text not null,
  email           text,
  preferences     text,
  created_at      timestamptz not null default now(),
  unique (organization_id, id),
  unique (organization_id, phone)
);

create table public.leads (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  customer_id     uuid not null,
  assigned_to     uuid references public.members(id),
  status          text not null default 'new'
                  check (status in ('new','contacted','visit','negotiation','won','lost')),
  requirement     text,
  budget          numeric(14,2),
  source          text,
  created_at      timestamptz not null default now(),
  unique (organization_id, id),
  foreign key (organization_id, customer_id)
    references public.customers (organization_id, id) on delete cascade
);

create table public.interactions (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  customer_id     uuid not null,
  notes           text not null,
  created_at      timestamptz not null default now(),
  foreign key (organization_id, customer_id)
    references public.customers (organization_id, id) on delete cascade
);

create table public.site_visits (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  lead_id         uuid not null,
  property_id     uuid not null,
  assigned_to     uuid references public.members(id),
  scheduled_at    timestamptz not null,
  status          text not null default 'scheduled'
                  check (status in ('scheduled','completed','cancelled','no_show')),
  feedback        text,
  foreign key (organization_id, lead_id)
    references public.leads (organization_id, id) on delete cascade,
  foreign key (organization_id, property_id)
    references public.properties (organization_id, id)
);

create table public.deals (
  id                uuid primary key default gen_random_uuid(),
  organization_id   uuid not null references public.organizations(id) on delete cascade,
  lead_id           uuid not null,
  property_id       uuid not null,
  assigned_to       uuid references public.members(id),
  status            text not null default 'negotiation'
                    check (status in ('negotiation','completed','cancelled')),
  amount            numeric(14,2) not null,
  agency_commission numeric(14,2) not null default 0,
  broker_commission numeric(14,2),
  commission_paid   boolean not null default false,
  closed_at         timestamptz,
  created_at        timestamptz not null default now(),
  unique (organization_id, id),
  foreign key (organization_id, lead_id)
    references public.leads (organization_id, id),
  foreign key (organization_id, property_id)
    references public.properties (organization_id, id)
);

create table public.deal_payments (
  id              uuid primary key default gen_random_uuid(),
  organization_id uuid not null references public.organizations(id) on delete cascade,
  deal_id         uuid not null,
  amount          numeric(14,2) not null check (amount > 0),
  method          text,
  paid_at         timestamptz not null default now(),
  foreign key (organization_id, deal_id)
    references public.deals (organization_id, id) on delete cascade
);

create function private.me(org uuid) returns public.members
language sql stable security definer set search_path = '' as $$
  select m.* from public.members m
  join public.organizations o on o.tenant_id = m.tenant_id
  where o.id = org and m.user_id = auth.uid() and m.is_active
    and (m.organization_id is null or m.organization_id = org);
$$;

create function private.is_paid(org uuid) returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.organizations o
    join public.tenants t on t.id = o.tenant_id
    where o.id = org and (t.trial_ends_at > now()
      or t.current_period_end + interval '3 days' > now()));
$$;

create function private.check_assignee() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if new.assigned_to is not null and not exists (
    select 1 from public.members m
    join public.organizations o on o.tenant_id = m.tenant_id
    where m.id = new.assigned_to and o.id = new.organization_id
      and (m.organization_id is null or m.organization_id = o.id)) then
    raise exception 'Assignee does not belong to this organization';
  end if;
  return new;
end $$;
create trigger assignee before insert or update on public.leads
  for each row execute function private.check_assignee();
create trigger assignee before insert or update on public.site_visits
  for each row execute function private.check_assignee();
create trigger assignee before insert or update on public.deals
  for each row execute function private.check_assignee();

create function private.close_deal() returns trigger
language plpgsql security definer set search_path = '' as $$
begin
  if new.status <> 'completed' then return new; end if;
  if tg_op = 'UPDATE' then
    if old.status = 'completed' then return new; end if;
  end if;
  new.closed_at := now();
  if new.broker_commission is null then
    select round(new.agency_commission * commission_pct / 100, 2)
      into new.broker_commission from public.members where id = new.assigned_to;
  end if;
  update public.properties
     set status = case listing_type when 'sale' then 'sold' else 'rented' end
   where id = new.property_id and status not in ('sold','rented');
  if not found then raise exception 'Property is already sold or rented'; end if;
  update public.leads set status = 'won' where id = new.lead_id;
  return new;
end $$;
create trigger close_deal before insert or update on public.deals
  for each row execute function private.close_deal();

do $$
declare t text;
begin
  foreach t in array array['tenants','organizations','members','billing_payments',
      'properties','customers','leads','interactions','site_visits','deals','deal_payments'] loop
    execute format('alter table public.%I enable row level security', t);
    execute format('revoke all on public.%I from anon, authenticated', t);
    execute format('grant select on public.%I to authenticated', t);
    execute format('grant all on public.%I to service_role', t);
  end loop;

  foreach t in array array['properties','customers','leads','interactions',
                           'site_visits','deals','deal_payments'] loop
    execute format('grant insert, update, delete on public.%I to authenticated', t);
    execute format('create policy paid_add on public.%I as restrictive for insert
      to authenticated with check (private.is_paid(organization_id))', t);
    execute format('create policy paid_edit on public.%I as restrictive for update
      to authenticated using (private.is_paid(organization_id))', t);
    execute format('create policy paid_remove on public.%I as restrictive for delete
      to authenticated using (private.is_paid(organization_id))', t);
  end loop;

  foreach t in array array['customers','interactions'] loop
    execute format('create policy org_all on public.%I for all to authenticated
      using ((private.me(organization_id)).id is not null)
      with check ((private.me(organization_id)).id is not null)', t);
  end loop;

  foreach t in array array['leads','site_visits'] loop
    execute format('create policy assigned on public.%I for all to authenticated
      using ((private.me(organization_id)).role <> ''broker''
             or assigned_to = (private.me(organization_id)).id)
      with check ((private.me(organization_id)).role <> ''broker''
             or assigned_to = (private.me(organization_id)).id)', t);
  end loop;
end $$;

create policy read on public.properties for select to authenticated
  using ((private.me(organization_id)).id is not null);
create policy write on public.properties for all to authenticated
  using ((private.me(organization_id)).role <> 'broker')
  with check ((private.me(organization_id)).role <> 'broker');

create policy manage on public.deals for all to authenticated
  using ((private.me(organization_id)).role in ('owner','admin'))
  with check ((private.me(organization_id)).role in ('owner','admin'));
create policy own on public.deals for select to authenticated
  using (assigned_to = (private.me(organization_id)).id);
create policy manage on public.deal_payments for all to authenticated
  using ((private.me(organization_id)).role in ('owner','admin'))
  with check ((private.me(organization_id)).role in ('owner','admin'));

create policy read on public.organizations for select to authenticated
  using ((private.me(id)).id is not null);
create policy read on public.tenants for select to authenticated using (
  exists (select 1 from public.organizations o where o.tenant_id = tenants.id));
create policy self on public.members for select to authenticated using (
  user_id = auth.uid() or exists (select 1 from public.organizations o
    where o.id = members.organization_id));
create policy owner on public.billing_payments for select to authenticated using (
  exists (select 1 from public.organizations o
    where o.tenant_id = billing_payments.tenant_id and (private.me(o.id)).role = 'owner'));

do $$
declare t text;
begin
  foreach t in array array['customers','leads','site_visits'] loop
    execute format('create policy admin_delete on public.%I as restrictive for delete
      to authenticated using ((private.me(organization_id)).role in (''owner'',''admin''))', t);
  end loop;
end $$;

create policy "Members can view colleagues" on public.profiles for select to authenticated
  using (exists (select 1 from public.members m where m.user_id = profiles.id));

grant usage on schema private to authenticated, service_role;

create view public.v_dashboard with (security_invoker = true) as
select o.tenant_id, o.id as organization_id, o.name,
  (select count(*) from public.properties p where p.organization_id = o.id) as properties,
  (select count(*) from public.leads l
    where l.organization_id = o.id and l.status not in ('won','lost')) as active_leads,
  (select count(*) from public.deals d
    where d.organization_id = o.id and d.status = 'completed') as completed_deals,
  (select coalesce(sum(agency_commission),0) from public.deals d
    where d.organization_id = o.id and d.status = 'completed') as revenue
from public.organizations o;
revoke all on public.v_dashboard from anon, authenticated;
grant select on public.v_dashboard to authenticated, service_role;

create index on public.members (user_id);
create index on public.properties (organization_id, status);
create index on public.leads (organization_id, status);
create index on public.leads (assigned_to);
create index on public.site_visits (organization_id, scheduled_at);
create index on public.deals (organization_id, closed_at);
commit;