# Real Estate SaaS: Project Description

## Overview

This is a multi-tenant web application for real estate agencies in India. An agency registers, gets a private workspace and a 14-day trial, and then manages its branches, team, property listings, leads, customers, site visits, sales and broker commissions in one place. Agencies pay for the service by subscription through Razorpay.

The product replaces spreadsheets and chat messages with one controlled workflow: a lead is captured, assigned to a broker, taken to see properties, moved into negotiation and closed as a sale or rental. Closing a deal updates the property and lead and calculates the broker's commission.

## Architecture

| Layer | Technology | Responsibility |
|---|---|---|
| Frontend | Nuxt 4, Vue 3, TypeScript | Landing page, sign-in, role-aware dashboard |
| Backend | ASP.NET Core on .NET 10, Entity Framework Core | REST API, business rules, billing, reminders |
| Database | Supabase PostgreSQL | Data, Row Level Security, triggers, plan limits |
| Sign-in and files | Supabase Auth and Storage | Accounts, access tokens, property photos |
| Payments | Razorpay subscriptions | Checkout, renewals, webhooks |
| Email | SMTP (optional) | Site visit reminders |

The user signs in with Supabase from the browser. The frontend sends the access token with each API call. The API validates the token, then runs the request inside a database transaction as the signed-in user, so the database's own security rules apply as well as the API's.

## Tenancy and structure

- A **tenant** is one agency. It holds the subscription and plan.
- An **organization** is a branch of an agency. Properties, leads and other business records belong to a branch.
- A **member** links a user to an agency and branch with a role and a commission percentage. An owner covers all branches.
- A **profile** is the user account. A platform role of `admin` marks the SaaS administrator.

One person can work in several branches of the same agency and uses one plan seat. They cannot work for two agencies, but staff can also own one agency of their own.

## Roles and permissions

| Area | Owner | Admin | Employee | Broker |
|---|---|---|---|---|
| Properties | Full | Full | Read and edit | Read |
| Customers | Full | Full | Read and edit | Own or linked to an assigned lead |
| Leads and site visits | Full | Full | Read and edit | Assigned only, no delete |
| Deals | Full | Full | None | Read own |
| Deal payments | Full | Full | None | None |
| Team | Manage admins, brokers, employees | Manage brokers, employees | View | None |
| Subscription | Manage | None | None | None |

The SaaS administrator can list and suspend agencies and read account and billing records, but cannot see their business data.

The rules are enforced in layers: the frontend hides pages and actions, the API checks a permission matrix (`Auth/Permissions.cs`), and PostgreSQL Row Level Security restricts the rows.

## Features

### Onboarding and team

Users register with email and password, then either create an agency with its first branch or accept an invitation. Invitations are matched on the confirmed email address. The app gives the inviter a link or mail draft to share; the server does not send invitation emails. Managers can change roles and commission rates, deactivate members and revoke invitations.

### Properties

Listings are residential or commercial, for sale or rent, with price, city, address, area, bedrooms, amenities and description. Status is available, on hold, sold or rented. Each property takes up to 10 photos (JPEG, PNG or WebP, 5 MB each). The list can be searched, filtered and paged.

### Leads

A lead has contact details, requirement, budget, source and an assigned broker. It moves through a fixed pipeline:

| From | Can move to |
|---|---|
| New | Contacted, Visit, Negotiation, Lost |
| Contacted | New, Visit, Negotiation, Lost |
| Visit | Contacted, Negotiation, Lost |
| Negotiation | Contacted, Visit, Won, Lost |
| Lost | Contacted (reopen) |
| Won | Final |

A lead becomes Won only by completing a sale. Reassigning a lead also moves its upcoming visits, except those another broker is covering.

### Customers

Converting a lead creates a customer profile, or links an existing one with the same phone number in that branch, and records an interaction note. Customer profiles keep preferences and an interaction history.

### Site visits

A visit links a lead, a property and a broker. It must be in the future and within one year, the property must be available or on hold, and the same broker or lead cannot have another visit within an hour. Visits are later marked completed, cancelled or no-show, with feedback.

The app lists upcoming visits and past ones still needing an outcome. A background job runs every five minutes and emails the assigned broker about visits in the next 24 hours, if SMTP is configured.

### Sales, payments and commissions

A deal starts in negotiation with an amount and the agency's commission, then is completed or cancelled. Payments are recorded against it and cannot exceed the deal amount. On completion, a database trigger:

1. Sets the closing date.
2. Calculates broker commission as agency commission × the broker's percentage, unless one was already entered.
3. Marks the property sold or rented.
4. Marks the lead won.

Managers can then mark the broker commission as paid.

### Dashboard and reports

The home page shows property, lead, deal, sales and revenue figures according to the user's role. Reports cover up to 24 months of sales, revenue, leads and broker performance, with CSV export. Months follow Indian time. Revenue means the agency's commission, not the property price.

## Subscription plans

| Plan | Monthly | Yearly | Users | Listings | Branches | Commissions and reports |
|---|---|---|---|---|---|---|
| Starter | ₹999 | ₹9,990 | 3 | 100 | 2 | No |
| Growth | ₹2,499 | ₹24,990 | 15 | Unlimited | 10 | Yes |
| Enterprise | Contact sales | Contact sales | Unlimited | Unlimited | Unlimited | Yes |

The trial has Growth limits. Paid access has a three-day grace period. After a subscription expires the workspace is read-only, although staff can still be changed and invitations revoked. The API verifies Razorpay signatures, ignores repeated webhook events, and also checks Razorpay when the owner opens the billing page.

## Code organization

### Backend

| Folder | Contents |
|---|---|
| `Auth/` | Token validation, permission matrix, per-request security filters |
| `Controllers/` | HTTP endpoints |
| `Services/` | Business logic, grouped by feature (Leads, Deals, Properties, SiteVisits, Team, Billing and others) |
| `Models/`, `Dtos/` | Database entities and API request and response shapes |
| `Data/` | Entity Framework database context |

### Frontend

| Folder | Contents |
|---|---|
| `app/pages/` | Screens, with dashboard routes scoped by agency and branch |
| `app/components/` | Sidebar, top bar, drawers, lead and visit cards, charts |
| `app/composables/` | Screen logic and API repositories |
| `app/config/` | Navigation, access rules, pipeline, landing page content |
| `app/middleware/`, `app/plugins/` | Route protection and the authenticated API client |
| `supabase/` | Migrations, local configuration and security tests |

The database schema is owned by the Supabase SQL migrations, not by Entity Framework migrations.

## Setup

1. Apply the migrations with `supabase db push`, preferably on a development project first.
2. Configure the backend with the Supabase URL and database connection string, allowed CORS origins, Razorpay keys and plan IDs, and optionally SMTP. Keep secrets in user secrets or environment variables.
3. Run the API with `dotnet run`.
4. In the frontend, set the Supabase URL and key, set `NUXT_PUBLIC_API_BASE` if the API is not on `http://localhost:5153`, then run `npm install` and `npm run dev`.
5. To create a SaaS administrator, set that user's profile role to `admin` in the Supabase SQL editor.

Swagger API documentation is available in development.

## Current gaps

- The platform administrator screen is a placeholder, although its API exists.
- The Settings section is a placeholder.
- The server does not send invitation emails.
- The landing page mentions custom roles and broker targets, which I did not find implemented.
- `ROLES.md` says there are no team management screens, but a Team page now exists.
- The billing code reads only the newest page of Razorpay invoices.
- The one test file I found covers database security rules; I found no API or frontend tests.
- The frontend README is still the default Nuxt starter text.
