# DarshanaTech.AuthWebAPI

Generic authentication Web API for SaaS applications. Provides JWT token generation. Superadmins are stored in a SQLite database; only the bootstrap key holder can create new ones.

## Flow

```
UI → Tenant API (api/auth/login) → DarshanaTech.AuthWebAPI (api/auth/login) → JWT returned
```

- **UI** calls Tenant API for login
- **Tenant API** proxies the request to DarshanaTech.AuthWebAPI
- **DarshanaTech.AuthWebAPI** validates credentials against the database and returns JWT
- **Tenant API** returns JWT to UI

## Creating Your First SuperAdmin

Superadmins are created via the bootstrap endpoint. **Only you** (holder of the secret key) should create superadmins.

1. Set the bootstrap key in `appsettings.json` under `SuperAdmin:BootstrapKey`, or set the `SUPERADMIN_BOOTSTRAP_KEY` environment variable. **Never commit the real key to source control.**

2. Call the bootstrap endpoint:

```bash
curl -X POST http://localhost:5142/api/auth/bootstrap-superadmin \
  -H "Content-Type: application/json" \
  -H "X-Bootstrap-Key: YOUR_SECRET_KEY" \
  -d '{"email":"superadmin@saas.com","password":"YourSecurePassword123!"}'
```

3. After creating your first superadmin, log in via the UI or `POST /api/auth/login` with the same credentials.

## Configuration

- **Port**: 5142 (default)
- **Database**: SQL Server (`DarshanaTechAuthDb` — separate from Tenant DB). Connection string: `ConnectionStrings:AuthDb`
- **JWT**: Configure `Jwt:Key`, `Jwt:Issuer`, `Jwt:Audience` in appsettings.json
- **Bootstrap key**: `SuperAdmin:BootstrapKey` or env var `SUPERADMIN_BOOTSTRAP_KEY` — required to create new superadmins

**Production**: Use `SUPERADMIN_BOOTSTRAP_KEY` environment variable instead of appsettings. Keep the key secret; only you should have it.

## Running

1. Start DarshanaTech.AuthWebAPI first: `dotnet run` (or from Visual Studio)
2. Create your first superadmin (see above)
3. Start Tenant API: `dotnet run`
4. Start UI: `dotnet run`
