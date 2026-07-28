# Mejores Prácticas y Checklist de Testing

## 1. Estructura de un Test Perfecto

```csharp
[Fact] // o [Theory] para tests parametrizados
public async Task MethodName_Scenario_ExpectedResult()
{
    // ARRANGE - Preparar todo lo necesario
    // 1. Crear mocks
    // 2. Configurar comportamiento de mocks
    // 3. Crear datos de prueba
    // 4. Instanciar la clase a testear
    
    // ACT - Ejecutar la acción
    // 1. Llamar al método
    // 2. Capturar el resultado
    
    // ASSERT - Verificar resultados
    // 1. Verificar el resultado
    // 2. Verificar que los mocks fueron llamados correctamente
}
```

## 2. Checklist Antes de Escribir un Test

- [ ] ¿Qué estoy testeando? (método, clase, comportamiento)
- [ ] ¿Cuál es el escenario? (datos válidos, inválidos, excepciones)
- [ ] ¿Cuál es el resultado esperado?
- [ ] ¿Necesito mocks? ¿De qué?
- [ ] ¿Hay dependencias externas? (BD, APIs, etc.)
- [ ] ¿Puedo usar Fixtures para reutilizar datos?

## 3. Tipos de Tests

### Unit Tests (Lo que estamos haciendo)
```csharp
// Testea una unidad de código en aislamiento
[Fact]
public async Task GetPaciente_WithValidId_ReturnsPaciente()
{
    // Mock de dependencias
    var mockRepository = new Mock<IPacienteRepository>();
    var useCase = new GetPacienteByIdUseCase(mockRepository.Object);
    
    // Test
    var result = await useCase.ExecuteAsync(1);
    
    // Verificar
    Assert.NotNull(result);
}
```

### Integration Tests (Opcional)
```csharp
// Testea múltiples componentes juntos
[Fact]
public async Task CreatePaciente_WithValidData_SavesAndReturns()
{
    // Usar una BD en memoria o test database
    var options = new DbContextOptionsBuilder<FisioTrackDbContext>()
        .UseInMemoryDatabase("TestDb")
        .Options;
    
    using (var context = new FisioTrackDbContext(options))
    {
        var repository = new PacienteRepository(context);
        var useCase = new CreatePacienteUseCase(repository, mapper);
        
        var result = await useCase.ExecuteAsync(createDto);
        
        Assert.NotNull(result);
        Assert.True(context.Pacientes.Any(p => p.Id == result.Id));
    }
}
```

## 4. Patrones de Mocking

### Setup Simple
```csharp
mockRepository
    .Setup(r => r.GetByIdAsync(1))
    .ReturnsAsync(paciente);
```

### Setup con It.IsAny
```csharp
mockRepository
    .Setup(r => r.AddAsync(It.IsAny<Paciente>()))
    .ReturnsAsync(paciente);
```

### Setup que lanza excepción
```csharp
mockRepository
    .Setup(r => r.GetByIdAsync(999))
    .ThrowsAsync(new KeyNotFoundException());
```

### Setup con Callback
```csharp
mockRepository
    .Setup(r => r.AddAsync(It.IsAny<Paciente>()))
    .Callback<Paciente>(p => p.Id = 1)
    .ReturnsAsync(paciente);
```

## 5. Patrones de Verificación

### Verificar que fue llamado exactamente una vez
```csharp
mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
```

### Verificar que fue llamado N veces
```csharp
mockRepository.Verify(r => r.AddAsync(It.IsAny<Paciente>()), Times.Exactly(3));
```

### Verificar que NUNCA fue llamado
```csharp
mockRepository.Verify(r => r.DeleteAsync(It.IsAny<int>()), Times.Never);
```

### Verificar que fue llamado al menos una vez
```csharp
mockRepository.Verify(r => r.GetByIdAsync(It.IsAny<int>()), Times.AtLeastOnce);
```

## 6. Assertions Comunes

```csharp
// Verificar que no es nulo
Assert.NotNull(result);

// Verificar que es nulo
Assert.Null(result);

// Verificar igualdad
Assert.Equal(expected, actual);

// Verificar que es verdadero/falso
Assert.True(condition);
Assert.False(condition);

// Verificar tipo
Assert.IsType<OkObjectResult>(result);
Assert.IsAssignableFrom<IEnumerable<PacienteDto>>(result);

// Verificar colecciones
Assert.Empty(collection);
Assert.NotEmpty(collection);
Assert.Single(collection);
Assert.Equal(5, collection.Count());

// Verificar excepciones
await Assert.ThrowsAsync<ArgumentNullException>(() => method());
Assert.Throws<InvalidOperationException>(() => method());

// Verificar rango
Assert.InRange(value, min, max);

// Verificar que contiene
Assert.Contains("text", result);
```

## 7. Fixtures - Reutilizar Datos

### Crear un Fixture
```csharp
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
```

