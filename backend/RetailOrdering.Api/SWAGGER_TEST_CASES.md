# Swagger Validation Guide

## Open Swagger

1. Start backend API.
2. Open: http://localhost:5000/swagger

## Default Admin Login

Admin login is fixed by file: backend/RetailOrdering.Api/default-admin.txt

Default values:

- Email: admin@retail.local
- Password: Admin@12345

Rules:

- Admin cannot register via public registration.
- Admin can only login with credentials from default-admin.txt.
- All public registration is customer-only.

## Validate Register Endpoint

Endpoint: POST /api/auth/register

### Valid payload

{
  "firstName": "Alice",
  "lastName": "Smith",
  "email": "alice@example.com",
  "password": "Pass@1234",
  "role": "Customer"
}

Expected: 200 OK

### Invalid email

Use email: "alice"

Expected: 400 with message "Validation failed."

### Weak password

Use password: "password"

Expected: 400 with message "Password must contain uppercase, lowercase, number, and special character."

### Admin self-registration blocked

Use role: "Admin"

Expected: 400 with message "Self-registration with Admin role is not allowed."

## Validate Login Endpoint

Endpoint: POST /api/auth/login

### Valid login

Expected: 200 OK, copy accessToken from response data.

### Invalid login

Use wrong password.

Expected: 401 Unauthorized.

## Validate Authorized Endpoints

1. Click Authorize in Swagger.
2. Paste: Bearer <token>
3. Call GET /api/auth/profile
   - Expected: 200 OK
4. Call GET /api/auth/admin-only with Customer token
   - Expected: 403 Forbidden

## Validation Response Shape

Model validation failures use:

{
  "success": false,
  "message": "Validation failed.",
  "data": null,
  "errors": ["..."]
}
