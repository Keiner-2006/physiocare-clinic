import React from 'react';
import '../styles/theme.css';
import './fisioterapeutas.css';

// Simple static page to list fisioterapeutas with the new palette
const fisioterapeutas = [
  { id: 1, nombre: 'Ana Martínez', especialidad: 'Terapia manual' },
  { id: 2, nombre: 'Luis García', especialidad: 'Ejercicio terapéutico' },
  { id: 3, nombre: 'María López', especialidad: 'Rehabilitación neurológica' },
  { id: 4, nombre: 'Carlos Ruiz', especialidad: 'Traumatología' },
];

export function FisioterapeutasListPage() {
  return (
    <div className="fp-root">
      <header className="fp-header">
        <div className="fp-brand">FisioTrack</div>
        <div className="fp-login-pill">Iniciar sesión</div>
      </header>
      <section className="fp-title">Gestión de Fisioterapeutas</section>
      <section className="fp-content">
        <table className="fp-table" aria-label="Lista de fisioterapeutas">
          <thead>
            <tr>
              <th>Nombre</th>
              <th>Especialidad</th>
            </tr>
          </thead>
          <tbody>
            {fisioterapeutas.map((f) => (
              <tr key={f.id}>
                <td>{f.nombre}</td>
                <td>{f.especialidad}</td>
              </tr>
            ))}
          </tbody>
        </table>
      </section>
    </div>
  );
}

export default FisioterapeutasListPage;
