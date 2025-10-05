import { useState } from 'react';
import { useNavigate, useLocation } from 'react-router-dom';
import { useAuth } from '../../context/AuthContext';
import axios from 'axios';
import './Login.css';
import { FaUser, FaLock, FaSignInAlt } from 'react-icons/fa';

function Login() {
  const [usuario, setUsuario] = useState('');
  const [password, setPassword] = useState('');
  const [error, setError] = useState('');
  const [isLoading, setIsLoading] = useState(false);
  const { login } = useAuth();
  const navigate = useNavigate();
  const location = useLocation();

  const handleSubmit = async (e) => {
    e.preventDefault();
    setIsLoading(true);
    setError('');

    try {
      // ✅ URL actualizada
      const response = await axios.post('http://localhost:5248/api/auth/login', {
        usuario,
        password,
      });

      // ✅ Guardar token y datos del usuario
      login({
        token: response.data.token,
        user: {
          nombre: response.data.nombreCompleto,
          email: response.data.email,
          usuario: response.data.usuario,
        },
      });

      const from = location.state?.from?.pathname || '/dashboard';
      navigate(from, { replace: true });
    } catch (err) {
      console.error('Error de login:', err);
      const message =
        err.response?.data?.message ||
        err.response?.data?.error ||
        'No se pudo iniciar sesión. Verifica tus credenciales.';
      setError(message);
    } finally {
      setIsLoading(false);
    }
  };

  return (
    <div className="login-container">
      <div className="login-card">
        <div className="login-header">
          <h2>Bienvenido</h2>
          <p>Ingresa tus credenciales para continuar</p>
        </div>

        <div className="login-body">
          {error && <div className="alert alert-danger error-message">{error}</div>}

          <form className="login-form" onSubmit={handleSubmit}>
            <div className="form-group">
              <label className="form-label">
                <FaUser className="me-2" /> Usuario
              </label>
              <input
                type="text"
                className="form-control"
                value={usuario}
                onChange={(e) => setUsuario(e.target.value)}
                required
                placeholder="Ingresa tu usuario"
              />
            </div>

            <div className="form-group">
              <label className="form-label">
                <FaLock className="me-2" /> Contraseña
              </label>
              <input
                type="password"
                className="form-control"
                value={password}
                onChange={(e) => setPassword(e.target.value)}
                required
                placeholder="Ingresa tu contraseña"
              />
            </div>

            <button type="submit" className="btn btn-primary login-btn w-100" disabled={isLoading}>
              {isLoading ? (
                <span>Cargando...</span>
              ) : (
                <>
                  <FaSignInAlt className="me-2" /> Ingresar
                </>
              )}
            </button>
          </form>
        </div>

        <div className="login-footer">
          <p>
            ¿No tienes cuenta?{' '}
            <button
              className="btn btn-link p-0"
              style={{
                color: '#0d6efd',
                textDecoration: 'underline',
                background: 'none',
                border: 'none',
              }}
              onClick={() => navigate('/register')}
            >
              Crear cuenta
            </button>
          </p>
        </div>
      </div>
    </div>
  );
}

export default Login;
