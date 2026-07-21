# Milestone 4 - Secure and Operable Web API

## Objective

Add JWT authentication, claims, role authorization, Options validation, CORS, API versioning, Swagger, validated file upload, and local demo data. The API now teaches the boundary between authentication (who the caller is) and authorization (what that caller may do).

## Interview answer first

"The login endpoint verifies an ASP.NET Identity password hash and issues a short-lived signed JWT. JWT bearer middleware validates signature, issuer, audience, and expiry, then builds `HttpContext.User` from claims. Authorization attributes enforce roles. The controller takes the creator ID from the trusted name-identifier claim instead of accepting it from JSON."

## Request flow and middleware order

```text
Angular origin
    |
Exception handler -> HTTPS -> CORS -> Authentication -> Authorization -> endpoint
                                      |                  |
                                      |                  +-- role policy
                                      +-- validate JWT, build ClaimsPrincipal
```

Order matters. Authentication must populate `User` before authorization evaluates it. CORS must run before authorization so even a rejected cross-origin request receives the required CORS headers. The exception middleware remains outermost so it can map later failures.

## Features and interview purpose

| Feature | Why it exists | Interview questions answered |
|---|---|---|
| `AuthService` | Coordinates lookup, password verification, and token creation | service layer, DI, SRP, dependency inversion |
| `PasswordHasher<User>` | Verifies salted, iterated hashes | hashing versus encryption, salts, credential storage |
| JWT generator | Issues stateless identity evidence | JWT structure, claims, signing, expiry |
| Bearer middleware | Validates every presented token | authentication schemes, 401, token validation |
| Role attributes | Protect privileged writes | authorization, claims, roles, 403 |
| Claim-derived creator | Stops user impersonation | mass assignment, trust boundaries |
| Options validation | Fails startup on unsafe configuration | Options pattern, environment variables |
| CORS policy | Allows only the Angular development origin | same-origin policy, preflight, middleware order |
| API versioning | Lets contracts evolve deliberately | backward compatibility, query/header versioning |
| Swagger | Makes the HTTP contract discoverable | OpenAPI versus Swagger, API testing |
| File upload | Demonstrates multipart input and safe storage names | `IFormFile`, limits, validation, path traversal |

## Important code

### Login and password verification

`AuthController` is anonymous only for `POST /api/auth/login`. `[ApiController]` runs Data Annotation validation before the action: email shape, required fields, and password length produce an automatic 400 response.

`AuthService` normalizes the email, loads one no-tracking user, verifies the stored hash, and returns the same null result for an unknown email or wrong password. A single generic 401 avoids revealing which accounts exist.

`PasswordHasher<User>.VerifyHashedPassword` verifies the encoded salt, work factor, and derived key. Passwords are hashed, not encrypted: the application never needs to recover the original value.

### JWT and claims

The token contains:

- `sub` and name identifier: stable user ID.
- name and email: display identity.
- role: `Employee`, `SupportAgent`, or `Administrator`.
- `jti`: unique token ID.
- issuer, audience, issued time, and expiry.

HMAC-SHA256 signs the header and payload. Signing does not encrypt them; clients can read claims. Never place passwords or secrets in a JWT.

Bearer validation checks issuer, audience, lifetime, signing key, and signature. A missing or invalid token produces 401. A valid token lacking the required role produces 403.

Ticket creation no longer accepts `CreatedByUserId`. The controller reads `ClaimTypes.NameIdentifier`; this is an authorization-boundary fix, not cosmetic DTO mapping.

### Role rules

| Operation | Required identity |
|---|---|
| Read tickets, create ticket, upload | Any authenticated user |
| Update details or status | `SupportAgent` or `Administrator` |
| Delete | `Administrator` |

Authentication asks "who are you?" Authorization asks "may you perform this operation?"

### Options and environment variables

`JwtOptions` binds the `Jwt` configuration section. Data Annotations validate issuer, audience, token lifetime, and a minimum 32-character signing key. `ValidateOnStart` prevents accepting traffic with invalid settings.

`appsettings.json` contains no signing secret. Set it outside source control:

```powershell
$env:Jwt__SigningKey = "replace-with-at-least-32-random-characters"
```

ASP.NET Core configuration uses `__` to represent `:` in environment-variable keys. In Azure App Service, put the same key in application settings and use Key Vault for stronger secret management.

### CORS

The named policy permits `http://localhost:4200`, any request header, and any HTTP method. It does not allow arbitrary origins or credentials. CORS is a browser rule; it is not authentication and does not stop non-browser clients.

A preflight is an `OPTIONS` request sent before certain cross-origin requests. The server replies with allowed origins, methods, and headers.

### API versioning and Swagger

Controllers declare API version 1.0. Clients may send `?api-version=1.0` or `X-Api-Version: 1.0`; omitted versions default to 1.0 and responses report supported versions. Header/query versioning preserves the existing routes and avoids duplicating controllers merely for teaching.

Swagger generates an OpenAPI document from endpoints and metadata. Its bearer security definition adds the Authorize control for testing protected endpoints. Swagger UI is enabled only in Development at `/swagger`; production exposure should be an explicit security decision.

The health endpoint remains a Minimal API. Ticket and authentication endpoints remain controllers. This demonstrates that Minimal APIs and MVC controllers can coexist; controllers suit this attribute-heavy API.

### File upload

