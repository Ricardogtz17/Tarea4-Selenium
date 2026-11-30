let products = JSON.parse(localStorage.getItem('products')) || [];

const form = document.getElementById('product-form');
const productList = document.getElementById('product-list');
const productIdInput = document.getElementById('product-id');
const submitBtn = document.getElementById('submit-btn');
const cancelBtn = document.getElementById('cancel-btn');

function saveToStorage() {
  localStorage.setItem('products', JSON.stringify(products));
}

function renderProducts() {
  productList.innerHTML = '';

  if (products.length === 0) {
    productList.innerHTML = `
      <tr>
        <td colspan="5" style="text-align: center; color: #6b7280;">
          No hay productos registrados todavía.
        </td>
      </tr>
    `;
    return;
  }

  products.forEach((product) => {
    const row = document.createElement('tr');
    row.innerHTML = `
      <td>${product.id}</td>
      <td>${product.name}</td>
      <td>RD$ ${Number(product.price).toFixed(2)}</td>
      <td>${product.stock}</td>
      <td>
        <button class="btn-edit" onclick="editProduct(${product.id})">Editar</button>
        <button class="btn-delete" onclick="deleteProduct(${product.id})">Eliminar</button>
      </td>
    `;
    productList.appendChild(row);
  });
}

function editProduct(id) {
  const product = products.find((p) => p.id === id);
  if (!product) return;

  productIdInput.value = product.id;
  document.getElementById('name').value = product.name;
  document.getElementById('price').value = product.price;
  document.getElementById('stock').value = product.stock;

  submitBtn.textContent = 'Actualizar Producto';
  cancelBtn.classList.remove('hidden');
}

function deleteProduct(id) {
  const confirmed = confirm('¿Estás seguro de que deseas eliminar este producto?');
  if (!confirmed) return;

  products = products.filter((p) => p.id !== id);
  if (Number(productIdInput.value) === id) {
    resetForm();
  }
  saveToStorage();
  renderProducts();
}

function resetForm() {
  form.reset();
  productIdInput.value = '';
  submitBtn.textContent = 'Guardar Producto';
  cancelBtn.classList.add('hidden');
}

cancelBtn.addEventListener('click', resetForm);

form.addEventListener('submit', (e) => {
  e.preventDefault();

  const id = productIdInput.value;
  const name = document.getElementById('name').value.trim();
  const price = parseFloat(document.getElementById('price').value);
  const stock = parseInt(document.getElementById('stock').value, 10);

  if (!name) { alert('El nombre es obligatorio.'); return; }
  if (name.length > 50) { alert('El nombre no puede superar 50 caracteres.'); return; }
  if (isNaN(price) || price <= 0) { alert('El precio debe ser mayor a 0.'); return; }
  if (price > 1000000) { alert('El precio no puede superar RD$ 1,000,000.'); return; }
  if (isNaN(stock) || stock < 0) { alert('La cantidad debe ser 0 o mayor.'); return; }
  if (stock > 10000) { alert('La cantidad no puede superar 10,000.'); return; }

  if (id) {
    const index = products.findIndex((p) => p.id === Number(id));
    if (index !== -1) {
      products[index] = { id: Number(id), name, price, stock };
    }
  } else {
    const newProduct = {
      id: Date.now(),
      name,
      price,
      stock
    };
    products.push(newProduct);
  }

  saveToStorage();
  renderProducts();
  resetForm();
});

renderProducts();

const logoutBtn = document.getElementById('logout-btn');
if (logoutBtn) {
  logoutBtn.addEventListener('click', () => {
    sessionStorage.removeItem('logged');
    window.location.href = 'login.html';
  });
}