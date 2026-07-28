# 📋 Sistema de Auditoría - Implementación en Frontend

## 📍 Resumen

Se ha implementado un sistema de auditoría automático en el backend que rastrea:
- **Quién** crear o modificó una entidad
- **Cuándo** se creó o modificó
- **Cambios** realizados (mediante DTOs)

En el frontend, estos datos se muestran automáticamente en componentes relevantes.

---

## 🔍 Campos de Auditoría en DTOs

### Todas las entidades principales incluyen:

```typescript
interface EntidadDto {
  // ... campos específicos ...
  
  // 📋 AUDITORÍA
  fechaCreacion: string;        // ISO 8601 - Cuándo se creó
  usuarioCreacion: string;      // Email o nombre del usuario que creó
  fechaModificacion?: string;   // ISO 8601 - Última modificación
  usuarioModificacion?: string; // Email o nombre del usuario que modificó
}
```

### Entidades que tienen auditoría:

✅ Persona (pacientes, fisioterapeutas, etc)
✅ Plan de Tratamiento
✅ Sesión
✅ Cita
✅ Tipos de Terapia
✅ Transacción de Pago

---

## 💰 Auditoría en Transacciones de Pago

En el componente `HistorialTransacciones`, se muestra:

```jsx
{transaccion.usuarioCreacion && (
  <p className="text-xs text-slate-500 mt-1">
    Registrado por: {transaccion.usuarioCreacion}
  </p>
)}
```

**Ejemplo de salida:**
```
Transacción #5
Registrado por: admin@fisiotrack.com
25 de Feb, 2026 a las 14:45
```

---

## 🛠️ Cómo Usar Datos de Auditoría en el Frontend

### 1. En Listados

```jsx
import { formatDistance } from "date-fns";
import { es } from "date-fns/locale";

export function ListaPlanes({ planes }) {
  return planes.map(plan => (
    <tr key={plan.id}>
      <td>{plan.tiposTerapia?.nombre}</td>
      <td>
        {formatDistance(new Date(plan.fechaCreacion), new Date(), {
          addSuffix: true,
          locale: es
        })}
      </td>
      <td>{plan.usuarioCreacion}</td>
    </tr>
  ));
}
```

### 2. En Detalles

```jsx
export function DetallePlan({ plan }) {
  return (
    <div className="space-y-4 border-t pt-4 text-sm text-slate-500">
      {/* ... otros detalles ... */}
      
      <div className="bg-slate-50 p-4 rounded-lg space-y-2">
        <h4 className="font-semibold text-slate-700">📋 Historial</h4>
        <div>
          <p className="text-xs text-slate-600">Creado:</p>
          <p className="font-medium">
            {new Date(plan.fechaCreacion).toLocaleString('es-ES')}
          </p>
          <p className="text-xs text-slate-600">Por: {plan.usuarioCreacion}</p>
        </div>
        
        {plan.fechaModificacion && (
          <div>
            <p className="text-xs text-slate-600">Último cambio:</p>
            <p className="font-medium">
              {new Date(plan.fechaModificacion).toLocaleString('es-ES')}
            </p>
            <p className="text-xs text-slate-600">Por: {plan.usuarioModificacion}</p>
          </div>
        )}
      </div>
    </div>
  );
}
```

### 3. En Modal de Confirmación

```jsx
export function ConfirmarDelete({ entidad, onConfirm }) {
  return (
    <div className="p-4 space-y-3 text-sm">
      <p className="font-medium">{entidad.nombre}</p>
      
      <div className="bg-orange-50 p-3 border border-orange-200 rounded-lg">
        <p className="text-orange-700">⚠️ Acción irreversible</p>
        <p className="text-xs text-orange-600 mt-1">
          Creado: {new Date(entidad.fechaCreacion).toLocaleDateString('es-ES')}
        </p>
      </div>
      
      <div className="flex gap-2">
        <button onClick={onConfirm} className="flex-1 bg-red-600 text-white font-medium py-2 rounded">
          Eliminar
        </button>
      </div>
    </div>
  );
}
```

## 📊 Auditoría en el Componente de Pagos

El componente `HistorialTransacciones` ya muestra la auditoría automáticamente:

```jsx
{transaccion.usuarioCreacion && (
  <p className="text-xs text-slate-500 mt-1">
    Registrado por: {transaccion.usuarioCreacion}
  </p>
)}
```

**Vista en el UI:**
```
💵 Efectivo
25 feb, 2026 a las 14:45
Registrado por: admin@fisiotrack.com

Referencia: REC-020226-001
Notas: Primer abono

+ $500.00
```

---

## 📈 Reportes de Auditoría

### Idea para Panel Administrativo

Crear una página de auditoría que muestre:

```jsx
export function AuditoriaPage() {
  const [filtro, setFiltro] = useState({
    usuario: "",
    entidad: "", // "Plan", "Sesion", "Cita", "Pago"
    rango: [new Date(Date.now() - 30*24*60*60*1000), new Date()],
  });

  // Mostrar tabla de cambios
  return (
    <div className="space-y-4">
      <Filtros onChange={setFiltro} />
      
      <table>
        <thead>
          <tr>
            <th>Entidad</th>
            <th>Acción</th>
            <th>Usuario</th>
            <th>Fecha</th>
            <th>Detalles</th>
          </tr>
        </thead>
        <tbody>
          {/* Filas de auditoría */}
        </tbody>
      </table>
    </div>
  );
}
```

