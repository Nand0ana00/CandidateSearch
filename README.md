# CandidateSearch

A multi-tenant candidate search platform developed using ASP.NET Core 10, React, TypeScript and PostgreSQL.

## Features
- Multi-tenant architecture
- User registration and login
- JWT authentication
- BCrypt password hashing
- Tenant-level data isolation
- Advanced candidate search
- Multiple search filters
- Age-based filtering
- Date-range filtering
- Sorting and pagination
- Database indexing
- Automated backend tests
- API performance benchmarking

## Technology Stack

| Layer | Technology |
|---|---|
| Backend | ASP.NET Core 10 |
| Language | C# |
| Frontend | React 19 |
| Frontend | TypeScript |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Authentication | JWT |
| Testing | xUnit |
| Build | Vite |

## Project Structure

- backend/ – API implementation
- frontend/ – React application
- tests/ – Automated tests
- performance/ – Benchmark scripts and results
- docs/ – Technical documentation

## Setup

Refer to docs/setup-guide.md.

## Documentation

See the docs directory for:
- Architecture
- Database Design
- API Documentation
- Security
- Performance Analysis
- Setup Guide

## Testing

Run backend tests:

    dotnet test

Build frontend:

    cd frontend
    npm run build

Run frontend lint:

    npm run lint

## Performance

Benchmark results are available in performance/results/.

## Security

The application implements JWT authentication, password hashing and tenant-level data isolation.

## Additional Assessment Documentation

- Operational procedures: docs/operational-runbook.md
- Assessment completion status: docs/assessment-status.md
- Tenant isolation verification: performance/tenant_isolation_check.sql

See these files for environment setup, benchmarking,
tenant verification, troubleshooting and known limitations.

---

## Assessment Submission Notes

Refer to [Submission Disclosure](docs/submission-disclosure.md)
for:

- Completed and partially completed requirements.
- Unfinished tasks and technical limitations.
- AI tool usage disclosure.
- Testing and verification evidence.
- Actual development time.
- Future improvements.


## Submission Information

See [Submission Disclosure](docs/submission-disclosure.md) for:

- Completed, partially completed and unverified requirements.
- AI tool usage disclosure.
- Testing and verification results.
- Development challenges and assumptions.
- Actual development duration.
- Future improvements.

See the `docs/` directory for architecture, database design,
security, API documentation, setup instructions and operational guidance.

## Assessment Submission Notes

The following documents describe the project status:

- `docs/final-completion-status.md` - implementation and verification status.
- `docs/submission-disclosure.md` - AI usage, challenges and limitations.
- `docs/performance-analysis.md` - performance testing evidence and limitations.

Performance testing limitations are explicitly disclosed.
The database contains 1 million records for each tenant,
but authenticated API benchmark results remain unverified.
