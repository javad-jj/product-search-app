# Backend (ASP.NET Core Web API)

## Endpoints
- `POST /products/generate?count=1000&seed=123` – generate fake products and store in DB (SQLite by default).
- `GET /products?page=1&pageSize=50` – paginated list of products.
- `GET /products/search?query=shoe&page=1&pageSize=50` – server-side search across fields. Supports string contains; also numeric/date/bool parsing.

## Quick Start
1. Install .NET 8 SDK.
2. From this folder:
   ```bash
   dotnet restore
   dotnet run
   ```
   API runs on `http://localhost:5000` and exposes Swagger at `/swagger`.

## Database
- Uses SQLite file `products.db`. Change connection string in `appsettings.json` to use SQL Server if preferred:
  ```json
  {
    "ConnectionStrings": { "Default": "Server=localhost;Database=ProductSearch;Trusted_Connection=True;TrustServerCertificate=True" }
  }
  ```
  And in `Program.cs`, replace `UseSqlite` with `UseSqlServer` (add the `Microsoft.EntityFrameworkCore.SqlServer` package).

## Notes
- DB is created automatically on startup via `EnsureCreated()`.
- Indexes added for `Name`, `Category`, `Brand`, `SKU`.
