# Plan de Acción - Implementar Testing en FisioTrackWeb

## Fase 1: Entender la Arquitectura (Ya Completada ✅)

Tu proyecto tiene esta estructura:

```
Controllers (Api)
    ↓ (inyecta)
UseCases (Application)
    ↓ (inyecta)
Repositories (Domain Ports)
    ↓ (implementa)
Infrastructure (BD)
```

**Clave:** Los tests deben mockear desde el nivel de Repositories hacia abajo.

---

## Fase 2: Configurar el Proyecto de Tests (Ya Completada ✅)

Tu `FisioTrackWeb.Test.csproj` ya tiene:
- ✅ xunit
- ✅ Moq
- ✅ Microsoft.NET.Test.Sdk

**Nada que hacer aquí.**

---

## Fase 3: Crear Estructura de Carpetas (Ya Completada ✅)

Se crearon:
```
FisioTrackWeb.Test/
├── TESTING_GUIDE.md
├── TESTING_DETAILED_GUIDE.md
├── TESTING_SUMMARY.md
├── BEST_PRACTICES.md
├── UnitTests/
│   ├── Controllers/
│   │   └── PacientesControllerTests.cs
│   ├── UseCases/
│   │   ├── Pacientes/
│   │   │   ├── GetAllPacientesUseCaseTests.cs
│   │   │   └── CreatePacienteUseCaseTests.cs
│   │   └── Citas/
│   │       ├── GetAllCitasUseCaseTests.cs
│   │       └── CreateCitaUseCaseAdvancedTests.cs
│   └── DTOs/
│       └── PacienteDtoTests.cs
├── Fixtures/
│   ├── PacienteFixture.cs
│   └── CitaFixture.cs
└── Mocks/
    └── MockRepositories.cs
```

---

## Fase 4: Implementar Tests (Próximos Pasos)

### Paso 1: Testear DTOs (Más Fácil)

**Archivos a crear:**
- `UnitTests/DTOs/CitaDtoTests.cs`
- `UnitTests/DTOs/FisioterapeutaDtoTests.cs`
- `UnitTests/DTOs/EspecialidadDtoTests.cs`
- etc.

**Patrón:**
```csharp
[Fact]
public void CitaDto_WithValidData_CreatesSuccessfully()
{
    var cita = new CitaDto { Id = 1, Estado = "Programada" };
    Assert.Equal(1, cita.Id);
}
```

**Tiempo estimado:** 1-2 horas

---

### Paso 2: Testear UseCases (Intermedio)

**Archivos a crear:**
- `UnitTests/UseCases/Pacientes/GetPacienteByIdUseCaseTests.cs`
- `UnitTests/UseCases/Pacientes/UpdatePacienteUseCaseTests.cs`
- `UnitTests/UseCases/Citas/GetCitaByIdUseCaseTests.cs`
- `UnitTests/UseCases/Citas/UpdateCitaStatusUseCaseTests.cs`
- etc.

**Patrón:**
```csharp
[Fact]
public async Task GetPacienteById_WithValidId_ReturnsPaciente()
{
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository.Setup(r => r.GetByIdWithDetailsAsync(1))
                  .ReturnsAsync(PacienteFixture.CreateValidPaciente());
    
    var useCase = new GetPacienteByIdUseCase(mockRepository.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync(1);
    
    Assert.NotNull(result);
    mockRepository.Verify(r => r.GetByIdWithDetailsAsync(1), Times.Once);
}
```

**Tiempo estimado:** 3-4 horas

---

### Paso 3: Testear Controladores (Más Difícil)

**Archivos a crear:**
- `UnitTests/Controllers/CitasControllerTests.cs`
- `UnitTests/Controllers/FisioterapeutasControllerTests.cs`
- `UnitTests/Controllers/EspecialidadesControllerTests.cs`
- etc.

**Patrón:**
```csharp
[Fact]
public async Task GetCitas_WithValidData_ReturnsOk()
{
    var mockUseCase = new Mock<GetAllCitasUseCase>();
    mockUseCase.Setup(u => u.ExecuteAsync())
               .ReturnsAsync(CitaFixture.CreateMultipleCitasDto());
    
    var controller = new CitasController(mockUseCase.Object, ...);
    var result = await controller.GetCitas();
    
    Assert.IsType<OkObjectResult>(result.Result);
}
```

**Tiempo estimado:** 4-5 horas

---

### Paso 4: Crear Fixtures para Todas las Entidades

**Archivos a crear:**
- `Fixtures/FisioterapeutaFixture.cs`
- `Fixtures/EspecialidadFixture.cs`
- `Fixtures/SesionFixture.cs`
- etc.

**Patrón:**
```csharp
public class FisioterapeutaFixture
{
    public static Fisioterapeuta CreateValidFisioterapeuta(int id = 1)
    {
        return new Fisioterapeuta
        {
            Id = id,
            Numero_Documento = "987654321",
            Primer_Nombre = "Dr. Carlos",
            // ... datos completos
        };
    }
}
```

**Tiempo estimado:** 2-3 horas

---

## Fase 5: Ejecutar y Validar Tests

### Comando para ejecutar todos los tests
```bash
dotnet test
```

### Comando para ejecutar con cobertura
```bash
dotnet test /p:CollectCoverage=true
```

### Comando para ejecutar un archivo específico
```bash
dotnet test --filter "FullyQualifiedName~PacientesControllerTests"
```

---

## Fase 6: Aumentar Cobertura

### Objetivo: 80%+ de cobertura

**Prioridad Alta:**
1. Controladores (80%+)
2. UseCases (90%+)
3. DTOs (100%)

**Prioridad Media:**
1. Servicios (85%+)
2. Validaciones (90%+)

