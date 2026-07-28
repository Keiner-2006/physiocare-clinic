import React from 'react';
import './landing.css';
import './SideNavLayout.css';

// Role-based left navigation. Renders patient-specific items when role === 'Paciente'.
export function SideNav({ role, onLogout }) {
  const isPaciente = role === 'Paciente';
  const itemsPaciente = [
    { id: 'dashboard', label: 'Mi Dashboard', icon: '📊' },
    { id: 'info', label: 'Mi Información', icon: '👤' },
    { id: 'citas', label: 'Mis Citas', icon: '📅' },
    { id: 'trts', label: 'Mis Tratamientos', icon: '📋' },
    { id: 'sesiones', label: 'Mis Sesiones', icon: '🏃' },
    { id: 'docs', label: 'Mis Documentos', icon: '📄' },
  ];
  const items = isPaciente ? itemsPaciente.concat({ id: 'help', label: 'Ayuda y Soporte', icon: '❓' }, { id: 'cerrar', label: 'Cerrar Sesión', icon: '🚪' }) : [];

  if (!role) return null;

  return (
    <aside className="ft-landing-sidenav" aria-label="Menú de navegación">
      <div className="fp-sidenav-header">
        <span>🏥 PhysioCare</span>
      </div>
  <ul className="fp-sidenav-list">
        {items.map((it) => (
          <li key={it.id} className="fp-sidenav-item">
            {it.id === 'cerrar' ? (
              <button onClick={onLogout} className="fp-sidenav-logout" style={{ background: 'transparent', border: 0, padding: 0 }}>
                <span className="fp-sidenav-icon" aria-hidden>{it.icon}</span>
                <span className="fp-sidenav-label">{it.label}</span>
              </button>
            ) : (
              <>
                <span className="fp-sidenav-icon" aria-hidden>{it.icon}</span>
                <span className="fp-sidenav-label">{it.label}</span>
              </>
            )}
          </li>
        ))}
      </ul>
    </aside>
  );
}

export default SideNav;
