# 🏥 Módulo de Especialidades - Documentación

## 📋 Descripción General

Módulo completo de administración de especialidades de fisioterapeutas con interfaces modernas y responsivas. Permite crear, editar, eliminar y buscar especialidades.

## 📁 Estructura de Archivos

```
src/
├── services/
│   └── especialidadesService.js          # Servicio API
├── hooks/
│   └── useEspecialidades.js              # Hook personalizado
├── components/
│   └── especialidades/
│       ├── EspecialidadCard.jsx          # Tarjeta de especialidad
│       ├── EspecialidadModal.jsx         # Modal crear/editar
│       └── EspecialidadSelect.jsx        # Selector para formularios
└── pages/
    └── especialidades/
        └── EspecialidadesAdminPage.jsx   # Página principal
```

## 🚀 Características

✨ **Interfaz Moderna**
- Diseño gradiente y animaciones suaves
- Componentes responsivos con Tailwind CSS
- Notificaciones inteligentes

📱 **Funcionalidades**
- Listar todas las especialidades
- Crear nueva especialidad
- Editar especialidad existente
- Eliminar especialidades
- Buscar/filtrar especialidades
- Validación de formularios

🔒 **Seguridad**
- Confirmación antes de eliminar
- Validación de datos en frontend y backend
- Límites de caracteres
- Manejo robusto de errores

## 📦 Instalación

### 1. Archivos ya incluidos:
- `EspecialidadesAdminPage.jsx` - Página principal
- `EspecialidadCard.jsx` - Componente tarjeta
- `EspecialidadModal.jsx` - Modal de formulario
- `EspecialidadSelect.jsx` - Selector reutilizable
- `especialidadesService.js` - Servicio API
- `useEspecialidades.js` - Hook personalizado

### 2. Dependencias requeridas:
```bash
npm install lucide-react
```

### 3. Configurar ruta (en tu router):
```jsx
import EspecialidadesAdminPage from './pages/especialidades/EspecialidadesAdminPage';

// En tu configuración de rutas:
{
  path: 'especialidades',
  element: <EspecialidadesAdminPage />,
  requiredRole: [2] // Solo Fisioterapeutas/Admin
}
```

## 💻 Uso

### Página Principal
```jsx
import EspecialidadesAdminPage from './pages/especialidades/EspecialidadesAdminPage';

function App() {
  return <EspecialidadesAdminPage />;
}
```

### Hook para otros componentes
```jsx
import { useEspecialidades } from './hooks/useEspecialidades';

function TuComponente() {
  const { especialidades, loading, fetch, create, update, remove } = useEspecialidades();
  
  useEffect(() => {
    fetch();
  }, []);
  
  return (
    // Tu JSX aquí
  );
}
```

### Selector en formularios
```jsx
import EspecialidadSelect from './components/especialidades/EspecialidadSelect';
import { useState } from 'react';

function MiFormulario() {
  const [especialidad, setEspecialidad] = useState(null);
  
  return (
    <form>
      <EspecialidadSelect 
        value={especialidad}
        onChange={setEspecialidad}
        placeholder="Selecciona una especialidad"
      />
    </form>
  );
}
```

## 🎨 Componentes

### EspecialidadCard
Tarjeta visual para mostrar una especialidad con opciones de editar y eliminar.

**Props:**
```jsx
<EspecialidadCard
  especialidad={{id, nombreEspecialidad, descripcion}}
  onEdit={(especialidad) => {}}
  onDelete={(id) => {}}
  loading={false}
/>
```

### EspecialidadModal
Modal para crear o editar especialidades.

**Props:**
```jsx
<EspecialidadModal
  isOpen={true}
  onClose={() => {}}
  onSubmit={(data) => {}}
  especialidad={null} // null para crear, objeto para editar
  loading={false}
/>
```

### EspecialidadSelect
Selector dropdown para especialidades.

**Props:**
```jsx
<EspecialidadSelect
  value={selectedEspecialidad}
  onChange={(especialidad) => {}}
  placeholder="Selecciona..."
  multiple={false}
  error={null}
  disabled={false}
/>
```

## 🔌 API Service

```jsx
import especialidadesService from './services/especialidadesService';

// Obtener todas
const result = await especialidadesService.getAll();

// Crear
const result = await especialidadesService.create({
  nombreEspecialidad: 'Fisioterapia Deportiva',
  descripcion: 'Tratamiento de lesiones deportivas...'
});

// Actualizar
const result = await especialidadesService.update(id, {
  nombreEspecialidad: 'Nuevo nombre',
  descripcion: 'Nueva descripción'
});

// Eliminar
const result = await especialidadesService.delete(id);
```

## 📊 Estructura de Datos

```javascript
// Especialidad
{
  id: 1,
  nombreEspecialidad: "Fisioterapia Deportiva",
  descripcion: "Tratamiento y prevención de lesiones deportivas..."
}

// Create Form
{
  nombreEspecialidad: "string (max 100)",
  descripcion: "string (max 500)"
}
```

## 🎯 Validaciones

- ✅ Nombre requerido (max 100 caracteres)
- ✅ Descripción requerida (max 500 caracteres)
- ✅ Confirmación antes de eliminar
- ✅ Búsqueda en tiempo real
- ✅ Validación de respuesta API

## 🌟 Características Visuales

- **Gradientes**: Azul a Cyan a Teal
- **Animaciones**: Transiciones suaves, hover effects
- **Iconos**: Lucide React (Stethoscope, Edit2, Trash2, etc)
- **Notificaciones**: Toast automático con autoclose
- **Responsive**: Mobile-first design
- **Dark mode ready**: Fácil adaptación

## 📱 Breakpoints

- `sm`: 640px
- `md`: 768px
- `lg`: 1024px
- `xl`: 1280px

## 🔄 Flujos de usuario

### Crear especialidad
1. Click en "Nueva Especialidad"
2. Modal se abre con formulario vacío
3. Llenar datos
4. Click en "Crear"
5. Validar en frontend
6. Enviar a backend
7. Actualizar lista
8. Mostrar notificación

### Editar especialidad
1. Click en botón "Editar" de tarjeta
2. Modal se abre con datos precargados
3. Modificar datos
4. Click en "Actualizar"
5. Validar en frontend
6. Enviar a backend
7. Actualizar lista
8. Mostrar notificación

### Eliminar especialidad
1. Click en botón "Eliminar"
2. Confirmar en dialog
3. Enviar solicitud a backend
4. Actualizar lista
5. Mostrar notificación

## 🐛 Manejo de Errores

Los errores se manejan en:
- Frontend: Validación de formulario
- Backend: Respuestas de error en API
- Service: Captura de excepciones
- UI: Notificaciones y mensajes de error

## 📝 Notas de Desarrollo

- El servicio re-envía errores desde backend
- Los modales previenen acciones durante carga
- La búsqueda es case-insensitive
- Las notificaciones expiran automáticamente
- Los botones tienen estados disabled durante carga

## 🚀 Próximas mejoras sugeridas

- [ ] Paginación si hay muchas especialidades
- [ ] Exportar a CSV/PDF
- [ ] Historial de cambios
- [ ] Búsqueda avanzada
- [ ] Ordenamiento personalizado
- [ ] Temas oscuro/claro
- [ ] Integración con perfiles de fisioterapeutas

## 📞 Soporte

Para reportar problemas o sugerir mejoras, contacta al equipo de desarrollo.