### Usar el Fixture
```csharp
[Fact]
public async Task CreatePaciente_WithValidData_Succeeds()
{
    var paciente = PacienteFixture.CreateValidPaciente();
    // ... usar paciente en el test
}
```

## 8. Tests Parametrizados

```csharp
[Theory]
[InlineData(1, "Juan")]
[InlineData(2, "María")]
[InlineData(3, "Carlos")]
public void GetPaciente_WithDifferentIds_ReturnsCorrectName(int id, string expectedName)
{
    var paciente = PacienteFixture.CreateValidPaciente(id);
    Assert.Equal(expectedName, paciente.Primer_Nombre);
}
```

## 9. Nombres de Tests Descriptivos

### ❌ MALO
```csharp
[Fact]
public void Test1() { }

[Fact]
public void GetPaciente() { }

[Fact]
public void CreatePaciente_Works() { }
```

### ✅ BUENO
```csharp
[Fact]
public void GetPaciente_WithValidId_ReturnsPaciente() { }

[Fact]
public void CreatePaciente_WithNullDto_ThrowsArgumentNullException() { }

[Fact]
public void UpdatePaciente_WithInvalidId_ReturnsBadRequest() { }
```

## 10. Evitar Errores Comunes

### ❌ NO hacer esto

```csharp
// 1. Acceder a Infrastructure
[Fact]
public void Test()
{
    var dbContext = new FisioTrackDbContext(); // ❌ NO
    var repository = new PacienteRepository(dbContext); // ❌ NO
}

// 2. Testear múltiples cosas en un test
[Fact]
public async Task CreateAndUpdatePaciente_Works()
{
    // Testea crear Y actualizar - ❌ NO
}

// 3. No verificar mocks
[Fact]
public async Task GetPaciente_ReturnsData()
{
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);
    
    var useCase = new GetPacienteByIdUseCase(mockRepository.Object);
    var result = await useCase.ExecuteAsync(1);
    
    Assert.NotNull(result);
    // ❌ No verificó que el mock fue llamado
}

// 4. Nombres genéricos
[Fact]
public void Test() { } // ❌ NO

// 5. Tests lentos
[Fact]
public void Test()
{
    Thread.Sleep(5000); // ❌ NO - Los tests deben ser rápidos
}
```

### ✅ HACER esto

```csharp
// 1. Usar Mocks
[Fact]
public async Task GetPaciente_WithValidId_ReturnsPaciente()
{
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);
    
    var useCase = new GetPacienteByIdUseCase(mockRepository.Object);
    var result = await useCase.ExecuteAsync(1);
    
    Assert.NotNull(result);
    mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once); // ✅ Verificar
}

// 2. Un test = un comportamiento
[Fact]
public async Task CreatePaciente_WithValidData_Succeeds() { }

[Fact]
public async Task UpdatePaciente_WithValidData_Succeeds() { }

// 3. Nombres descriptivos
[Fact]
public async Task GetPaciente_WithValidId_ReturnsPaciente() { }

// 4. Tests rápidos
[Fact]
public async Task GetPaciente_WithValidId_ReturnsPaciente()
{
    // Sin delays, sin acceso a BD
}
```

## 11. Cobertura de Tests

### Qué testear

```
✅ Casos exitosos (happy path)
✅ Casos de error (validaciones)
✅ Excepciones
✅ Valores nulos
✅ Valores límite
✅ Comportamiento de mocks
```

### Qué NO testear

```
❌ Métodos privados (testea los públicos)
❌ Librerías externas (confía en ellas)
❌ Código de terceros
❌ Detalles de implementación
```

## 12. Ejecutar Tests

```bash
# Ejecutar todos
dotnet test

# Ejecutar un archivo específico
dotnet test --filter "FullyQualifiedName~PacientesControllerTests"

# Ejecutar una clase específica
dotnet test --filter "FullyQualifiedName~PacientesControllerTests.GetPacientes_WithValidData_ReturnsAllPacientes"

# Con cobertura
dotnet test /p:CollectCoverage=true

# Verbose
dotnet test --verbosity detailed

# Watch mode (ejecuta tests automáticamente al guardar)
dotnet watch test
```

## 13. Organización de Carpetas

```
FisioTrackWeb.Test/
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
│   │   │   ├── GetAllCitasUseCaseTests.cs
│   │   │   ├── CreateCitaUseCaseTests.cs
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

## 14. Objetivo de Cobertura

```
Mínimo: 70%
Bueno: 80%
Excelente: 90%+

Enfócate en:
1. Controladores (80%+)
2. UseCases (90%+)
3. DTOs (100%)
4. Servicios (85%+)
```

## 15. Recursos Útiles

- **xUnit Docs:** https://xunit.net/
- **Moq Docs:** https://github.com/moq/moq4
- **Unit Testing Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices
- **AAA Pattern:** https://www.arrangeactassert.com/
