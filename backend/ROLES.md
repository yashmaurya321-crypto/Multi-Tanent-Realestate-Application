# Roles and permissions

SaaS Admin is `profiles.role = 'admin'`. The agency roles are `members.role`.

| Resource | Owner | Admin (own branch) | Employee | Broker |
|---|---|---|---|---|
| Properties | read, write, delete | read, write, delete | read, write | read |
| Customers, interactions | all | all | read, write | own or with an assigned lead |
| Leads, site visits | all | all | read, write | assigned only; no delete |
| Deals | all | all | none | read own |
| Deal payments | all | all | none | none |
| Team list | read | read | read | none |
| Roles, deactivation, invites | admin, broker, employee | broker, employee | none | none |
| Billing records | read | none | none | none |

SaaS Admin: lists and suspends agencies, reads account and billing rows. No access to agency business data.

One person can work in several branches of the same agency (one `members` row per branch, one plan seat),
but not for two agencies. Staff can also create and own one agency of their own, besides their job.
An agency can have 2 organizations on Starter, 10 on Growth (and during the trial), unlimited on Enterprise.

Nobody can change their own role, or create or edit an owner. An expired subscription is read-only,
except that staff can still be changed or deactivated and invitations revoked.

## Where it is enforced
- **RLS:** `supabase/migrations/20261226000000_roles_permissions.sql` (plus 002 and 003).
- **API:** `backend/Auth/Permissions.cs` (matrix) and `backend/Auth/RlsAttribute.cs`. Each request runs as the
  `authenticated` database role, so RLS also applies to the API.
- New endpoints need `[OrgAccess(...)]` with `[Resource(...)]`, `[SaasAdmin]` or `[Rls]`. Without one, the
  action runs as the connection's database user and may bypass RLS.

## Setup
1. `supabase db push` (try on a dev project first). The migration fails if a user already has two active memberships.
2. Make yourself SaaS admin, in the Supabase SQL editor:
   `update public.profiles set role = 'admin' where email = 'you@example.com';`
3. Keep "Confirm email" ON in Supabase Auth. Invitations are matched on the confirmed email address.
4. Optional test (rolls back): `psql "$DB_URL" -v ON_ERROR_STOP=1 -f supabase/tests/rls_roles.sql`

## Endpoints
- `GET /api/orgs/{orgId}/me`
- CRUD: `/api/orgs/{orgId}/` `properties`, `customers`, `interactions`, `leads`, `site-visits`, `deals`, `deal-payments`
- `GET leads/search`, `GET leads/summary`, `PATCH leads/{id}/status`, `PATCH leads/{id}/assignee`,
  `POST leads/{id}/convert`, `GET brokers`
- `GET site-visits/search`, `GET site-visits/reminders`, `PATCH site-visits/{id}/status`
  (`POST`/`PUT site-visits` schedules and reschedules)
- `GET team`, `PATCH team/{memberId}`, `GET|POST invitations`, `DELETE invitations/{id}` (same prefix)
- `GET /api/invitations/mine`, `POST /api/invitations/{id}/accept`
- `GET /api/platform/agencies`, `PUT /api/platform/agencies/{tenantId}/suspension`

## Not included
- Invitation emails (the invited person registers or signs in, then sees the invite).
- Team management and SaaS admin screens.
- Employees can read colleagues' commission percentage.

## Leads and site visits
- Assigning leads: owner, admin, employee. A broker covering a visit can read that lead, not change it.
- Email reminders to the assigned broker, 24 hours ahead, are off until SMTP is set
  (`Smtp:Host`, `Smtp:Port`, `Smtp:User`, `Smtp:Password`, `Smtp:From`; keep the password in user secrets).
