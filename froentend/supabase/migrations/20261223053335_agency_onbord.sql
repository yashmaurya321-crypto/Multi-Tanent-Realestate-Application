begin;

create function public.create_agency(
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

  if exists (select 1 from public.members
             where user_id = uid and (is_active or role = 'owner')) then
    raise exception 'You already belong to an agency' using errcode = '23505';
  end if;

  insert into public.tenants (name) values (trim(agency_name))
  returning id into new_tenant;

  insert into public.organizations (tenant_id, name, city, phone)
  values (new_tenant, trim(org_name), org_city, org_phone);

  insert into public.members (tenant_id, organization_id, user_id, role)
  values (new_tenant, null, uid, 'owner');

  return new_tenant;
end $$;
revoke all on function public.create_agency(text, text, text, text) from public, anon;
grant execute on function public.create_agency(text, text, text, text) to authenticated;

create function private.my_tenant_ids() returns setof uuid
language sql stable security definer set search_path = '' as $$
  select tenant_id from public.members where user_id = auth.uid() and is_active;
$$;

create policy tenant_owners on public.members for select to authenticated
  using (role = 'owner' and tenant_id in (select private.my_tenant_ids()));

grant update (name, city, phone) on public.organizations to authenticated;
create policy manage_update on public.organizations for update to authenticated
  using ((private.me(id)).role in ('owner','admin') and private.is_paid(id))
  with check ((private.me(id)).role in ('owner','admin'));

commit;