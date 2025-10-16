async function call(endpoint) {
  const res = await fetch(endpoint);
  const txt = await res.text();
  const xhit = res.headers.get('X-Proxy-Cache');
  const key  = res.headers.get('X-Proxy-Key');
  const ms   = res.headers.get('X-Proxy-Duration-ms');
  addHist(endpoint, xhit, key, ms);
  return { status: res.status, body: safeJson(txt), headers: { xhit, key, ms } };
}

function safeJson(txt) {
  try { return JSON.stringify(JSON.parse(txt), null, 2); }
  catch { return txt; }
}

function addHist(ep, hit, key, ms) {
  const tbody = document.querySelector('#hist tbody');
  const tr = document.createElement('tr');
  tr.innerHTML = `<td>${ep}</td><td>${hit||''}</td><td>${key||''}</td><td>${ms||''}</td>`;
  tbody.prepend(tr);
}

document.getElementById('btnGet').onclick = async () => {
  const id = document.getElementById('pid').value || 1;
  const { body } = await call(`/api/productos/${id}`);
  document.getElementById('output').textContent = body;
};

document.getElementById('btnPrecio').onclick = async () => {
  const id = document.getElementById('pid').value || 1;
  const { body } = await call(`/api/productos/${id}/precio-iva`);
  document.getElementById('output').textContent = body;
};

document.getElementById('btnClear').onclick = async () => {
  const key = document.getElementById('cacheKey').value;
  const res = await fetch(`/api/productos/clear-cache?key=${encodeURIComponent(key)}`, { method: 'POST' });
  const txt = await res.text();
  document.getElementById('outClear').textContent = safeJson(txt);
};
