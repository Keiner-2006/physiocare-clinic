# Guía Detallada de Testing - Respuestas a Preguntas Comunes

## 1. ¿Cómo testear Controladores sin acceder a Infrastructure?

### Respuesta: Usar Mocks de los UseCases

```csharp
// ❌ INCORRECTO - Accede a Infrastructure
[Fact]
public async Task GetPacientes_ReturnsOk()
{
    var dbContext = new FisioTrackDbContext(); // ❌ NO HACER ESTO
    var controller = new PacientesController(dbContext);
    var result = await controller.GetPacientes();
}

// ✅ CORRECTO - Usa Mocks
[Fact]
public async Task GetPacientes_ReturnsOk()
{
    var mockUseCase = new Mock<GetAllPacientesUseCase>();
    mockUseCase.Setup(u => u.ExecuteAsync()).ReturnsAsync(new List<PacienteDto>());
    
    var controller = new PacientesController(mockUseCase.Object, ...);
    var result = await controller.GetPacientes();
    
    Assert.IsType<OkObjectResult>(result.Result);
}
```

**Ventajas:**
- ✅ Tests rápidos (sin BD)
- ✅ Tests aislados (sin dependencias externas)
- ✅ Fácil de mantener
- ✅ Puedes simular errores

**Ver ejemplo completo:** `PacientesControllerTests.cs`

---

## 2. ¿Cómo testear UseCases sin acceder a Infrastructure?

### Respuesta: Usar Mocks de Repositorios

```csharp
// ❌ INCORRECTO - Accede a Infrastructure
[Fact]
public async Task GetAllPacientes_ReturnsAll()
{
    var repository = new PacienteRepository(dbContext); // ❌ NO HACER ESTO
    var useCase = new GetAllPacientesUseCase(repository);
    var result = await useCase.ExecuteAsync();
}

// ✅ CORRECTO - Usa Mocks
[Fact]
public async Task GetAllPacientes_ReturnsAll()
{
    var mockRepository = new Mock<IPacienteRepository>();
    var mockMapper = new Mock<IMapper>();
    
    var pacientes = new List<Paciente> { /* datos */ };
    mockRepository.Setup(r => r.GetAllWithDetailsAsync()).ReturnsAsync(pacientes);
    
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
}
```

**Ventajas:**
- ✅ Tests independientes de la BD
- ✅ Puedes testear casos de error
- ✅ Tests determinísticos

**Ver ejemplo completo:** `GetAllPacientesUseCaseTests.cs`

---

## 3. ¿Cómo testear DTOs?

### Respuesta: Validar propiedades y comportamiento

```csharp
// ✅ CORRECTO - Testear DTOs
[Fact]
public void PacienteDto_WithValidData_CreatesSuccessfully()
{
    var paciente = new PacienteDto
    {
        Id = 1,
        Primer_Nombre = "Juan",
        // ... otras propiedades
    };

    Assert.NotNull(paciente);
    Assert.Equal(1, paciente.Id);
    Assert.Equal("Juan", paciente.Primer_Nombre);
}

[Fact]
public void PacienteDto_AllowsNullableFields()
{
    var paciente = new PacienteDto
    {
        Segundo_Nombre = null, // Nullable
        Direccion = null,      // Nullable
    };

    Assert.Null(paciente.Segundo_Nombre);
    Assert.Null(paciente.Direccion);
}
```

**Ventajas:**
- ✅ Valida estructura de datos
- ✅ Documenta propiedades esperadas
- ✅ Detecta cambios accidentales

**Ver ejemplo completo:** `PacienteDtoTests.cs`

---

## 4. ¿Cómo usar Fixtures para reutilizar datos?

### Respuesta: Crear clases con métodos estáticos

```csharp
// ✅ CORRECTO - Usar Fixtures
public class PacienteFixture
{
    public static Paciente CreateValidPaciente(int id = 1)
    {
        return new Paciente
        {
            Id = id,
            Numero_Documento = "123456789",
            Primer_Nombre = "Juan",
            // ... datos completos
        };
    }
}

// En tus tests:
[Fact]
public async Task CreatePaciente_WithValidData_Succeeds()
{
    var paciente = PacienteFixture.CreateValidPaciente();
    // ... usar paciente en el test
}
```

**Ventajas:**
- ✅ Reutilizable en múltiples tests
- ✅ Datos consistentes
- ✅ Fácil de mantener

**Ver ejemplo completo:** `PacienteFixture.cs`

---

## 5. Estructura de Carpetas Recomendada

```
FisioTrackWeb.Test/
├── TESTING_GUIDE.md                    ← Guía general
├── TESTING_DETAILED_GUIDE.md           ← Este archivo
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
│   │   │   └── ...
│   │   └── ...
│   └── DTOs/
│       ├── PacienteDtoTests.cs
│       ├── CitaDtoTests.cs
│       └── ...
├── Fixtures/
│   ├── PacienteFixture.cs
│   ├── CitaFixture.cs
│   └── ...
└── Mocks/
    ├── MockRepositories.cs
    └── MockServices.cs
```

