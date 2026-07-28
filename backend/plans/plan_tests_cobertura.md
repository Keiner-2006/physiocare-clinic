# Plan de Tests -bertura  Co0% - FisioTrackWeb

## Resumen Ejecutivo

Este documento detalla el plan para implementar tests unitarios para los UseCases que actualmente tienen **0% de cobertura** en el proyecto FisioTrackWeb. El proyecto usa:
- **Framework de Testing**: xUnit
- **Mocking**: Moq
- **Patrón de Tests**: Arrange-Act-Assert
- **Fixtures**: Clases estáticas en `FisioTrackWeb.Test/Fixtures/`

---

## Estado Actual

- **Tests existentes**: 196 tests passando
- **Cobertura actual**: ~4.4% (muchos UseCases con 0%)
- **Tests objetivo**: ~80-100 tests adicionales necesarios

---

## Módulos a Testear (8 módulos)

### 🔵 MITAD 1 - Tests que implementaremos aquí (Módulos 1-4)

#### **MÓDULO 1: CATÁLOGOS** (6 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Catalogos/`

| UseCase | Método | Dependencias | Tests Estimados |
|---------|--------|--------------|-----------------|
| GetCatalogosUseCase | GetGenerosAsync() | IGeneroRepository, IMapper | 3 tests |
| GetCatalogosUseCase | GetEstadosCivilesAsync() | IEstadoCivilRepository, IMapper | 3 tests |
| GetCatalogosUseCase | GetTiposSangreAsync() | ITipoDeSangreRepository, IMapper | 3 tests |
| GetCatalogosUseCase | GetTiposDocumentoAsync() | ITipoDocumentoPersonaRepository, IMapper | 3 tests |
| GetCatalogosUseCase | GetEstadosCitasAsync() | IEstadoCitasRepository, IMapper | 3 tests |
| GetCatalogosUseCase | GetEstadosPlanAsync() | IEstadoPlanTratamientoRepository, IMapper | 3 tests |

**Estrategia**:
- Mock de repositorios simples (solo `GetAllAsync`)
- Mock de AutoMapper
- Tests básicos: retorno de datos, lista vacía, llamada única al repo

**Total Módulo 1**: ~18 tests

---

#### **MÓDULO 2: FISIOTERAPEUTAS** (7 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Fisioterapeutas/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateFisioterapeutaUseCase | IFisioterapeutaRepository, IUsuarioRepository, IHorarioDisponibilidadRepository, IMapper | 5 tests |
| GetAllFisioterapeutasUseCase | IFisioterapeutaRepository, IMapper | 3 tests |
| GetFisioterapeutaByIdUseCase | IFisioterapeutaRepository, IMapper | 3 tests |
| CreateHorarioUseCase | IHorarioDisponibilidadRepository, IMapper | 3 tests |
| UpdateHorarioUseCase | IHorarioDisponibilidadRepository, IMapper | 3 tests |
| GetAllHorariosDisponibilidadUseCase | IHorarioDisponibilidadRepository, IMapper | 3 tests |
| GetHorarioDisponibilidadUseCase | IHorarioDisponibilidadRepository, IMapper | 3 tests |

**Estrategia**:
- CreateFisioterapeutaUseCase es complejo: crea usuario + horarios por defecto
- Requires mocking BCrypt.Net.BCrypt (usar `Moq.Protected` o aislar el método)
- Fixtures existentes: `FisioterapeutaFixture.cs`

**Total Módulo 2**: ~23 tests

---

#### **MÓDULO 3: LISTA ESPERA DIAGNÓSTICO** (6 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/ListaEsperaDiagnostico/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| GetAllListaEsperaDiagnosticoUseCase | IListaEsperaDiagnosticoRepository, IMapper | 3 tests |
| GetListaEsperaByIdUseCase | IListaEsperaDiagnosticoRepository, IMapper | 3 tests |
| GetListaEsperaByEstadoUseCase | IListaEsperaDiagnosticoRepository, IMapper | 3 tests |
| CreateListaEsperaDiagnosticoUseCase | IListaEsperaDiagnosticoRepository, IMapper | 3 tests |
| AsignarFisioterapeutaListaEsperaUseCase | IListaEsperaDiagnosticoRepository, IMapper | 3 tests |
| DeleteListaEsperaDiagnosticoUseCase | IListaEsperaDiagnosticoRepository | 3 tests |

