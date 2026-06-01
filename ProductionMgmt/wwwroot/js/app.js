// ============ Утилиты ============
async function api(url, method = "GET", body = null) {
    const opts = { method, headers: { "Content-Type": "application/json" } };
    if (body !== null) opts.body = JSON.stringify(body);
    const res = await fetch(url, opts);
    const text = await res.text();
    const data = text ? JSON.parse(text) : null;
    if (!res.ok) throw data || { error: "Ошибка запроса" };
    return data;
}

function fmtDate(s) {
    if (!s) return "—";
    const d = new Date(s);
    return d.toLocaleString("ru-RU", { day: "2-digit", month: "2-digit", hour: "2-digit", minute: "2-digit" });
}

const STATUS_COLORS = {
    Pending: "#9ca3af", InProgress: "#2563eb", Completed: "#16a34a", Cancelled: "#dc2626"
};

// ============ Вкладки ============
document.querySelectorAll(".tab").forEach(tab => {
    tab.addEventListener("click", () => {
        document.querySelectorAll(".tab").forEach(t => t.classList.remove("active"));
        document.querySelectorAll(".panel").forEach(p => p.classList.remove("active"));
        tab.classList.add("active");
        document.getElementById(tab.dataset.tab).classList.add("active");
        refresh(tab.dataset.tab);
    });
});

function refresh(tab) {
    if (tab === "materials") loadMaterials();
    else if (tab === "products") { loadCategories(); loadProducts(); loadProductMaterialsPicker(); }
    else if (tab === "orders") { loadOrders(); loadOrderForm(); }
    else if (tab === "lines") loadLines();
}

// ============ МАТЕРИАЛЫ ============
document.getElementById("matLowStock").addEventListener("change", loadMaterials);

async function loadMaterials() {
    const low = document.getElementById("matLowStock").checked;
    const list = await api(`/api/materials?low_stock=${low}`);
    const body = document.getElementById("matBody");
    body.innerHTML = list.map(m => `
        <tr class="${m.isLowStock ? "low" : ""}">
            <td>${m.name}</td>
            <td>${m.quantity}</td>
            <td>${m.unit}</td>
            <td>${m.minStock}</td>
            <td><button onclick="refill(${m.id})">Пополнить</button></td>
        </tr>`).join("");
}

async function addMaterial() {
    const name = document.getElementById("matName").value.trim();
    const quantity = parseFloat(document.getElementById("matQty").value) || 0;
    const unit = document.getElementById("matUnit").value.trim();
    const minStock = parseFloat(document.getElementById("matMin").value) || 0;
    if (!name) return alert("Введите название");
    await api("/api/materials", "POST", { name, quantity, unit, minStock });
    document.getElementById("matName").value = "";
    document.getElementById("matQty").value = "";
    document.getElementById("matUnit").value = "";
    document.getElementById("matMin").value = "";
    loadMaterials();
}

async function refill(id) {
    const amount = parseFloat(prompt("На сколько пополнить?", "100"));
    if (isNaN(amount)) return;
    await api(`/api/materials/${id}/stock`, "PUT", { amount });
    loadMaterials();
}

// ============ ПРОДУКТЫ ============
async function loadCategories() {
    const cats = await api("/api/products/categories");
    const sel = document.getElementById("prodCatFilter");
    sel.innerHTML = '<option value="">Все категории</option>' +
        cats.map(c => `<option value="${c}">${c}</option>`).join("");
}

async function loadProducts() {
    const cat = document.getElementById("prodCatFilter").value;
    const search = document.getElementById("prodSearch").value.trim();
    const list = await api(`/api/products?category=${encodeURIComponent(cat)}&search=${encodeURIComponent(search)}`);
    const body = document.getElementById("prodBody");
    body.innerHTML = list.map(p => `
        <tr>
            <td>${p.name}</td>
            <td>${p.prodTime}</td>
            <td>${p.category}</td>
            <td><button onclick="showProductMaterials(${p.id}, '${p.name.replace(/'/g, "")}')">Материалы</button></td>
        </tr>`).join("");
}

