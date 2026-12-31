begin;

create function public.create_organization(
  current_org uuid, org_name text, org_city text default null, org_phone text default null)
returns uuid
language plpgsql security definer set search_path = '' as $$
declare
  caller public.members := private.me(current_org);
  new_org uuid;
begin
  if caller.id is null or caller.role <> 'owner' or not private.is_paid(current_org) then
    raise exception 'Only the owner of a paid-up agency can add organizations' using errcode = '42501';
  end if;
  if coalesce(length(trim(org_name)), 0) not between 2 and 120 then
    raise exception 'Names must be 2 to 120 characters' using errcode = '23514';
  end if;

  insert into public.organizations (tenant_id, name, city, phone)
  values (caller.tenant_id, trim(org_name), nullif(trim(org_city), ''), nullif(trim(org_phone), ''))
  returning id into new_org;

  return new_org;
end $$;
revoke all on function public.create_organization(uuid, text, text, text) from public, anon;
grant execute on function public.create_organization(uuid, text, text, text) to authenticated;

commit;
