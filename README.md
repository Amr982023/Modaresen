# مدرسين بورسعيد | Modaresen Port Said

A local marketplace that connects students and parents in Port Said with private tutors,
university instructors and course instructors. It is a directory with a trust layer, not an
online teaching platform: people find a teacher, see the price for the subject, grade and area
they need, and contact them. A review can only be written after both sides confirm that a
lesson happened, and verification is a record of documents checked, never a claim about quality.

- Frontend (Next.js 15, App Router, RTL Arabic): https://modaresen-app.vercel.app
- API (.NET 8, CQRS with MediatR, EF Core): https://modaresenapi.runasp.net
- Health check: https://modaresenapi.runasp.net/health

## Layout

```
frontend/                    Next.js app (public site + dashboard)
src/
  Modaresen.Domain/          Entities and business rules, no framework
  Modaresen.Application/     Commands, queries, DTOs, validation (MediatR)
  Modaresen.Infrastructure/  EF Core, repositories, JWT, seed data
  Modaresen.API/             Controllers, middleware, composition root
tests/
  Modaresen.UnitTests/       Domain rules plus HTTP tests against the real API
Modaresen.sln
```

## Run the frontend

```bash
cd frontend
npm install
API_BASE_URL=https://modaresenapi.runasp.net npm run dev   # http://localhost:3000
```

`API_BASE_URL` points the pages at the API. Leave it unset and the app falls back to the bundled
mock data in `frontend/lib/mock`, which is useful for design work without a backend.

## Run the API

```bash
dotnet restore
dotnet run --project src/Modaresen.API
```

Configuration (environment variables or `appsettings.Development.json`):

| Setting | Purpose |
| --- | --- |
| `ConnectionStrings__Default` | Database connection string |
| `Cors__AllowedOrigins__0` | Origin allowed to call the API from a browser |
| `Database__MigrateOnStartup` | `true` applies migrations and seeds on start (used on shared hosting) |
| `Auth__JwtKey` | Signing key for dashboard tokens, 32+ characters |
| `Admin__Email`, `Admin__Password` | First dashboard account, created on start when both are set |
| `Features__Featured__Enabled` | `false` keeps the paid featured package off: plans, subscriptions, badges and the ordering boost are all ignored until it is `true` |

Tests:

```bash
dotnet test
```

## Dashboard

The dashboard lives at `/admin` in the frontend and talks only to `/api/admin/*`, which requires a
bearer token with the `Admin` role. It covers the overview counts, teacher management (verify,
hide, edit, delete, restore), the per-period fee with who paid and who still owes, review
moderation, contact requests and blocked addresses.

## Teacher area

`/teacher` is where a teacher registers, signs in and manages their own profile: headline, bio,
areas, price points (subject, grade, area, mode and hourly price), YouTube videos, the phone and
whether it is public. It also lists the contact requests sent to them with an accept action, and
shows the publication status with the rejection reason when there is one. A new profile is
`PendingReview` and stays out of search until an admin approves it, and a profile with no price
never appears in search at all.

The paid package lives inside the same page: the plans the admin defines, and a Vodafone Cash
reference the teacher sends, which an admin confirms in the dashboard. Nothing about it is visible
while `Features__Featured__Enabled` is off.

## Data

The seed in `Modaresen.Infrastructure/Persistence/Seed` is invented demo data for Port Said.
No teacher, price or review in it describes a real person.
