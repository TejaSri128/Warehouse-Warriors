# Authentication & User Management Module

This module implements JWT-based authentication with role authorization using Clean Architecture patterns.

## Backend Folder Structure

- backend/RetailOrdering.Api/Controllers
- backend/RetailOrdering.Api/Services/Interfaces
- backend/RetailOrdering.Api/Services/Implementations
- backend/RetailOrdering.Api/Repositories/Interfaces
- backend/RetailOrdering.Api/Repositories/Implementations
- backend/RetailOrdering.Api/Models
- backend/RetailOrdering.Api/DTOs/Auth
- backend/RetailOrdering.Api/Common

## Frontend Folder Structure

- frontend/src/app/core/services
- frontend/src/app/core/guards
- frontend/src/app/core/interceptors
- frontend/src/app/features/auth

## API Endpoints

- POST /api/auth/register
- POST /api/auth/login
- GET /api/auth/profile (Auth required)
- GET /api/auth/admin-only (Admin role)

## Default Admin Credentials

- File: backend/RetailOrdering.Api/default-admin.txt
- Default admin login:
  - Email: admin@retail.local
  - Password: Admin@12345
- Admin cannot self-register through /api/auth/register.
- Customer registration remains public.

## Sample Requests and Responses

### Register

Request:

{
  "firstName": "Alice",
  "lastName": "Smith",
  "email": "alice@example.com",
  "password": "Pass@1234",
  "role": "Customer"
}

Response:

{
  "success": true,
  "message": "User registered successfully.",
  "data": {
    "accessToken": "<jwt>",
    "expiresAtUtc": "2026-03-24T13:05:00Z",
    "user": {
      "id": "9be9d6e8-a24e-4dce-bb0e-95ce4a2c3e0f",
      "firstName": "Alice",
      "lastName": "Smith",
      "email": "alice@example.com",
      "role": "Customer"
    }
  }
}

### Login

Request:

{
  "email": "alice@example.com",
  "password": "Pass@1234"
}

Response:

{
  "success": true,
  "message": "Login successful.",
  "data": {
    "accessToken": "<jwt>",
    "expiresAtUtc": "2026-03-24T13:05:00Z",
    "user": {
      "id": "9be9d6e8-a24e-4dce-bb0e-95ce4a2c3e0f",
      "firstName": "Alice",
      "lastName": "Smith",
      "email": "alice@example.com",
      "role": "Customer"
    }
  }
}

### Profile

Response:

{
  "success": true,
  "message": "Success",
  "data": {
    "id": "9be9d6e8-a24e-4dce-bb0e-95ce4a2c3e0f",
    "firstName": "Alice",
    "lastName": "Smith",
    "email": "alice@example.com",
    "role": "Customer"
  }
}

## Error Handling

- Validation errors return 400 via model validation.
- Duplicate registration returns 400 with consistent payload.
- Invalid credentials return 401 with consistent payload.
- Missing token returns 401 automatically from auth middleware.
- Non-admin access to admin endpoint returns 403.
- All unhandled exceptions are normalized by ExceptionHandlingMiddleware.

## Swagger Validation Testing

Use Swagger UI instead of Postman:

1. Run backend API.
2. Open Swagger UI at /swagger.
3. Expand api/auth endpoints.
4. Use Try it out for each test case below.

Recommended Swagger test cases:

- Register success with valid payload and strong password.
- Register failure with invalid email format.
- Register failure with weak password.
- Register failure with role set to Admin (blocked by policy).
- Login success with valid credentials.
- Login failure with invalid password.
- Profile failure without JWT token (401).
- Profile success with valid Bearer token from login response.
- Admin-only failure with Customer token (403).

Swagger now shows validation constraints directly from DTO annotations (required, min/max length, regex), and validation failures return a consistent API response envelope.

## Backend Startup

1. Navigate to backend/RetailOrdering.Api
2. Configure SQL Server connection and JWT key in appsettings.json
3. Run EF migrations (if needed):
   - dotnet ef migrations add InitAuthModule
   - dotnet ef database update
4. Run API:
   - dotnet run

## Frontend Startup

1. Ensure Angular dependencies are installed.
2. Set API URL in frontend/src/environments/environment.ts
3. Register routes/interceptor via app.config.ts (already included).
4. Run Angular app.
