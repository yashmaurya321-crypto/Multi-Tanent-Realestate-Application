# Real Estate SaaS

A multi-tenant real estate management platform built for real estate agencies in India. Each agency gets a private workspace to manage branches, team members, property listings, leads, customers, site visits, deals, payments and broker commissions.

Agencies can start with a 14-day free trial and continue using the platform through monthly or yearly subscriptions powered by Razorpay.

The platform replaces spreadsheets and scattered chat messages with a controlled business workflow: capture a lead, assign a broker, schedule property visits, manage negotiations and close a sale or rental. Closing a deal automatically updates the property and lead and calculates the broker's commission.

## Features

### Agency and team management
- Agency registration with a 14-day free trial.
- Create an agency and its first branch during onboarding.
- Invite team members and accept invitations.
- Four roles: Owner, Admin, Employee and Broker.
- Multiple branches under one agency.
- Role-based access and permissions.
- Manage team members, commission percentages and invitations.
- Deactivate members and revoke pending invitations.

### Property management
- Residential and commercial property listings.
- Sale and rental property types.
- Property details including price, city, address, area, bedrooms, amenities and description.
- Upload up to 10 property photos (JPEG, PNG or WebP, maximum 5 MB each).
- Property statuses: Available, On Hold, Sold and Rented.
- Search, filters and pagination.

### Lead management
- Capture and manage customer enquiries.
- Assign leads to brokers.
- Track lead requirements, budgets and sources.
- Fixed lead pipeline with controlled status transitions.
- Reassign leads and automatically transfer eligible upcoming site visits.
- Convert leads into customers.
- Track lead progress from enquiry to completed deal.

### Customer management
- Convert leads into customer profiles.
- Link an existing customer using the same phone number within a branch.
- Store customer preferences and requirements.
- Maintain customer interaction history and notes.

### Site visit management
- Schedule property visits with assigned brokers.
- Validate visit dates and scheduling conflicts.
- Prevent conflicting visits for the same broker or lead within one hour.
- Track completed, cancelled and no-show visits.
- Record visit feedback.
- Display upcoming visits and past visits requiring an outcome.
- Automatic email reminders for upcoming visits when SMTP is configured.

### Deals, payments and commissions
- Create and manage sale and rental deals.
- Track negotiation, completion and cancellation.
- Record payments against deals.
- Prevent recorded payments from exceeding the deal amount.
- Automatically calculate broker commissions when a deal is completed.
- Automatically update property and lead statuses.
- Track broker commission payment status.

### Dashboard and reports
- Role-based dashboards.
- Property, lead, deal, sales and revenue statistics.
- Sales and revenue reports covering up to 24 months.
- Lead performance and broker performance reports.
- CSV report exports.
- Monthly reporting based on Indian time.
- Revenue represents the agency's commission, not the total property transaction value.

### Subscription and billing
- 14-day free trial with Growth plan limits.
- Monthly and yearly subscription options.
- Razorpay subscription integration.
- Automatic subscription renewal handling.
- Webhook signature verification.
- Duplicate webhook event protection.
- Plan-based limits for users, listings and branches.
- Three-day grace period after paid subscription expiry.
- Read-only workspace access after subscription expiry.

## Architecture

| Layer | Technology | Responsibility |
|---|---|---|
| Frontend | Nuxt 4, Vue 3, TypeScript | Landing page, authentication and role-aware dashboard |
| Backend | ASP.NET Core (.NET 10), Entity Framework Core | REST API, business logic, billing and reminders |
| Database | Supabase PostgreSQL | Application data, Row Level Security, triggers and plan limits |
| Authentication | Supabase Auth | User accounts and access tokens |
| File Storage | Supabase Storage | Property photos and uploaded files |
| Payments | Razorpay Subscriptions | Checkout, billing, renewals and webhooks |
| Email | SMTP (optional) | Site visit reminders |

### Request authentication flow

1. Users sign in through Supabase Auth from the frontend.
2. Supabase provides an access token.
3. The frontend sends the access token with every authenticated API request.
4. ASP.NET Core validates the access token and identifies the user.
5. The API executes database operations using the authenticated user's database context.
6. PostgreSQL Row Level Security (RLS) applies additional access restrictions.
7. The API returns the authorized response to the frontend.

This provides multiple security layers through token validation, API permissions and database-level access control.

## Multi-Tenant Architecture

The application uses an agency-based multi-tenant architecture.

### Core concepts

| Concept | Description |
|---|---|
| Tenant | One real estate agency. Owns the subscription and plan. |
| Organization | A branch belonging to an agency. Business records are associated with branches. |
| Member | Connects a user to an agency and branch with a role and commission percentage. |
| Profile | Represents the user's account and platform-level role. |

