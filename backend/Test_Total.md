# Plan de Testing - FisioTrackWeb

## Resumen Ejecutivo

Este documento presenta el plan de trabajo para implementar tests unitarios para todos los controladores de la API FisioTrackWeb. El problema principal es que **Moq no puede mockear clases concretas de UseCases**, por lo que es necesario crear interfaces antes de poder testear los controladores.

---

## Estado Actual

### Tests Existentes: ✅ 243 Tests Pasando
- Tests de DTOs
- Tests de UseCases  
- Tests de Controladores (solo algunos)

### Problema Técnico Principal
Moq solo puede mockear **interfaces** o **clases virtuales**, no clases concretas. Los controladores de FisioTrackWeb utilizan clases concretas de UseCases en su mayoria, lo que impide el testing unitario tradicional.

---

## Analisis de Controladores

### Controladores CON Interfaz (Ya Testeables o con Base)

| # | Controlador | Interfaz UseCase | Estado Tests |
|---|-------------|------------------|--------------|
| 1 | AlergiasController | IAlergiasUseCases | ✅ Tests existen |
| 2 | CatalogosController | ICatalogosUseCases | ✅ Tests existen |
| 3 | CitasController | ICitasUseCases | ✅ Tests existen |
| 4 | EspecialidadesController | IEspecialidadesUseCases | ✅ Tests existen |
| 5 | FisioterapeutasController | IFisioterapeutasUseCases | ✅ Tests existen |
| 6 | PacientesController | IPacientesUseCases | ✅ Tests existen |
| 7 | UsuariosController | IUsuariosUseCases | ✅ Tests existen |

### Controladores SIN Interfaz (No Testeables con Moq)

| # | Controlador | UseCases Concretos Usados | Prioridad |
|---|-------------|---------------------------|-----------|
| 1 | DiagnosticoController | CreateDiagnosticoUseCase, ConfirmarDiagnosticoUseCase, GetDiagnosticosByPacienteUseCase, GetUltimoDiagnosticoUseCase | ALTA |
| 2 | DisponibilidadController | GetAllHorariosDisponibilidadUseCase, GetHorarioDisponibilidadUseCase, CreateHorarioUseCase, UpdateHorarioUseCase | MEDIA |
| 3 | DocumentosController | GetDocumentosByPacienteUseCase, CreateDocumentoUseCase | MEDIA |
| 4 | ListaEsperaDiagnosticoController | GetAllListaEsperaDiagnosticoUseCase, GetListaEsperaByIdUseCase, GetListaEsperaByEstadoUseCase, CreateListaEsperaDiagnosticoUseCase, AsignarFisioterapeutaListaEsperaUseCase, DeleteListaEsperaDiagnosticoUseCase | ALTA |
| 5 | PagosController | RegistrarPagoUseCase | ALTA |
| 6 | PlanesTratamientoController | CreatePlanTratamientoUseCase, UpdatePlanTratamientoUseCase, GetPlanesByPacienteUseCase, GetPlanesParaReevaluacionUseCase, GetPlanesByFisioterapeutaUseCase | ALTA |
| 7 | RecepcionistasController | CreateRecepcionistaUseCase, UpdateRecepcionistaUseCase, GetAllRecepcionistasUseCase | ALTA |
| 8 | RecursosController | GetAllRecursosUseCase, CreateRecursoTerapiaUseCase, UpdateRecursoTerapiaUseCase | ALTA |
| 9 | SalasController | Usa DbContext directamente (CASO ESPECIAL) | BAJA |
| 10 | SesionesController | CreateSesionUseCase, GetSesionesByPlanUseCase, UpdateSesionUseCase, FinalizarSesionUseCase | ALTA |
| 11 | TiposTerapiaController | GetAllTiposTerapiaUseCase, CreateTipoTerapiaUseCase, UpdateTipoTerapiaUseCase | MEDIA |
| 12 | TiposCitaController | GetAllTiposCitaUseCase, GetTipoCitaByIdUseCase, CreateTipoCitaUseCase, UpdateTipoCitaUseCase, DeleteTipoCitaUseCase | MEDIA |

---

## Plan de Implementacion

### Fase 1: Crear Interfaces para UseCases (Ordenado por Prioridad)

#### Prioridad ALTA (12 interfaces)

**1. DiagnosticoUseCases (4 interfaces)**
- ICreateDiagnosticoUseCase
- IConfirmarDiagnosticoUseCase
- IGetDiagnosticosByPacienteUseCase
- IGetUltimoDiagnosticoUseCase

**2. ListaEsperaDiagnosticoUseCases (6 interfaces)**
- IGetAllListaEsperaDiagnosticoUseCase
- IGetListaEsperaByIdUseCase
- IGetListaEsperaByEstadoUseCase
- ICreateListaEsperaDiagnosticoUseCase
- IAsignarFisioterapeutaListaEsperaUseCase
- IDeleteListaEsperaDiagnosticoUseCase

**3. Pagos (1 interfaz)**
- IRegistrarPagoUseCase

**4. PlanesTratamientoUseCases (5 interfaces)**
- ICreatePlanTratamientoUseCase
- IUpdatePlanTratamientoUseCase
- IGetPlanesByPacienteUseCase
- IGetPlanesParaReevaluacionUseCase
- IGetPlanesByFisioterapeutaUseCase

**5. Recepcionistas (3 interfaces)**
- ICreateRecepcionistaUseCase
- IUpdateRecepcionistaUseCase
- IGetAllRecepcionistasUseCase

