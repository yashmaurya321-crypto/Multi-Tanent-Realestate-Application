begin;
create function pg_temp.login(n int) returns void language sql as $$
  select set_config('request.jwt.claims',
    json_build_object('sub', format('00000000-0000-0000-0000-%s', lpad(n::text,12,'0')), 'role','authenticated')::text, true);
$$;
create function pg_temp.run(q text) returns int language plpgsql as $$
declare n int;
begin
  execute q; get diagnostics n = row_count; return n;
exception when others then return -1;
end $$;
create function pg_temp.expect(label text, actual bigint, wanted bigint) returns void language plpgsql as $$
begin
  if actual is distinct from wanted then raise exception 'FAIL %: got %, wanted %', label, actual, wanted; end if;
  raise notice 'ok  %', label;
end $$;

insert into auth.users (id, email, email_confirmed_at)
select format('00000000-0000-0000-0000-%s', lpad(n::text,12,'0'))::uuid, 'u'||n||'@rls.test', now()
from generate_series(1,7) n;
update public.profiles set role = 'admin' where email = 'u1@rls.test';

select pg_temp.login(2); select public.create_agency('Alpha Realty','Virar');
select pg_temp.login(7); select public.create_agency('Beta Realty','Vasai');
create temp table ids on commit drop as
  select o.tenant_id t, o.id o from public.organizations o where o.name = 'Virar';
grant select on ids to authenticated;
insert into public.members (tenant_id, organization_id, user_id, role)
select t, o, format('00000000-0000-0000-0000-%s', lpad(n::text,12,'0'))::uuid, r
from ids, (values (3,'admin'),(4,'broker'),(5,'employee')) v(n,r);
insert into public.customers (id, organization_id, name, phone)
select '10000000-0000-0000-0000-000000000001', o, 'Hidden Customer', '1' from ids;

set local role authenticated;

select pg_temp.login(4);
select pg_temp.expect('broker cannot see unrelated customer', (select count(*) from public.customers), 0);
select pg_temp.expect('broker can add own customer', pg_temp.run($$insert into public.customers(organization_id,name,phone) select o,'Mine','2' from ids returning *$$), 1);
select pg_temp.expect('broker sees only own customer', (select count(*) from public.customers), 1);
select pg_temp.expect('broker cannot add property', pg_temp.run($$insert into public.properties(organization_id,title,category,listing_type,price,city) select o,'x','residential','sale',1,'Virar' from ids$$), -1);
select pg_temp.expect('broker cannot link hidden customer', pg_temp.run($$insert into public.leads(organization_id,contact_name,contact_phone,customer_id,assigned_to)
  select o,'x','1','10000000-0000-0000-0000-000000000001',(select id from public.members where user_id=auth.uid()) from ids$$), -1);
select pg_temp.expect('broker can add own lead without customer', pg_temp.run($$insert into public.leads(organization_id,contact_name,contact_phone,assigned_to)
  select o,'New person','9',(select id from public.members where user_id=auth.uid()) from ids$$), 1);
select pg_temp.expect('broker can create the customer of own lead', pg_temp.run($$insert into public.customers(organization_id,name,phone)
  select organization_id,contact_name,contact_phone from public.leads where contact_name='New person' returning *$$), 1);
select pg_temp.expect('broker can convert own lead', pg_temp.run($$update public.leads set converted_at=now(),
  customer_id=(select id from public.customers where name='New person') where contact_name='New person' returning *$$), 1);
select pg_temp.expect('broker can note the conversion', pg_temp.run($$insert into public.interactions(organization_id,customer_id,notes)
  select organization_id,customer_id,'Converted' from public.leads where contact_name='New person' returning *$$), 1);
select pg_temp.expect('broker cannot add lead for nobody', pg_temp.run($$insert into public.leads(organization_id,contact_name,contact_phone) select o,'x','8' from ids$$), -1);
select pg_temp.expect('broker sees only self and owner', (select count(*) from public.members), 2);
select pg_temp.expect('broker cannot promote self', pg_temp.run($$update public.members set role='admin' where user_id=auth.uid()$$), 0);
select pg_temp.expect('broker cannot invite', pg_temp.run($$insert into public.invitations(tenant_id,organization_id,email,role) select t,o,'z@rls.test','employee' from ids$$), -1);

select pg_temp.login(5);
select pg_temp.expect('employee sees all customers', (select count(*) from public.customers), 3);
select pg_temp.expect('employee can add property', pg_temp.run($$insert into public.properties(organization_id,title,category,listing_type,price,city) select o,'Flat','residential','sale',1,'Virar' from ids$$), 1);
select pg_temp.expect('employee cannot delete property', pg_temp.run($$delete from public.properties$$), 0);
select pg_temp.expect('employee sees no deals', (select count(*) from public.deals), 0);
select pg_temp.expect('employee cannot change roles', pg_temp.run($$update public.members set role='employee' where role='broker'$$), 0);
select pg_temp.expect('employee sees no agency account', (select count(*) from public.tenants), 0);

select pg_temp.login(3);
select pg_temp.expect('admin can deactivate broker', pg_temp.run($$update public.members set is_active=false where role='broker'$$), 1);
select pg_temp.expect('admin can reactivate broker', pg_temp.run($$update public.members set is_active=true where role='broker'$$), 1);
select pg_temp.expect('admin cannot create admin', pg_temp.run($$update public.members set role='admin' where role='broker'$$), -1);
select pg_temp.expect('admin cannot touch owner', pg_temp.run($$update public.members set is_active=false where role='owner'$$), 0);
select pg_temp.expect('admin can invite employee', pg_temp.run($$insert into public.invitations(tenant_id,organization_id,email,role) select t,o,'u6@rls.test','employee' from ids$$), 1);