Important tenancy rules:

- Each agency has its own private workspace.
- An agency can have multiple branches.
- One user can work across multiple branches of the same agency.
- A user consumes only one subscription seat within an agency, regardless of the number of branches.
- A user cannot work for two different agencies.
- Staff members can also own an agency of their own.
- Owners have access across all branches of their agency.
- The platform administrator has a separate platform-level role.

### Roles and permissions

The platform supports four agency roles.

| Area | Owner | Admin | Employee | Broker |
|---|---|---|---|---|
| Properties | Full access | Full access | Read and edit | Read only |
| Customers | Full access | Full access | Read and edit | Own or linked to assigned lead |
| Leads and site visits | Full access | Full access | Read and edit | Assigned records only, no delete |
| Deals | Full access | Full access | No access | Read own deals |
| Deal payments | Full access | Full access | No access | No access |
| Team | Manage Admins, Brokers and Employees | Manage Brokers and Employees | View | No access |
| Subscription | Manage | No access | No access | No access |

### Platform administrator

The SaaS platform administrator has a separate `admin` role in `public.profiles`.

Platform administrator capabilities:

- List registered agencies.
- Suspend agencies.
- Read account and billing records.
- Manage platform-level administration.

The platform administrator cannot access agency business data such as properties, leads, customers or deals.

### Permission enforcement

Permissions are enforced through three layers:

1. **Frontend:** Hides unauthorized pages, navigation items and actions.
2. **Backend:** Checks the permission matrix defined in `Auth/Permissions.cs`.
3. **Database:** PostgreSQL Row Level Security restricts access to tenant and branch data.

Frontend restrictions are not considered a security boundary; the backend and database enforce actual authorization.

## Detailed Business Workflows

### 1. Agency onboarding and invitations

- A new user registers using email and password.
- The user can create a new agency with its first branch or accept an existing invitation.
- Invitations are matched against the user's confirmed email address.
- The application provides an invitation link or mail draft for the inviter to share manually.
- The server does not currently send invitation emails.
- Agency managers can update roles and commission percentages, deactivate members and revoke invitations.

### 2. Property listing workflow

Properties can be registered as residential or commercial and classified as sale or rental listings.

Each property includes:
- Name and description.
- Property type and listing type.
- Price, city and address.
- Area and bedroom information.
- Amenities.
- Up to 10 property images.
- Current listing status.

Property listing statuses:

- Available
- On Hold
- Sold
- Rented

### 3. Lead pipeline

Leads follow a controlled pipeline.

| Current status | Allowed next statuses |
|---|---|
| New | Contacted, Visit, Negotiation, Lost |
| Contacted | New, Visit, Negotiation, Lost |
| Visit | Contacted, Negotiation, Lost |
| Negotiation | Contacted, Visit, Won, Lost |
| Lost | Contacted (reopen) |
| Won | Final |

A lead can become Won only after completing a sale or rental deal.

When a lead is reassigned, its upcoming site visits are also reassigned, except visits already covered by another broker.

### 4. Customer conversion

When converting a lead:

1. The system checks whether a customer with the same phone number already exists in the branch.
2. If an existing customer is found, the lead is linked to that customer.
3. Otherwise, a new customer profile is created.
4. An interaction note is recorded.
5. Customer preferences and interaction history remain available for future reference.

### 5. Site visit scheduling

A site visit connects three records:

- Lead
- Property
- Broker

Validation rules:

- Visit must be scheduled in the future.
- Visit cannot be more than one year ahead.
- Property must be Available or On Hold.
- The same broker cannot have another conflicting visit within one hour.
- The same lead cannot have another conflicting visit within one hour.

Visit outcomes:

- Completed
- Cancelled
- No-show

Completed visits can include feedback.

A background job runs every five minutes and sends email reminders to assigned brokers for visits scheduled within the next 24 hours, provided SMTP is configured.

### 6. Deal, payment and broker commission workflow

A deal starts in Negotiation with a transaction amount and the agency's commission.

Deals can be:
- Negotiation
- Completed
- Cancelled

Payments are recorded against the deal and cannot exceed its total amount.

When a deal is completed, a PostgreSQL database trigger automatically:

1. Sets the deal closing date.
2. Calculates the broker commission using the agency commission and broker's commission percentage, unless a commission has already been entered.
3. Updates the property status to Sold or Rented.
4. Updates the associated lead status to Won.

Managers can subsequently mark the broker commission as paid.

## Subscription Plans

The application supports the following subscription plans:

