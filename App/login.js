const USER = 'admin';
const PASS = '1234';

document.getElementById('login-form').addEventListener('submit', (e) => {
  e.preventDefault();

  const user = document.getElementById('username').value.trim();
  const pass = document.getElementById('password').value;
  const error = document.getElementById('login-error');

  if (!user || !pass) {
    error.textContent = 'Usuario y contraseña son obligatorios.';
    error.classList.remove('hidden');
    return;
  }

  if (user === USER && pass === PASS) {
    sessionStorage.setItem('logged', 'true');
    window.location.href = 'index.html';
  } else {
    error.textContent = 'Credenciales incorrectas.';
    error.classList.remove('hidden');
  }
});