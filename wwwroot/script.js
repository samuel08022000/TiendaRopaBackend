// ==========================================
// CONFIGURACIÓN INICIAL
// ==========================================

// Si tus archivos están en wwwroot, usamos la ruta relativa "/api".
// Si no, usa "https://localhost:7213/api"
const API_URL = "/api";

// Estado global de la aplicación
let cart = [];
let currentUser = null;
let currentCategory = "sudaderas"; // Categoría por defecto
let allProductsList = []; // Aquí guardaremos lo que venga de la BD

// Referencias al DOM (HTML)
const registerForm = document.getElementById("registerForm"); // <--- AGREGAR ESTO
const loginContainer = document.getElementById("loginContainer");
const storeContainer = document.getElementById("storeContainer");
const loginForm = document.getElementById("loginForm");
const logoutBtn = document.getElementById("logoutBtn");
const cartBtn = document.getElementById("cartBtn");
const cartModal = document.getElementById("cartModal");
const closeCart = document.getElementById("closeCart");
const userEmail = document.getElementById("userEmail");
const cartCount = document.getElementById("cartCount");
const cartItems = document.getElementById("cartItems");
const cartTotal = document.getElementById("cartTotal");
const productsGrid = document.getElementById("productsGrid");
const categoryBtns = document.querySelectorAll(".category-btn");
const authTabBtns = document.querySelectorAll(".auth-tab-btn");

// ==========================================
// 1. INICIO Y CARGA DE DATOS
// ==========================================

// Al iniciar la página
document.addEventListener("DOMContentLoaded", () => {
    // Verificar si ya había sesión iniciada (opcional, si guardas token)
    const storedUser = localStorage.getItem("userEmail");
    if (storedUser) {
        iniciarSesionExitoso(storedUser);
    }
});

// ==========================================
// 2. AUTENTICACIÓN (Conectado a Swagger)
// ==========================================
registerForm.addEventListener("submit", handleRegister); // <--- AGREGAR ESTO
loginForm.addEventListener("submit", handleLogin);
logoutBtn.addEventListener("click", handleLogout);
async function handleRegister(e) {
    e.preventDefault();
    const name = document.getElementById("regName").value;
    const email = document.getElementById("regEmail").value;
    const password = document.getElementById("regPassword").value;
    const messageDiv = document.getElementById("regMessage");

    if (password.length < 6) {
        alert("La contraseña debe tener al menos 6 caracteres");
        return;
    }

    messageDiv.style.display = "block";
    messageDiv.textContent = "Creando cuenta...";
    messageDiv.className = "message";

    try {
        // Conectando al endpoint que vi en tu Swagger
        const response = await fetch(`${API_URL}/Auth/registro`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            // Asegúrate que estos nombres (nombre, email, password) sean
            // IGUALES a los que pide tu C# en el objeto de registro
            body: JSON.stringify({
                nombre: name,
                email: email,
                password: password
            })
        });

        if (response.ok) {
            messageDiv.className = "message success";
            messageDiv.textContent = "¡Cuenta creada! Ahora puedes iniciar sesión.";
            registerForm.reset();
            // Opcional: Cambiar automáticamente a la pestaña de login
            setTimeout(() => document.querySelector('[data-tab="login"]').click(), 2000);
        } else {
            const errorText = await response.text();
            messageDiv.className = "message error";
            messageDiv.textContent = "Error: " + errorText;
        }

    } catch (error) {
        console.error(error);
        messageDiv.className = "message error";
        messageDiv.textContent = "Error de conexión con el servidor.";
    }
}
async function handleLogin(e) {
    e.preventDefault();
    const email = document.getElementById("email").value;
    const password = document.getElementById("password").value;

    if (!email || !password) {
        alert("Por favor ingresa correo y contraseña");
        return;
    }

    try {
        // Llamada a tu API: POST /api/Auth/login
        const response = await fetch(`${API_URL}/Auth/login`, {
            method: "POST",
            headers: { "Content-Type": "application/json" },
            body: JSON.stringify({ email: email, password: password })
        });

        if (response.ok) {
            // Si el login es correcto
            const data = await response.json();

            // C# puede devolver { token: "...", email: "..." }
            // Usamos el email que devolvió o el que escribió el usuario
            const usuarioLogueado = data.email || email;

            iniciarSesionExitoso(usuarioLogueado);
        } else {
            alert("Error: Usuario o contraseña incorrectos");
        }
    } catch (error) {
        console.error("Error login:", error);
        alert("No se pudo conectar al servidor. Verifica que el Backend esté corriendo.");
    }
}

function iniciarSesionExitoso(email) {
    currentUser = email;
    localStorage.setItem("userEmail", email); // Guardar para no perder sesión al recargar

    loginContainer.classList.remove("active");
    storeContainer.classList.add("active");
    userEmail.textContent = email;

    // Una vez logueado, cargamos los productos reales
    fetchProducts();
}

function handleLogout() {
    currentUser = null;
    cart = [];
    localStorage.removeItem("userEmail");

    // Opcional: Llamar a /api/Auth/logout si lo necesitas
    // fetch(`${API_URL}/Auth/logout`, { method: "POST" });

    storeContainer.classList.remove("active");
    loginContainer.classList.add("active");
    loginForm.reset();
    updateCartUI();
}

// ==========================================
// 3. PRODUCTOS (Conectado a Swagger)
// ==========================================

