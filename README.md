# Product Search Web App

A simple full-stack app to dynamically filter a list of product items.

## Stack
- Backend: ASP.NET Core (.NET 8) + Entity Framework Core + SQLite (easily switchable to SQL Server)
- Frontend: Vanilla JavaScript + HTML/CSS

## How to Run (Quick)
1. **Backend**
   ```bash
   cd backend/ProductSearch
   dotnet restore
   dotnet run
   ```
   Visit Swagger at `http://localhost:5000/swagger`.

   Seed data:
   ```bash
   curl -X POST "http://localhost:5000/products/generate?count=1000"
   ```

2. **Frontend**
   - Open `frontend/index.html` in your browser.
   - Start typing in the search box.

## Endpoints
- `POST /products/generate?count=1000&seed=123` – generate products
- `GET /products?page=1&pageSize=50` – list products
- `GET /products/search?query=...&page=1&pageSize=50` – search

## Notes
- Server-side filtering across string fields (contains, case-insensitive) and parsing support for number/date/bool fields.
- CORS is open for demo convenience.
