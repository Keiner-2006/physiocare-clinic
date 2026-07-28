# Quick Start - Testing en FisioTrackWeb

## ⚡ 5 Minutos para Empezar

### 1. Ejecuta los tests de ejemplo
```bash
cd C:\Users\KEINER ARIAS\source\repos\FisioTrackWeb
dotnet test
```

**Resultado esperado:** Todos los tests pasan ✅

---

### 2. Abre un test de ejemplo
Abre: `FisioTrackWeb.Test/UnitTests/DTOs/PacienteDtoTests.cs`

**Observa:**
- Estructura simple
- Patrón AAA (Arrange-Act-Assert)
- Assertions claras

---

### 3. Copia el patrón
```csharp
[Fact]
public void PacienteDto_WithValidData_CreatesSuccessfully()
{
    // ARRANGE
    var paciente = new PacienteDto { Id = 1, Primer_Nombre = "Juan" };
    
    // ACT
    // (nada que hacer aquí para DTOs)
    
    // ASSERT
    Assert.Equal(1, paciente.Id);
}
```

---

### 4. Crea tu primer test
Copia este patrón y adapta para tu DTO:

```csharp
[Fact]
public void CitaDto_WithValidData_CreatesSuccessfully()
{
    // ARRANGE
    var cita = new CitaDto 
    { 
        Id = 1, 
        Estado = "Programada",
        Duracion = 45
    };
    
    // ACT
    // (nada que hacer aquí para DTOs)
    
    // ASSERT
    Assert.Equal(1, cita.Id);
    Assert.Equal("Programada", cita.Estado);
    Assert.Equal(45, cita.Duracion);
}
```

---

### 5. Ejecuta tu test
```bash
dotnet test --filter "CitaDtoTests"
```

**Resultado esperado:** Tu test pasa ✅

---

## 🎯 Próximos 30 Minutos

### Paso 1: Entender UseCases (10 minutos)
Abre: `FisioTrackWeb.Test/UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs`

**Observa:**
- Cómo crear mocks
- Cómo hacer setup
- Cómo verificar

---

### Paso 2: Crear un test de UseCase (15 minutos)
Copia este patrón:

```csharp
[Fact]
public async Task GetAllCitas_ReturnsAll()
{
    // ARRANGE
    var mockRepository = new Mock<ICitaRepository>();
    var mockMapper = new Mock<IMapper>();
    
    var citas = new List<Cita> 
    { 
        new Cita { Id = 1, Estado = "Programada" },
        new Cita { Id = 2, Estado = "Completada" }
    };
    
    mockRepository.Setup(r => r.GetAllAsync())
                  .ReturnsAsync(citas);
    
    var citasDto = new List<CitaDto>
    {
        new CitaDto { Id = 1, Estado = "Programada" },
        new CitaDto { Id = 2, Estado = "Completada" }
    };
    
    mockMapper.Setup(m => m.Map<IEnumerable<CitaDto>>(It.IsAny<IEnumerable<Cita>>()))
              .Returns(citasDto);
    
    var useCase = new GetAllCitasUseCase(mockRepository.Object, mockMapper.Object);
    
    // ACT
    var result = await useCase.ExecuteAsync();
    
    // ASSERT
    Assert.NotNull(result);
    Assert.Equal(2, result.Count());
    mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
}
```

---

### Paso 3: Ejecuta tu test
```bash
dotnet test --filter "GetAllCitasUseCaseTests"
```

**Resultado esperado:** Tu test pasa ✅

---

## 🎓 Próxima Hora

### Paso 1: Entender Controladores (15 minutos)
Abre: `FisioTrackWeb.Test/UnitTests/Controllers/PacientesControllerTests.cs`

**Observa:**
- Cómo mockear UseCases
- Cómo testear HTTP status codes
- Cómo verificar resultados

---

### Paso 2: Crear un test de Controlador (30 minutos)
Copia este patrón:

```csharp
[Fact]
public async Task GetCitas_ReturnsOk()
{
    // ARRANGE
    var mockUseCase = new Mock<GetAllCitasUseCase>();
    var citas = new List<CitaDto>
    {
        new CitaDto { Id = 1, Estado = "Programada" },
        new CitaDto { Id = 2, Estado = "Completada" }
    };
    
    mockUseCase.Setup(u => u.ExecuteAsync())
               .ReturnsAsync(citas);
    
    var controller = new CitasController(
        mockUseCase.Object,
        new Mock<GetCitaByIdUseCase>().Object,
        new Mock<CreateCitaUseCase>().Object,
        new Mock<UpdateCitaStatusUseCase>().Object,
        new Mock<GetCitasByPacienteUseCase>().Object,
        new Mock<UpdateDiagnosticoUseCase>().Object
    );
    
    // ACT
    var result = await controller.GetCitas();
    
    // ASSERT
    var okResult = Assert.IsType<OkObjectResult>(result.Result);
    Assert.Equal(200, okResult.StatusCode);
    
    var returnedCitas = Assert.IsAssignableFrom<IEnumerable<CitaDto>>(okResult.Value);
    Assert.Equal(2, returnedCitas.Count());
    
    mockUseCase.Verify(u => u.ExecuteAsync(), Times.Once);
}
```

