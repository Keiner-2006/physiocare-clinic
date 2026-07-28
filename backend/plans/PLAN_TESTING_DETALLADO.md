# Plan Detallado de Testing - FisioTrackWeb

## 📊 Resumen Ejecutivo

El proyecto cuenta con **19 módulos (Controllers)** y **múltiples UseCases**. Actualmente solo existen tests para **Pacientes** y **Citas**, dejando un **85%+ de cobertura pendiente**.

---

## 📁 Estructura de Tests Existentes

```
FisioTrackWeb.Test/
├── UnitTests/
│   ├── Controllers/
│   │   ├── CitasControllerAdvancedTests.cs      ✅ EXISTE
│   │   └── PacientesControllerTests.cs           ✅ EXISTE
│   ├── DTOs/
│   │   └── PacienteDtoTests.cs                  ✅ EXISTE
│   └── UseCases/
│       ├── Citas/
│       │   ├── CreateCitaUseCaseAdvancedTests.cs ✅ EXISTE
│       │   └── GetAllCitasUseCaseTests.cs       ✅ EXISTE
│       └── Pacientes/
│           ├── CreatePacienteUseCaseTests.cs    ✅ EXISTE
│           └── GetAllPacientesUseCaseTests.cs   ✅ EXISTE
├── Fixtures/
│   ├── CitaFixture.cs                           ✅ EXISTE
│   └── PacienteFixture.cs                       ✅ EXISTE
└── Mocks/
    └── MockRepositories.cs                      ✅ EXISTE
```

---

## 🔴 Módulos y Tests Pendientes

### **DIVISIÓN 1: Tests que implementaremos ahora (Tests 1-40)**

#### Módulo 1: Alergias
- **UseCases disponibles:**
  - `GetAllAlergiasUseCase` 
  - `CreateAlergiaPacienteUseCase`
- **Tests a crear:**
  1. `AlergiaDtoTests.cs` - Tests de DTO
  2. `GetAllAlergiasUseCaseTests.cs` - Tests del UseCase
  3. `CreateAlergiaPacienteUseCaseTests.cs` - Tests de creación
  4. `AlergiasControllerTests.cs` - Tests del Controller

#### Módulo 2: Usuarios/Auth
- **UseCases disponibles:**
  - `GetAllUsersUseCase`
  - `CreateUsuarioUseCase`
  - `LoginUseCase`
- **Tests a crear:**
  5. `UserDtoTests.cs` - Tests de DTO (UsuarioDto, LoginRequestDto, LoginResponseDto)
  6. `GetAllUsersUseCaseTests.cs` - Tests del UseCase
  7. `CreateUsuarioUseCaseTests.cs` - Tests de creación
  8. `LoginUseCaseTests.cs` - Tests de login
  9. `UsuariosControllerTests.cs` - Tests del Controller
  10. `LoginRequestDtoTests.cs` - Tests de validación

#### Módulo 3: Especialidades
- **UseCases disponibles:**
  - `GetAllEspecialidadesUseCase`
  - `CreateEspecialidadUseCase`
- **Tests a crear:**
  11. `EspecialidadDtoTests.cs` - Tests de DTO
  12. `GetAllEspecialidadesUseCaseTests.cs` - Tests del UseCase
  13. `CreateEspecialidadUseCaseTests.cs` - Tests de creación
  14. `EspecialidadesControllerTests.cs` - Tests del Controller

#### Módulo 4: Fisioterapeutas
- **UseCases disponibles:**
  - `GetAllFisioterapeutasUseCase`
  - `GetFisioterapeutaByIdUseCase`
  - `CreateFisioterapeutaUseCase`
  - `CreateHorarioUseCase`
  - `GetAllHorariosDisponibilidadUseCase`
  - `GetHorarioDisponibilidadUseCase`
  - `UpdateHorarioUseCase`
- **Tests a crear:**
  15. `FisioterapeutaDtoTests.cs` - Tests de DTO
  16. `CreateFisioterapeutaUseCaseTests.cs` - Tests de creación
  17. `GetAllFisioterapeutasUseCaseTests.cs` - Tests de listado
  18. `GetFisioterapeutaByIdUseCaseTests.cs` - Tests por ID
  19. `CreateHorarioUseCaseTests.cs` - Tests de horario
  20. `UpdateHorarioUseCaseTests.cs` - Tests de actualización
  21. `FisioterapeutasControllerTests.cs` - Tests del Controller

