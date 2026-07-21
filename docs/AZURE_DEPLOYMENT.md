# Azure deployment design

## Target architecture

```text
Browser
  -> Azure Static Web Apps: Angular files and SPA fallback
  -> HTTPS / JWT
  -> Azure App Service: ASP.NET Core API
  -> Azure SQL Database
  -> Azure Blob Storage: attachments
```

Use Application Insights for logs and traces. Store configuration in App Service settings or Key Vault. Use managed identity for Azure SQL and Blob Storage when the organization supports it.

## Important .NET 9 constraint

.NET 9 is an STS release in maintenance and reaches end of support on 10 November 2026. This solution uses .NET 9 because that is the project requirement; schedule an upgrade before that date. Source: [.NET support policy](https://dotnet.microsoft.com/en-us/platform/support/policy).

## Resource mapping

| Local component | Azure component | Reason |
|---|---|---|
| Angular development server | Static Web Apps | CDN-hosted static SPA with HTTPS |
| ASP.NET Core process | App Service | Managed web hosting and deployment slots |
| LocalDB | Azure SQL Database | Managed, durable relational database |
| `LocalFileStorage` | Blob Storage implementation of `IFileStorage` | Durable, scalable object storage |
| Local logs | Application Insights | Central queries, failures, dependencies, traces |
| `appsettings.json` secrets | App settings or Key Vault | No secrets in source control |

The current `LocalFileStorage` and `http://localhost:5135/api` Angular provider are development defaults. A real deployment must supply a Blob Storage implementation and environment-specific API base URL.

## Configuration

Required API values include:

```text
ConnectionStrings__DefaultConnection
Jwt__Issuer
Jwt__Audience
Jwt__SigningKey
Cors__AllowedOrigins__0
```

Set the allowed origin to the Static Web Apps hostname. Never commit the signing key or database password. App Service settings override source configuration; see [Configure an App Service app](https://learn.microsoft.com/en-us/azure/app-service/configure-common).

For Angular 17 and later, Static Web Apps uses the build output's `browser` folder. This repository publishes `frontend/dist/frontend/browser` and includes `staticwebapp.config.json` for client-side route fallback. See [Deploy Angular to Static Web Apps](https://learn.microsoft.com/en-us/azure/static-web-apps/deploy-angular).

## Azure DevOps pipeline

[`azure-pipelines.yml`](../azure-pipelines.yml) restores and builds .NET 9, publishes the API, installs locked npm dependencies, builds Angular, and publishes separate API and Angular artifacts.

A release pipeline should then:

1. Deploy the API artifact to an App Service staging slot.
2. Apply reviewed, idempotent database scripts from `database/`; do not run destructive migrations automatically on application startup.
3. Deploy the Angular artifact to Static Web Apps.
4. Smoke-test health, login, ticket CRUD, authorization, and SPA deep links.
5. Swap the App Service slot after approval.
6. Roll back by swapping slots and redeploying the previous static artifact; restore the database only through an approved recovery procedure.

Service connections and Azure resource names are intentionally absent because they are organization-owned credentials and identifiers.

## Request path: DNS, TCP, TLS, HTTP

DNS resolves the host name to an endpoint. The client establishes a TCP connection, negotiates TLS for HTTPS, then sends HTTP requests. "SSL" is the legacy name commonly used for the certificate/TLS layer. The API validates the JWT after transport security is established.

## Caching choices

- Browser/CDN caching: hashed Angular assets; avoid caching `index.html` for long periods.
- HTTP caching: suitable for stable public reference data with `Cache-Control` and validators.
- Application caching: possible for categories, with an explicit invalidation policy.
- Distributed caching: use when multiple API instances must share cached state.
- Never cache authorization decisions or user-specific responses under a shared key.

Caching is not added to this small practice application because correctness and a clear database path are more valuable than speculative complexity.
