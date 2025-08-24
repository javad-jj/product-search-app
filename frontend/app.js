const API = "http://localhost:5000/products";

let state = {
  query: "",
  page: 1,
  pageSize: 20,
  total: 0
};

function debounce(fn, delay = 300) {
  let t = null;
  return (...args) => {
    clearTimeout(t);
    t = setTimeout(() => fn(...args), delay);
  };
}

async function fetchJson(url) {
  const res = await fetch(url);
  if (!res.ok) throw new Error(`HTTP ${res.status}`);
  return res.json();
}

async function loadInitial() {
  const data = await fetchJson(`${API}?page=${state.page}&pageSize=${state.pageSize}`);
  state.total = data.total;
  renderCount(data.total);
  renderProducts(data.items);
  renderPager();
}

const search = debounce(async (q) => {
  state.query = q;
  state.page = 1;
  if (!q) {
    const data = await fetchJson(`${API}?page=${state.page}&pageSize=${state.pageSize}`);
    state.total = data.total;
    renderCount(data.total);
    renderProducts(data.items);
    renderPager();
  } else {
    const data = await fetchJson(`${API}/search?query=${encodeURIComponent(q)}&page=${state.page}&pageSize=${state.pageSize}`);
    state.total = data.total;
    renderCount(data.total);
    renderProducts(data.items);
    renderPager();
  }
}, 350);

async function goToPage(p) {
  state.page = p;
  let url = !state.query
    ? `${API}?page=${state.page}&pageSize=${state.pageSize}`
    : `${API}/search?query=${encodeURIComponent(state.query)}&page=${state.page}&pageSize=${state.pageSize}`;
  const data = await fetchJson(url);
  renderProducts(data.items);
  renderPager();
}

function renderCount(total) {
  const el = document.getElementById("count");
  el.textContent = `${total} match${total === 1 ? "" : "es"}`;
}

function renderProducts(items) {
  const container = document.getElementById("results");
  container.innerHTML = "";
  if (!items.length) {
    container.innerHTML = "<p>No products found.</p>";
    return;
  }

  const frag = document.createDocumentFragment();
  for (const p of items) {
    const card = document.createElement("div");
    card.className = "card";
    card.innerHTML = `
      <div><strong>${escapeHtml(p.name)}</strong> <span class="badge">${escapeHtml(p.brand)}</span> <span class="badge">${escapeHtml(p.category)}</span></div>
      <div class="meta">SKU: ${escapeHtml(p.sku)} • Released: ${new Date(p.releaseDate).toLocaleDateString()} • Rating: ${p.customerRating.toFixed(2)}</div>
      <div>${escapeHtml(p.description)}</div>
      <div class="meta">Color: ${escapeHtml(p.availableColor)} • Size: ${escapeHtml(p.availableSize)} • Stock: ${p.stockQuantity} • Status: ${p.availabilityStatus ? "Available" : "Unavailable"}</div>
      <div class="price">$${Number(p.price).toFixed(2)}</div>
    `;
    frag.appendChild(card);
  }
  container.appendChild(frag);
}

function renderPager() {
  const pager = document.getElementById("pager");
  pager.innerHTML = "";
  const totalPages = Math.max(1, Math.ceil(state.total / state.pageSize));

  const first = document.createElement("button");
  first.textContent = "⏮";
  first.disabled = state.page === 1;
  first.onclick = () => goToPage(1);
  pager.appendChild(first);

  const prev = document.createElement("button");
  prev.textContent = "◀";
  prev.disabled = state.page === 1;
  prev.onclick = () => goToPage(state.page - 1);
  pager.appendChild(prev);

  const pageInfo = document.createElement("span");
  pageInfo.style.padding = "8px 12px";
  pageInfo.textContent = `Page ${state.page} / ${totalPages}`;
  pager.appendChild(pageInfo);

  const next = document.createElement("button");
  next.textContent = "▶";
  next.disabled = state.page >= totalPages;
  next.onclick = () => goToPage(state.page + 1);
  pager.appendChild(next);

  const last = document.createElement("button");
  last.textContent = "⏭";
  last.disabled = state.page >= totalPages;
  last.onclick = () => goToPage(totalPages);
  pager.appendChild(last);
}

function escapeHtml(str) {
  return String(str).replace(/[&<>"']/g, s => ({'&':'&amp;','<':'&lt;','>':'&gt;','"':'&quot;',"'":'&#39;'}[s]));
}

document.getElementById("searchBox").addEventListener("input", (e) => {
  search(e.target.value);
});

loadInitial().catch(err => {
  document.getElementById("results").innerHTML = `<p>Failed to load. Is the backend running on http://localhost:5000 ?</p><pre>${err}</pre>`;
});
