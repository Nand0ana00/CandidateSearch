# CandidateSearch – Operational Runbook

## 1. System Requirements
- Ubuntu 22.04 or compatible Linux
- .NET SDK 10
- Node.js and npm
- PostgreSQL 14+
- Python 3

## 2. Environment Configuration

Never commit actual credentials.

Backend environment variables:

- ConnectionStrings__DefaultConnection
- Jwt__Key
- Jwt__Issuer
- Jwt__Audience

Frontend environment:
- VITE_API_BASE_URL
- VITE_TENANT_ID

Use frontend/.env.example as the configuration template.
Keep actual .env files outside version control.

## 3. Database Setup

Create the PostgreSQL database:

    createdb candidate_search_db

Configure the database connection through environment variables.

Apply migrations:

    dotnet ef database update \
      --project backend/CandidateSearch.API

## 4. Run Backend

    cd ~/CandidateSearch
    dotnet run --project backend/CandidateSearch.API

API:
    http://localhost:5171

Health checks:
    GET /health
    GET /health/db

Swagger:
    http://localhost:5171/swagger

## 5. Run Frontend

    cd ~/CandidateSearch/frontend
    npm install
    npm run dev

## 6. Testing

Backend:

    cd ~/CandidateSearch
    dotnet test

Frontend lint:

    cd frontend
    npm run lint

Frontend production build:

    npm run build

## 7. Scalability and Benchmarking

Data generation:

    python3 performance/generate_data.py

Bulk import:

    python3 performance/bulk_import.py

API benchmarking:

    python3 performance/api_benchmark.py

Filtered search benchmarking:

    python3 performance/filtered_search_benchmark.py

Use the existing benchmark CSV files in performance/results/.

Record:
- Average response time.
- P95 response time.
- Requests per second.
- Failed requests.
- Dataset size.
- Concurrent request count.
- Data insertion rate.

The PostgreSQL COPY mechanism is suitable for large-scale bulk loading.

Do not compare benchmark results unless the hardware,
database configuration and workload are equivalent.

## 8. Multi-Tenant Isolation Verification

Create two separate tenant accounts.

1. Register one user under Tenant One.
2. Register another user under Tenant Two.
3. Log in separately.
4. Obtain their JWT access tokens.
5. Execute candidate searches using each token.
6. Confirm each tenant receives only its own records.
7. Attempt to manipulate tenant-related request parameters.
8. Confirm that tenant identity is taken from authenticated claims.

For concurrent-import verification:

1. Prepare separate datasets for both tenants.
2. Start both imports concurrently.
3. Wait for both operations to finish.
4. Run the SQL verification script:
   performance/tenant_isolation_check.sql
5. Compare tenant-specific record counts.

Never use a client-provided tenant ID as authorization evidence.

## 9. Troubleshooting

| Problem | Investigation |
|---|---|
| API connection refused | Check whether Kestrel is running |
| Database connection failure | Verify PostgreSQL service and connection string |
| HTTP 401 | Check JWT expiration and Authorization header |
| HTTP 403 | Check authorization policies |
| CORS error | Verify frontend origin configuration |
| Empty search results | Check filters and tenant association |
| Migration failure | Inspect database schema and migration history |
| Slow queries | Examine PostgreSQL execution plans and indexes |

## 10. Technical Decisions and Trade-offs

- ASP.NET Core Web API provides backend endpoints.
- PostgreSQL provides persistent relational storage.
- Entity Framework Core provides database-level querying.
- JWT provides stateless authentication.
- BCrypt provides password hashing.
- Tenant IDs associate users and candidates with organizations.
- AsNoTracking reduces tracking overhead for read-only searches.
- Database-side filtering, sorting and pagination avoid unnecessary data transfer.
- Composite indexes support frequent tenant-specific searches.

Trade-offs:
- JWT access tokens require appropriate expiration and key management.
- Large datasets require careful index and storage management.
- More indexes improve some searches but increase insertion overhead.
- Caching was not included in the current implementation.

## 11. Hardware and Software Reporting

Capture actual environment details using:

    lscpu
    free -h
    df -h
    uname -a
    psql --version
    dotnet --version
    node --version

Document the actual CPU, RAM, storage and software versions.

## 12. Limitations and Future Improvements

- Full 10-million-record testing has not been established.
- Larger-scale concurrent import measurements remain future work.
- Additional PostgreSQL query-plan analysis is recommended.
- Higher concurrency testing is recommended.
- Memory and CPU profiling can be expanded.
- Automated integration tests for concurrent tenant imports can be added.

## 13. AI Usage Disclosure

AI assistance was used for implementation guidance, debugging,
documentation and code-review support.

The developer independently reviewed and executed the
reported build, test, lint and frontend production-build commands.

Performance results are based on the recorded benchmark files.
Unexecuted experiments are identified as future work.

## 14. Time and Assessment Approach

The project was developed iteratively alongside academic
commitments.

The implementation was validated through backend builds,
automated tests, frontend linting, production builds,
API health checks and recorded performance benchmarks.

Further time would be allocated to large-scale load testing,
concurrent import verification and additional integration tests.
