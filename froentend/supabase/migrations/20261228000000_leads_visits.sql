begin;

alter table public.leads
  add column contact_name  text,
  add column contact_phone text,
  add column contact_email text,
  add column converted_at  timestamptz;

update public.leads l
   set contact_name = c.name, contact_phone = c.phone, contact_email = c.email, converted_at = l.created_at
  from public.customers c
 where c.id = l.customer_id and c.organization_id = l.organization_id;

alter table public.leads
  alter column contact_name set not null,
  alter column contact_phone set not null,
  alter column customer_id drop not null;

drop policy broker_link on public.leads;
create policy broker_link on public.leads as restrictive for insert to authenticated
  with check ((private.me(organization_id)).role <> 'broker' or customer_id is null
    or exists (select 1 from public.customers c where c.id = customer_id));
drop policy broker_link_edit on public.leads;
create policy broker_link_edit on public.leads as restrictive for update to authenticated
  using (true)
  with check ((private.me(organization_id)).role <> 'broker' or customer_id is null
    or exists (select 1 from public.customers c where c.id = customer_id));

create function private.has_visit_for(org uuid, lead uuid) returns boolean
language sql stable security definer set search_path = '' as $$
  select exists (select 1 from public.site_visits v
    where v.organization_id = org and v.lead_id = lead
      and v.assigned_to = (private.me(org)).id);
$$;
create policy visit_lead on public.leads for select to authenticated
  using (private.has_visit_for(organization_id, id));

alter table public.site_visits add column reminder_sent_at timestamptz;

create function private.reset_reminder() returns trigger
language plpgsql set search_path = '' as $$
begin
  if new.scheduled_at is distinct from old.scheduled_at
     or new.assigned_to is distinct from old.assigned_to then
    new.reminder_sent_at := null;
  end if;
  return new;
end $$;
create trigger reset_reminder before update on public.site_visits
  for each row execute function private.reset_reminder();

create index on public.site_visits (scheduled_at) where status = 'scheduled' and reminder_sent_at is null;
create index on public.site_visits (lead_id);

commit;
