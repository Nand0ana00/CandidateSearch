# API Documentation – CandidateSearch

## 1. Introduction

CandidateSearch provides a RESTful API for user authentication and searching candidate profiles.

The backend is developed using ASP.NET Core 10, Entity Framework Core and PostgreSQL.

All candidate search endpoints require JWT authentication.

## 2. Base URL

Development:

http://localhost:5000

The actual port depends on the configured ASP.NET Core launch profile.

Swagger UI is available at:

/swagger

## 3. Authentication Endpoints

### 3.1 User Registration

**Endpoint:** POST /api/auth/register

Registers a new user and creates an associated candidate profile.

Request:

```json
{
  "tenantId": "TENANT-GUID",
  "email": "candidate@example.com",
  "password": "Secure@123",
  "name": "Test Candidate",
  "dateOfBirth": "2001-12-23",
  "gender": "Male",
  "education": "BTech",
  "location": "Kerala"
}