---

## 6. Patrón AAA (Arrange-Act-Assert)

Todos los tests deben seguir este patrón:

```csharp
[Fact]
public async Task MethodName_Scenario_ExpectedResult()
{
    // ARRANGE - Preparar datos y mocks
    var mockRepository = new Mock<IPacienteRepository>();
    var mockMapper = new Mock<IMapper>();
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    
    var pacientes = new List<Paciente> { /* datos */ };
    mockRepository.Setup(r => r.GetAllWithDetailsAsync()).ReturnsAsync(pacientes);
    
    // ACT - Ejecutar la acción
    var result = await useCase.ExecuteAsync();
    
    // ASSERT - Verificar resultados
    Assert.NotNull(result);
    Assert.Equal(pacientes.Count, result.Count());
    mockRepository.Verify(r => r.GetAllWithDetailsAsync(), Times.Once);
}
```

---

## 7. Convenciones de Nombres para Tests

```
[MethodName]_[Scenario]_[ExpectedResult]

Ejemplos:
✅ GetPacientes_WithValidData_ReturnsAllPacientes
✅ CreatePaciente_WithNullDto_ThrowsArgumentNullException
✅ UpdatePaciente_WithInvalidId_ReturnsBadRequest
✅ DeletePaciente_WhenNotFound_ReturnsNotFound
✅ GetPaciente_WithValidId_ReturnsOkWithPaciente
```

---

## 8. Verificación de Mocks

```csharp
// Verificar que un método fue llamado exactamente una vez
mockRepository.Verify(r => r.GetAllWithDetailsAsync(), Times.Once);

// Verificar que un método fue llamado exactamente N veces
mockRepository.Verify(r => r.AddAsync(It.IsAny<Paciente>()), Times.Exactly(3));

// Verificar que un método NUNCA fue llamado
mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);

// Verificar que un método fue llamado al menos una vez
mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.AtLeastOnce);
```

---

## 9. Testear Casos de Error

```csharp
[Fact]
public async Task GetPaciente_WithInvalidId_ReturnsNotFound()
{
    // ARRANGE
    var mockUseCase = new Mock<GetPacienteByIdUseCase>();
    mockUseCase.Setup(u => u.ExecuteAsync(999)).ReturnsAsync((PacienteDto)null);
    
    var controller = new PacientesController(mockUseCase.Object, ...);
    
    // ACT
    var result = await controller.GetPaciente(999);
    
    // ASSERT
    Assert.IsType<NotFoundResult>(result.Result);
}

[Fact]
public async Task CreatePaciente_WithDuplicateDocumento_ThrowsException()
{
    // ARRANGE
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository
        .Setup(r => r.AddAsync(It.IsAny<Paciente>()))
        .ThrowsAsync(new InvalidOperationException("Duplicate"));
    
    var useCase = new CreatePacienteUseCase(mockRepository.Object, mockMapper.Object);
    
    // ACT & ASSERT
    await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.ExecuteAsync(dto));
}
```

---

## 10. Ejecutar Tests

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar tests de un archivo específico
dotnet test --filter "FullyQualifiedName~PacientesControllerTests"

# Ejecutar tests con cobertura
dotnet test /p:CollectCoverage=true

# Ejecutar tests en modo verbose
dotnet test --verbosity detailed
```

---

## 11. Checklist para Escribir Buenos Tests

- [ ] El test tiene un nombre descriptivo (AAA pattern)
- [ ] El test es independiente (no depende de otros tests)
- [ ] El test no accede a Infrastructure (usa Mocks)
- [ ] El test verifica un solo comportamiento
- [ ] El test es rápido (< 1 segundo)
- [ ] El test es determinístico (siempre pasa o siempre falla)
- [ ] El test verifica tanto casos exitosos como de error
- [ ] El test verifica que los mocks fueron llamados correctamente

---

## 12. Próximos Pasos

1. **Crear tests para todos los controladores:**
   - CitasController
   - FisioterapeutasController
   - EspecialidadesController
   - etc.

2. **Crear tests para todos los UseCases:**
   - GetAllCitasUseCase
   - CreateCitaUseCase
   - UpdateCitaStatusUseCase
   - etc.

3. **Crear Fixtures para todas las entidades:**
   - CitaFixture
   - FisioterapeutaFixture
   - EspecialidadFixture
   - etc.

4. **Considerar Integration Tests:**
   - Testear flujos completos (Controller → UseCase → Mock Repository)
   - Testear mapeos de AutoMapper
   - Testear validaciones

---

## Recursos Útiles

- **xUnit Documentation:** https://xunit.net/
- **Moq Documentation:** https://github.com/moq/moq4
- **Unit Testing Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices
