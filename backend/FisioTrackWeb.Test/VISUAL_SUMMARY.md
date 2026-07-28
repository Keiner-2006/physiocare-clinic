# Testing en FisioTrackWeb - Resumen Visual

## 🎯 El Objetivo

Testear tu backend **sin acceder a Infrastructure (sin BD)** usando **Mocks**.

---

## 🏗️ Arquitectura de Tu Proyecto

```
┌─────────────────────────────────────────────────────────────┐
│                    API (Controllers)                        │
│  PacientesController, CitasController, etc.                 │
└────────────────────────┬────────────────────────────────────┘
                         │ (inyecta)
┌────────────────────────▼────────────────────────────────────┐
│              Application (UseCases)                         │
│  GetAllPacientesUseCase, CreatePacienteUseCase, etc.        │
└────────────────────────┬────────────────────────────────────┘
                         │ (inyecta)
┌────────────────────────▼────────────────────────────────────┐
│              Domain (Ports/Interfaces)                      │
│  IPacienteRepository, ICitaRepository, etc.                 │
└────────────────────────┬────────────────────────────────────┘
                         │ (implementa)
┌────────────────────────▼────────────────────────────────────┐
│         Infrastructure (Repositories + BD)                  │
│  PacienteRepository, FisioTrackDbContext, etc.              │
│  ❌ NO ACCEDER AQUÍ EN LOS TESTS                            │
└─────────────────────────────────────────────────────────────┘
```

---

## 🧪 Cómo Testear Sin Acceder a Infrastructure

### Opción ❌ INCORRECTA

```csharp
[Fact]
public async Task GetPacientes_ReturnsAll()
{
    // ❌ Accede a Infrastructure
    var dbContext = new FisioTrackDbContext();
    var repository = new PacienteRepository(dbContext);
    var useCase = new GetAllPacientesUseCase(repository, mapper);
    
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
}
```

**Problemas:**
- ❌ Lento (acceso a BD)
- ❌ Frágil (depende de BD)
- ❌ No aislado (depende de estado externo)
- ❌ Difícil de mantener

---

### Opción ✅ CORRECTA

```csharp
[Fact]
public async Task GetPacientes_ReturnsAll()
{
    // ✅ Usa Mocks
    var mockRepository = new Mock<IPacienteRepository>();
    var mockMapper = new Mock<IMapper>();
    
    var pacientes = new List<Paciente> { /* datos */ };
    mockRepository.Setup(r => r.GetAllWithDetailsAsync())
                  .ReturnsAsync(pacientes);
    
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
    mockRepository.Verify(r => r.GetAllWithDetailsAsync(), Times.Once);
}
```

**Ventajas:**
- ✅ Rápido (sin BD)
- ✅ Robusto (sin dependencias externas)
- ✅ Aislado (sin estado externo)
- ✅ Fácil de mantener

---

## 📊 Tres Niveles de Testing

### 1️⃣ Testing de DTOs (Más Fácil)

```csharp
[Fact]
public void PacienteDto_WithValidData_CreatesSuccessfully()
{
    var paciente = new PacienteDto 
    { 
        Id = 1, 
        Primer_Nombre = "Juan" 
    };
    
    Assert.Equal(1, paciente.Id);
}
```

**Complejidad:** ⭐ (Muy fácil)
**Tiempo:** 5 minutos
**Archivo:** `UnitTests/DTOs/PacienteDtoTests.cs`

---

### 2️⃣ Testing de UseCases (Intermedio)

```csharp
[Fact]
public async Task GetAllPacientes_ReturnsAll()
{
    // Mock del repositorio
    var mockRepository = new Mock<IPacienteRepository>();
    mockRepository.Setup(r => r.GetAllWithDetailsAsync())
                  .ReturnsAsync(new List<Paciente> { /* datos */ });
    
    var useCase = new GetAllPacientesUseCase(mockRepository.Object, mockMapper.Object);
    var result = await useCase.ExecuteAsync();
    
    Assert.NotNull(result);
}
```

