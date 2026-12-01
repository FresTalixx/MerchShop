const api = {
    products: "/api/products",
    orders: "/api/orders"
};

const state = {
    products: [],
    orders: [],
    cart: new Map(),
    selectedOrderId: null,
    toastTimeout: null
};

const elements = {
    productList: document.querySelector("#product-list"),
    productForm: document.querySelector("#product-form"),
    productInspector: document.querySelector("#product-inspector"),
    cartItems: document.querySelector("#cart-items"),
    cartCount: document.querySelector("#cart-count"),
    cartTotal: document.querySelector("#cart-total"),
    placeOrder: document.querySelector("#place-order"),
    orderList: document.querySelector("#order-list"),
    orderDetail: document.querySelector("#order-detail"),
    orderLookup: document.querySelector("#order-lookup"),
    orderIdInput: document.querySelector("#order-id-input"),
    toast: document.querySelector("#toast")
};

function escapeHtml(value) {
    return String(value).replace(/[&<>"']/g, character => ({
        "&": "&amp;",
        "<": "&lt;",
        ">": "&gt;",
        '"': "&quot;",
        "'": "&#39;"
    })[character]);
}

function money(value) {
    return new Intl.NumberFormat(undefined, {
        style: "currency",
        currency: "USD",
        maximumFractionDigits: 2
    }).format(value);
}

function notify(message, isError = false) {
    clearTimeout(state.toastTimeout);
    elements.toast.textContent = message;
    elements.toast.classList.toggle("error", isError);
    elements.toast.classList.add("visible");
    state.toastTimeout = setTimeout(() => elements.toast.classList.remove("visible"), 3800);
}

async function request(url, options = {}) {
    const response = await fetch(url, {
        ...options,
        headers: {
            ...(options.body ? { "Content-Type": "application/json" } : {}),
            ...options.headers
        }
    });
    const text = await response.text();
    let body = null;
    if (text) {
        try {
            body = JSON.parse(text);
        } catch {
            body = text;
        }
    }

    if (!response.ok) {
        const validationMessages = body?.errors
            ? Object.values(body.errors).flat().join(" ")
            : "";
        const detail = typeof body === "string"
            ? body
            : validationMessages || body?.detail || body?.title || body?.message || `Request failed (${response.status})`;
        throw new Error(detail);
    }
    return body;
}

function productGlyph(name) {
    const letters = Array.from(name.trim()).filter(letter => /[\p{L}\p{N}]/u.test(letter));
    return escapeHtml((letters[0] || "M").toUpperCase());
}

function renderProducts() {
    if (!state.products.length) {
        elements.productList.innerHTML = '<div class="empty-state">No products yet. Add the first one below.</div>';
        return;
    }

    elements.productList.innerHTML = state.products.map(product => {
        const availability = product.isAvailable
            ? '<span class="availability">AVAILABLE</span>'
            : '<span class="availability unavailable">UNAVAILABLE</span>';
        const addButton = product.isAvailable
            ? `<button class="button button-dark add-button" data-action="cart-add" data-id="${product.id}" type="button">Add to order <span aria-hidden="true">+</span></button>`
            : '<button class="button button-dark add-button" type="button" disabled>Unavailable</button>';
        return `
            <article class="product-card">
                <div class="product-art">
                    ${availability}
                    <span class="product-glyph">${productGlyph(product.name)}</span>
                </div>
                <div class="product-info">
                    <div class="product-topline">
                        <h3>${escapeHtml(product.name)}</h3>
                        <span class="product-price">${money(product.price)}</span>
                    </div>
                    <p class="product-stock">${Number(product.quantity)} in stock · #${product.id}</p>
                    <div class="product-actions">
                        ${addButton}
                        <button class="button button-outline" data-action="product-view" data-id="${product.id}" type="button">Details</button>
                        <button class="button button-outline icon-button" data-action="product-delete" data-id="${product.id}" type="button" aria-label="Delete ${escapeHtml(product.name)}">×</button>
                    </div>
                </div>
            </article>`;
    }).join("");
}

function renderCart() {
    const lines = [...state.cart.entries()]
        .map(([id, quantity]) => {
            const product = state.products.find(item => item.id === id);
            return product ? { product, quantity } : null;
        })
        .filter(Boolean);

    const total = lines.reduce((sum, line) => sum + line.product.price * line.quantity, 0);
    elements.cartCount.textContent = String(lines.reduce((sum, line) => sum + line.quantity, 0));
    elements.cartTotal.textContent = money(total);
    elements.placeOrder.disabled = lines.length === 0;

    if (!lines.length) {
        elements.cartItems.innerHTML = '<p class="empty-note">Your list is looking a little light. Add something from the catalog.</p>';
        return;
    }

    elements.cartItems.innerHTML = lines.map(({ product, quantity }) => `
        <div class="cart-line">
            <strong>${escapeHtml(product.name)}</strong>
            <small>${money(product.price)} each</small>
            <div class="quantity-control">
                <button data-action="cart-decrease" data-id="${product.id}" type="button" aria-label="Decrease quantity">−</button>
                <span>${quantity}</span>
                <button data-action="cart-increase" data-id="${product.id}" type="button" aria-label="Increase quantity">+</button>
            </div>
            <span class="cart-line-total">${money(product.price * quantity)}</span>
        </div>`).join("");
}

function renderOrders() {
    if (!state.orders.length) {
        elements.orderList.innerHTML = '<div class="empty-state">No orders yet. Create one from the catalog.</div>';
        return;
    }

    elements.orderList.innerHTML = state.orders.map(order => `
        <button class="order-card ${order.id === state.selectedOrderId ? "selected" : ""}" data-action="order-view" data-id="${order.id}" type="button">
            <span>
                <strong>Order #${order.id}</strong>
                <small>${order.items.length} ${order.items.length === 1 ? "item" : "items"}</small>
            </span>
            <span class="order-card-total">${money(order.totalPrice)}</span>
        </button>`).join("");
}

function renderOrderDetail(order) {
    state.selectedOrderId = order.id;
    elements.orderIdInput.value = String(order.id);
    renderOrders();

    const lines = order.items.length
        ? order.items.map(item => `
            <div class="detail-item">
                <strong>${escapeHtml(item.productName)}</strong>
                <small>${item.quantity} × ${money(item.unitPrice)} · #${item.productId}</small>
                <span>${money(item.totalPrice)}</span>
                <button class="remove-item" data-action="order-item-delete" data-order-id="${order.id}" data-product-id="${item.productId}" type="button">Remove item</button>
            </div>`).join("")
        : '<p class="empty-note">This order has no items.</p>';

    const productOptions = state.products
        .filter(product => product.isAvailable)
        .map(product => `<option value="${product.id}">${escapeHtml(product.name)} · ${money(product.price)}</option>`)
        .join("");

    elements.orderDetail.innerHTML = `
        <div class="detail-order-heading">
            <div>
                <h3>Order #${order.id}</h3>
                <p>${order.items.length} ${order.items.length === 1 ? "item" : "items"} · saved prices</p>
            </div>
            <span class="cart-count">✓</span>
        </div>
        <div class="detail-items">${lines}</div>
        <div class="order-summary"><span>Order total</span><strong>${money(order.totalPrice)}</strong></div>
        <form class="add-to-order" id="add-to-order-form">
            <label>Product
                <select name="productId" required ${productOptions ? "" : "disabled"}>
                    ${productOptions || '<option value="">No available products</option>'}
                </select>
            </label>
            <label>Quantity
                <input name="quantity" type="number" min="1" step="1" value="1" required>
            </label>
            <button class="button button-dark" type="submit" ${productOptions ? "" : "disabled"}>Add item</button>
        </form>
        <form id="order-lookup" class="lookup-form">
            <label for="order-id-input">Look up order</label>
            <div class="inline-fields">
                <input id="order-id-input" type="number" min="1" step="1" required placeholder="Order ID" value="${order.id}">
                <button class="button button-dark button-small" type="submit">Find order</button>
            </div>
        </form>`;

    attachLookupForm();
    document.querySelector("#add-to-order-form").addEventListener("submit", addItemToOrder);
}

function renderOrderPlaceholder(message = "Select an order to see its items, or look one up by ID.") {
    state.selectedOrderId = null;
    renderOrders();
    elements.orderDetail.innerHTML = `
        <div class="detail-placeholder">
            <span class="placeholder-icon">↗</span>
            <h3>Order details</h3>
            <p>${escapeHtml(message)}</p>
        </div>
        <form id="order-lookup" class="lookup-form">
            <label for="order-id-input">Look up order</label>
            <div class="inline-fields">
                <input id="order-id-input" type="number" min="1" step="1" required placeholder="Order ID">
                <button class="button button-dark button-small" type="submit">Find order</button>
            </div>
        </form>`;
    attachLookupForm();
}

function attachLookupForm() {
    document.querySelector("#order-lookup").addEventListener("submit", async event => {
        event.preventDefault();
        const id = Number(new FormData(event.currentTarget).get("id") || event.currentTarget.querySelector("input").value);
        if (!Number.isSafeInteger(id) || id < 1) {
            notify("Enter a valid order ID.", true);
            return;
        }
        await loadOrder(id);
    });
}

async function loadProducts() {
    try {
        state.products = await request(api.products);
        renderProducts();
        renderCart();
    } catch (error) {
        elements.productList.innerHTML = `<div class="empty-state">${escapeHtml(error.message)}</div>`;
        notify(`Couldn't load products: ${error.message}`, true);
    }
}

async function loadOrders() {
    try {
        state.orders = await request(api.orders);
        renderOrders();
    } catch (error) {
        elements.orderList.innerHTML = `<div class="empty-state">${escapeHtml(error.message)}</div>`;
        notify(`Couldn't load orders: ${error.message}`, true);
    }
}