select pg_temp.login(5);
select pg_temp.expect('employee can add lead', pg_temp.run($$insert into public.leads(id,organization_id,contact_name,contact_phone)
  select '20000000-0000-0000-0000-000000000001',o,'Walk in','7' from ids$$), 1);
select pg_temp.login(4);
select pg_temp.expect('broker cannot see unassigned lead', (select count(*) from public.leads where contact_name='Walk in'), 0);
select pg_temp.login(5);
select pg_temp.expect('employee can give the broker a visit', pg_temp.run($$insert into public.site_visits(organization_id,lead_id,property_id,assigned_to,scheduled_at)
  select o,'20000000-0000-0000-0000-000000000001',(select id from public.properties limit 1),
    (select id from public.members where role='broker'), now() + interval '2 hours' from ids$$), 1);
select pg_temp.login(4);
select pg_temp.expect('covering broker sees the lead', (select count(*) from public.leads where contact_name='Walk in'), 1);
select pg_temp.expect('covering broker cannot change the lead', pg_temp.run($$update public.leads set status='lost' where contact_name='Walk in'$$), 0);
select pg_temp.expect('covering broker can record the outcome', pg_temp.run($$update public.site_visits set status='cancelled', feedback='Asked to postpone'$$), 1);
select pg_temp.login(7);
select pg_temp.expect('other agency sees no Alpha leads', (select count(*) from public.leads), 0);
select pg_temp.expect('other agency sees no Alpha visits', (select count(*) from public.site_visits), 0);

select pg_temp.login(6);
select pg_temp.expect('invitee sees invitation', (select count(*) from public.my_invitations()), 1);
select pg_temp.expect('invitee can accept', pg_temp.run($$select public.accept_invitation((select id from public.my_invitations()))$$), 1);
select pg_temp.expect('invitee now sees branch', (select count(*) from public.organizations), 1);

select pg_temp.login(7);
select pg_temp.expect('other agency sees no Alpha customers', (select count(*) from public.customers), 0);
select pg_temp.expect('other agency cannot edit Alpha staff', pg_temp.run($$update public.members set is_active=false where role<>'owner'$$), 0);

select pg_temp.login(2);
select public.create_organization((select o from ids), 'Nalasopara');
select pg_temp.expect('owner can invite the broker to another branch', pg_temp.run($$insert into public.invitations(tenant_id,organization_id,email,role)
  select tenant_id,id,'u4@rls.test','broker' from public.organizations where name='Nalasopara'$$), 1);
select pg_temp.login(4);
select pg_temp.expect('broker can join the second branch', pg_temp.run($$select public.accept_invitation((select id from public.my_invitations()))$$), 1);
select pg_temp.expect('broker sees both branches', (select count(*) from public.organizations), 2);
select pg_temp.login(7);
select pg_temp.expect('other agency can invite the broker', pg_temp.run($$insert into public.invitations(tenant_id,organization_id,email,role)
  select tenant_id,id,'u4@rls.test','broker' from public.organizations where name='Vasai'$$), 1);
select pg_temp.login(4);
select pg_temp.expect('broker cannot join a second agency', pg_temp.run($$select public.accept_invitation((select id from public.my_invitations()))$$), -1);

select pg_temp.expect('broker can create own agency', pg_temp.run($$select public.create_agency('Gamma Realty','Palghar')$$), 1);
select pg_temp.expect('broker cannot own two agencies', pg_temp.run($$select public.create_agency('Delta Realty','Dahanu')$$), -1);
select pg_temp.expect('broker sees own agency and both branches', (select count(*) from public.organizations), 3);
select pg_temp.expect('broker cannot move leads to own agency', pg_temp.run($$update public.leads
  set organization_id=(select id from public.organizations where name='Palghar'), assigned_to=null, customer_id=null
  where contact_name='New person'$$), -1);
select pg_temp.login(2);
select pg_temp.expect('employer cannot see the broker''s agency', (select count(*) from public.organizations where name='Palghar'), 0);

select pg_temp.login(7);
reset role;
create temp table beta on commit drop as select id o, tenant_id t from public.organizations where name='Vasai';
grant select on beta to authenticated;
set local role authenticated;
select pg_temp.expect('growth allows 10 organizations', (select sum(pg_temp.run(format(
  'select public.create_organization(%L, %L)', o, 'Branch '||n))) from beta, generate_series(2,10) n), 9);
select pg_temp.expect('growth refuses the 11th', pg_temp.run($$select public.create_organization((select o from beta), 'Branch 11')$$), -1);
reset role;
delete from public.organizations where name like 'Branch %' and tenant_id = (select t from beta);
update public.tenants set plan_code='starter', current_period_end=now() + interval '30 days' where id = (select t from beta);
set local role authenticated;
select pg_temp.expect('starter allows 2 organizations', pg_temp.run($$select public.create_organization((select o from beta), 'Branch 2')$$), 1);
select pg_temp.expect('starter refuses the 3rd', pg_temp.run($$select public.create_organization((select o from beta), 'Branch 3')$$), -1);

select pg_temp.login(1);
select pg_temp.expect('saas admin sees all agencies', (select count(*) from public.tenants where name in ('Alpha Realty','Beta Realty')), 2);
select pg_temp.expect('saas admin sees no business data', (select count(*) from public.customers), 0);
select pg_temp.expect('saas admin can suspend', pg_temp.run($$update public.tenants set suspended_at=now() where name='Alpha Realty'$$), 1);
select pg_temp.login(2);
select pg_temp.expect('suspended owner sees nothing', (select count(*) from public.customers), 0);
rollback;