**Complejidad:** ⭐⭐ (Intermedio)
**Tiempo:** 10 minutos
**Archivo:** `UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs`

---

### 3️⃣ Testing de Controladores (Más Difícil)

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

**Complejidad:** ⭐⭐⭐ (Más difícil)
**Tiempo:** 15 minutos
**Archivo:** `UnitTests/Controllers/PacientesControllerTests.cs`

---

## 🔄 Patrón AAA (Arrange-Act-Assert)

Todos los tests siguen este patrón:

```
┌─────────────────────────────────────────────────────────────┐
│ ARRANGE - Preparar                                          │
│ • Crear mocks                                               │
│ • Configurar comportamiento                                 │
│ • Crear datos de prueba                                     │
│ • Instanciar la clase a testear                             │
└─────────────────────────────────────────────────────────────┘
                         ↓
┌─────────────────────────────────────────────────────────────┐
│ ACT - Ejecutar                                              │
│ • Llamar al método                                          │
│ • Capturar el resultado                                     │
└─────────────────────────────────────────────────────────────┘
                         ↓
┌─────────────────────────────────────────────────────────────┐
│ ASSERT - Verificar                                          │
│ • Verificar el resultado                                    │
│ • Verificar que los mocks fueron llamados                   │
└─────────────────────────────────────────────────────────────┘
```

---

## 📁 Estructura de Carpetas

```
FisioTrackWeb.Test/
│
├── 📚 Documentación
│   ├── INDEX.md                    ← Índice de archivos
│   ├── TESTING_GUIDE.md            ← Guía general
│   ├── TESTING_DETAILED_GUIDE.md   ← Respuestas detalladas
│   ├── TESTING_SUMMARY.md          ← Resumen ejecutivo
│   ├── BEST_PRACTICES.md           ← Mejores prácticas
│   └── IMPLEMENTATION_PLAN.md      ← Plan de acción
│
├── 🧪 Tests
│   └── UnitTests/
│       ├── Controllers/
│       │   ├── PacientesControllerTests.cs
│       │   └── CitasControllerAdvancedTests.cs
│       ├── UseCases/
│       │   ├── Pacientes/
│       │   │   ├── GetAllPacientesUseCaseTests.cs
│       │   │   └── CreatePacienteUseCaseTests.cs
│       │   └── Citas/
│       │       ├── GetAllCitasUseCaseTests.cs
│       │       └── CreateCitaUseCaseAdvancedTests.cs
│       └── DTOs/
│           └── PacienteDtoTests.cs
│
├── 🔧 Utilidades
│   ├── Fixtures/
│   │   ├── PacienteFixture.cs
│   │   └── CitaFixture.cs
│   └── Mocks/
│       └── MockRepositories.cs
```

---

## 🚀 Cómo Empezar

### Paso 1: Leer (30 minutos)
```
1. TESTING_SUMMARY.md (5 min)
2. TESTING_GUIDE.md (10 min)
3. BEST_PRACTICES.md (15 min)
```

### Paso 2: Entender (25 minutos)
```
1. PacienteDtoTests.cs (5 min)
2. GetAllPacientesUseCaseTests.cs (10 min)
3. PacientesControllerTests.cs (10 min)
```

### Paso 3: Ejecutar (2 minutos)
```bash
dotnet test
```

### Paso 4: Crear (10-15 minutos por test)
```
1. Copia el patrón de un test de ejemplo
2. Adapta para tu caso de uso
3. Ejecuta dotnet test
4. Verifica que pase
```

---

## 📊 Flujo de Testing

```
┌─────────────────────────────────────────────────────────────┐
│ Test                                                        │
├─────────────────────────────────────────────────────────────┤
│                                                             │
│  1. ARRANGE                                                 │
│     ├── Crear Mock<IPacienteRepository>                    │
│     ├── Setup: mockRepository.Setup(...)                   │
│     └── Crear useCase con mock                             │
│                                                             │
│  2. ACT                                                     │
│     └── var result = await useCase.ExecuteAsync()          │
│                                                             │
│  3. ASSERT                                                  │
│     ├── Assert.NotNull(result)                             │
│     └── mockRepository.Verify(...)                         │
│                                                             │
└─────────────────────────────────────────────────────────────┘
```