async function fetchProducts() {
    productsGrid.innerHTML = '<div class="loading">Cargando catálogo...</div>';

    try {
        // Llamada a tu API: GET /api/Productos
        const response = await fetch(`${API_URL}/Productos`);

        if (!response.ok) throw new Error("Error al traer productos");

        const dataBack = await response.json();

        // TRADUCTOR: Convertimos los datos de C# (Mayúsculas) a nuestro formato JS
        allProductsList = dataBack.map(item => ({
            id: item.id || item.Id,
            name: item.nombre || item.Nombre || item.Name,
            description: item.descripcion || item.Descripcion || "Sin descripción",
            price: item.precio || item.Precio || item.Price || 0,
            category: (item.categoria || item.Categoria || item.Category || "").toLowerCase(),
            stock: item.stock || item.Stock || 10,
            // Si viene imagen usala, si no, pon un emoji por defecto según categoría
            emoji: item.imagenUrl ? `<img src="${item.imagenUrl}" style="width:100%;height:100%;object-fit:cover">` : getEmojiForCategory(item.categoria)
        }));

        displayProducts();

    } catch (error) {
        console.error(error);
        productsGrid.innerHTML = '<p>Error cargando productos. ¿El backend está encendido?</p>';
    }
}

// Función auxiliar para poner emojis si no hay fotos
function getEmojiForCategory(cat) {
    const c = (cat || "").toLowerCase();
    if (c.includes("sudadera")) return "👕";
    if (c.includes("polera")) return "👔";
    if (c.includes("chamarra")) return "🧥";
    if (c.includes("jean") || c.includes("pantalon")) return "👖";
    return "📦";
}

function displayProducts() {
    // Filtramos la lista global según la categoría seleccionada
    const filtered = allProductsList.filter(p =>
        p.category.includes(currentCategory.toLowerCase())
    );

    productsGrid.innerHTML = "";

    if (filtered.length === 0) {
        productsGrid.innerHTML = `<p>No hay productos en la categoría "${currentCategory}"</p>`;
        return;
    }

    filtered.forEach((product) => {
        const card = document.createElement("div");
        card.className = `product-card`;
        card.innerHTML = `
            <div class="product-image">${product.emoji}</div>
            <div class="product-info">
                <div class="product-title">${product.name}</div>
                <div class="product-description">${product.description}</div>
                <div class="product-price">$${product.price.toFixed(2)}</div>
                <div class="product-stock">Stock: ${product.stock}</div>
                <button class="add-to-cart-btn" onclick="addToCart('${product.id}')">
                    Añadir al Carrito
                </button>
            </div>
        `;
        productsGrid.appendChild(card);
    });
}

// Eventos de botones de categoría
categoryBtns.forEach((btn) => {
    btn.addEventListener("click", (e) => {
        categoryBtns.forEach((b) => b.classList.remove("active"));
        e.target.classList.add("active");
        currentCategory = e.target.dataset.category;
        displayProducts();
    });
});

// ==========================================
// 4. CARRITO DE COMPRAS (Local)
// ==========================================
// Nota: El carrito se mantiene en memoria del navegador por ahora.
// Si quieres guardar el carrito en BD, necesitarías un endpoint POST /api/Carrito

function addToCart(productId) {
    // Buscamos en la lista global
    const product = allProductsList.find(p => p.id == productId);

    if (!product) return;

    const existingItem = cart.find((item) => item.id === product.id);
    if (existingItem) {
        existingItem.quantity++;
    } else {
        cart.push({ ...product, quantity: 1 });
    }

    updateCartUI();
    showNotification(`${product.name} añadido al carrito`);
}

function updateCartUI() {
    cartCount.textContent = cart.reduce((acc, item) => acc + item.quantity, 0);

    if (cart.length === 0) {
        cartItems.innerHTML = '<div class="empty-cart">Tu carrito está vacío</div>';
        cartTotal.textContent = "0.00";
        return;
    }

    cartItems.innerHTML = cart.map((item, index) => `
        <div class="cart-item">
            <div class="cart-item-info">
                <div class="cart-item-name">${item.name}</div>
                <div class="cart-item-details">Cant: ${item.quantity}</div>
            </div>
            <div class="cart-item-price">$${(item.price * item.quantity).toFixed(2)}</div>
            <button class="remove-btn" onclick="removeFromCart(${index})">X</button>
        </div>
    `).join("");

    const total = cart.reduce((sum, item) => sum + (item.price * item.quantity), 0);
    cartTotal.textContent = total.toFixed(2);
}

function removeFromCart(index) {
    cart.splice(index, 1);
    updateCartUI();
}

// Funciones visuales del modal
cartBtn.addEventListener("click", () => cartModal.classList.add("active"));
closeCart.addEventListener("click", () => cartModal.classList.remove("active"));
cartModal.addEventListener("click", (e) => {
    if (e.target === cartModal) cartModal.classList.remove("active");
});

// Notificaciones
function showNotification(message) {
    const n = document.createElement("div");
    n.style.cssText = `position:fixed;top:20px;right:20px;background:var(--accent-color);color:#fff;padding:15px;border-radius:6px;z-index:300;`;
    n.textContent = message;
    document.body.appendChild(n);
    setTimeout(() => n.remove(), 2000);
}

// Pestañas de Login/Registro (Visual)
authTabBtns.forEach((btn) => {
    btn.addEventListener("click", (e) => {
        const tabName = e.target.dataset.tab;
        authTabBtns.forEach((b) => b.classList.remove("active"));
        e.target.classList.add("active");
        document.querySelectorAll(".auth-tab-content").forEach((content) => {
            content.classList.remove("active");
        });
        document.getElementById(`${tabName}-tab`).classList.add("active");
    });
});