`POST /api/tickets/{ticketId}/attachments` consumes `multipart/form-data`. It rejects an unknown ticket, empty files, files over 5 MB, and extensions outside PDF/PNG/JPG/JPEG/TXT. `Path.GetFileName` removes path components from the displayed name. Storage uses a server-generated GUID filename, so the client cannot choose a disk path or overwrite another file.

`LocalFileStorage` is a small DI boundary. It stores local practice files under the API project and is git-ignored. Azure deployment would replace it with Blob Storage; App Service local disk is not the correct durable store. Production must also inspect file signatures and malware, not trust extensions or `Content-Type`.

### Validation and filters

Data Annotations are declarative model validation. `[ApiController]` adds the built-in model-state filter, which short-circuits invalid requests with 400 before controller code runs. Authorization attributes are authorization filters. A custom validation filter is unnecessary duplication here.

### HTTP and security

- HTTPS uses TLS to protect tokens in transit. JWT without HTTPS can be stolen.
- 400: malformed/invalid input.
- 401: missing or invalid authentication.
- 403: authenticated but forbidden.
- 404: ticket does not exist.
- 201: upload created a stored resource.
- Cookies are browser-managed and may need CSRF protection; this SPA sends a bearer token explicitly.
- Server session stores identity state server-side; this access token is stateless until expiry. Revocation needs short lifetimes, a denylist, or refresh-token design.

## Run the milestone

Prerequisites: .NET SDK 9.0.304, SQL Server LocalDB, and the Milestone 3 migration.

```powershell
dotnet restore
dotnet ef database update --project src/InterviewDesk.Infrastructure --startup-project src/InterviewDesk.Api
# Execute database/002_demo_seed.sql against InterviewDesk.
$env:Jwt__SigningKey = "replace-with-at-least-32-random-characters"
dotnet run --project src/InterviewDesk.Api
```

Local demo credentials are `admin@interviewdesk.local` / `Demo@12345`. They exist only to make interview practice repeatable. Never deploy that seed script.

Login request:

```json
{
  "email": "admin@interviewdesk.local",
  "password": "Demo@12345"
}
```

Send the returned token as `Authorization: Bearer <token>`.

## Likely interview questions

1. JWT parts? Header, payload, signature.
2. Is JWT encrypted? No; normally it is Base64URL-encoded and signed.
3. 401 versus 403? Authentication failure versus insufficient permission.
4. Why validate issuer and audience? Prevent accepting a valid token created by or intended for another system.
5. Why not trust `CreatedByUserId` from the body? The client could impersonate another user.
6. Hashing versus encryption? Hashing is one-way verification; encryption is reversible with a key.
7. Why short token expiry? It limits exposure after theft.
8. What is CORS? Browser enforcement of permitted cross-origin access, not an API security boundary.
9. Why middleware order? Each component depends on context produced by earlier middleware.
10. Why version an API? Evolve contracts without silently breaking existing clients.

## Follow-up questions

- Symmetric signing versus RSA signing?
- Access tokens versus refresh tokens?
- How would logout/revocation work?
- Claims versus roles versus policies?
- Why store tokens in memory instead of `localStorage`?
- What causes a CORS preflight?
- How would Swagger describe multiple API versions?
- How would Blob Storage use short-lived SAS URLs?
- How would rate limiting protect login?
- How would an external identity provider replace local JWT issuance?

## Common mistakes

- Committing signing keys or database credentials.
- Putting sensitive data in readable JWT claims.
- Accepting a user ID or role from request JSON.
- Calling `UseAuthorization` before `UseAuthentication`.
- Returning 403 for invalid credentials instead of 401.
- Using CORS as authentication.
- Allowing any origin together with credentials.
- Trusting upload filenames, extensions, or content types.
- Storing durable uploads on App Service local disk.
- Adding a public registration endpoint that accepts an administrator role.

## Coding round

1. Easy: Count each character in a token-like string using `Dictionary<char,int>`.
2. Easy: Remove duplicate file extensions while preserving first occurrence using `HashSet<string>`.
3. Easy-medium: Validate balanced parentheses using `Stack<char>`.
4. Medium: Process upload jobs FIFO using `Queue<T>` and return failed jobs for retry.
5. Medium: Find the first non-repeating character in an email address.
6. Medium: Group claims by type and return a dictionary of value lists using LINQ.
7. Infosys level: Implement a fixed-window login-attempt limiter using `ConcurrentDictionary<string, Queue<DateTimeOffset>>`.
8. SQL: Return each role and its user count, including roles with zero users.

## Git checkpoint

```powershell
git status
git add .
git commit -m "feat: secure and version the web API"
```

## What to Remember for the Interview

- JWT is signed, not encrypted; validate issuer, audience, lifetime, key, and signature.
- Authentication builds the principal; authorization evaluates claims, roles, or policies.
- Use 401 for invalid identity and 403 for insufficient permission.
- Derive ownership from trusted claims, never request JSON.
- Keep secrets outside source control and validate Options at startup.
- Middleware order is exception handling, HTTPS, CORS, authentication, authorization, endpoints.
- `[ApiController]` supplies model-binding validation behavior through a built-in filter.
- CORS is browser policy, not server authentication.
- Validate upload size/type, generate storage names, and use Blob Storage in Azure.
- Version contracts intentionally and expose Swagger only where appropriate.