**Estrategia**:
- Nota: Usa alias `using DomainListaEspera = FisioTrackWeb.Domain.Entities.ListaEsperaDiagnostico;`
- Fixtures existentes: `ListaEsperaDiagnosticoFixture.cs`
- Tests para casos de uso principal y casos edge (no encontrado, etc.)

**Total Módulo 3**: ~18 tests

---

#### **MÓDULO 4: SESIONES** (4 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Sesiones/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateSesionUseCase | ISesionRepository, IMapper, IValidacionAgendaService | 4 tests |
| GetSesionesByPlanUseCase | ISesionRepository, IMapper | 3 tests |
| UpdateSesionUseCase | ISesionRepository, IMapper | 3 tests |
| FinalizarSesionUseCase | ISesionRepository, IMapper, IAuditoriaService | 4 tests |

**Estrategia**:
- CreateSesionUseCase requiere mock de `IValidacionAgendaService.ValidarDisponibilidad()`
- FinalizarSesionUseCase requiere mock de `IAuditoriaService.RegistrarAccion()`
- Fixtures existentes: `SesionesFixture.cs`
- El servicio de validación retorna `ResultadoValidacion` con `EsValido` y `MensajeError`

**Total Módulo 4**: ~14 tests

---

### 🔴 MITAD 2 - Tests para otro agente (Módulos 5-8)

#### **MÓDULO 5: PACIENTES - DOCUMENTOS** (3 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Pacientes/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateDocumentoUseCase | IDocumentosClinicosRepository | 3 tests |
| GetDocumentosByPacienteUseCase | IDocumentosClinicosRepository, IMapper | 3 tests |
| GetAllTiposDocumentoClinicoUseCase | ITiposDocumentoClinicoRepository, IMapper | 3 tests |

**Estrategia**:
- UseCases relativamente simples
- Fixtures existentes: `DocumentosFixture.cs`
- Nota: `GetDocumentosByPacienteUseCase` implementa interfaz `IGetDocumentosByPacienteUseCase`

**Total Módulo 5**: ~9 tests

---

#### **MÓDULO 6: PLANES TRATAMIENTO - TIPOS TERAPIA** (3 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/PlanesTratamiento/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateTipoTerapiaUseCase | ITiposTerapiaRepository, IMapper | 3 tests |
| UpdateTipoTerapiaUseCase | ITiposTerapiaRepository, IMapper | 3 tests |
| GetAllTiposTerapiaUseCase | ITiposTerapiaRepository, IMapper | 3 tests |

**Estrategia**:
- UseCases simples de CRUD
- Fixtures existentes: `TiposTerapiaFixture.cs`
- Nota: El UseCase usa `UpdateTipoTerapiaDto` del namespace correcto

**Total Módulo 6**: ~9 tests

---

#### **MÓDULO 7: DIAGNÓSTICO** (4 UseCases)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Diagnostico/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateDiagnosticoUseCase | IDiagnosticoRepository, IPacienteRepository, ICitaRepository, IMapper | 4 tests |
| ConfirmarDiagnosticoUseCase | IDiagnosticoRepository, IPacienteRepository, IMapper | 3 tests |
| GetDiagnosticosByPacienteUseCase | IDiagnosticoRepository, IPacienteRepository | 3 tests |
| GetUltimoDiagnosticoUseCase | IDiagnosticoRepository, IPacienteRepository | 3 tests |

**Estrategia**:
- CreateDiagnosticoUseCase valida que paciente y cita existan
- ConfirmarDiagnosticoUseCase actualiza diagnóstico a "Confirmado"
- Fixtures existentes: `DiagnosticoFixture.cs`
- Nota: Usa alias `using DomainDiagnostico = FisioTrackWeb.Domain.Entities.Diagnostico;`

**Total Módulo 7**: ~13 tests

