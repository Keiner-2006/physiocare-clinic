# Guía Completa de Testing en FisioTrackWeb

## Arquitectura del Proyecto

Tu proyecto sigue una arquitectura limpia con capas:
- **FisioTrackWeb.Api**: Controladores (Controllers)
- **FisioTrackWeb.Application**: Casos de uso (UseCases), DTOs, Servicios
- **FisioTrackWeb.Domain**: Entidades, Puertos (Interfaces)
- **FisioTrackWeb.Infrastructure**: Implementación de repositorios, acceso a BD

## Principios de Testing

### 1. **NO hacer referencia a Infrastructure en los tests**
- Los tests deben ser independientes de la base de datos
- Usar Mocks para simular repositorios
- Usar Mocks para simular servicios externos

### 2. **Niveles de Testing**

```
┌─────────────────────────────────────────┐
│  Integration Tests (Opcional)           │
│  - Prueba controlador + UseCase + Mocks │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Unit Tests - Controllers               │
│  - Prueba lógica del controlador        │
│  - Mock de UseCases                     │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Unit Tests - UseCases                  │
│  - Prueba lógica de negocio             │
│  - Mock de Repositorios                 │
│  - Mock de Servicios                    │
└─────────────────────────────────────────┘
                    ↓
┌─────────────────────────────────────────┐
│  Unit Tests - DTOs                      │
│  - Validación de mapeos                 │
│  - Validación de propiedades            │
└─────────────────────────────────────────┘
```

## Estructura de Carpetas Recomendada

```
FisioTrackWeb.Test/
├── TESTING_GUIDE.md
├── UnitTests/
│   ├── Controllers/
│   │   ├── PacientesControllerTests.cs
│   │   ├── CitasControllerTests.cs
│   │   └── ...
│   ├── UseCases/
│   │   ├── Pacientes/
│   │   │   ├── GetAllPacientesUseCaseTests.cs
│   │   │   ├── CreatePacienteUseCaseTests.cs
│   │   │   └── ...
│   │   ├── Citas/
│   │   └── ...
│   └── DTOs/
│       ├── PacienteDtoTests.cs
│       └── ...
├── Fixtures/
│   ├── PacienteFixture.cs
│   ├── CitaFixture.cs
│   └── ...
└── Mocks/
    ├── MockRepositories.cs
    └── MockServices.cs
```

## Patrón AAA (Arrange-Act-Assert)

Todos los tests deben seguir este patrón:

```csharp
[Fact]
public async Task GetPacientes_ShouldReturnAllPacientes()
{
    // ARRANGE - Preparar datos y mocks
    var mockRepository = new Mock<IPacienteRepository>();
    var mockMapper = new Mock<IMapper>();
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    
    // ACT - Ejecutar la acción
    var result = await useCase.ExecuteAsync();
    
    // ASSERT - Verificar resultados
    Assert.NotNull(result);
}
```

## Dependencias Necesarias

Ya tienes en tu .csproj:
- ✅ xunit (Framework de testing)
- ✅ Moq (Mocking)
- ✅ Microsoft.NET.Test.Sdk

Opcional pero recomendado:
- FluentAssertions (Assertions más legibles)
- AutoFixture (Generación de datos de prueba)

## Convenciones de Nombres

```
[MethodName]_[Scenario]_[ExpectedResult]

Ejemplos:
- GetPacientes_WithValidData_ReturnsAllPacientes
- CreatePaciente_WithNullDto_ThrowsArgumentNullException
- UpdatePaciente_WithInvalidId_ReturnsBadRequest
```

## Próximos Pasos

1. Ver ejemplos en:
   - `PacientesControllerTests.cs` - Testing de Controladores
   - `GetAllPacientesUseCaseTests.cs` - Testing de UseCases
   - `PacienteDtoTests.cs` - Testing de DTOs

2. Crear fixtures para datos de prueba reutilizables

3. Implementar tests para todos los controladores y casos de uso