#### Módulo 5: Disponibilidad
- **Tests a crear:**
  22. `HorarioDisponibilidadDtoTests.cs` - Tests de DTO
  23. `GetAllHorariosDisponibilidadUseCaseTests.cs` - Tests del UseCase
  24. `DisponibilidadControllerTests.cs` - Tests del Controller

#### Módulo 6: Catalogos
- **UseCases disponibles:**
  - `GetCatalogosUseCase`
- **Tests a crear:**
  25. `CatalogoDtoTests.cs` - Tests de DTO
  26. `GetCatalogosUseCaseTests.cs` - Tests del UseCase
  27. `CatalogosControllerTests.cs` - Tests del Controller

#### Módulo 7: Diagnostico
- **UseCases disponibles:**
  - `DiagnosticoUseCases` (completo con múltiples operaciones)
- **Tests a crear:**
  28. `DiagnosticoDtosTests.cs` - Tests de DTOs
  29. `DiagnosticoUseCasesTests.cs` - Tests del UseCase
  30. `DiagnosticoControllerTests.cs` - Tests del Controller

#### Módulo 8: ListaEsperaDiagnostico
- **UseCases disponibles:**
  - `ListaEsperaDiagnosticoUseCases`
- **Tests a crear:**
  31. `ListaEsperaDiagnosticoDtoTests.cs` - Tests de DTO
  32. `ListaEsperaDiagnosticoUseCasesTests.cs` - Tests del UseCase
  33. `ListaEsperaDiagnosticoControllerTests.cs` - Tests del Controller

---

### **DIVISIÓN 2: Tests para otro agente (Tests 41-80+)**

#### Módulo 9: Pagos
- **UseCases disponibles:**
  - `RegistrarPagoUseCase`
- **Tests a crear:**
  34. `TransaccionPagoDtosTests.cs` - Tests de DTO
  35. `RegistrarPagoUseCaseTests.cs` - Tests del UseCase
  36. `PagosControllerTests.cs` - Tests del Controller

#### Módulo 10: PlanesTratamiento
- **UseCases disponibles:**
  - `PlanTratamientoUseCases`
  - `GetAllTiposTerapiaUseCase`
  - `TiposTerapiaCrudUseCases`
- **Tests a crear:**
  37. `PlanTratamientoDtosTests.cs` - Tests de DTOs
  38. `TipoTerapiaDtoTests.cs` - Tests de tipo terapia
  39. `PlanTratamientoUseCasesTests.cs` - Tests del UseCase
  40. `PlanesTratamientoControllerTests.cs` - Tests del Controller

#### Módulo 11: Recepcionistas
- **UseCases disponibles:**
  - `RecepcionistaCrudUseCases`
- **Tests a crear:**
  41. `RecepcionistaDtoTests.cs` - Tests de DTO
  42. `RecepcionistaCrudUseCasesTests.cs` - Tests del UseCase
  43. `RecepcionistasControllerTests.cs` - Tests del Controller

#### Módulo 12: Recursos
- **UseCases disponibles:**
  - `GetAllRecursosUseCase`
  - `CreateRecursoTerapiaUseCase`
  - `UpdateRecursoTerapiaUseCase`
- **Tests a crear:**
  44. `RecursoTerapiaDtoTests.cs` - Tests de DTO
  45. `CreateRecursoTerapiaUseCaseTests.cs` - Tests de creación
  46. `GetAllRecursosUseCaseTests.cs` - Tests de listado
  47. `RecursosControllerTests.cs` - Tests del Controller

#### Módulo 13: Sesiones
- **UseCases disponibles:**
  - `SesionUseCases`
- **Tests a crear:**
  48. `SesionDtosTests.cs` - Tests de DTOs
  49. `RecursosUtilizadosDtoTests.cs` - Tests de recursos
  50. `SesionUseCasesTests.cs` - Tests del UseCase
  51. `SesionesControllerTests.cs` - Tests del Controller

#### Módulo 14: TiposCita
- **UseCases disponibles:**
  - `TiposCitaUseCases`
