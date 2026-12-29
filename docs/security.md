# Security Documentation – CandidateSearch

## 1. Overview

CandidateSearch implements security controls to protect user credentials, authenticate API requests and isolate candidate data belonging to different organizations.

The application uses ASP.NET Core authentication, JWT tokens, BCrypt password hashing and tenant-aware database queries.

## 2. Authentication

The application supports:

- User registration.
- User login.
- JWT-based authentication.
- Protected candidate search endpoints.
- Token expiration after one hour.

The authentication endpoints are:

| Method | Endpoint | Purpose |
|---|---|---|
| POST | /api/auth/register | Register a user |
| POST | /api/auth/login | Authenticate a user |
| GET | /api/candidates/search | Search candidates (authenticated) |

## 3. Password Security

Passwords are hashed using BCrypt before being stored in PostgreSQL.

The application enforces the following password requirements:

- Minimum 8 characters.
- At least one uppercase letter.
- At least one lowercase letter.
- At least one number.
- At least one special character.

Plain-text passwords are never stored in the database.

## 4. JWT Security

JSON Web Tokens are used to authenticate API requests.

The generated tokens contain:

- Candidate ID.
- User ID.
- Tenant ID.
- Email address.

Token validation includes:

- Issuer validation.
- Audience validation.
- Token expiration validation.
- Signing key validation.
- Zero clock-skew allowance.

The signing algorithm is HMAC-SHA256.

## 5. Multi-Tenant Data Isolation

CandidateSearch supports multiple independent organizations.

Each user and candidate record is associated with a Tenant ID.

Tenant isolation is enforced through authenticated JWT claims.

Candidate search queries always apply the authenticated tenant ID.

The system also excludes the currently logged-in candidate from search results.

Database constraints enforce the relationship between users and candidates using both User ID and Tenant ID.

## 6. Database Security

- Entity Framework Core is used for database operations.
- Parameterized database queries are generated through EF Core.
- Passwords are stored as BCrypt hashes.
- Unique tenant-aware email constraints prevent duplicate registrations within an organization.
- Foreign keys maintain relational integrity.

## 7. API Security

- Candidate search requires authorization.
- Invalid or missing tokens result in HTTP 401.
- Invalid search parameters result in HTTP 400.
- Registration conflicts return HTTP 409.
- CORS restricts browser access to the configured React development origin.

## 8. Input Validation

The application validates:

- Email format.
- Password requirements.
- Tenant existence.
- Pagination parameters.
- Search parameter lengths.
- Age ranges.
- Date ranges.
- Sorting fields.
- Sorting directions.

## 9. Security Testing

The following authentication scenarios have been tested:

| Test Case | Result |
|---|---|
| Valid registration | Passed |
| Duplicate registration | Passed |
| Weak password | Passed |
| Invalid tenant | Passed |
| Valid login | Passed |
| Incorrect password | Passed |
| Same email in different tenants | Passed |

Total authentication tests: 7

Passed: 7

Failed: 0

## 10. Production Security Recommendations

Before production deployment:

1. Store JWT signing keys in a secure secrets manager.
2. Use HTTPS for all production communication.
3. Configure CORS with the actual production frontend origin.
4. Consider HttpOnly, Secure and SameSite cookies or a Backend-for-Frontend approach instead of localStorage for browser token storage.
5. Implement rate limiting for authentication endpoints.
6. Add security monitoring and audit logging.
7. Review dependency vulnerabilities regularly.
8. Perform penetration testing before public deployment.

The current frontend stores JWT tokens in localStorage. This is a known security consideration because JavaScript can access stored tokens.

## 11. Conclusion

CandidateSearch implements authentication, password hashing, JWT validation and tenant-level data isolation.

Additional production hardening and security testing are recommended before deployment.