async function showProductMaterials(id, name) {
    const list = await api(`/api/products/${id}/materials`);
    const box = document.getElementById("prodMaterials");
    if (!list.length) { box.innerHTML = `<p>Для «${name}» материалы не привязаны.</p>`; return; }
    box.innerHTML = `<h4>Материалы для «${name}» (на 1 шт):</h4>
        <ul>${list.map(m => `<li>${m.name}: ${m.quantityNeeded} ${m.unit} (на складе ${m.inStock})</li>`).join("")}</ul>`;
}

let allMaterialsCache = [];
async function loadProductMaterialsPicker() {
    allMaterialsCache = await api("/api/materials");
}

async function addProduct() {
    const name = document.getElementById("newProdName").value.trim();
    const prodTime = parseInt(document.getElementById("newProdTime").value) || 0;
    const category = document.getElementById("newProdCat").value.trim();
    if (!name) return alert("Введите название");
    await api("/api/products", "POST", { name, prodTime, category });
    document.getElementById("newProdName").value = "";
    document.getElementById("newProdTime").value = "";
    document.getElementById("newProdCat").value = "";
    loadCategories(); loadProducts();
}

// ============ ЗАКАЗЫ ============
async function loadOrders() {
    const status = document.getElementById("orderStatusFilter").value;
    const list = await api(`/api/orders?status=${status}`);
    const body = document.getElementById("orderBody");
    body.innerHTML = list.map(o => `
        <tr>
            <td>#${o.id}</td>
            <td>${o.product ?? "—"}</td>
            <td>${o.quantity}</td>
            <td><span class="badge" style="background:${STATUS_COLORS[o.status] || "#999"}">${o.status}</span></td>
            <td>${fmtDate(o.end)}</td>
            <td>
                <div class="progress"><div class="bar" style="width:${o.progressPercent}%"></div></div>
                <small>${o.progressPercent}%</small>
            </td>
            <td>
                <button onclick="startOrder(${o.id})">▶ В производство</button>
                <button onclick="setProgress(${o.id})">Прогресс</button>
                <button class="danger" onclick="cancelOrder(${o.id})">Отменить</button>
            </td>
        </tr>`).join("");
}

async function loadOrderForm() {
    const products = await api("/api/products");
    document.getElementById("orderProduct").innerHTML =
        products.map(p => `<option value="${p.id}" data-time="${p.prodTime}">${p.name}</option>`).join("");
    const lines = await api("/api/lines?available=true");
    document.getElementById("orderLine").innerHTML =
        '<option value="">— без линии —</option>' +
        lines.map(l => `<option value="${l.id}">${l.name} (k=${l.efficiency})</option>`).join("");
    recalcOrder();
}

function onOrderProductChange() { recalcOrder(); }

async function recalcOrder() {
    const productId = parseInt(document.getElementById("orderProduct").value);
    const quantity = parseInt(document.getElementById("orderQty").value);
    const lineId = document.getElementById("orderLine").value;
    const box = document.getElementById("orderCalc");
    if (!productId || !quantity) { box.innerHTML = ""; return; }
    try {
        const r = await api("/api/calculate/production", "POST",
            { productId, quantity, lineId: lineId ? parseInt(lineId) : null });
        box.innerHTML = `
            <p><b>Расчёт:</b> время производства ≈ ${r.productionMinutes} мин (${r.productionHours} ч),
               завершение ≈ ${fmtDate(r.estimatedEnd)}, коэф. ${r.efficiencyFactor}</p>
            ${r.materialsEnough
                ? '<p class="ok">✓ Материалов достаточно</p>'
                : '<p class="err">✗ Не хватает: ' + r.materialShortages.join("; ") + '</p>'}`;
    } catch (e) { box.innerHTML = `<p class="err">${e.error || "Ошибка расчёта"}</p>`; }
}

