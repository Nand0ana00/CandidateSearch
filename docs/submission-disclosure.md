# CandidateSearch - Submission Disclosure

## 1. Work Completed

I implemented a candidate search application with an ASP.NET
Core backend, React and TypeScript frontend, and PostgreSQL
database.

The completed work includes:

- User registration and login.
- JWT authentication and authorization implementation.
- Multi-tenant data separation.
- Candidate search and filtering.
- Pagination and sorting.
- Database integration.
- API documentation.
- Security and operational documentation.

## 2. Testing and Verification

The following results were verified:

- Backend build completed successfully.
- All 7 backend unit tests passed.
- Frontend ESLint completed successfully.
- Frontend production build completed successfully.
- PostgreSQL contains 1 million users and candidates
  for each of the two organizations.
- Tenant mismatch verification returned zero mismatches.
- Swagger endpoint returned HTTP 200.

## 3. Performance Testing

I generated and imported synthetic benchmark data for
both organizations.

The database verification confirmed:

- Organization One: 1,000,000 candidates.
- Organization Two: 1,000,000 candidates.
- Tenant mismatches: 0.

I also attempted authenticated performance testing
with different search filters and concurrency levels.

However, the final benchmark recorded 1,000 failed requests.
Both tenants returned HTTP 401.

Because of this, I have not treated the performance
measurements as successful or claimed verified throughput
or latency results.

## 4. AI Tool Disclosure

I used AI tools as development assistance during this project.

They helped me with:
- Understanding requirements.
- Implementation suggestions.
- Debugging.
- SQL queries.
- Test and benchmark scripts.
- Documentation preparation.

I independently executed and checked the builds,
unit tests, frontend lint checks and database verification.

I reviewed the implementation with AI assistance and
take responsibility for the submitted work.

## 5. Challenges

Some challenges I encountered were:

- PostgreSQL authentication configuration.
- Multi-tenant data verification.
- Large-scale synthetic data imports.
- Concurrent import configuration.
- JWT authentication during performance testing.
- Performance testing on local hardware.

## 6. Assumptions

- Each organization is represented by a separate tenant.
- Users and candidates belong to a tenant.
- Candidate searches must remain tenant-specific.
- PostgreSQL is the primary relational database.

## 7. Time Spent

Development duration: To be confirmed based on my actual
working hours.

The time included implementation, debugging, database
integration, testing and documentation.

## 8. Future Improvements

If I had more time, I would:

- Resolve the authentication issue in the benchmark.
- Repeat authenticated load testing.
- Collect reliable latency and throughput measurements.
- Add more integration and security tests.
- Improve deployment and monitoring.

## 9. Final Note

This repository contains the work I completed during
the assessment period.

I have clearly identified the completed, partially
completed and unverified areas so that the reviewer
can evaluate the work accurately.