| Feature | Starter | Growth | Enterprise |
|---|---:|---:|---:|
| Monthly price | ₹999 | ₹2,499 | Contact sales |
| Yearly price | ₹9,990 | ₹24,990 | Contact sales |
| Users | 3 | 15 | Unlimited |
| Property listings | 100 | Unlimited | Unlimited |
| Branches | 2 | 10 | Unlimited |
| Broker commissions | No | Yes | Yes |
| Reports | No | Yes | Yes |

### Trial and subscription rules

- Every new agency receives a 14-day free trial.
- Trial access uses Growth plan limits.
- Paid subscriptions have a three-day grace period.
- After subscription expiry, the workspace becomes read-only.
- Staff management and invitation revocation remain available after expiry.
- Razorpay handles subscription payments and renewals.
- The backend verifies Razorpay webhook signatures.
- Repeated webhook events are ignored.
- The billing page also checks subscription status with Razorpay when opened by the owner.

## Project Structure

```text
.
├── backend/                       # ASP.NET Core REST API
│   ├── Auth/                      # Token validation and permissions
│   ├── Controllers/               # HTTP API endpoints
│   ├── Services/                  # Feature-based business logic
│   ├── Models/                    # Database entities
│   ├── Dtos/                      # API request and response models
│   └── Data/                      # Entity Framework database context
│
└── frontend/                      # Nuxt 4 web application
    ├── app/
    │   ├── pages/                 # Application screens and routes
    │   ├── components/            # Reusable UI components
    │   ├── composables/           # Shared application logic
    │   ├── config/                # Navigation, permissions and constants
    │   ├── middleware/            # Route protection
    │   └── plugins/               # Authenticated API client and plugins
    │
    └── supabase/
        ├── migrations/            # Database schema and migrations
        ├── config.toml            # Local Supabase configuration
        └── tests/                 # Database security tests
```

### Backend organization

| Folder | Responsibility |
|---|---|
| `Auth/` | Token validation, permission matrix and security filters |
| `Controllers/` | HTTP endpoints |
| `Services/` | Business logic grouped by feature |
| `Models/` | Database entities |
| `Dtos/` | API request and response contracts |
| `Data/` | Database context and data access |

Services are organized around features such as Leads, Deals, Properties, SiteVisits, Team and Billing.

### Frontend organization

| Folder | Responsibility |
|---|---|
| `app/pages/` | Landing page, authentication and dashboard screens |
| `app/components/` | Sidebar, top bar, drawers, cards and charts |
| `app/composables/` | Screen logic and API repositories |
| `app/config/` | Navigation, access rules, pipeline and landing page content |
| `app/middleware/` | Route protection |
| `app/plugins/` | Authenticated API client |
| `supabase/` | Database migrations and security tests |

The Supabase SQL migrations are the source of truth for the database schema. Entity Framework migrations are not used to manage the Supabase database schema.

## Prerequisites

Install the following before running the application:

- .NET 10 SDK
- Node.js 22 or later
- npm
- A Supabase project
- Supabase CLI
- Razorpay account (only for subscription billing)
- SMTP server (optional, for email reminders)

## Getting Started

### 1. Database setup

Navigate to the frontend directory:

```bash
cd frontend
```

Link your Supabase project:

```bash
supabase link --project-ref <your-project-ref>
```

Apply the database migrations:

```bash
supabase db push
```

Use a development Supabase project first.

### 2. Backend setup

Navigate to the backend directory:

```bash
cd backend
```

Initialize .NET User Secrets:

```bash
dotnet user-secrets init
```

Configure the Supabase settings:

```bash
dotnet user-secrets set "Supabase:Url" "https://<project-ref>.supabase.co"

dotnet user-secrets set "Supabase:AnonKey" "<anon-key>"

dotnet user-secrets set "ConnectionStrings:Supabase" "<postgres-connection-string>"
```

Run the backend:

```bash
dotnet run
```

The API runs at:

```text
http://localhost:5153
```

Swagger API documentation is available in development.

### 3. Optional backend configuration

The following settings can be configured using .NET User Secrets or environment variables.

| Setting | Purpose |
|---|---|
| `Supabase:JwtSecret` | Legacy shared-secret JWT validation, if applicable |
| `Cors:Origins` | Allowed frontend origins |
| `Razorpay:KeyId` | Razorpay public key ID |
| `Razorpay:KeySecret` | Razorpay secret key |
| `Razorpay:WebhookSecret` | Webhook signature verification |
| `Razorpay:Plans:starter:monthly` | Starter monthly plan ID |
| `Razorpay:Plans:starter:yearly` | Starter yearly plan ID |
| `Razorpay:Plans:growth:monthly` | Growth monthly plan ID |
| `Razorpay:Plans:growth:yearly` | Growth yearly plan ID |
| `Smtp:Host` | SMTP server hostname |
| `Smtp:Port` | SMTP server port |
| `Smtp:User` | SMTP username |
| `Smtp:Password` | SMTP password |
| `Smtp:From` | Sender email address |

