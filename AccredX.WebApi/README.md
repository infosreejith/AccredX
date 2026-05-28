# AccredX API

Production-grade ASP.NET Core 10 Web API for the AccredX accreditation management system.

---

## Quick Start

### 1 — Run the API

```bash
cd AccredX.WebApi
dotnet run
```

API starts at **http://localhost:5072** (configure in `Properties/launchSettings.json`).

### 2 — Open Swagger UI

```
http://localhost:5072/swagger
```

### 3 — Authenticate in Swagger

1. Call **POST /api/auth/login** with a demo account (see table below).
2. Copy the `token` from the response.
3. Click **Authorize** (top-right) → paste the token → **Authorize**.
4. All protected endpoints now show a padlock and include the `Authorization: Bearer …` header automatically.

---

## Demo Accounts

| Username | Password  | Role  | Description          |
|----------|-----------|-------|----------------------|
| admin    | Admin@123 | Admin | Sees all data, can approve/reject applications |
| jsmith   | User@123  | User  | Standard accreditation applicant |
| adavis   | User@123  | User  | BBC reporter         |
| mkarim   | User@123  | User  | Al Jazeera cameraman |
| lchen    | User@123  | User  | Reuters photographer |

---

## Running API + Mobile App Together

### iOS Simulator
The simulator shares the Mac's network. The MAUI app calls `http://localhost:5000/api/` — no extra config needed.

### Android Emulator
The emulator maps `10.0.2.2` to your Mac's loopback.  
The MAUI app calls `http://10.0.2.2:5000/api/` — make sure the API is running first.

### Step-by-step
```bash
# Terminal 1 — start the API
cd AccredX.WebApi && dotnet run

# Terminal 2 (optional) — run the mobile app
cd AccredX && dotnet build -f net10.0-ios   # then deploy from Xcode / VS
```

---

## API Endpoints

### Auth
| Method | Path              | Auth | Description                |
|--------|-------------------|------|----------------------------|
| POST   | /api/auth/login   | ✗    | Login → returns JWT token  |
| GET    | /api/auth/me      | ✔    | Current user profile       |
| POST   | /api/auth/logout  | ✔    | Logout (client clears token) |

### Dashboard
| Method | Path                              | Auth      | Description                      |
|--------|-----------------------------------|-----------|----------------------------------|
| GET    | /api/dashboard/stats              | ✔         | Stats (role-filtered)            |
| GET    | /api/dashboard/recent-applications| ✔         | Last 5 applications              |

### Applications
| Method | Path                              | Auth      | Description                          |
|--------|-----------------------------------|-----------|--------------------------------------|
| GET    | /api/applications                 | ✔         | List (Admin=all, User=own)           |
| GET    | /api/applications/{id}            | ✔         | Full detail                          |
| POST   | /api/applications                 | ✔         | Create draft                         |
| PUT    | /api/applications/{id}/submit     | ✔         | Submit draft for approval            |
| PUT    | /api/applications/{id}/approve    | Admin only | Approve submitted application       |
| PUT    | /api/applications/{id}/reject     | Admin only | Reject submitted application        |

### Users (Admin only)
| Method | Path           | Auth       | Description    |
|--------|----------------|------------|----------------|
| GET    | /api/users     | Admin only | List all users |
| GET    | /api/users/{id}| Admin only | User detail    |

---

## Configuration

### JWT (appsettings.json)
```json
{
  "Jwt": {
    "Key":           "CHANGE_THIS_IN_PRODUCTION",
    "Issuer":        "AccredX.WebApi",
    "Audience":      "AccredX.App",
    "ExpiryMinutes": 1440
  }
}
```

### Database — Switching to SQL Server

The API uses **in-memory database** by default (no setup required).  
To switch to SQL Server for production:

1. Add the connection string to `appsettings.Production.json`:
   ```json
   {
     "ConnectionStrings": {
       "DefaultConnection": "Server=.;Database=AccredX;Trusted_Connection=True;"
     }
   }
   ```

2. Generate EF migrations:
   ```bash
   dotnet ef migrations add InitialCreate
   dotnet ef database update
   ```

No code changes required — the `AddDatabase` extension automatically switches to SQL Server when `DefaultConnection` is populated.

---

## Response Format

All endpoints return the same envelope:

```json
// Success
{ "success": true, "data": { … }, "error": null }

// Error
{ "success": false, "data": null, "error": { "code": "ERROR_CODE", "message": "Human readable" } }
```
