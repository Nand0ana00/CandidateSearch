# Database Design – CandidateSearch

## 1. Overview

CandidateSearch uses PostgreSQL as its relational database and Entity Framework Core (EF Core) as its ORM.

The database is designed to support multiple organizations (tenants), secure user authentication, candidate profile management, and efficient candidate searches.

The database contains three primary tables:

1. tenants
2. users
3. candidates

## 2. Database Technology

- Database: PostgreSQL
- ORM: Entity Framework Core
- Provider: Npgsql
- Database name: candidate_search_db
- Primary key support: UUID and BIGINT
- Relationships: One-to-Many and One-to-One

## 3. Entity Structure

### 3.1 Tenants Table

Stores organization information.

| Column | Data Type | Constraints |
|---|---|---|
| id | UUID | Primary Key |
| name | VARCHAR(150) | NOT NULL |
| created_at | TIMESTAMPTZ | Default CURRENT_TIMESTAMP |

Each tenant represents an independent organization using CandidateSearch.

### 3.2 Users Table

Stores authentication and account information.

| Column | Data Type | Constraints |
|---|---|---|
| id | UUID | Primary Key |
| tenant_id | UUID | Foreign Key |
| email | VARCHAR(320) | NOT NULL |
| normalized_email | VARCHAR(320) | NOT NULL |
| password_hash | VARCHAR(100) | NOT NULL |
| created_at | TIMESTAMPTZ | Default CURRENT_TIMESTAMP |

Important constraints:

- Unique constraint on (tenant_id, normalized_email).
- Alternate key on (id, tenant_id).
- Foreign key relationship with tenants.
- One-to-one relationship with candidates.

The unique email constraint allows different organizations to register users with the same email address while preventing duplicate accounts within one organization.

Passwords are stored as BCrypt hashes rather than plain text.

### 3.3 Candidates Table

Stores candidate profile and activity information.

| Column | Data Type | Constraints |
|---|---|---|
| id | BIGINT | Primary Key, Identity |
| user_id | UUID | Composite Foreign Key |
| tenant_id | UUID | Composite Foreign Key |
| name | VARCHAR(150) | Nullable |
| date_of_birth | DATE | Nullable |
| gender | VARCHAR(30) | Nullable |
| education | VARCHAR(100) | Nullable |
| location | VARCHAR(150) | Nullable |
| created_at | TIMESTAMPTZ | Default CURRENT_TIMESTAMP |
| last_login_at | TIMESTAMPTZ | Nullable |

Candidate information is associated with a registered user.

The last_login_at field tracks the most recent successful login.

## 4. Entity Relationships

### 4.1 Tenant to User

Relationship: One-to-Many.

- One tenant can have multiple users.
- Every user belongs to one tenant.
- The relationship uses tenant_id.
- Deletion behavior is RESTRICT.

### 4.2 User to Candidate

Relationship: One-to-One.

- Each user has one candidate profile.
- Each candidate belongs to one user.
- The relationship uses the composite foreign key (user_id, tenant_id).
- The referenced alternate key is (id, tenant_id) in users.

This ensures that the candidate and associated user belong to the same tenant.

## 5. ER Diagram

```mermaid
erDiagram
    TENANTS ||--o{ USERS : contains
    USERS ||--|| CANDIDATES : owns

    TENANTS {
        uuid id PK
        varchar name
        timestamptz created_at
    }

    USERS {
        uuid id PK
        uuid tenant_id FK
        varchar email
        varchar normalized_email
        varchar password_hash
        timestamptz created_at
    }

    CANDIDATES {
        bigint id PK
        uuid user_id FK
        uuid tenant_id FK
        varchar name
        date date_of_birth
        varchar gender
        varchar education
        varchar location
        timestamptz created_at
        timestamptz last_login_at
    }




