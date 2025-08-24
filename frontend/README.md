# Frontend (Vanilla JS)

Open `index.html` in a browser. It calls the backend at `http://localhost:5000/products`.

- On load: calls `GET /products` and renders a paginated list.
- As you type: calls `GET /products/search?query=...` with a debounce.
- Pagination controls let reviewers browse more results.
