
# System Architecture – CandidateSearch

## 1. Introduction

CandidateSearch is a multi-tenant candidate search application designed to allow users belonging to different organizations to register, authenticate and search candidate profiles.

The application follows a client-server architecture.

The frontend communicates with a REST API developed using ASP.NET Core. The backend uses Entity Framework Core to interact with a PostgreSQL database.

JWT authentication is used to secure candidate search operations, while tenant identification ensures that users can access candidate records belonging only to their organization.

## 2. Architecture Overview

The application consists of four main components:

1. Presentation Layer – React frontend.
2. API Layer – ASP.NET Core Web API.
3. Data Access Layer – Entity Framework Core.
4. Database Layer – PostgreSQL.

### Architecture Diagram

```text
+--------------------------------------+
|              USER                    |
|                                      |
|       Login / Candidate Search       |
+------------------+-------------------+
                   |
                   v
+--------------------------------------+
|           FRONTEND                   |
|                                      |
|          React + TypeScript           |
|                                      |
|  +-------------+  +---------------+  |
|  | Login Page  |  | Search Page   |  |
|  +-------------+  +---------------+  |
|                                      |
|  +-------------+  +---------------+  |
|  | Auth Service|  |Candidate      |  |
|  |             |  |Service        |  |
|  +-------------+  +---------------+  |
+------------------+-------------------+
                   |
                   | HTTP / HTTPS
                   | REST API + JWT
                   v
+--------------------------------------+
|          BACKEND API                 |
|                                      |
|          ASP.NET Core 10             |
|                                      |
|  +--------------------------------+  |
|  |         Controllers            |  |
|  |                                |  |
|  | AuthController                 |  |
|  | CandidatesController           |  |
|  +--------------------------------+  |
|                                      |
|  +--------------------------------+  |
|  |          Services              |  |
|  |                                |  |
|  | AuthService                    |  |
|  | JwtService                     |  |
|  +--------------------------------+  |
|                                      |
|  +--------------------------------+  |
|  |       Middleware               |  |
|  |                                |  |
|  | GlobalExceptionMiddleware      |  |
|  | JWT Authentication             |  |
|  | Authorization                  |  |
|  +--------------------------------+  |
|                                      |
|  +--------------------------------+  |
|  |        AppDbContext             |  |
|  |        Entity Framework Core   |  |
|  +--------------------------------+  |
+------------------+-------------------+
                   |
                   | Npgsql
                   v
+--------------------------------------+
|            DATABASE                  |
|                                      |
|             PostgreSQL               |
|                                      |
|  +----------+                        |
|  | tenants  |                        |
|  +----------+                        |
|  | users    |                        |
|  +----------+                        |
|  | candidates                        |
|  +----------+                        |
+--------------------------------------+