---

## 🔐 Consideraciones de Seguridad

✅ **Trazabilidad**: Cada cambio se registra con usuario y fecha
✅ **No se pueden ocultar cambios**: La auditoría es automática
✅ **Historial completo**: Se mantiene registro de creación y modificación
✅ **Responsabilidad**: Se sabe exactamente quién hizo qué cambio

---

## 🎯 Casos de Uso

### 1. Auditar Cambios en Plan de Tratamiento

```jsx
// Ver cuándo se creó el plan y quién lo creó
const plan = await planesService.getById(1);
console.log(`Plan creado el ${plan.fechaCreacion} por ${plan.usuarioCreacion}`);

// Si fue modificado, ver cuándo y por quién
if (plan.fechaModificacion) {
  console.log(`Modificado el ${plan.fechaModificacion} por ${plan.usuarioModificacion}`);
}
```

### 2. Mostrar Historial en Detalles

```jsx
// En cualquier página de detalles
<section className="bg-slate-50 p-4 rounded-lg">
  <h3 className="font-semibold mb-3">📋 Información de Auditoría</h3>
  <div className="text-sm space-y-2">
    <div>
      <span className="text-slate-600">Creado:</span>
      <span className="font-medium ml-2">
        {new Date(registro.fechaCreacion).toLocaleString('es-ES')}
      </span>
    </div>
    <div>
      <span className="text-slate-600">Por:</span>
      <span className="font-medium ml-2">{registro.usuarioCreacion}</span>
    </div>
    {registro.fechaModificacion && (
      <>
        <div>
          <span className="text-slate-600">Modificado:</span>
          <span className="font-medium ml-2">
            {new Date(registro.fechaModificacion).toLocaleString('es-ES')}
          </span>
        </div>
        <div>
          <span className="text-slate-600">Por:</span>
          <span className="font-medium ml-2">{registro.usuarioModificacion}</span>
        </div>
      </>
    )}
  </div>
</section>
```

### 3. Registros de Pago (Auditoría Completa)

El historial de pagos ya incorpora auditoría:

```jsx
// HistorialTransacciones.jsx ya muestra:
// - Quién registró cada pago (usuarioCreacion)
// - Cuándo se registró (fechaCreacion)
// - Referencia de la transacción
// - Notas adicionales
```

---

## 📚 Integración con Componentes Existentes

### Badge de Auditoría Rápida

```jsx
export function AuditoriaBadge({ entidad }) {
  const fecha = new Date(entidad.fechaCreacion);
  const dias = Math.floor((Date.now() - fecha) / (1000 * 60 * 60 * 24));
  
  return (
    <div className="text-xs text-slate-500 flex items-center gap-1">
      <Clock className="w-3 h-3" />
      Hace {dias} días por {entidad.usuarioCreacion.split('@')[0]}
    </div>
  );
}
```

### Timeline de Cambios

```jsx
export function TimelineCambios({ entidad }) {
  const cambios = [
    {
      fecha: entidad.fechaCreacion,
      usuario: entidad.usuarioCreacion,
      accion: "Creado"
    },
    ...(entidad.fechaModificacion ? [{
      fecha: entidad.fechaModificacion,
      usuario: entidad.usuarioModificacion,
      accion: "Modificado"
    }] : [])
  ];
  
  return (
    <div className="space-y-3">
      {cambios.map((cambio, idx) => (
        <div key={idx} className="flex gap-3">
          <div className="text-sm font-medium text-slate-700">
            {cambio.accion}
          </div>
          <div className="text-sm text-slate-500">
            {new Date(cambio.fecha).toLocaleString('es-ES')}
            {" - "}
            {cambio.usuario}
          </div>
        </div>
      ))}
    </div>
  );
}
```

---

## 🚀 Próximos Pasos

1. **Integrar auditoría en páginas de detalles**:
   - Mostrar información de creación/modificación
   - Mostrar quién realizó los cambios

2. **Crear dashboard de auditoría**:
   - Filtrar por usuario
   - Filtrar por entidad
   - Filtrar por rango de fechas
   - Buscar cambios específicos

3. **Agregar reportes**:
   - Cambios por usuario
   - Cambios por tipo de entidad
   - Actividad en período específico

4. **Alertas de cambios críticos**:
   - Notificar cuando un plan se marca como pagado
   - Notificar cambios en datos del paciente
   - Historial de eliminaciones (soft delete)

---

## 💡 Best Practices

✅ Siempre mostrar auditoría en páginas de detalles
✅ Incluir auditoría en confirmaciones de eliminación
✅ Mostrar quién registró pagos (transparencia)
✅ Permitir filtrar por usuario en reportes
✅ Mantener registro histórico (nunca eliminar auditoría)
✅ Usar formatos de fecha localizados (es-ES para español)

