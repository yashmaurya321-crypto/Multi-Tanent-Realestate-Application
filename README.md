# Real Estate SaaS

A multi-tenant web application for real estate agencies. Each agency gets a private workspace to manage branches, team members, property listings, leads, customers, site visits, sales and broker commissions, paid for by subscription.

## Features

- Agency onboarding with a 14-day trial and team invitations
- Four roles: Owner, Admin, Employee and Broker
- Multiple branches per agency
- Property listings with search, filters and photos
- Lead pipeline with assignment and conversion to customers
- Site visit scheduling with clash checks and email reminders
- Deals, payments and automatic broker commission
- Dashboard and reports with CSV export
- Razorpay subscriptions with plan limits

## Tech stack

| Part | Technology |
|---|---|
| Frontend | Nuxt 4, Vue 3, TypeScript |
| Backend | ASP.NET Core (.NET 10), Entity Framework Core |
| Database | Supabase PostgreSQL with Row Level Security |
| Auth and storage | Supabase |
| Payments | Razorpay |

## Project structure

```
.
├── backend/            REST API
│   ├── Auth/           token validation and permissions
│   ├── Controllers/    HTTP endpoints
│   ├── Services/       business logic, grouped by feature
│   ├── Models/  Dtos/  entities and API contracts
│   └── Data/           database context
└── froentned/          web app
    ├── app/            pages, components, composables, config
    └── supabase/       migrations and security tests
```

## Prerequisites

- .NET 10 SDK
- Node.js 22 or later
- A Supabase project and the Supabase CLI
- A Razorpay account (only for billing)
- An SMTP server (only for email reminders)

## Getting started

### 1. Database

```bash
cd froentned
supabase link --project-ref <your-project-ref>
supabase db push
```

Use a development project first.

### 2. Backend

```bash
cd backend
dotnet user-secrets init
dotnet user-secrets set "Supabase:Url" "https://<project-ref>.supabase.co"
dotnet user-secrets set "Supabase:AnonKey" "<anon-key>"
dotnet user-secrets set "ConnectionStrings:Supabase" "<postgres-connection-string>"
dotnet run
```

The API runs on `http://localhost:5153`. Swagger is available in development.

Optional settings:

| Setting | Purpose |
|---|---|
| `Supabase:JwtSecret` | For projects that sign tokens with the legacy shared secret |
| `Cors:Origins` | Allowed frontend addresses; set in `appsettings.Development.json` for local use |
| `Razorpay:KeyId`, `Razorpay:KeySecret`, `Razorpay:WebhookSecret` | Billing |
| `Razorpay:Plans:starter:monthly` (also `yearly`, and `growth`) | Razorpay plan IDs |
| `Smtp:Host`, `Smtp:Port`, `Smtp:User`, `Smtp:Password`, `Smtp:From` | Visit reminders; off when `Host` is empty |

For Razorpay webhooks, point them to `/api/webhooks/razorpay` on your public API address.

### 3. Frontend

Create `froentned/.env`:

```env
SUPABASE_URL=https://<project-ref>.supabase.co
SUPABASE_KEY=<anon-key>
NUXT_PUBLIC_API_BASE=http://localhost:5153
```

Then run:

```bash
cd froentned
npm install
npm run dev
```

The app opens on `http://localhost:3000`.

### 4. Platform administrator

In the Supabase SQL editor, set `role` to `admin` on the user's row in `public.profiles`.

## Security

- The API checks every request against a role permission matrix.
- PostgreSQL Row Level Security keeps each agency's data separate.
- Never commit `.env` files, connection strings or Razorpay secrets.

`froentned/supabase/tests/rls_roles.sql` tests the database security rules. Run it only against a development database.

## Known limitations

- The platform administrator and Settings screens are not finished.
- Invitation links must be shared manually.
- There are no automated API or frontend tests.
