# Resumen Ejecutivo - Testing en FisioTrackWeb

## El Problema

Tu proyecto tiene una estructura de capas limpia:
- **Controllers** → **UseCases** → **Repositories** → **Infrastructure (BD)**

El desafío es testear sin acceder a Infrastructure (sin BD).

## La Solución: Mocks

### Concepto Simple
Un **Mock** es un objeto falso que simula el comportamiento de un objeto real.

```
┌─────────────────────────────────────────────────────────┐
│ Test                                                    │
├─────────────────────────────────────────────────────────┤
│ Controller                                              │
│   ↓ (inyecta)                                           │
│ Mock UseCase ← Simula el comportamiento real            │
│   ↓ (inyecta)                                           │
│ Mock Repository ← Simula datos sin acceder a BD         │
└─────────────────────────────────────────────────────────┘
```

## Tres Niveles de Testing

### 1️⃣ Testing de DTOs (Más Simple)
```csharp
[Fact]
public void PacienteDto_WithValidData_CreatesSuccessfully()
{
    var paciente = new PacienteDto { Id = 1, Primer_Nombre = "Juan" };
    Assert.Equal(1, paciente.Id);
}
```
**Archivo:** `UnitTests/DTOs/PacienteDtoTests.cs`

### 2️⃣ Testing de UseCases (Intermedio)
```csharp
[Fact]
public async Task GetAllPacientes_ReturnsAll()
{
    // Mock del repositorio
    var mockRepo = new Mock<IPacienteRepository>();
    mockRepo.Setup(r => r.GetAllWithDetailsAsync())
            .ReturnsAsync(new List<Paciente> { /* datos */ });
    
    var useCase = new GetAllPacientesUseCase(mockRepo.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
}
```
**Archivo:** `UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs`

### 3️⃣ Testing de Controladores (Más Complejo)
```csharp
[Fact]
public async Task GetPacientes_ReturnsOk()
{
    // Mock del UseCase
    var mockUseCase = new Mock<GetAllPacientesUseCase>();
    mockUseCase.Setup(u => u.ExecuteAsync())
               .ReturnsAsync(new List<PacienteDto> { /* datos */ });
    
    var controller = new PacientesController(mockUseCase.Object, ...);
    var result = await controller.GetPacientes();
    
    Assert.IsType<OkObjectResult>(result.Result);
}
```
**Archivo:** `UnitTests/Controllers/PacientesControllerTests.cs`

## Archivos Creados

### 📚 Guías
- `TESTING_GUIDE.md` - Guía general de testing
- `TESTING_DETAILED_GUIDE.md` - Guía detallada con respuestas a preguntas comunes
- `TESTING_SUMMARY.md` - Este archivo

### 🧪 Tests de Ejemplo
- `UnitTests/DTOs/PacienteDtoTests.cs` - Cómo testear DTOs
- `UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs` - Cómo testear UseCases
- `UnitTests/UseCases/Pacientes/CreatePacienteUseCaseTests.cs` - Cómo testear creación
- `UnitTests/UseCases/Citas/GetAllCitasUseCaseTests.cs` - Otro ejemplo de UseCase
- `UnitTests/Controllers/PacientesControllerTests.cs` - Cómo testear Controladores

### 🔧 Utilidades
- `Fixtures/PacienteFixture.cs` - Datos de prueba reutilizables para Pacientes
- `Fixtures/CitaFixture.cs` - Datos de prueba reutilizables para Citas
- `Mocks/MockRepositories.cs` - Mocks comunes de repositorios

## Patrón AAA (Arrange-Act-Assert)

Todos los tests siguen este patrón:

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // ARRANGE - Preparar datos y mocks
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository.Setup(r => r.GetAllWithDetailsAsync())
                  .ReturnsAsync(new List<Paciente> { /* datos */ });
    
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    
    // ACT - Ejecutar la acción
    var result = await useCase.ExecuteAsync();
    
    // ASSERT - Verificar resultados
    Assert.NotNull(result);
    mockRepository.Verify(r => r.GetAllWithDetailsAsync(), Times.Once);
}
```

## Convención de Nombres

```
[MethodName]_[Scenario]_[ExpectedResult]