---

#### **MÓDULO 8: USUARIOS - CREATE USUARIO** (1 UseCase)
**Ubicación**: `FisioTrackWeb.Application/UseCases/Usuarios/`

| UseCase | Dependencias | Tests Estimados |
|---------|--------------|-----------------|
| CreateUsuarioUseCase | IUsuarioRepository, IPersonaRepository, IEmailService | 5 tests |

**Estrategia**:
- Valida email duplicado
- Usa BCrypt para hash de contraseña
- Envía correo de bienvenida (try-catch - no debe fallar si email falla)
- Fixtures existentes: `UsuarioFixture.cs`
- Requiere mock de `IEmailService.SendWelcomeEmail()`

**Total Módulo 8**: ~5 tests

---

## Distribución de Tests

```
MITAD 1 (Tests aquí):
├── Módulo 1: Catálogos        → 18 tests
├── Módulo 2: Fisioterapeutas → 23 tests  
├── Módulo 3: ListaEspera      → 18 tests
├── Módulo 4: Sesiones         → 14 tests
└── TOTAL MITAD 1:            → 73 tests

MITAD 2 (Otro agente):
├── Módulo 5: Pacientes-Docs  →  9 tests
├── Módulo 6: TiposTerapia    →  9 tests
├── Módulo 7: Diagnostico      → 13 tests
├── Módulo 8: CreateUsuario   →  5 tests
└── TOTAL MITAD 2:            → 36 tests

TOTAL APROXIMADO: 109 tests adicionales
```

---

## Dependencias y Servicios a Mockear

### Servicios del Application Layer

```csharp
// Para Sesiones - IValidacionAgendaService
IValidacionAgendaService.ValidarDisponibilidad(int fisioterapeutaId, int salaId, DateTime fechaHora, int duracionMinutos)
→ Retorna: Task<ResultadoValidacion> donde ResultadoValidacion tiene EsValido (bool) y MensajeError (string?)

// Para Sesiones - IAuditoriaService
IAuditoriaService.RegistrarAccion(string accion, string modulo, int? registroId, int usuarioId, string? detalle)
→ Retorna: Task

// Para Usuarios - IEmailService
IEmailService.SendWelcomeEmail(string email, string nombre, string username, string password)
→ Retorna: void
```

### Repositorios del Domain Layer (todos usan IRepository<T>)

```
- IGeneroRepository : IRepository<Genero>
- IEstadoCivilRepository : IRepository<Estado_Civil>
- ITipoDeSangreRepository : IRepository<TipoDeSangre>
- ITipoDocumentoPersonaRepository : IRepository<TipoDocumentoPersona>
- IEstadoCitasRepository : IRepository<Estado_Citas>
- IEstadoPlanTratamientoRepository : IRepository<Estado_PlanTratamiento>
- IFisioterapeutaRepository : IRepository<Fisioterapeuta>
- IUsuarioRepository : IRepository<Usuario>
- IHorarioDisponibilidadRepository : IRepository<Horario_Disponibilidad>
- IListaEsperaDiagnosticoRepository : IRepository<ListaEsperaDiagnostico>
- ISesionRepository : IRepository<Sesion>
- IDocumentosClinicosRepository : IRepository<DocumentosClinicosPaciente>
- ITiposDocumentoClinicoRepository : IRepository<TiposDocumentoClinico>
- ITiposTerapiaRepository : IRepository<TiposTerapia>
- IDiagnosticoRepository : IRepository<Diagnostico>
- IPacienteRepository : IRepository<Paciente>
- ICitaRepository : IRepository<Cita>
- IPersonaRepository : IRepository<Persona>
```

---

## Estructura de Archivos a Crear