For local development, configure allowed CORS origins in `appsettings.Development.json`.

SMTP reminders are disabled when `Smtp:Host` is empty.

### 4. Razorpay webhook configuration

Configure your Razorpay webhook URL to point to:

```text
https://<your-public-api-domain>/api/webhooks/razorpay
```

Configure the matching webhook secret in the backend settings.

### 5. Frontend setup

Navigate to the frontend directory:

```bash
cd frontend
```

Create a `.env` file:

```env
SUPABASE_URL=https://<project-ref>.supabase.co
SUPABASE_KEY=<anon-key>
NUXT_PUBLIC_API_BASE=http://localhost:5153
```

Install dependencies:

```bash
npm install
```

Start the development server:

```bash
npm run dev
```

The frontend opens at:

```text
http://localhost:3000
```

### 6. Platform administrator setup

To create a SaaS platform administrator:

1. Open the Supabase SQL Editor.
2. Find the corresponding user's record in `public.profiles`.
3. Update the user's platform role to `admin`.

Example:

```sql
UPDATE public.profiles
SET role = 'admin'
WHERE id = '<user-id>';
```

Only authorized platform administrators should receive this role.

## Security

The application uses multiple security mechanisms to protect agency data.

### Authentication and authorization

- Supabase Auth handles user authentication.
- The backend validates access tokens on authenticated requests.
- API permissions are checked against the role permission matrix.
- Tenant and branch access is validated before business operations.

### Database security

- PostgreSQL Row Level Security protects tenant data.
- Database policies restrict unauthorized access to agency and branch records.
- Database triggers handle automated deal completion updates and commission calculations.
- Supabase SQL migrations maintain the database schema.

### Secrets management

Never commit the following to Git:

- `.env` files.
- Supabase database connection strings.
- Razorpay secret keys.
- Razorpay webhook secrets.
- SMTP passwords.
- Other private credentials.

Use .NET User Secrets for local backend development and secure environment variables in production.

### RLS security tests

Database security tests are located at:

```text
frontend/supabase/tests/rls_roles.sql
```

Run these tests only against a development database.

## Known Limitations and Current Gaps

The following items are not fully implemented or have known limitations:

1. **Platform administrator UI:** The administrator screen is currently a placeholder, although the related API exists.
2. **Settings section:** The Settings section is currently a placeholder.
3. **Invitation emails:** Invitation links must be shared manually. The backend does not send invitation emails.
4. **Custom roles:** The landing page mentions custom roles, but this functionality has not been implemented.
5. **Broker targets:** The landing page mentions broker targets, but this functionality has not been implemented.
6. **Razorpay invoice pagination:** The billing implementation currently reads only the newest page of Razorpay invoices.
7. **Automated testing:** No automated API or frontend tests were found.
8. **Database testing:** The existing test file covers database security rules.
9. **Documentation:** The frontend README still contains the default Nuxt starter documentation.
10. **Team documentation:** `ROLES.md` states that team management screens are unavailable, but a Team page now exists. The documentation needs updating.

## Development Notes

- Use a development Supabase project when testing migrations and RLS policies.
- Keep database schema changes inside Supabase SQL migrations.
- Keep business logic in backend services rather than duplicating it across controllers.
- Use DTOs for API request and response contracts.
- Apply tenant and branch authorization to all business operations.
- Never rely only on frontend role checks for security.
- Test Razorpay webhooks using a development configuration before production deployment.
- Keep frontend and backend environment configurations separate.

## Future Improvements

Potential improvements for future development:

- Complete platform administrator management screens.
- Implement agency and branch settings.
- Add automated API integration tests.
- Add frontend component and end-to-end tests.
- Implement automated invitation emails.
- Add custom roles and configurable permissions.
- Add broker targets and performance tracking.
- Improve Razorpay invoice pagination and billing history.
- Expand automated deployment and monitoring.

## Project Goal

The goal of this project is to provide Indian real estate agencies with a centralized, secure and scalable SaaS platform that simplifies property management, lead tracking, broker coordination, customer management, site visits, sales and subscription billing.

By combining Nuxt, ASP.NET Core, Supabase PostgreSQL, Row Level Security and Razorpay, the application provides a structured multi-tenant architecture that can support multiple real estate agencies independently within a single SaaS platform.
