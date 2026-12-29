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