```
FisioTrackWeb.Test/
├── UnitTests/
│   └── UseCases/
│       ├── Catalogos/
│       │   └── GetCatalogosUseCaseTests.cs       (NUEVO)
│       ├── Fisioterapeutas/
│       │   └── FisioterapeutaUseCasesTests.cs    (NUEVO)
│       ├── ListaEsperaDiagnostico/
│       │   └── ListaEsperaDiagnosticoUseCasesTests.cs  (NUEVO)
│       ├── Sesiones/
│       │   └── SesionUseCasesTests.cs           (NUEVO)
│       ├── Pacientes/
│       │   └── DocumentosUseCasesTests.cs       (NUEVO - MITAD 2)
│       ├── PlanesTratamiento/
│       │   └── TiposTerapiaUseCasesTests.cs      (NUEVO - MITAD 2)
│       ├── Diagnostico/
│       │   └── DiagnosticoUseCasesTests.cs      (NUEVO - MITAD 2)
│       └── Usuarios/
│           └── CreateUsuarioUseCaseTests.cs     (NUEVO - MITAD 2)
```

---

## Patrón de Test a Usar

```csharp
using AutoMapper;
using FisioTrackWeb.Application.DTOs.XXX;
using FisioTrackWeb.Application.UseCases.XXX;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.XXX
{
    public class XXXUseCaseTests
    {
        private readonly Mock<IXXXRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly XXXUseCase _useCase;

        public XXXUseCaseTests()
        {
            _mockRepository = new Mock<IXXXRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new XXXUseCase(
                _mockRepository.Object, 
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsXXX_WhenDataExists()
        {
            // Arrange
            var entity = EntityFixture.CreateEntity();
            var dto = DtoFixture.CreateDto();

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Entity> { entity });

            _mockMapper
                .Setup(m => m.Map<IEnumerable<Dto>>(It.IsAny<IEnumerable<Entity>>()))
                .Returns(new List<Dto> { dto });

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }
    }
}
```

---

## Consideraciones Importantes

### Errores Comunes a Evitar

1. **BCrypt en CreateFisioterapeutaUseCase**: 
   - El código usa `BCrypt.Net.BCrypt.HashPassword()` directamente
   - Solución: No es necesario mockear para tests básicos, o usar `Moq.Protected`

2. **Servicios con dependencias adicionales**:
   - `CreateSesionUseCase` requiere mock de `IValidacionAgendaService`
   - `FinalizarSesionUseCase` requiere mock de `IAuditoriaService`
   - `CreateUsuarioUseCase` requiere mock de `IEmailService`

3. **Interfaces de repositorio especiales**:
   - `GetAllFisioterapeutasUseCase` usa `GetAllWithEspecialidadesAsync()`
   - `GetFisioterapeutaByIdUseCase` usa `GetByIdWithDetailsAsync()`
   - `GetSesionesByPlanUseCase` usa `GetByPlanTratamientoIdAsync()`

4. **Alias de namespace**:
   - Algunos UseCases usan alias para evitar conflictos de nombres
   - Ejemplo: `using DomainDiagnostico = FisioTrackWeb.Domain.Entities.Diagnostico;`

### Recomendaciones de Implementación

1. **Comenzar por Módulo 1 (Catálogos)** - Son los más simples
2. **Seguir orden** - Cada módulo siguiente puede tener mayor complejidad
3. **Ejecutar tests frecuentemente** - Verificar compilación después de cada módulo
4. **Usar fixtures existentes** - Reducen código repetido

---

## Próximos Pasos

### Para este agente (Mitad 1):
1. Implementar tests del Módulo 1: Catálogos (18 tests)
2. Implementar tests del Módulo 2: Fisioterapeutas (23 tests)
3. Implementar tests del Módulo 3: ListaEsperaDiagnostico (18 tests)
4. Implementar tests del Módulo 4: Sesiones (14 tests)
5. Verificar compilación y ejecución de tests

### Para otro agente (Mitad 2):
1. Implementar tests del Módulo 5: Pacientes-Documentos (9 tests)
2. Implementar tests del Módulo 6: TiposTerapia (9 tests)
3. Implementar tests del Módulo 7: Diagnostico (13 tests)
4. Implementar tests del Módulo 8: CreateUsuario (5 tests)
5. Verificar compilación y ejecución de tests

---

*Documento generado: 2026-03-09*
*Proyecto: FisioTrackWeb*
*Total tests actuales: 196*
*Tests objetivo: ~305 (196 + ~109)*