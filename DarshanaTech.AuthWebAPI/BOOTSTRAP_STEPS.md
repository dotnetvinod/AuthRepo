# Steps to Create Your First SuperAdmin

## Step 1: Set the Bootstrap Key

Open `appsettings.json` and set a secret key. The default is `CHANGE_ME_USE_ENV_VAR_IN_PRODUCTION` — you can use that for testing, or change it to something like `MySecretKey123`:

```json
"SuperAdmin": {
  "BootstrapKey": "MySecretKey123"
}
```

**Remember:** Use the same key in Step 4.

---

## Step 2: Start AuthWebAPI

1. Open a terminal (PowerShell or Command Prompt).
2. Run:

```powershell
cd c:\PersonalWork\SMS\AuthWebAPI\DarshanaTech.AuthWebAPI
dotnet run
```

3. Wait until you see: `Now listening on: http://localhost:5142`
4. **Leave this terminal open** — the API must keep running.

---

## Step 3: Open a New Terminal

Open a **second** terminal window. Do not close the first one.

---

## Step 4: Call the Bootstrap Endpoint

Choose **one** of these methods. Replace `MySecretKey123` with the key you set in Step 1.

### Option A: PowerShell (Invoke-RestMethod) — Recommended

```powershell
$headers = @{
    "Content-Type" = "application/json"
    "X-Bootstrap-Key" = "MySecretKey123"
}
$body = @{
    email = "superadmin@saas.com"
    password = "SuperAdmin123!"
} | ConvertTo-Json

Invoke-RestMethod -Uri "http://localhost:5142/api/auth/bootstrap-superadmin" -Method POST -Headers $headers -Body $body
```

### Option B: PowerShell (curl.exe — real curl)

```powershell
curl.exe -X POST "http://localhost:5142/api/auth/bootstrap-superadmin" -H "Content-Type: application/json" -H "X-Bootstrap-Key: MySecretKey123" -d "{\"email\":\"superadmin@saas.com\",\"password\":\"SuperAdmin123!\"}"
```

### Option C: Using the default key from appsettings

If you did **not** change the key and left it as `CHANGE_ME_USE_ENV_VAR_IN_PRODUCTION`:

```powershell
Invoke-RestMethod -Uri "http://localhost:5142/api/auth/bootstrap-superadmin" -Method POST -Headers @{"Content-Type"="application/json"; "X-Bootstrap-Key"="CHANGE_ME_USE_ENV_VAR_IN_PRODUCTION"} -Body '{"email":"superadmin@saas.com","password":"SuperAdmin123!"}'
```

---

## Step 5: Check the Result

- **Success:** You should see something like: `message : SuperAdmin created successfully`
- **401 Unauthorized:** The `X-Bootstrap-Key` does not match. Check the key in `appsettings.json`.
- **500 Error:** Bootstrap key not configured, or database/SQL Server issue.
- **Connection refused:** AuthWebAPI is not running. Go back to Step 2.

---

## Step 6: Log In

After creating the superadmin, log in via the UI at http://localhost:5212 (or your UI port) with:
- **Email:** superadmin@saas.com
- **Password:** SuperAdmin123!
