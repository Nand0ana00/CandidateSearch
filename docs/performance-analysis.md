# Performance Analysis – CandidateSearch

## 1. Overview

Performance testing was conducted to evaluate the CandidateSearch API under different request loads and candidate search scenarios.

The primary objectives were:

- Measure API response times.
- Evaluate concurrent request handling.
- Compare performance across tenants.
- Evaluate search filter performance.
- Measure request throughput.
- Verify successful request processing.

## 2. Test Environment

| Component | Technology |
|---|---|
| Backend | ASP.NET Core 10 |
| Database | PostgreSQL |
| ORM | Entity Framework Core |
| Database Provider | Npgsql |
| Frontend | React and TypeScript |
| API Testing | Automated benchmark scripts |

## 3. Dataset

The performance dataset contains approximately 100,000 candidate records per tenant.

Separate datasets were generated for:

- Tenant 1
- Tenant 2

The benchmark datasets include candidate information used for filtering, sorting and pagination tests.

## 4. API Benchmark Results

The final API baseline measured 100 requests per tenant at different concurrency levels.

### Tenant 1

| Concurrency | Avg Response | P95 | Requests/sec |
|---|---:|---:|---:|
| 1 | 29.23 ms | 39.99 ms | 33.85 |
| 5 | 36.56 ms | 48.51 ms | 133.92 |
| 10 | 55.05 ms | 89.28 ms | 176.72 |

### Tenant 2

| Concurrency | Avg Response | P95 | Requests/sec |
|---|---:|---:|---:|
| 1 | 35.35 ms | 40.00 ms | 28.00 |
| 5 | 34.95 ms | 48.14 ms | 140.86 |
| 10 | 53.05 ms | 71.00 ms | 181.75 |

All 600 requests in the final API baseline were successful.

Failed requests: 0.

## 5. Filtered Search Benchmark

Filtered search was evaluated using 50 requests per scenario at concurrency levels of 1 and 5.

The following scenarios were tested:

1. Unfiltered search.
2. Name search.
3. Gender filtering.
4. Education filtering.
5. Location filtering.
6. Age filtering.
7. Created date filtering.
8. Last login filtering.
9. Name sorting.
10. Pagination.

All recorded filtered-search scenarios completed with zero failed requests.

### Selected Results

| Scenario | Tenant | Concurrency | Avg Response |
|---|---|---:|---:|
| Name search | 1 | 1 | 22.22 ms |
| Gender filter | 1 | 1 | 41.05 ms |
| Education filter | 1 | 1 | 13.00 ms |
| Location filter | 1 | 1 | 37.01 ms |
| Age filter | 1 | 1 | 23.10 ms |
| Created date filter | 1 | 1 | 7.22 ms |
| Last login filter | 1 | 1 | 37.36 ms |
| Name sorting | 1 | 1 | 70.30 ms |
| Pagination | 1 | 1 | 37.83 ms |

## 6. Database Optimization

CandidateSearch uses tenant-aware database indexes to support frequently executed search operations.

The configured indexes include:

- Tenant ID and Created At.
- Tenant ID and Last Login At.
- Tenant ID and Date Of Birth.
- Tenant ID and Gender.
- Tenant ID and Location.
- Tenant ID and Education.

Additional optimizations include:

- Entity Framework Core asynchronous queries.
- AsNoTracking for read-only candidate searches.
- Database-side filtering.
- Database-side sorting.
- Database-side pagination.
- Selecting only the required candidate fields.

## 7. Multi-Tenant Performance

Both tenants were tested independently.

The results demonstrate that the API successfully processed concurrent requests for both tenants.

Tenant-specific filtering was applied during candidate searches.

No failed requests were recorded in the supplied baseline datasets.

## 8. Performance Observations

The benchmark results show:

- Successful request processing at concurrency levels of 1, 5 and 10.
- Increased throughput under concurrent workloads.
- Different response times depending on search complexity.
- Higher response times for sorting operations compared with some simpler filters.
- Efficient response times for created-date filtering in the tested environment.

Performance measurements depend on the hardware, database configuration, dataset and workload.

## 9. Limitations and Future Improvements

The current benchmark covers approximately 100,000 records per tenant.

Further testing is required to validate performance at larger scales, including the 10-million-record target if required by the project specification.

Potential improvements include:

- Additional composite indexes.
- PostgreSQL query-plan analysis.
- Connection pooling evaluation.
- Caching frequently requested data.
- Higher concurrency testing.
- Memory and CPU profiling.
- Load testing with larger datasets.

## 10. Conclusion

The performance tests demonstrate that CandidateSearch can process candidate searches and concurrent API requests successfully with the tested datasets.

The implementation uses database indexing, asynchronous operations, filtering and pagination to support efficient candidate retrieval.

Further large-scale testing is recommended before making claims about performance at millions of records.

## 11. Benchmark Data Sources

The following benchmark files were used:

- performance/results/final_baseline.csv
- performance/results/final_filtered_baseline.csv

These files contain the recorded performance measurements used in this analysis.

---

## Final Large-Scale Verification - 30 December 2026

The final database verification reported:

| Tenant | Users | Candidates |
|---|---:|---:|
| Organization One | 1,000,000 | 1,000,000 |
| Organization Two | 1,000,000 | 1,000,000 |

The tenant mismatch query returned zero mismatches.

PostgreSQL statistics were refreshed using ANALYZE.

### Final API Benchmark Attempt

The final benchmark covered two tenants, multiple search
scenarios and concurrency levels.

- Requests attempted: 1,000
- Successful requests: 0
- Failed requests: 1,000
- Observed HTTP status: 401

This indicates that authenticated API performance was
not successfully measured in this execution.

No throughput or latency conclusions should be drawn
from this failed benchmark.

The database record counts are verified separately
and should not be interpreted as proof of successful
API load testing.
