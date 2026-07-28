# 💳 Guía de Implementación: Sistema de Pagos en Frontend

## 📋 Resumen

Se ha implementado un sistema completo de pagos en el frontend que se integra con el backend. Incluye:

✅ Servicio para consumir endpoints de pagos
✅ Modal para registrar pagos
✅ Componente para mostrar estado de pagos
✅ Componente para historial de transacciones
✅ Badge visual para estados de pago
✅ Validaciones completas

---

## 🔧 Servicio: `pagosService`

Ubicación: `src/services/pagosService.js`

### Métodos Disponibles:

```javascript
import { pagosService } from "@/services/pagosService";

// Registrar un pago
const pago = await pagosService.registrarPago({
  planTratamientoId: 1,
  monto: 150.00,
  metodoPago: "Efectivo",            // "Efectivo" | "Transferencia" | "Tarjeta"
  referencia: "TRF123456789",        // Opcional (requerido para transferencia/tarjeta)
  notas: "Primer abono"              // Opcional
});

// Obtener historial de pagos de un plan
const pagos = await pagosService.getHistorialPlan(1);

// Obtener todos los pagos de un paciente
const pagosPaciente = await pagosService.getPagosPaciente(1);
```

---

## 🎨 Componentes Disponibles

### 1. **`RegistrarPagoModal`** - Modal para Registrar Pagos

Ubicación: `src/components/pagos/RegistrarPagoModal.jsx`

#### Props:
```jsx
<RegistrarPagoModal
  isOpen={boolean}              // Si el modal está abierto
  onClose={function}           // Callback al cerrar
  planId={number}              // ID del plan (requerido)
  saldoPendiente={number}      // Monto pendiente
  onPagoRegistrado={function}  // Callback al registrar pago exitosamente
/>
```

#### Uso Completo:

```jsx
import { useState } from "react";
import RegistrarPagoModal from "@/components/pagos/RegistrarPagoModal";

export default function MiComponente() {
  const [showModalPago, setShowModalPago] = useState(false);
  const plan = { id: 1, saldoPendiente: 500 };

  const handlePagoRegistrado = (transaccion) => {
    console.log("Pago registrado:", transaccion);
    // Aquí puedes recargar el estado del plan, actualizar lista, etc.
  };

  return (
    <>
      <button onClick={() => setShowModalPago(true)}>
        Registrar Pago
      </button>

      <RegistrarPagoModal
        isOpen={showModalPago}
        onClose={() => setShowModalPago(false)}
        planId={plan.id}
        saldoPendiente={plan.saldoPendiente}
        onPagoRegistrado={handlePagoRegistrado}
      />
    </>
  );
}
```

#### Características:
- ✅ Validación automática de monto
- ✅ Requiere referencia para transferencia/tarjeta
- ✅ Valida que el monto no exceda saldo pendiente
- ✅ Manejo de errores amigable
- ✅ Mensaje de éxito después de registrar

---

### 2. **`EstadoPagosCard`** - Tarjeta de Estado de Pagos

Ubicación: `src/components/pagos/EstadoPagosCard.jsx`

#### Props:
```jsx
<EstadoPagosCard
  plan={object}                  // Objeto del plan con financieros
  onPagoRegistrado={function}   // Callback al registrar pago
/>
```

#### Estructura esperada del plan:
```typescript
{
  id: 1,
  valorTotal: 1500,              // Costo total
  saldoPendiente: 500,           // Pendiente
  estadoPago: "Parcial",         // "Pendiente" | "Parcial" | "Pagado"
  tiposTerapia: {
    nombre: "Terapia Física",
    costoBase: 250
  }
}
```

#### Uso:

```jsx
import EstadoPagosCard from "@/components/pagos/EstadoPagosCard";

export default function DetallesPlan() {
  const plan = {
    id: 1,
    valorTotal: 1500,
    saldoPendiente: 500,
    estadoPago: "Parcial",
    tiposTerapia: { nombre: "Terapia Física", costoBase: 250 }
  };

  return (
    <EstadoPagosCard
      plan={plan}
      onPagoRegistrado={(pago) => {
        console.log("Pago registrado:", pago);
        // Recargar estado del plan
      }}
    />
  );
}
```

#### Muestra:
- Monto total
- Monto pagado
- Saldo pendiente
- Barra de progreso
- Estado actual
- Botón para registrar pago (si no está pagado)

---

### 3. **`HistorialTransacciones`** - Historial de Pagos

Ubicación: `src/components/pagos/HistorialTransacciones.jsx`

#### Props:
```jsx
<HistorialTransacciones
  planId={number}        // ID del plan (requerido)
  compact={boolean}      // Si true, muestra últimas 5 transacciones
/>
```

#### Uso Compacto (en lista):

```jsx
<HistorialTransacciones planId={1} compact={true} />
```

#### Uso Completo:

```jsx
<HistorialTransacciones planId={1} compact={false} />
```