---

## 🎯 Convención de Nombres

```
[MethodName]_[Scenario]_[ExpectedResult]

Ejemplos:
✅ GetPacientes_WithValidData_ReturnsAllPacientes
✅ CreatePaciente_WithNullDto_ThrowsArgumentNullException
✅ UpdatePaciente_WithInvalidId_ReturnsBadRequest
✅ DeletePaciente_WhenNotFound_ReturnsNotFound
```

---

## 📈 Cobertura de Tests

```
Objetivo: 80%+

Prioridad Alta:
├── Controladores (80%+)
├── UseCases (90%+)
└── DTOs (100%)

Prioridad Media:
├── Servicios (85%+)
└── Validaciones (90%+)

Prioridad Baja:
├── Mapeos (80%+)
└── Configuración (70%+)
```

---

## ✅ Checklist de Implementación

### Fase 1: DTOs
- [ ] PacienteDtoTests.cs ✅
- [ ] CitaDtoTests.cs
- [ ] FisioterapeutaDtoTests.cs
- [ ] EspecialidadDtoTests.cs

### Fase 2: Fixtures
- [ ] PacienteFixture.cs ✅
- [ ] CitaFixture.cs ✅
- [ ] FisioterapeutaFixture.cs
- [ ] EspecialidadFixture.cs

### Fase 3: UseCases
- [ ] GetAllPacientesUseCaseTests.cs ✅
- [ ] CreatePacienteUseCaseTests.cs ✅
- [ ] GetAllCitasUseCaseTests.cs ✅
- [ ] CreateCitaUseCaseAdvancedTests.cs ✅
- [ ] Otros UseCases...

### Fase 4: Controladores
- [ ] PacientesControllerTests.cs ✅
- [ ] CitasControllerAdvancedTests.cs ✅
- [ ] Otros Controladores...

---

## 🔑 Conceptos Clave

### Mock
Un objeto falso que simula el comportamiento de un objeto real.

```csharp
var mockRepository = new Mock<IPacienteRepository>();
```

### Setup
Configurar el comportamiento del mock.

```csharp
mockRepository.Setup(r => r.GetByIdAsync(1))
              .ReturnsAsync(paciente);
```

### Verify
Verificar que el mock fue llamado correctamente.

```csharp
mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
```

### Fixture
Datos de prueba reutilizables.

```csharp
var paciente = PacienteFixture.CreateValidPaciente();
```

---

## 📞 Preguntas Rápidas

**P: ¿Por dónde empiezo?**
R: Lee `TESTING_SUMMARY.md` (5 min) y ejecuta `dotnet test`

**P: ¿Cómo creo un test?**
R: Copia el patrón de `PacienteDtoTests.cs` o `GetAllPacientesUseCaseTests.cs`

**P: ¿Qué es un Mock?**
R: Un objeto falso que simula el comportamiento de un objeto real

**P: ¿Por qué no acceder a Infrastructure?**
R: Porque los tests serían lentos, frágiles y difíciles de mantener

**P: ¿Cuántos tests debo escribir?**
R: Suficientes para cubrir casos exitosos, de error y validaciones

---

## 🎓 Recursos

- **xUnit:** https://xunit.net/
- **Moq:** https://github.com/moq/moq4
- **Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices

---

## 🏁 Resumen

Tienes:
- ✅ 6 guías de documentación
- ✅ 6 tests de ejemplo
- ✅ 2 fixtures reutilizables
- ✅ 1 utilidad de mocks comunes
- ✅ Un plan de implementación completo

**Ahora es tu turno de crear más tests siguiendo estos patrones.**

¡Buena suerte! 🚀