**Prioridad Baja:**
1. Mapeos (80%+)
2. Configuración (70%+)

---

## Checklist de Implementación

### Fase 1: DTOs
- [ ] PacienteDtoTests.cs ✅
- [ ] CitaDtoTests.cs
- [ ] FisioterapeutaDtoTests.cs
- [ ] EspecialidadDtoTests.cs
- [ ] SesionDtoTests.cs
- [ ] PlanTratamientoDtoTests.cs

### Fase 2: Fixtures
- [ ] PacienteFixture.cs ✅
- [ ] CitaFixture.cs ✅
- [ ] FisioterapeutaFixture.cs
- [ ] EspecialidadFixture.cs
- [ ] SesionFixture.cs
- [ ] PlanTratamientoFixture.cs

### Fase 3: UseCases - Pacientes
- [ ] GetAllPacientesUseCaseTests.cs ✅
- [ ] GetPacienteByIdUseCaseTests.cs
- [ ] CreatePacienteUseCaseTests.cs ✅
- [ ] UpdatePacienteUseCaseTests.cs
- [ ] GetDocumentosByPacienteUseCaseTests.cs

### Fase 4: UseCases - Citas
- [ ] GetAllCitasUseCaseTests.cs ✅
- [ ] GetCitaByIdUseCaseTests.cs
- [ ] CreateCitaUseCaseTests.cs ✅
- [ ] UpdateCitaStatusUseCaseTests.cs
- [ ] GetCitasByPacienteUseCaseTests.cs

### Fase 5: UseCases - Otros
- [ ] Fisioterapeutas
- [ ] Especialidades
- [ ] Sesiones
- [ ] Planes de Tratamiento
- [ ] Usuarios
- [ ] etc.

### Fase 6: Controladores
- [ ] PacientesControllerTests.cs ✅
- [ ] CitasControllerTests.cs
- [ ] FisioterapeutasControllerTests.cs
- [ ] EspecialidadesControllerTests.cs
- [ ] SesionesControllerTests.cs
- [ ] etc.

---

## Tiempo Total Estimado

| Fase | Tarea | Tiempo |
|------|-------|--------|
| 1 | Entender arquitectura | ✅ Hecho |
| 2 | Configurar proyecto | ✅ Hecho |
| 3 | Crear estructura | ✅ Hecho |
| 4 | DTOs | 1-2 horas |
| 5 | Fixtures | 2-3 horas |
| 6 | UseCases | 6-8 horas |
| 7 | Controladores | 5-7 horas |
| 8 | Validar cobertura | 1-2 horas |
| **Total** | | **15-25 horas** |

---

## Próximos Pasos Inmediatos

### 1. Ejecutar los tests de ejemplo
```bash
cd C:\Users\KEINER ARIAS\source\repos\FisioTrackWeb
dotnet test
```

### 2. Crear tests para DTOs
Copiar el patrón de `PacienteDtoTests.cs` para otros DTOs.

### 3. Crear Fixtures para otras entidades
Copiar el patrón de `PacienteFixture.cs` y `CitaFixture.cs`.

### 4. Crear tests para UseCases
Copiar el patrón de `GetAllPacientesUseCaseTests.cs` y `CreatePacienteUseCaseTests.cs`.

### 5. Crear tests para Controladores
Copiar el patrón de `PacientesControllerTests.cs`.

---

## Archivos de Referencia

### Guías
- `TESTING_GUIDE.md` - Guía general
- `TESTING_DETAILED_GUIDE.md` - Respuestas a preguntas comunes
- `TESTING_SUMMARY.md` - Resumen ejecutivo
- `BEST_PRACTICES.md` - Mejores prácticas
- `IMPLEMENTATION_PLAN.md` - Este archivo

### Ejemplos de Tests
- `UnitTests/DTOs/PacienteDtoTests.cs` - Cómo testear DTOs
- `UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs` - Cómo testear GetAll
- `UnitTests/UseCases/Pacientes/CreatePacienteUseCaseTests.cs` - Cómo testear Create
- `UnitTests/UseCases/Citas/GetAllCitasUseCaseTests.cs` - Otro ejemplo de GetAll
- `UnitTests/UseCases/Citas/CreateCitaUseCaseAdvancedTests.cs` - Casos avanzados
- `UnitTests/Controllers/PacientesControllerTests.cs` - Cómo testear Controladores

### Utilidades
- `Fixtures/PacienteFixture.cs` - Datos de prueba para Pacientes
- `Fixtures/CitaFixture.cs` - Datos de prueba para Citas
- `Mocks/MockRepositories.cs` - Mocks comunes

---

## Preguntas Frecuentes

### P: ¿Por qué no acceder a Infrastructure en los tests?
**R:** Porque:
1. Los tests serían lentos (acceso a BD)
2. Los tests serían frágiles (dependen de BD)
3. Los tests no serían aislados (dependen de estado externo)
4. Los tests serían difíciles de mantener

### P: ¿Qué es un Mock?
**R:** Un objeto falso que simula el comportamiento de un objeto real, sin acceder a recursos externos.

### P: ¿Cuántos tests debo escribir?
**R:** Suficientes para cubrir:
- Casos exitosos (happy path)
- Casos de error
- Validaciones
- Excepciones

### P: ¿Qué cobertura debo alcanzar?
**R:** Mínimo 70%, objetivo 80%+, excelente 90%+

### P: ¿Cómo ejecuto los tests?
**R:** `dotnet test`

---

## Recursos

- **xUnit:** https://xunit.net/
- **Moq:** https://github.com/moq/moq4
- **Unit Testing Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices
- **AAA Pattern:** https://www.arrangeactassert.com/