#### Características:
- ✅ Carga automática de transacciones
- ✅ Agrupa por mes
- ✅ Muestra método de pago
- ✅ Muestra referencia y notas
- ✅ Muestra quién registró el pago (auditoría)
- ✅ Modo compacto para listas
- ✅ Manejo de errores

---

### 4. **`EstadoPagoBadge`** - Badge de Estado

Ubicación: `src/components/pagos/EstadoPagoBadge.jsx`

#### Props:
```jsx
<EstadoPagoBadge
  estadoPago={"Pagado"}       // "Pendiente" | "Parcial" | "Pagado"
  saldoPendiente={500}        // Monto pendiente (para tooltip)
  compact={false}             // Versión compacta
/>
```

#### Uso en Listas:

```jsx
<EstadoPagoBadge
  estadoPago={plan.estadoPago}
  saldoPendiente={plan.saldoPendiente}
  compact={true}
/>
```

#### Uso en Detalles:

```jsx
<EstadoPagoBadge
  estadoPago={plan.estadoPago}
  saldoPendiente={plan.saldoPendiente}
  compact={false}
/>
```

---

## 📊 Ejemplo Completo: Página de Detalles de Plan

```jsx
import { useState, useEffect } from "react";
import { planesService } from "@/services/planesService";
import EstadoPagosCard from "@/components/pagos/EstadoPagosCard";
import HistorialTransacciones from "@/components/pagos/HistorialTransacciones";
import EstadoPagoBadge from "@/components/pagos/EstadoPagoBadge";

export default function DetallesPlanPage({ planId }) {
  const [plan, setPlan] = useState(null);
  const [loading, setLoading] = useState(true);

  useEffect(() => {
    const cargarPlan = async () => {
      try {
        const datos = await planesService.getById(planId);
        setPlan(datos);
      } catch (error) {
        console.error("Error:", error);
      } finally {
        setLoading(false);
      }
    };

    cargarPlan();
  }, [planId]);

  const handlePagoRegistrado = async () => {
    // Recargar plan para actualizar estado
    try {
      const datos = await planesService.getById(planId);
      setPlan(datos);
    } catch (error) {
      console.error("Error recargando plan:", error);
    }
  };

  if (loading) return <div>Cargando...</div>;
  if (!plan) return <div>Plan no encontrado</div>;

  return (
    <div className="space-y-6 max-w-4xl mx-auto">
      {/* Header */}
      <div className="flex items-center justify-between">
        <h1 className="text-3xl font-bold">{plan.tiposTerapia?.nombre}</h1>
        <EstadoPagoBadge
          estadoPago={plan.estadoPago}
          saldoPendiente={plan.saldoPendiente}
        />
      </div>

      {/* Grid: Estado de Pagos + Información */}
      <div className="grid grid-cols-1 lg:grid-cols-3 gap-6">
        {/* Estado de Pagos */}
        <div className="lg:col-span-1">
          <EstadoPagosCard
            plan={plan}
            onPagoRegistrado={handlePagoRegistrado}
          />
        </div>

        {/* Información del Plan */}
        <div className="lg:col-span-2 bg-white rounded-lg border border-slate-200 p-6 space-y-4">
          <div>
            <p className="text-sm text-slate-600">Sesiones Programadas</p>
            <p className="text-2xl font-bold">{plan.sesionesProgramadas}</p>
          </div>
          <div>
            <p className="text-sm text-slate-600">Frecuencia Semanal</p>
            <p className="text-2xl font-bold">{plan.frecuenciaSemanal}x/semana</p>
          </div>
          <div>
            <p className="text-sm text-slate-600">Período</p>
            <p className="text-sm font-medium">
              {new Date(plan.fechaInicio).toLocaleDateString()} -
              {new Date(plan.fechaFin).toLocaleDateString()}
            </p>
          </div>
        </div>
      </div>

      {/* Historial de Transacciones */}
      <div className="bg-white rounded-lg border border-slate-200 p-6">
        <h2 className="text-xl font-bold mb-4">Historial de Pagos</h2>
        <HistorialTransacciones planId={plan.id} compact={false} />
      </div>
    </div>
  );
}
```

---

## 📱 Ejemplo: Integración en Lista de Planes

