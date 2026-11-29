const API = "/api";
const ORDER_KEY = "merchshop_order_id";
const EMOJIS = ["👕", "🧥", "🧢", "☕", "🎒", "🖼️", "🧦", "📓"];
const GRADIENTS = [
    "linear-gradient(135deg,#3a2a6b,#7c5cff)",
    "linear-gradient(135deg,#6b2a45,#ff3d77)",
    "linear-gradient(135deg,#1f4f5c,#34c3c3)",
    "linear-gradient(135deg,#5c4a1f,#ffb53d)"
];

const $ = (id) => document.getElementById(id);
const money = (n) => Number(n).toFixed(2) + " ₴";

let orderId = null;
let order = null;
let toastTimer;

function toast(msg, isError = false) {
    const t = $("toast");
    t.textContent = msg;
    t.className = "toast" + (isError ? " error" : "");
    clearTimeout(toastTimer);
    toastTimer = setTimeout(() => t.classList.add("hidden"), 3000);
}

async function request(path, options = {}) {
    const res = await fetch(API + path, {
        headers: { "Content-Type": "application/json" },
        ...options
    });
    if (!res.ok) {
        let message = `Помилка ${res.status}`;
        try {
            const data = await res.json();
            if (data.message) message = data.message;
            else if (Array.isArray(data) && data.length) message = data.map(e => e.errorMessage).join("; ");
        } catch { }
        const err = new Error(message);
        err.status = res.status;
        throw err;
    }
    return res.status === 204 ? null : res.json();
}

// ---- API ----
const api = {
    products: () => request("/products"),
    product: (id) => request(`/products/${id}`),
    createOrder: () => request("/orders", { method: "POST" }),
    getOrder: (id) => request(`/orders/${id}`),
    changeItem: (id, productId, quantity) =>
        request(`/orders/${id}/items`, { method: "POST", body: JSON.stringify({ productId, quantity }) }),
    removeItem: (id, productId) => request(`/orders/${id}/items/${productId}`, { method: "DELETE" }),
    clear: (id) => request(`/orders/${id}/clear`, { method: "POST" }),
    checkout: (id) => request(`/orders/${id}/checkout`, { method: "POST" })
};

// ---- Кошик ----
async function createCart() {
    const created = await api.createOrder();
    orderId = created.id;
    localStorage.setItem(ORDER_KEY, orderId);
    order = await api.getOrder(orderId);
}

async function initCart() {
    const saved = localStorage.getItem(ORDER_KEY);
    if (saved) {
        try {
            const existing = await api.getOrder(saved);
            if (existing.status === "Cart") {
                orderId = existing.id;
                order = existing;
                return;
            }
        } catch { }
    }
    await createCart();
}

async function refreshCart() {
    order = await api.getOrder(orderId);
    renderCart();
}

async function addToCart(productId, quantity = 1) {
    try {
        await api.changeItem(orderId, productId, quantity);
        await refreshCart();
        if (quantity > 0) toast("Додано в кошик");
    } catch (e) {
        toast(e.message, true);
    }
}

async function removeFromCart(productId) {
    try {
        await api.removeItem(orderId, productId);
        await refreshCart();
    } catch (e) {
        toast(e.message, true);
    }
}

async function clearCart() {
    try {
        await api.clear(orderId);
        await refreshCart();
    } catch (e) {
        toast(e.message, true);
    }
}

async function checkout() {
    try {
        await api.checkout(orderId);
        toast("Замовлення №" + orderId + " оформлено!");
        await createCart();
        renderCart();
        closeCart();
    } catch (e) {
        toast(e.message, true);
    }
}

