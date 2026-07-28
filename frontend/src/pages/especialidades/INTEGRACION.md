// 🎯 EJEMPLO DE INTEGRACIÓN

// 1. EN TU ARCHIVO DE RUTAS PRINCIPAL (App.jsx o similar)

import EspecialidadesAdminPage from './pages/especialidades/EspecialidadesAdminPage';

export const routes = [
  // ... otras rutas

  {
    path: 'admin/especialidades',
    element: <EspecialidadesAdminPage />,
    requiredRole: [2], // Solo Fisioterapeutas/Admin
  },

  // O si usas React Router v6:
];

// 2. EN TU SIDEBAR O MENÚ DE NAVEGACIÓN

import { Stethoscope } from 'lucide-react';
import { Link } from 'react-router-dom';

function MenuAdmin() {
  return (
    <nav>
      {/* ... otros items */}
      <Link 
        to="/admin/especialidades"
        className="flex items-center gap-2 px-4 py-2 rounded-lg hover:bg-blue-50"
      >
        <Stethoscope size={20} />
        <span>Especialidades</span>
      </Link>
    </nav>
  );
}

// 3. USAR EL HOOK EN OTRO COMPONENTE

import { useEspecialidades } from './hooks/useEspecialidades';
import { useEffect } from 'react';

function ListadoFisioterapeutas() {
  const { especialidades, fetch } = useEspecialidades();

  useEffect(() => {
    fetch();
  }, []);

  return (
    <div>
      <h2>Selecciona especialidades del fisioterapeuta</h2>
      {especialidades.map(esp => (
        <div key={esp.id} className="p-2 border rounded">
          {esp.nombreEspecialidad}
        </div>
      ))}
    </div>
  );
}

// 4. USAR EL COMPONENTE SELECT EN UN FORMULARIO

import EspecialidadSelect from './components/especialidades/EspecialidadSelect';
import { useState } from 'react';

function CrearFisioterapeuta() {
  const [formData, setFormData] = useState({
    nombre: '',
    especialidad: null,
  });

  return (
    <form>
      <input 
        type="text" 
        placeholder="Nombre"
        value={formData.nombre}
        onChange={(e) => setFormData({...formData, nombre: e.target.value})}
      />
      
      <EspecialidadSelect
        value={formData.especialidad}
        onChange={(esp) => setFormData({...formData, especialidad: esp})}
        placeholder="Selecciona una especialidad"
      />

      <button type="submit">Guardar</button>
    </form>
  );
}

// 5. PROTEGER LA RUTA CON ROLE GUARD

import RoleGuard from './components/RoleGuard';

function ProtectedRoute() {
  return (
    <RoleGuard requiredRoles={[2]}> {/* Solo Admin/Fisioterapeuta */}
      <EspecialidadesAdminPage />
    </RoleGuard>
  );
}

// 6. EJEMPLO DE INTEGRACIÓN EN VITE + REACT ROUTER

// Si usas React Router v6
import { BrowserRouter, Routes, Route } from 'react-router-dom';

function App() {
  return (
    <BrowserRouter>
      <Routes>
        <Route path="/" element={<Home />} />
        
        <Route element={<PrivateRoute />}>
          <Route element={<RoleGuard requiredRoles={[2]} />}>
            <Route 
              path="admin/especialidades" 
              element={<EspecialidadesAdminPage /> }
            />
          </Route>
        </Route>
      </Routes>
    </BrowserRouter>
  );
}

// 7. PERSONALIZACIÓN DE ESTILOS (si es necesario)

// En tu archivo de estilos global o en un archivo especialidades.css:

/*
  Los estilos ya están incluidos con Tailwind CSS
  Pero puedes agregar animaciones personalizadas si lo deseas:
*/

@keyframes slideInFromTop {
  from {
    opacity: 0;
    transform: translateY(-20px);
  }
  to {
    opacity: 1;
    transform: translateY(0);
  }
}

.animate-in {
  animation: slideInFromTop 0.3s ease-out;
}
