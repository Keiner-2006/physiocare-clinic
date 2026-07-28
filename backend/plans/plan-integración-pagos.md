# Plan de Implementación: Sistema de Pagos y Auditoría

Este plan detalla la integración de funcionalidades financieras y de auditoría en el sistema FisioTrack. La propuesta se centra en asignar un costo base a las terapias, gestionar el estado de pago de los planes de tratamiento y habilitar el rastreo de cambios en la base de datos.

## 1. Cambios en el Modelo de Datos (Dominio)

### Entidad: `TiposTerapia`
Se agregará un costo base para cada tipo de tratamiento.
- `decimal CostoBase` (Ej: 50.00)

### Entidades Auditables (Capa Base)
Se creará una clase `BaseEntity` para habilitar la auditoría automática.
- `DateTime FechaCreacion`
- `string? UsuarioCreacion`
- `DateTime? FechaModificacion`
- `string? UsuarioModificacion`

### Entidad: `PlanTratamiento`
Se actualizará para reflejar la situación financiera del paciente respecto al tratamiento.
- `decimal ValorTotal` (Cálculo sugerido: `SesionesProgramadas * TiposTerapia.CostoBase`)
- `decimal SaldoPendiente`
- `EstadoPago (Enum)`: 
  - `Pendiente` (0% pagado)
  - `Parcial` (Pagado entre 1% y 99%)
  - `Pagado` (100% pagado)

### Nueva Entidad: `TransaccionPago`
Para registrar cada abono realizado por el paciente.
- `int Id`
- `int PlanTratamientoId`
- `decimal Monto`
- `DateTime FechaPago`
- `MetodoPago (Enum)`: `Efectivo`, `Transferencia`, `Tarjeta`
- `string? Nota`

---

## 2. Lógica de Negocio (Casos de Uso)

### Cálculo Automático
Al crear un `PlanTratamiento`, el sistema debe:
1.  Consultar el `CostoBase` de la terapia seleccionada.
2.  Calcular el `ValorTotal` multiplicando el costo por el número de sesiones programadas.
3.  Establecer el `SaldoPendiente` igual al `ValorTotal`.

### Flujo de Pagos
- **Pago Inicial (50%)**: Al registrar el primer abono, el estado cambia a `Parcial` y se descuenta el monto del `SaldoPendiente`.
- **Pago Final**: Al completar el saldo, el estado cambia a `Pagado`.
- **Pago Total (100%)**: Si se abona el total desde el principio, el estado pasa directamente a `Pagado`.

---

## 3. Implementación de Auditoría (Infraestructura)

Se sugiere utilizar un interceptor de Entity Framework (`SaveChangesInterceptor`) para que:
- Siempre que se haga un `AddAsync`, se llene `FechaCreacion` y `UsuarioCreacion`.
- Siempre que se haga un `Update`, se llene `FechaModificacion` y `UsuarioModificacion`.

---

## 4. Endpoints de API Sugeridos

- `POST /api/pagos`: Registrar un nuevo abono.
- `GET /api/pagos/plan/{id}`: Ver historial de pagos de un tratamiento.
- `GET /api/reportes/ingresos`: Resumen de pagos recibidos por rango de fechas.

---

## 5. Pasos de Ejecución (Checklist)

1.  [ ] Crear clase base `AuditableEntity`.
2.  [ ] Modificar `TiposTerapia`, `PlanTratamiento` y `Sesion` para heredar de la base.
3.  [ ] Agregar campos financieros a `TiposTerapia` y `PlanTratamiento`.
4.  [ ] Crear la entidad `TransaccionPago`.
5.  [ ] Actualizar `MappingProfile` y DTOs correspondientes.
6.  [ ] Generar y aplicar Migración a la base de datos.
7.  [ ] Implementar lógica de cálculo en `CreatePlanTratamientoUseCase`.
8.  [ ] Desarrollar controlador para gestión de Pagos.