function renderCart() {
    const items = order?.items ?? [];
    const count = items.reduce((s, i) => s + i.quantity, 0);
    $("cart-count").textContent = count;
    $("cart-total").textContent = money(order?.totalAmount ?? 0);
    $("checkout-btn").disabled = $("clear-btn").disabled = items.length === 0;

    const box = $("cart-items");
    if (!items.length) {
        box.innerHTML = '<div class="empty">Кошик порожній</div>';
        return;
    }
    box.innerHTML = "";
    for (const i of items) {
        const row = document.createElement("div");
        row.className = "line";
        row.innerHTML = `
            <div class="line-info">
                <div class="line-name"></div>
                <div class="line-sub">${money(i.unitPrice)}</div>
                <div class="qty">
                    <button data-act="dec">−</button>
                    <span>${i.quantity}</span>
                    <button data-act="inc">+</button>
                </div>
            </div>
            <div class="line-total">${money(i.totalPrice)}</div>
            <button class="remove" title="Видалити">🗑</button>`;
        row.querySelector(".line-name").textContent = i.name;
        row.querySelector('[data-act="dec"]').onclick = () => addToCart(i.productId, -1);
        row.querySelector('[data-act="inc"]').onclick = () => addToCart(i.productId, 1);
        row.querySelector(".remove").onclick = () => removeFromCart(i.productId);
        box.appendChild(row);
    }
}

function openCart() {
    $("cart").classList.remove("hidden");
    $("overlay").classList.remove("hidden");
}
function closeCart() {
    $("cart").classList.add("hidden");
    $("overlay").classList.add("hidden");
}

// ---- Товари ----
function thumbStyle(id) {
    return `background:${GRADIENTS[id % GRADIENTS.length]}`;
}

async function loadProducts() {
    const box = $("products");
    try {
        const products = await api.products();
        box.innerHTML = "";
        if (!products.length) {
            box.innerHTML = '<div class="empty">Товарів поки немає</div>';
            return;
        }
        for (const p of products) {
            const card = document.createElement("div");
            card.className = "card";
            card.innerHTML = `
                <div class="thumb" style="${thumbStyle(p.id)}">${EMOJIS[p.id % EMOJIS.length]}</div>
                <div class="card-body">
                    <h3 class="card-title"></h3>
                    <div class="price">${money(p.price)}</div>
                    <button class="btn">Додати в кошик</button>
                </div>`;
            card.querySelector(".card-title").textContent = p.name;
            card.querySelector(".thumb").onclick = card.querySelector(".card-title").onclick = () => showProduct(p.id);
            card.querySelector(".btn").onclick = () => addToCart(p.id, 1);
            box.appendChild(card);
        }
    } catch (e) {
        box.innerHTML = '<div class="empty">Не вдалося завантажити товари</div>';
        toast(e.message, true);
    }
}

async function showProduct(id) {
    try {
        const p = await api.product(id);
        const c = $("modal-content");
        c.innerHTML = `
            <div class="thumb" style="${thumbStyle(p.id)}">${EMOJIS[p.id % EMOJIS.length]}</div>
            <div class="card-body">
                <h3></h3>
                <div class="price">${money(p.price)}</div>
                <div class="modal-actions">
                    <button class="btn" data-act="add">Додати в кошик</button>
                    <button class="btn btn-ghost" data-act="close">Закрити</button>
                </div>
            </div>`;
        c.querySelector("h3").textContent = p.name;
        c.querySelector('[data-act="add"]').onclick = () => { addToCart(p.id, 1); closeModal(); };
        c.querySelector('[data-act="close"]').onclick = closeModal;
        $("modal").classList.remove("hidden");
    } catch (e) {
        toast(e.status === 404 ? "Товар не знайдено" : e.message, true);
    }
}
function closeModal() { $("modal").classList.add("hidden"); }

// ---- Init ----
$("cart-btn").onclick = openCart;
$("cart-close").onclick = closeCart;
$("overlay").onclick = closeCart;
$("modal").onclick = (e) => { if (e.target === $("modal")) closeModal(); };
$("clear-btn").onclick = clearCart;
$("checkout-btn").onclick = checkout;

(async function init() {
    loadProducts();
    try {
        await initCart();
        renderCart();
    } catch (e) {
        toast("Не вдалося створити кошик: " + e.message, true);
    }
})();
