# UserJournal — ASP.NET Core 8 REST API

## Tech Stack

| Component | Technology |
|-----------|-----------|
| Framework | ASP.NET Core 8 |
| ORM | Entity Framework Core 8 (Code-First) |
| Database | PostgreSQL 16 |
| Auth | JWT Bearer |
| Docs | Swagger / OpenAPI |

---

## Quick Start (Docker)

```bash
docker compose up --build
```

- API: http://localhost:8080
- Swagger UI: http://localhost:8080/swagger

---

## Quick Start (local .NET)

### Prerequisites
- .NET 8 SDK
- PostgreSQL running on localhost:5432

### Run

```bash
# Restore packages
dotnet restore

# Apply migrations (auto-applied on startup too)
dotnet ef database update

# Run
dotnet run
```

---

## Authentication Flow

1. **Obtain a token** — POST `api.user.partner.rememberMe?code=YOUR_UNIQUE_CODE`
   - Returns `{ "token": "..." }`
2. **Use the token** — Include `Authorization: Bearer <token>` in all subsequent requests.

---

## API Endpoints

### Auth
| Method | Path | Auth |
|--------|------|------|
| POST | `/api.user.partner.rememberMe?code={code}` | ❌ |

### Journal
| Method | Path | Auth |
|--------|------|------|
| POST | `/api.user.journal.getRange?skip={n}&take={n}` | ✅ |
| POST | `/api.user.journal.getSingle?id={eventId}` | ✅ |

### Tree
| Method | Path | Auth |
|--------|------|------|
| POST | `/api.user.tree.get?treeName={name}` | ✅ |

### Tree Nodes
| Method | Path | Auth |
|--------|------|------|
| POST | `/api.user.tree.node.create?treeName={name}&nodeName={name}&parentNodeId={id}` | ✅ |
| POST | `/api.user.tree.node.delete?nodeId={id}` | ✅ |
| POST | `/api.user.tree.node.rename?nodeId={id}&newNodeName={name}` | ✅ |

---

## Error Handling

### SecureException (expected business errors)
```json
{
  "type": "Secure",
  "id": "638136064526554554",
  "data": { "message": "You have to delete all children nodes first" }
}
```

### Unexpected exceptions
```json
{
  "type": "Exception",
  "id": "638136064187111634",
  "data": { "message": "Internal server error ID = 638136064187111634" }
}
```

All exceptions are stored in the `JournalEntries` table with full stack trace and request parameters.

---

## Configuration

Key settings in `appsettings.json` / environment variables:

| Key | Description |
|-----|-------------|
| `ConnectionStrings__DefaultConnection` | PostgreSQL connection string |
| `Jwt__Secret` | HMAC-SHA256 signing secret (≥32 chars) |
| `Jwt__Issuer` | JWT issuer claim |
| `Jwt__Audience` | JWT audience claim |

---
