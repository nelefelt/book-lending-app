# Book Lending

A small full-stack book lending app. Users can browse the catalog, borrow and return copies, view their loan history, discover popular titles, and get "readers also borrowed" recommendations.

Authentication is intentionally omitted. The API uses a fixed current borrower.

## Features

- Browse books and see current availability
- Borrow an available copy and return an active loan
- View active and previous loans
- Popular books ranking
- "Readers also borrowed" recommendations
- Estimated reading time based on completed loan history

## Tech stack

- Backend: ASP.NET Core (.NET 10), EF Core, SQLite, xUnit
- Frontend: Next.js (App Router), TypeScript, React, TanStack Query, plain CSS

## Project structure

```text
backend/BookLending.Api/         API, services, EF Core, SQLite
backend/BookLending.Api.Tests/   xUnit tests for borrow/return flows
frontend/                        Next.js application
```

## Prerequisites

- .NET 10 SDK
- Node.js 20 or later

## Run the backend

From the repository root:

```bash
dotnet run --project backend/BookLending.Api
```

The API runs at `http://localhost:5151`.

On startup, the application applies pending EF Core migrations and seeds the SQLite database. No manual migration or seed step is required.

## Run the frontend

Create a file named `.env.local` inside the `frontend` folder and copy the value from `frontend/.env.example` into it:

```env
NEXT_PUBLIC_API_BASE_URL=http://localhost:5151
```

Then, from the repository root:

```bash
cd frontend
npm install
npm run dev
```

The frontend runs at `http://localhost:3000`.

## Tests

From the repository root:

```bash
dotnet test backend/BookLending.Api.Tests
```

## Architecture

- **Backend:** Thin controllers with business logic in services, using EF Core and SQLite for persistence.
- **Data integrity:** Database-level constraints ensure that a physical book copy cannot have more than one active loan at a time.
- **Frontend:** Next.js Server Components are used for initial data loading, with Client Components and TanStack Query for interactive flows.