async function createOrder() {
    const productId = parseInt(document.getElementById("orderProduct").value);
    const quantity = parseInt(document.getElementById("orderQty").value);
    const lineId = document.getElementById("orderLine").value;
    if (!productId || !quantity) return alert("Выберите продукт и количество");
    try {
        await api("/api/orders", "POST",
            { productId, quantity, lineId: lineId ? parseInt(lineId) : null });
        document.getElementById("orderQty").value = "";
        loadOrders(); loadOrderForm();
    } catch (e) {
        alert((e.error || "Ошибка") + (e.shortages ? "\n" + e.shortages.join("\n") : ""));
    }
}

async function startOrder(id) {
    try { await api(`/api/orders/${id}/start`, "POST"); loadOrders(); }
    catch (e) { alert(e.error || "Ошибка"); }
}

async function setProgress(id) {
    const percent = parseInt(prompt("Прогресс выполнения, %:", "50"));
    if (isNaN(percent)) return;
    await api(`/api/orders/${id}/progress`, "PUT", { percent });
    loadOrders();
}

async function cancelOrder(id) {
    if (!confirm("Отменить заказ?")) return;
    await api(`/api/orders/${id}/cancel`, "POST");
    loadOrders();
}

// ============ ЛИНИИ ============
async function loadLines() {
    const lines = await api("/api/lines");
    const grid = document.getElementById("linesGrid");
    const cards = await Promise.all(lines.map(async l => {
        const schedule = await api(`/api/lines/${l.id}/schedule`);
        const isActive = l.status === "Active";
        return `
        <div class="line-card ${isActive ? "on" : "off"}">
            <div class="line-head">
                <b>${l.name}</b>
                <span class="dot ${isActive ? "green" : "red"}"></span>
            </div>
            <p>Статус: <b>${isActive ? "работает" : "остановлена"}</b></p>
            <p>Текущий продукт: ${l.currentProduct ?? "—"}</p>
            ${l.progress != null ? `<div class="progress"><div class="bar" style="width:${l.progress}%"></div></div>` : ""}
            <p>Коэф. эффективности: <b>${l.efficiency}</b></p>
            <div class="line-controls">
                <button onclick="lineStatus(${l.id}, 'Active')">▶ Запустить</button>
                <button class="danger" onclick="lineStatus(${l.id}, 'Stopped')">■ Остановить</button>
                <button onclick="lineEff(${l.id})">⚙ Коэффициент</button>
            </div>
            <details>
                <summary>Расписание (${schedule.length})</summary>
                <ul>${schedule.map(s => `<li>#${s.id} ${s.product} ×${s.quantity} — ${s.status}, до ${fmtDate(s.end)}
                    <button onclick="reschedule(${s.id})">перенести</button></li>`).join("") || "<li>нет заказов</li>"}</ul>
            </details>
        </div>`;
    }));
    grid.innerHTML = cards.join("");
}

async function lineStatus(id, status) {
    await api(`/api/lines/${id}/status`, "PUT", { status });
    loadLines();
}

async function lineEff(id) {
    const v = parseFloat(prompt("Коэффициент эффективности (0.5–2.0):", "1.0"));
    if (isNaN(v)) return;
    await api(`/api/lines/${id}/efficiency`, "PUT", { efficiencyFactor: v });
    loadLines();
}

async function reschedule(id) {
    const v = prompt("Новая дата старта (ГГГГ-ММ-ДД ЧЧ:ММ):", "2026-06-10 09:00");
    if (!v) return;
    const d = new Date(v.replace(" ", "T"));
    if (isNaN(d)) return alert("Неверная дата");
    await api(`/api/orders/${id}/reschedule`, "PUT", { startDate: d.toISOString() });
    loadLines();
}

// Старт.
loadMaterials();