✅ GetPacientes_WithValidData_ReturnsAllPacientes
✅ CreatePaciente_WithNullDto_ThrowsArgumentNullException
✅ UpdatePaciente_WithInvalidId_ReturnsBadRequest
```

## Cómo Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests de un archivo específico
dotnet test --filter "FullyQualifiedName~PacientesControllerTests"

# Ejecutar con cobertura
dotnet test /p:CollectCoverage=true

# Ejecutar en modo verbose
dotnet test --verbosity detailed
```

## Próximos Pasos

1. **Copiar el patrón** de los tests de ejemplo a otros controladores y UseCases
2. **Crear Fixtures** para todas las entidades (Cita, Fisioterapeuta, etc.)
3. **Testear casos de error** (validaciones, excepciones, etc.)
4. **Aumentar cobertura** hasta alcanzar 80%+

## Checklist para Escribir Buenos Tests

- [ ] Nombre descriptivo (AAA pattern)
- [ ] Independiente (no depende de otros tests)
- [ ] Sin acceso a Infrastructure (usa Mocks)
- [ ] Verifica un solo comportamiento
- [ ] Rápido (< 1 segundo)
- [ ] Determinístico (siempre pasa o siempre falla)
- [ ] Verifica casos exitosos y de error
- [ ] Verifica que los mocks fueron llamados correctamente

## Dependencias Disponibles

Ya tienes en tu `.csproj`:
- ✅ **xunit** - Framework de testing
- ✅ **Moq** - Librería de mocking
- ✅ **Microsoft.NET.Test.Sdk** - SDK de testing

## Estructura de Carpetas

```
FisioTrackWeb.Test/
├── TESTING_GUIDE.md
├── TESTING_DETAILED_GUIDE.md
├── TESTING_SUMMARY.md (este archivo)
├── UnitTests/
│   ├── Controllers/
│   │   └── PacientesControllerTests.cs
│   ├── UseCases/
│   │   ├── Pacientes/
│   │   │   ├── GetAllPacientesUseCaseTests.cs
│   │   │   └── CreatePacienteUseCaseTests.cs
│   │   └── Citas/
│   │       └── GetAllCitasUseCaseTests.cs
│   └── DTOs/
│       └── PacienteDtoTests.cs
├── Fixtures/
│   ├── PacienteFixture.cs
│   └── CitaFixture.cs
└── Mocks/
    └── MockRepositories.cs
```

## Ejemplo Completo: Testing de Pacientes

### 1. Test del DTO
```csharp
[Fact]
public void PacienteDto_WithValidData_CreatesSuccessfully()
{
    var paciente = new PacienteDto { Id = 1, Primer_Nombre = "Juan" };
    Assert.Equal(1, paciente.Id);
}
```

### 2. Test del UseCase
```csharp
[Fact]
public async Task GetAllPacientes_ReturnsAll()
{
    var mockRepo = new Mock<IPacienteRepository>();
    mockRepo.Setup(r => r.GetAllWithDetailsAsync())
            .ReturnsAsync(PacienteFixture.CreateMultiplePacientes());
    
    var useCase = new GetAllPacientesUseCase(mockRepo.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
}
```

### 3. Test del Controlador
```csharp
[Fact]
public async Task GetPacientes_ReturnsOk()
{
    var mockUseCase = new Mock<GetAllPacientesUseCase>();
    mockUseCase.Setup(u => u.ExecuteAsync())
               .ReturnsAsync(PacienteFixture.CreateMultiplePacientesDto());
    
    var controller = new PacientesController(mockUseCase.Object, ...);
    var result = await controller.GetPacientes();
    
    Assert.IsType<OkObjectResult>(result.Result);
}
```

## Ventajas de Este Enfoque

✅ **Rápido** - Sin acceso a BD, los tests corren en milisegundos
✅ **Aislado** - Cada test es independiente
✅ **Mantenible** - Fácil de entender y modificar
✅ **Confiable** - Resultados determinísticos
✅ **Escalable** - Fácil de agregar más tests
✅ **Documentación** - Los tests documentan el comportamiento esperado

## Recursos

- **xUnit:** https://xunit.net/
- **Moq:** https://github.com/moq/moq4
- **Unit Testing Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices
