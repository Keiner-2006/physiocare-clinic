# 📋 Diseño del Módulo de Paciente - PhysioCare

## 🎯 Análisis de Requisitos

### Estructura Actual del Proyecto
- **Framework**: React 19 + React Router 7
- **Estilizado**: Tailwind CSS + Lucide Icons
- **Arquitectura**: Context API para autenticación
- **Autenticación**: JWT con roles (Admin=1, Fisio=2, Paciente=3)
- **Patrón**: Servicios centralizados, componentes reutilizables

### Flujo Actual de Paciente
```
LoginPage → AuthContext (rol=3) → AppLayout + Sidebar → Dashboard
```

### Limitaciones Detectadas
❌ El Sidebar muestra opciones de Admin/Fisio a pacientes  
❌ No existe dashboard personalizado para pacientes  
❌ No hay vista integrada de información personal  
❌ Falta acceso visual a mi información sin ir a historial  

---

## 🏗️ Arquitectura Propuesta - Módulo Paciente

### Estructura de Carpetas
```
src/
├── pages/
│   └── paciente/                    # 🆕 Nuevo módulo
│       ├── PacienteDashboardPage.jsx        # Dashboard personal
│       ├── MiInformacionPage.jsx            # Perfil e información
│       ├── MisCitasPage.jsx                 # Citas del paciente
│       ├── MiHistorialPage.jsx              # Historial clínico
│       ├── MisTratamientosPage.jsx          # Planes de tratamiento
│       ├── MisSesionesPage.jsx              # Sesiones completadas
│       └── MisDocumentosPage.jsx            # Documentos clínicos
├── components/
│   └── paciente/                    # 🆕 Componentes específicos
│       ├── PacienteSidebar.jsx              # Sidebar personalizado
│       ├── MedicamentosCard.jsx             # Card de medicamentos
│       ├── AlergiasAlert.jsx                # Alert de alergias
│       ├── SesionCard.jsx                   # Card de sesión
│       ├── CitaPacienteCard.jsx             # Card de cita simple
│       ├── ProgressPlan.jsx                 # Progreso del plan
│       └── DocumentoItem.jsx                # Item de documento
├── services/
│   └── pacienteServices.js          # 🆕 Servicios específicos
├── hooks/
│   └── usePaciente.js               # 🆕 Hook para datos del paciente
```

---

## 🎨 Diseño Visual (Basado en Identidad Actual)

### Paleta de Colores
- **Primario**: Indigo-600 (#4f46e5)
- **Secundario**: Indigo-50/100 (backgrounds)
- **Neutrales**: Slate para textos
- **Estados**: 
  - Completada: Emerald
  - Pendiente: Amber
  - Cancelada: Red

### Componentes Base a Reutilizar
```
StatCard → Para métricas
LoadingSpinner → Para carga
Badge → Para estados
AlertBanner → Para alertas
```

---

## 📱 Vistas del Módulo Paciente

### 1. **PacienteDashboardPage** (Dashboard)
**Objetivo**: Vista centralizada de lo más importante para el paciente

```
┌─────────────────────────────────────────────┐
│ 👋 Bienvenido, [Nombre Paciente]            │
├─────────────────────────────────────────────┤
│                                             │
│  📊 ESTADÍSTICAS RÁPIDAS                    │
│  ┌──────────────┬──────────────┐            │
│  │ 🏥 Citas     │ 📋 Planes    │            │
│  │  2 próximas  │ 1 activo     │            │
│  └──────────────┴──────────────┘            │
│                                             │
│  ⚠️ ALERTAS IMPORTANTES (Si aplica)         │
│  • Plan vence en 3 semanas                  │
│  • Próxima sesión: Mañana 10:00 AM          │
│                                             │
│  📅 PRÓXIMAS CITAS                          │
│  ┌─────────────────────────────────────┐   │
│  │ Cita: Fisioterapia General          │   │
│  │ 📆 15 Feb 2025 - 10:00 AM           │   │
│  │ 👨‍⚕️ Dr. López - Fisioterapia         │   │
│  │ 📍 Consultorio 2 - Duración: 45 min │   │
│  └─────────────────────────────────────┘   │
│                                             │
│  🎯 MIS PLANES ACTIVOS                      │
│  ┌─────────────────────────────────────┐   │
│  │ Plan: Rehabilitación Lesión Rodilla │   │
│  │ Estado: En Progreso (12/15 sesiones)│   │
│  │ Progreso: ████████░░ 80%            │   │
│  └─────────────────────────────────────┘   │
│                                             │
└─────────────────────────────────────────────┘
```

**Componentes**:
- Header personalizado
- StatCard (citas, planes, sesiones)
- AlertBanner (alertas médicas)
- CitaPacienteCard (cita próxima)
- ProgressPlan (planes activos)
- Accesos rápidos a otras secciones

---

### 2. **MiInformacionPage** (Perfil)
```
┌─────────────────────────────────────────────┐
│ 👤 MI INFORMACIÓN                           │
├─────────────────────────────────────────────┤
│                                             │
│  INFORMACIÓN PERSONAL                       │
│  ┌──────────────────────────────────────┐  │
│  │ Nombre: Juan García Rodríguez        │  │
│  │ Email: juan.garcia@email.com         │  │
│  │ Teléfono: +1 (555) 123-4567         │  │
│  │ DOB: 1990-05-15 (34 años)           │  │
│  │ Dirección: Calle Principal 123       │  │
│  └──────────────────────────────────────┘  │
│                                             │
│  INFORMACIÓN MÉDICA                         │
│  ┌──────────────────────────────────────┐  │
│  │ 🩸 Tipo de Sangre: O+                │  │
│  │ 👨 Género: Masculino                 │  │
│  │ 💍 Estado Civil: Soltero             │  │
│  └──────────────────────────────────────┘  │
│                                             │
│  ⚠️ ALERGIAS CRÍTICAS                       │
│  ┌──────────────────────────────────────┐  │
│  │ 🚨 Penicilina (ALÉRGICO)             │  │
│  │ ⚠️ Ibuprofeno (Intolerancia)         │  │
│  └──────────────────────────────────────┘  │
│                                             │
│  💊 MEDICAMENTOS ACTUALES                   │
│  ┌──────────────────────────────────────┐  │
│  │ • Paracetamol 500mg - 2x/día         │  │
│  │ • Glucosamina - 1x/día               │  │
│  └──────────────────────────────────────┘  │
│                                             │
│  👨‍👩‍👦‍👦 CONTACTO DE EMERGENCIA              │
│  ┌──────────────────────────────────────┐  │
│  │ María García (Hermana)               │  │
│  │ Teléfono: +1 (555) 987-6543         │  │
│  └──────────────────────────────────────┘  │
│                                             │
│  [ Editar Información ]                    │
│                                             │
└─────────────────────────────────────────────┘
```

**Skills Aplicados**:
- Secciones colapsables con transiciones
- Visual hierarchy clara
- Alerta destacada para alergias
- Información estructurada en cards

---

### 3. **MisCitasPage** (Citas del Paciente)
```
┌─────────────────────────────────────────────┐
│ 📅 MIS CITAS                                │
│ Filtros: [Próximas] [Completadas] [Todas]  │
├─────────────────────────────────────────────┤
│                                             │
│  PRÓXIMAS CITAS                             │
│  ┌─────────────────────────────────────┐   │
│  │ 📆 15 Feb 2025 - 10:00 AM          │   │
│  │ 🏥 Fisioterapia General             │   │
│  │ 👨‍⚕️ Dr. López                        │   │
│  │ 📍 Consultorio 2                    │   │
│  │ ⏱️ Duración: 45 minutos              │   │
│  │ Status: ✅ Confirmada               │   │
│  │ [ Detalles ] [ Cancelar ]           │   │
│  └─────────────────────────────────────┘   │
│                                             │
│  ┌─────────────────────────────────────┐   │
│  │ 📆 20 Feb 2025 - 02:00 PM          │   │
│  │ 🏥 Masaje Terapéutico               │   │
│  │ 👨‍⚕️ Dra. Chen                        │   │
│  │ 📍 Sala Masaje                      │   │
│  │ ⏱️ Duración: 60 minutos              │   │
│  │ Status: ⏳ Pendiente Confirmación    │   │
│  │ [ Detalles ] [ Cancelar ]           │   │
│  └─────────────────────────────────────┘   │
│                                             │
│  HISTORIAL DE CITAS                         │
│  ┌─────────────────────────────────────┐   │
│  │ ✅ 10 Feb 2025 - Completada         │   │
│  │ 📆 08 Feb 2025 - Completada         │   │
│  └─────────────────────────────────────┘   │
│                                             │
└─────────────────────────────────────────────┘
```

**Skills Aplicados**:
- Tabs para filtrar estados
- Timeline visual
- Acciones rápidas (detalles, cancelar)
- Lazy loading si hay muchas citas

---

### 4. **MiHistorialPage** (Historial Clínico)
```
Heredar estructura actual de HistorialPage
pero optimizado para vista del paciente propio
```

---

### 5. **MisTratamientosPage** (Planes)
```
┌─────────────────────────────────────────────┐
│ 🎯 MIS PLANES DE TRATAMIENTO                │
├─────────────────────────────────────────────┤
│                                             │
│  PLAN ACTIVO: Rehabilitación Rodilla       │
│  ┌─────────────────────────────────────┐   │
│  │ 📋 Descripción: Recuperación post-  │   │
│  │    cirugía menisco lesionado        │   │
│  │                                     │   │
│  │ 📅 Inicio: 01 Ene 2025              │   │
│  │ ⏳ Duración: 8 semanas               │   │
│  │ 👨‍⚕️ Fisioterapeuta: Dr. López        │   │
│  │                                     │   │
│  │ 📊 PROGRESO                         │   │
│  │ Sesiones: 12/15 completadas         │   │
│  │ Progreso: ████████░░ 80%            │   │
│  │                                     │   │
│  │ 🎯 OBJETIVOS                        │   │
│  │ ✅ Rango de movimiento 0-90°        │   │
│  │ ✅ Caminar sin ayuda                │   │
│  │ 🔲 Subir escaleras sin dolor        │   │
│  │                                     │   │
│  │ 💊 RESTRICCIONES                    │   │
│  │ • Limite actividades de alto impacto│   │
│  │ • Evite correr por 2 semanas más    │   │
│  │ • Aplicar hielo después de ejercicio│   │
│  │                                     │   │
│  │ [ Ver Detalles Completos ]          │   │
│  └─────────────────────────────────────┘   │
│                                             │
│  PLANES COMPLETADOS                         │
│  ┌─────────────────────────────────────┐   │
│  │ ✅ Fortalecimiento Hombro (Dic 2024)│   │
│  │ ✅ Recuperación Lumbar (Oct 2024)   │   │
│  └─────────────────────────────────────┘   │
│                                             │
└─────────────────────────────────────────────┘
```

---

### 6. **MisSesionesPage** (Sesiones)
```
Vista tipo timeline o table de sesiones
completadas con evolución
```

---

## 🔧 Skills y Mejores Prácticas a Implementar

### 1. **Architecture Patterns**
- ✅ Custom Hook (`usePaciente`) para lógica centralizada
- ✅ Compound Components (Cards con composición)
- ✅ Fetch patterns con caching
- ✅ Error boundaries para manejo de errores

### 2. **Performance**
- ✅ Code splitting por ruta (lazy loading)
- ✅ Memoización con React.memo en cards
- ✅ Image optimization con lazy loading
- ✅ Virtualization si hay listas largas

### 3. **UX/UI**
- ✅ Skeleton loading en lugar de spinners
- ✅ Micro-interactions (hover effects, transitions)
- ✅ Progressive disclosure (expandible sections)
- ✅ Empty states informativos
- ✅ Breadcrumbs para navegación clara

### 4. **Accesibilidad**
- ✅ ARIA labels en buttons
- ✅ Focus management
- ✅ Keyboard navigation
- ✅ Color contrast compliance

### 5. **Seguridad**
- ✅ Validación de usuario en cada ruta
- ✅ No mostrar datos de otros pacientes
- ✅ XSS prevention con sanitización

### 6. **SEO & Mobile**
- ✅ Responsive design (mobile-first)
- ✅ Meta tags
- ✅ Touch-friendly buttons (min 44x44px)

---

## 📊 Estructura de Datos Esperada

```javascript
// Paciente Completo
{
  id: 123,
  tipoDocumento: "CC",
  numeroDocumento: "1234567890",
  primerNombre: "Juan",
  segundoNombre: "Carlos",
  primerApellido: "García",
  segundoApellido: "Rodríguez",
  email: "juan@email.com",
  telefono: "+1 (555) 123-4567",
  fechaNacimiento: "1990-05-15",
  genero: "M",
  tipoDeSangre: "O+",
  estadoCivil: "Soltero",
  direccion: "Calle Principal 123",
  contactoEmergencia: "María García, +1 (555) 987-6543",
  
  // Relaciones
  alergias: [
    { id: 1, nombre: "Penicilina", nivel: "CRÍTICA" },
    { id: 2, nombre: "Ibuprofeno", nivel: "LEVE" }
  ],
  medicamentos: [
    { id: 1, nombre: "Paracetamol", dosis: "500mg", frecuencia: "2x/día" }
  ],
  citas: [...],
  planes: [...],
  sesiones: [...],
  documentos: [...]
}
```

---

## 🔄 Flujo de Autenticación Actualizado

```
┌──────────────┐
│  LoginPage   │ Paciente entra email+contraseña
└──────┬───────┘
       │
       ▼
┌──────────────────────┐
│  AuthContext.login   │ Almacena: token, rolId(3), personaId
└──────┬───────────────┘
       │
       ▼
┌──────────────────────────────────────┐
│  RoleGuard (roles=[3])               │ Solo pacientes
└──────┬───────────────────────────────┘
       │
       ▼
┌──────────────────────────────────────┐
│  PacienteAppLayout                   │ Layout personalizado
│  ├─ PacienteSidebar                  │ Menú simplificado
│  ├─ Header                           │ Barra superior
│  └─ Outlet                           │
└──────┬───────────────────────────────┘
       │
       ▼
┌──────────────────────────────────────┐
│  Una de estas páginas:               │
│  ├─ PacienteDashboardPage            │
│  ├─ MiInformacionPage                │
│  ├─ MisCitasPage                     │
│  ├─ MiHistorialPage                  │
│  ├─ MisTratamientosPage              │
│  └─ MisSesionesPage                  │
└──────────────────────────────────────┘
```

---

## 🔌 Endpoints API a Consumir

```javascript
// Del paciente logueado (personaId del token)
GET    /api/pacientes/{personaId}
GET    /api/pacientes/{personaId}/citas
GET    /api/pacientes/{personaId}/planes
GET    /api/pacientes/{personaId}/documentos
GET    /api/sesiones/plan/{planId}
GET    /api/historial-estatico-paciente/{personaId}

// Actualización (si es aplicable)
PUT    /api/pacientes/{personaId}
```

---

## 📋 Componentes a Crear

### Componentes Base
```
1. PacienteSidebar.jsx         - Menú personalizado (menos opciones)
2. CitaPacienteCard.jsx     - Card simple para cita del paciente
3. SesionCard.jsx          - Card para sesión completada
4. ProgressPlan.jsx        - Barra de progreso del plan
5. AlergiasAlert.jsx       - Alert destacado para alergias
6. MedicamentosCard.jsx    - Card para medicamentos
7. DocumentoItem.jsx       - Item para documento
8. EmptyState.jsx          - Estado vacío personalizado
```

### Pages
```
1. pages/paciente/PacienteDashboardPage.jsx
2. pages/paciente/MiInformacionPage.jsx
3. pages/paciente/MisCitasPage.jsx
4. pages/paciente/MiHistorialPage.jsx
5. pages/paciente/MisTratamientosPage.jsx
6. pages/paciente/MisSesionesPage.jsx
7. pages/paciente/MisDocumentosPage.jsx
```

### Services & Hooks
```
1. services/pacienteServices.js - Servicios específicos para paciente
2. hooks/usePaciente.js - Hook para obtener datos del paciente
3. layouts/PacienteAppLayout.jsx - Layout personalizado para paciente
```

---

## ✅ Checklist de Implementación

### Fase 1: Layout & Navigation
- [ ] Crear PacienteSidebar simplificado
- [ ] Crear PacienteAppLayout
- [ ] Actualizar rutas en App.jsx para pacientes

### Fase 2: Dashboard
- [ ] PacienteDashboardPage con estadísticas
- [ ] Componentes: CitaPacienteCard, ProgressPlan, AlergiasAlert

### Fase 3: Información Personal
- [ ] MiInformacionPage
- [ ] Componente MedicamentosCard
- [ ] Componente AlergiasAlert mejorado

### Fase 4: Citas y Planes
- [ ] MisCitasPage
- [ ] MisTratamientosPage
- [ ] Componente ProgressPlan avanzado

### Fase 5: Historial y Sesiones
- [ ] MiHistorialPage
- [ ] MisSesionesPage
- [ ] Componente SesionCard

### Fase 6: Optimización
- [ ] Error boundaries
- [ ] Skeleton loading
- [ ] UX improvements
- [ ] Mobile responsiveness testing

---

## 🎨 Guía de Colores por Rol

**Para Pacientes** (rol=3):
- Primario: Indigo-600 (igual al actual)
- Acento: Teal o Cyan para destacar información médica
- Estados: Mantener Emerald/Amber/Red