**6. Recursos (3 interfaces)**
- IGetAllRecursosUseCase
- ICreateRecursoTerapiaUseCase
- IUpdateRecursoTerapiaUseCase

**7. Sesiones (4 interfaces)**
- ICreateSesionUseCase
- IGetSesionesByPlanUseCase
- IUpdateSesionUseCase
- IFinalizarSesionUseCase

#### Prioridad MEDIA (6 interfaces)

**8. Disponibilidad (4 interfaces)**
- IGetAllHorariosDisponibilidadUseCase
- IGetHorarioDisponibilidadUseCase
- ICreateHorarioUseCase
- IUpdateHorarioUseCase

**9. Documentos (2 interfaces)**
- IGetDocumentosByPacienteUseCase
- ICreateDocumentoUseCase

**10. TiposTerapia (3 interfaces)**
- IGetAllTiposTerapiaUseCase
- ICreateTipoTerapiaUseCase
- IUpdateTipoTerapiaUseCase

**11. TiposCita (5 interfaces)**
- IGetAllTiposCitaUseCase
- IGetTipoCitaByIdUseCase
- ICreateTipoCitaUseCase
- IUpdateTipoCitaUseCase
- IDeleteTipoCitaUseCase

#### Prioridad BAJA (CASO ESPECIAL)

**12. SalasController**
- Este controlador usa FisioTrackDbContext directamente
- Requiere refactorización para usar Repository Pattern
- O usar integración tests con base de datos en memoria

---

### Fase 2: Actualizar Controladores

Por cada interfaz creada, actualizar el controlador correspondiente:

```
// Antes (clase concreta)
public class DiagnosticoController : ControllerBase
{
    private readonly CreateDiagnosticoUseCase _createDiagnosticoUseCase;
}

// Despues (interfaz)
public class DiagnosticoController : ControllerBase
{
    private readonly ICreateDiagnosticoUseCase _createDiagnosticoUseCase;
}
```

---

### Fase 3: Actualizar Inyeccion de Dependencias

En `Program.cs` o `DependencyInjection.cs`, cambiar el registro de servicios:

```csharp
// Antes
services.AddScoped<CreateDiagnosticoUseCase>();

// Despues
services.AddScoped<ICreateDiagnosticoUseCase, CreateDiagnosticoUseCase>();
```

---

### Fase 4: Crear Tests de Controladores

Una vez tener las interfaces, crear archivos de tests en:
```
FisioTrackWeb.Test/UnitTests/Controllers/
```

Estructura sugerida:
```
Controllers/
├── DiagnosticoControllerTests.cs
├── DisponibilidadControllerTests.cs
├── DocumentosControllerTests.cs
├── ListaEsperaDiagnosticoControllerTests.cs
├── PagosControllerTests.cs
├── PlanesTratamientoControllerTests.cs
├── RecepcionistasControllerTests.cs
├── RecursosControllerTests.cs
├── SesionesControllerTests.cs
├── TiposTerapiaControllerTests.cs
└── TiposCitaControllerTests.cs
```

---

## Orden Recomendado de Implementacion

### Sprint 1: Alta Prioridad (60% del esfuerzo)
1. Crear interfaces para DiagnosticoUseCases
2. Actualizar DiagnosticoController
3. Crear tests DiagnosticoController

4. Crear interfaces para ListaEsperaDiagnosticoUseCases
5. Actualizar ListaEsperaDiagnosticoController
6. Crear tests ListaEsperaDiagnosticoController

7. Crear interfaces para Pagos
8. Actualizar PagosController
9. Crear tests PagosController

10. Crear interfaces para PlanesTratamientoUseCases
11. Actualizar PlanesTratamientoController
12. Crear tests PlanesTratamientoController

### Sprint 2: Media Prioridad (30% del esfuerzo)
13. Crear interfaces para Recepcionistas
14. Crear interfaces para Recursos
15. Crear interfaces para Sesiones
16. Crear interfaces para Disponibilidad
17. Crear interfaces para Documentos
18. Crear interfaces para TiposTerapia
19. Crear interfaces para TiposCita

### Sprint 3: Baja Prioridad (10% del esfuerzo)
20. Refactorizar SalasController (usar repository pattern)
21. Crear tests SalasController (o usar integración tests)

---

## Resumen de Interfaces a Crear

| Modulo | Interfaces |
|--------|------------|
| Diagnostico | 4 |
| ListaEsperaDiagnostico | 6 |
| Pagos | 1 |
| PlanesTratamiento | 5 |
| Recepcionistas | 3 |
| Recursos | 3 |
| Sesiones | 4 |
| Disponibilidad | 4 |
| Documentos | 2 |
| TiposTerapia | 3 |
| TiposCita | 5 |
| **TOTAL** | **40** |

---

## Beneficios de Este Enfoque

1. **Testabilidad**: Todos los controladores serán unitariamente testables
2. **Mantenibilidad**: Las interfaces permiten cambiar implementaciones facilmente
3. **Flexibilidad**: Facilita el testing de integración en el futuro
4. **Calidad**: Mayor cobertura de código y detección de errores

---

## Notas Adicionales

- Los tests de UseCases ya existentes siguen siendo valiosos
- Los tests de DTOs no requieren cambios
- La refactorización es progresiva: se puede hacer por módulos
- Verificar siempre la compilación después de cada cambio
- Ejecutar `dotnet build` antes de `dotnet test`

---

*Documento generado: 2026-03-10*
*Proyecto: FisioTrackWeb*
*Framework: xUnit + Moq*
