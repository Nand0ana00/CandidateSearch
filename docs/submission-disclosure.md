# CandidateSearch – Submission Disclosure

## 1. Completion Status

### Completed

I have completed the following parts of the project:

- Developed the backend API using ASP.NET Core.
- Built the frontend using React and TypeScript.
- Integrated the PostgreSQL database.
- Implemented user registration and login.
- Added JWT-based authentication and authorization.
- Implemented multi-tenant data separation.
- Developed candidate search and filtering.
- Added pagination and sorting.
- Set up database relationships and constraints.
- Added API documentation and project-related documentation.
- Completed the backend build and frontend production build.

### Partially Completed

Some parts of the performance testing are still incomplete:

- Performance and scalability testing.
- Concurrent data import testing.
- API load testing.
- Final performance measurements.

I was not able to fully verify the latest concurrent imports and authenticated load tests for both tenants.

## 2. Testing and Verification

I performed the following checks during development:

- Backend build – Passed.
- Frontend build – Passed.
- Frontend ESLint – Passed.
- Backend unit tests – 7 passed, 0 failed.
- Tenant isolation SQL verification – 0 mismatches.
- Total tenant-linked records verified – 200005.

While working on performance testing, I faced a few issues, including PostgreSQL authentication errors, database credential problems and temporary storage limitations during a verification query. Some authenticated benchmark requests also failed.

Because of these issues, I could not complete all the planned performance tests. I have mentioned these limitations instead of reporting them as successful tests.

## 3. Use of AI Tools

I used AI tools during the development of this project to get suggestions and help when I faced difficulties.

I mainly used them for:
- Understanding requirements and planning the implementation.
- Getting suggestions while writing code.
- Finding and fixing errors.
- Preparing SQL queries.
- Working on test and performance scripts.
- Preparing and improving project documentation.

I reviewed the code and made changes wherever needed. I also ran the builds, unit tests, frontend lint checks, database queries and API tests to verify the implementation.

I understand the submitted code and take responsibility for the work included in this project.

## 4. Challenges Faced

During the project, I faced a few challenges:

- Configuring PostgreSQL authentication and database access.
- Implementing and verifying tenant-based data separation.
- Setting up concurrent data imports.
- Running performance tests on my local system.
- Handling temporary database storage limitations.

I tried different approaches to resolve these issues, but some performance tests still need further verification.

## 5. Assumptions

While developing the application, I followed these assumptions:

- Each organization has its own tenant.
- Users and candidates are associated with a tenant.
- A logged-in user should only be able to access candidate data belonging to their own tenant.
- PostgreSQL is used as the main database.

## 6. Time Spent

Actual development duration: 7 Days.

This includes the time spent on backend and frontend development, database integration, testing, debugging and documentation.

## 7. Future Improvements

If I get more time to work on this project, I would like to:

- Complete and verify the concurrent import tests.
- Perform authenticated API load testing at different concurrency levels.
- Improve database query performance based on actual measurements.
- Add more automated integration and security tests.
- Improve deployment and monitoring.
- Do more frontend usability testing.

## 8. Final Note

I have completed the main application features and verified them through builds, tests and database checks. Some of the performance and scalability testing could not be completed successfully within the available time.

I have clearly mentioned the parts that are incomplete or not fully verified. This submission represents the work I completed during the assessment period.