async function loadOrder(id, showToast = true) {
    try {
        const order = await request(`${api.orders}/${id}`);
        const index = state.orders.findIndex(existing => existing.id === order.id);
        if (index >= 0) state.orders[index] = order;
        else state.orders.unshift(order);
        renderOrderDetail(order);
    } catch (error) {
        renderOrderPlaceholder(error.message);
        if (showToast) notify(`Couldn't load order: ${error.message}`, true);
    }
}

async function reloadOrder(id) {
    await loadOrders();
    await loadOrder(id, false);
}

elements.productList.addEventListener("click", async event => {
    const button = event.target.closest("button[data-action]");
    if (!button) return;
    const id = Number(button.dataset.id);
    const product = state.products.find(item => item.id === id);
    if (!product) return;

    try {
        if (button.dataset.action === "cart-add") {
            state.cart.set(id, (state.cart.get(id) || 0) + 1);
            renderCart();
            notify(`${product.name} added to your order.`);
        } else if (button.dataset.action === "product-view") {
            const details = await request(`${api.products}/${id}`);
            elements.productInspector.innerHTML = `
                <strong>${escapeHtml(details.name)} · ${money(details.price)}</strong>
                <p>Product #${details.id} · ${Number(details.quantity)} in stock · ${details.isAvailable ? "Available" : "Unavailable"}</p>`;
            elements.productInspector.classList.remove("hidden");
        } else if (button.dataset.action === "product-delete") {
            if (!window.confirm(`Delete "${product.name}" from the catalog? Products in existing orders cannot be deleted.`)) return;
            await request(`${api.products}/${id}`, { method: "DELETE" });
            state.cart.delete(id);
            notify("Product deleted.");
            await loadProducts();
        }
    } catch (error) {
        notify(error.message, true);
    }
});

elements.cartItems.addEventListener("click", event => {
    const button = event.target.closest("button[data-action]");
    if (!button) return;
    const id = Number(button.dataset.id);
    const quantity = state.cart.get(id) || 0;
    if (button.dataset.action === "cart-increase") state.cart.set(id, quantity + 1);
    if (button.dataset.action === "cart-decrease") {
        if (quantity <= 1) state.cart.delete(id);
        else state.cart.set(id, quantity - 1);
    }
    renderCart();
});

elements.productForm.addEventListener("submit", async event => {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const product = {
        name: String(form.get("name")).trim(),
        price: Number(form.get("price")),
        quantity: Number(form.get("quantity")),
        isAvailable: form.has("isAvailable")
    };

    try {
        const created = await request(api.products, {
            method: "POST",
            body: JSON.stringify(product)
        });
        event.currentTarget.reset();
        event.currentTarget.elements.isAvailable.checked = true;
        notify(`Product created with ID ${created.id}.`);
        await loadProducts();
    } catch (error) {
        notify(error.message, true);
    }
});

elements.placeOrder.addEventListener("click", async () => {
    const items = [...state.cart.entries()].map(([productId, quantity]) => ({ productId, quantity }));
    if (!items.length) return;
    try {
        const order = await request(api.orders, {
            method: "POST",
            body: JSON.stringify({ items })
        });
        state.cart.clear();
        renderCart();
        notify(`Order #${order.id} placed.`);
        await loadOrders();
        renderOrderDetail(order);
        document.querySelector("#orders").scrollIntoView({ behavior: "smooth", block: "start" });
    } catch (error) {
        notify(error.message, true);
    }
});

elements.orderList.addEventListener("click", event => {
    const button = event.target.closest("button[data-action='order-view']");
    if (button) loadOrder(Number(button.dataset.id));
});

elements.orderDetail.addEventListener("click", async event => {
    const button = event.target.closest("button[data-action='order-item-delete']");
    if (!button) return;
    try {
        await request(`${api.orders}/${button.dataset.orderId}/items/${button.dataset.productId}`, {
            method: "DELETE"
        });
        notify("Item removed from the order.");
        await reloadOrder(Number(button.dataset.orderId));
    } catch (error) {
        notify(error.message, true);
    }
});

async function addItemToOrder(event) {
    event.preventDefault();
    const form = new FormData(event.currentTarget);
    const productId = Number(form.get("productId"));
    const quantity = Number(form.get("quantity"));
    const orderId = state.selectedOrderId;
    if (!orderId || !Number.isSafeInteger(productId) || !Number.isSafeInteger(quantity) || quantity < 1) {
        notify("Choose a product and a quantity greater than zero.", true);
        return;
    }

    try {
        await request(`${api.orders}/${orderId}/items?productId=${productId}&quantity=${quantity}`, {
            method: "POST"
        });
        notify("Item added to the order.");
        await reloadOrder(orderId);
    } catch (error) {
        notify(error.message, true);
    }
}

document.querySelector("#refresh-products").addEventListener("click", loadProducts);
document.querySelector("#refresh-orders").addEventListener("click", loadOrders);
attachLookupForm();
renderCart();
Promise.all([loadProducts(), loadOrders()]);
