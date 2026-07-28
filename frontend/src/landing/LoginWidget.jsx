import React from 'react';
import './landing.css';

// Login widget - redirige a la página de login real
export default function LoginWidget({ onLogin }) {
  const handleLoginClick = () => {
    // Redirigir a la página de login real
    window.location.href = '/login';
  };

  return (
    <button
      className="login-icon"
      aria-label="Iniciar sesión"
      onClick={handleLoginClick}
    >
      Iniciar Sesión
    </button>
  );
}