---

### Paso 3: Ejecuta tu test
```bash
dotnet test --filter "CitasControllerTests"
```

**Resultado esperado:** Tu test pasa ✅

---

## 📚 Documentación Completa

Cuando necesites más detalles, lee:

1. **VISUAL_SUMMARY.md** - Resumen visual (5 min)
2. **TESTING_SUMMARY.md** - Resumen ejecutivo (10 min)
3. **TESTING_GUIDE.md** - Guía general (15 min)
4. **BEST_PRACTICES.md** - Mejores prácticas (20 min)
5. **TESTING_DETAILED_GUIDE.md** - Respuestas detalladas (30 min)
6. **IMPLEMENTATION_PLAN.md** - Plan de acción (15 min)

---

## 🔑 Conceptos Clave en 1 Minuto

### Mock
```csharp
var mockRepository = new Mock<IPacienteRepository>();
```
Un objeto falso que simula el comportamiento real.

### Setup
```csharp
mockRepository.Setup(r => r.GetByIdAsync(1))
              .ReturnsAsync(paciente);
```
Configura qué devuelve el mock cuando se llama.

### Verify
```csharp
mockRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
```
Verifica que el mock fue llamado correctamente.

### Fixture
```csharp
var paciente = PacienteFixture.CreateValidPaciente();
```
Datos de prueba reutilizables.

---

## 🚀 Comandos Útiles

```bash
# Ejecutar todos los tests
dotnet test

# Ejecutar un archivo específico
dotnet test --filter "FullyQualifiedName~PacienteDtoTests"

# Ejecutar con cobertura
dotnet test /p:CollectCoverage=true

# Ejecutar en modo verbose
dotnet test --verbosity detailed

# Watch mode (ejecuta tests automáticamente)
dotnet watch test
```

---

## ✅ Checklist Rápido

- [ ] Ejecuté `dotnet test` ✅
- [ ] Leí `VISUAL_SUMMARY.md`
- [ ] Leí `TESTING_SUMMARY.md`
- [ ] Entendí el patrón AAA
- [ ] Creé mi primer test de DTO
- [ ] Creé mi primer test de UseCase
- [ ] Creé mi primer test de Controlador
- [ ] Todos mis tests pasan ✅

---

## 🎯 Objetivo Final

Crear tests para:
- ✅ Todos los DTOs
- ✅ Todos los UseCases
- ✅ Todos los Controladores
- ✅ Alcanzar 80%+ de cobertura

---

## 💡 Tips

1. **Copia y adapta** - No reinventes la rueda, copia los patrones
2. **Un test = un comportamiento** - No testees múltiples cosas en un test
3. **Nombres descriptivos** - El nombre debe decir qué testea
4. **Rápido** - Los tests deben correr en milisegundos
5. **Independiente** - Un test no debe depender de otro

---

## 🆘 Si Algo No Funciona

### Error: "Cannot resolve symbol"
**Solución:** Asegúrate de tener los `using` correctos:
```csharp
using Moq;
using Xunit;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.UseCases.Pacientes;
```

### Error: "Test not found"
**Solución:** Asegúrate de que la clase tiene `[Fact]` o `[Theory]`:
```csharp
[Fact]
public void MyTest() { }
```

### Error: "Mock setup failed"
**Solución:** Asegúrate de que el setup coincide con la llamada:
```csharp
// Setup
mockRepository.Setup(r => r.GetByIdAsync(1))
              .ReturnsAsync(paciente);

// Llamada
var result = await repository.GetByIdAsync(1); // ✅ Coincide
```

---

## 📞 Preguntas Rápidas

**P: ¿Cuánto tiempo toma escribir un test?**
R: 5-15 minutos dependiendo de la complejidad

**P: ¿Necesito testear todo?**
R: No, enfócate en lógica importante y casos de error

**P: ¿Qué es mejor, muchos tests simples o pocos tests complejos?**
R: Muchos tests simples - son más fáciles de mantener

**P: ¿Cómo sé si mi test es bueno?**
R: Si es rápido, independiente, y tiene un nombre descriptivo

---

## 🎓 Próximos Pasos

1. ✅ Ejecuta `dotnet test`
2. ✅ Lee `VISUAL_SUMMARY.md`
3. ✅ Crea tu primer test de DTO
4. ✅ Crea tu primer test de UseCase
5. ✅ Crea tu primer test de Controlador
6. ✅ Lee `BEST_PRACTICES.md`
7. ✅ Crea tests para todos los DTOs
8. ✅ Crea tests para todos los UseCases
9. ✅ Crea tests para todos los Controladores
10. ✅ Alcanza 80%+ de cobertura

---

## 🏁 ¡Listo!

Ya tienes todo lo que necesitas para empezar a testear.

**Ahora es tu turno. ¡Buena suerte! 🚀**