```jsx
import { useState, useEffect } from "react";
import { planesService } from "@/services/planesService";
import EstadoPagoBadge from "@/components/pagos/EstadoPagoBadge";
import HistorialTransacciones from "@/components/pagos/HistorialTransacciones";
import EstadoPagosCard from "@/components/pagos/EstadoPagosCard";

export default function ListaPlanesPage() {
  const [planes, setPlanes] = useState([]);
  const [planExpandido, setPlanExpandido] = useState(null);

  useEffect(() => {
    cargarPlanes();
  }, []);

  const cargarPlanes = async () => {
    try {
      const datos = await planesService.getAll();
      setPlanes(datos);
    } catch (error) {
      console.error("Error:", error);
    }
  };

  const handlePagoRegistrado = () => {
    cargarPlanes();
  };

  return (
    <div className="space-y-4">
      {planes.map((plan) => (
        <div key={plan.id} className="bg-white rounded-lg border border-slate-200 p-6 space-y-4">
          {/* Row Principal */}
          <div className="flex items-center justify-between">
            <div>
              <h3 className="text-lg font-bold">{plan.tiposTerapia?.nombre}</h3>
              <p className="text-sm text-slate-500">
                {plan.sesionesProgramadas} sesiones
              </p>
            </div>
            <EstadoPagoBadge
              estadoPago={plan.estadoPago}
              saldoPendiente={plan.saldoPendiente}
              compact={true}
            />
          </div>

          {/* Expandible */}
          {planExpandido === plan.id && (
            <div className="border-t border-slate-200 pt-4 space-y-4">
              {/* Estado Financiero */}
              <EstadoPagosCard
                plan={plan}
                onPagoRegistrado={handlePagoRegistrado}
              />

              {/* Historial - Compacto */}
              <div>
                <h4 className="font-semibold mb-2">Últimas Transacciones</h4>
                <HistorialTransacciones planId={plan.id} compact={true} />
              </div>
            </div>
          )}

          {/* Botón Expandir */}
          <button
            onClick={() =>
              setPlanExpandido(
                planExpandido === plan.id ? null : plan.id
              )
            }
            className="text-blue-600 font-medium text-sm hover:text-blue-700"
          >
            {planExpandido === plan.id ? "Ocultar" : "Ver detalles"}
          </button>
        </div>
      ))}
    </div>
  );
}
```

---

## 🔐 Estados y Transiciones

### Estados de Pago

```
PENDIENTE
  ↓ (Primer pago)
PARCIAL
  ↓ (Pago final)
PAGADO
```

- **Pendiente**: Sin pagos registrados
- **Parcial**: Al menos un pago registrado, pero aún hay saldo
- **Pagado**: Saldo completamente cubierto (saldoPendiente = 0)

---

## ✨ Características Implementadas

### Validaciones
- ✅ Monto no puede ser menor o igual a 0
- ✅ Monto no puede exceder saldo pendiente
- ✅ Referencia requerida para transferencia/tarjeta
- ✅ Campos requeridos validados

### Auditoría
- ✅ Cada transacción registra `fechaCreacion`
- ✅ Cada transacción registra `usuarioCreacion`
- ✅ Se muestra quién registró el pago

### UX
- ✅ Cálculo automático de porcentaje pagado
- ✅ Barra de progreso visual
- ✅ Validaciones amigables con mensajes claros
- ✅ Estado de carga en modal
- ✅ Mensaje de éxito después de registrar
- ✅ Tooltip con monto pendiente en badge

---

## 📋 DTOs Esperados del Backend

### Plan (con información financiera)
```typescript
interface PlanTratamientoDto {
  id: number;
  valorTotal: number;           // Monto total
  saldoPendiente: number;       // Pendiente
  estadoPago: string;           // "Pendiente" | "Parcial" | "Pagado"
  tiposTerapia: {
    nombre: string;
    costoBase: number;
  };
  // ... otros campos
  fechaCreacion: string;
  usuarioCreacion: string;
}
```

### Transacción
```typescript
interface TransaccionPagoDto {
  id: number;
  planTratamientoId: number;
  monto: number;
  metodoPago: string;           // "Efectivo" | "Transferencia" | "Tarjeta"
  referencia?: string;
  notas?: string;
  fechaCreacion: string;
  usuarioCreacion: string;
  planTratamiento?: {
    saldoPendiente: number;
    estadoPago: string;
  };
}
```

---

## 🚀 Próximos Pasos

1. **Integrar en páginas existentes**:
   - Buscar página de detalles de plan
   - Buscar lista de planes
   - Agregar componentes de pagos

2. **Agregar en páginas de paciente**:
   - Vista de "Mis Planes" con estado de pagos
   - Poder registrar pagos

3. **Panel administrativo**:
   - Vista de todos los planes con filtro por estado de pago
   - Reportes de ingresos
   - Historial financiero

---

## 📞 Ejemplos de Integración Rápida

### En un componente existente:

```jsx
import EstadoPagoBadge from "@/components/pagos/EstadoPagoBadge";

// En tu JSX existente:
<EstadoPagoBadge
  estadoPago={plan.estadoPago}
  saldoPendiente={plan.saldoPendiente}
  compact={true}
/>
```

### Agregar histórico a una tabla:

```jsx
import HistorialTransacciones from "@/components/pagos/HistorialTransacciones";

// En una fila expandible:
{expandido && (
  <HistorialTransacciones planId={plan.id} compact={true} />
)}
```

### Agregar modal de pago a un botón:

```jsx
import RegistrarPagoModal from "@/components/pagos/RegistrarPagoModal";

const [showPago, setShowPago] = useState(false);

<button onClick={() => setShowPago(true)}>Registrar Pago</button>

<RegistrarPagoModal
  isOpen={showPago}
  onClose={() => setShowPago(false)}
  planId={plan.id}
  saldoPendiente={plan.saldoPendiente}
  onPagoRegistrado={() => {
    setShowPago(false);
    // Recargar datos
  }}
/>
```

