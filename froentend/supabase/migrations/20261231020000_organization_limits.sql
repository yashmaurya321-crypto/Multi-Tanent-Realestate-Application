begin;

alter table public.plans add column max_organizations integer;
update public.plans set max_organizations = 2  where code = 'starter';
update public.plans set max_organizations = 10 where code = 'growth';

create function private.limit_organizations() returns trigger
language plpgsql security definer set search_path = '' as $$
declare cap integer;
begin
  perform pg_advisory_xact_lock(hashtextextended('limit:' || new.tenant_id::text, 0));
  cap := (private.plan_of(new.tenant_id)).max_organizations;
  if cap is not null and
      (select count(*) from public.organizations o where o.tenant_id = new.tenant_id) >= cap then
    raise exception 'Your plan allows % organizations. Upgrade to add more.', cap using errcode = 'PL001';
  end if;
  return new;
end $$;
create trigger plan_limit before insert on public.organizations
  for each row execute function private.limit_organizations();

commit;