- **Tests a crear:**
  52. `TipoCitaDtoTests.cs` - Tests de DTO
  53. `TiposCitaUseCasesTests.cs` - Tests del UseCase
  54. `TiposCitaControllerTests.cs` - Tests del Controller

#### Módulo 15: TiposTerapia
- **UseCases disponibles:**
  - `GetAllTiposTerapiaUseCase`
  - `TiposTerapiaCrudUseCases`
- **Tests a crear:**
  55. `TiposTerapiaDtoTests.cs` - Tests de DTO
  56. `GetAllTiposTerapiaUseCaseTests.cs` - Tests del UseCase
  57. `TiposTerapiaControllerTests.cs` - Tests del Controller

#### Módulo 16: Documentos
- **UseCases disponibles:**
  - `CreateDocumentoUseCase`
  - `GetDocumentosByPacienteUseCase`
  - `GetAllTiposDocumentoClinicoUseCase`
- **Tests a crear:**
  58. `DocumentoClinicoDtoTests.cs` - Tests de DTO
  59. `CreateDocumentoUseCaseTests.cs` - Tests de creación
  60. `DocumentosControllerTests.cs` - Tests del Controller

#### Módulo 17: Salas
- **Tests a crear:**
  61. `SalasControllerTests.cs` - Tests del Controller (si hay UseCases)

#### Módulo 18: Citas (Ampliación)
- **Tests adicionales a crear:**
  62. `UpdateCitaStatusUseCaseTests.cs` - Tests de actualización de estado
  63. `UpdateDiagnosticoUseCaseTests.cs` - Tests de diagnóstico
  64. `GetCitaByIdUseCaseTests.cs` - Tests por ID
  65. `CitasControllerAdvancedTests.cs` - Tests avanzados

#### Módulo 19: Pacientes (Ampliación)
- **Tests adicionales a crear:**
  66. `GetDocumentosByPacienteUseCaseTests.cs` - Tests de documentos
  67. `GetAllTiposDocumentoClinicoUseCaseTests.cs` - Tests de tipos documento

---

## 🏗️ Fixtures Necesarios por Crear

| Fixture | Módulo | Estado |
|---------|--------|--------|
| `AlergiaFixture.cs` | Alergias | 🔴 PENDIENTE |
| `UsuarioFixture.cs` | Usuarios | 🔴 PENDIENTE |
| `EspecialidadFixture.cs` | Especialidades | 🔴 PENDIENTE |
| `FisioterapeutaFixture.cs` | Fisioterapeutas | 🔴 PENDIENTE |
| `HorarioDisponibilidadFixture.cs` | Disponibilidad | 🔴 PENDIENTE |
| `DiagnosticoFixture.cs` | Diagnostico | 🔴 PENDIENTE |
| `ListaEsperaDiagnosticoFixture.cs` | ListaEspera | 🔴 PENDIENTE |
| `PagoFixture.cs` | Pagos | 🔴 PENDIENTE |
| `PlanTratamientoFixture.cs` | PlanesTratamiento | 🔴 PENDIENTE |
| `TipoTerapiaFixture.cs` | TiposTerapia | 🔴 PENDIENTE |
| `RecepcionistaFixture.cs` | Recepcionistas | 🔴 PENDIENTE |
| `RecursoTerapiaFixture.cs` | Recursos | 🔴 PENDIENTE |
| `SesionFixture.cs` | Sesiones | 🔴 PENDIENTE |
| `TipoCitaFixture.cs` | TiposCita | 🔴 PENDIENTE |

---

## ⚠️ Errores Corregidos a Considerar en Tests

Los siguientes errores fueron corregidos y deben considerarse al escribir tests:

1. **Sesion - FechaHora**: La entidad `Sesion` tuvo un error porque no contenía `FechaHora`. Los tests deben considerar la propiedad correcta.
2. **Nullabilidad**: Múltiples advertencias CS8603 sobre posibles valores nulos. Tests deben validar null checks.
3. **Entity Framework - ThenInclude**: Problemas con ICollection vs IEnumerable en propiedades de navegación.
4. **Usuario Repository**: Métodos con posibles retornos nulos.

---

## 📋 Patrón para Crear Tests

Cada módulo debe seguir esta estructura:

### 1. DTO Tests
```csharp
// UnitTests/DTOs/[Modulo]DtoTests.cs
public class [Modulo]DtoTests
{
    [Fact]
    public void Dto_WithValidData_CreatesSuccessfully() { }
    
    [Fact]
    public void Dto_Validation_[Scenario]_[ExpectedResult]() { }
}
```

### 2. UseCase Tests
```csharp
// UnitTests/UseCases/[Modulo]/[UseCase]Tests.cs
public class [UseCase]Tests
{
    [Fact]
    public async Task UseCase_Execute_[Scenario]_[ExpectedResult]() { }
}
```

### 3. Controller Tests
```csharp
// UnitTests/Controllers/[Modulo]ControllerTests.cs
public class [Modulo]ControllerTests
{
    [Fact]
    public async Task Controller_Action_[Scenario]_[ExpectedResult]() { }
}
```

---

## 📍 Punto de División (Mitad de Tests)

**A partir del Test #41 empieza la segunda parte** que será para otro agente:

```
Tests 1-40:  [Módulos 1-8] → Alergias, Usuarios, Especialidades, Fisioterapeutas, 
                          Disponibilidad, Catalogos, Diagnostico, ListaEspera

Tests 41-67: [Módulos 9-19] → Pagos, PlanesTratamiento, Recepcionistas, Recursos, 
                            Sesiones, TiposCita, TiposTerapia, Documentos, Salas, 
                            Citas(Ampliación), Pacientes(Ampliación)
```

---

## ✅ Checklist de Implementación

### Primera Mitad (Tests 1-40)
- [ ] 1-4: Alergias (DTO, 2 UseCases, Controller)
- [ ] 5-10: Usuarios (DTO, 3 UseCases, Controller)
- [ ] 11-14: Especialidades (DTO, 2 UseCases, Controller)
- [ ] 15-21: Fisioterapeutas (DTO, 6 UseCases, Controller)
- [ ] 22-24: Disponibilidad (DTO, UseCase, Controller)
- [ ] 25-27: Catalogos (DTO, UseCase, Controller)
- [ ] 28-30: Diagnostico (DTO, UseCase, Controller)
- [ ] 31-33: ListaEsperaDiagnostico (DTO, UseCase, Controller)

### Segunda Mitad (Tests 34-67) - PARA OTRO AGENTE
- [ ] 34-36: Pagos
- [ ] 37-40: PlanesTratamiento
- [ ] 41-43: Recepcionistas
- [ ] 44-47: Recursos
- [ ] 48-51: Sesiones
- [ ] 52-54: TiposCita
- [ ] 55-57: TiposTerapia
- [ ] 58-60: Documentos
- [ ] 61: Salas
- [ ] 62-65: Citas (Ampliación)
- [ ] 66-67: Pacientes (Ampliación)

---

## 🎯 Prioridades de Testing

### Alta Prioridad (Core Business)
1. **Citas** - Ya tiene tests básicos, completar
2. **Pacientes** - Ya tiene tests básicos, completar
3. **Usuarios/Auth** - Seguridad crítica
4. **Pagos** - Transacciones financieras

### Media Prioridad (Operación)
5. **Sesiones** - Core del tratamiento
6. **PlanesTratamiento** - Planeación
7. **Diagnostico** - Evaluación médica
8. **Fisioterapeutas** - Recursos humanos

### Baja Prioridad (Soporte)
9. Catalogos, Especialidades, TiposCita, TiposTerapia, Recursos, etc.

---

## 📝 Notas Importantes

1. **Usar Mocks**: Todos los tests deben usar mocks de repositorios (no acceder a BD)
2. **Patrón AAA**: Arrange-Act-Assert en cada test
3. **Naming Convention**: `[Metodo]_[Escenario]_[ResultadoEsperado]`
4. **Fixtures**: Crear datos de prueba reutilizables antes de los tests
5. **Cobertura Objetivo**: 80%+ de cobertura de código
6. **Errores Comunes**: Verificar null checks, validaciones de entrada, excepciones

---

*Plan creado: 2026-03-09*
*Proyecto: FisioTrackWeb*
*Total de tests planificados: ~67+*
