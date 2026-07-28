# Índice de Archivos de Testing - FisioTrackWeb

## 📚 Guías y Documentación

### 1. **TESTING_GUIDE.md**
- Guía general de testing
- Arquitectura del proyecto
- Principios de testing
- Estructura de carpetas recomendada
- Patrón AAA (Arrange-Act-Assert)
- Dependencias necesarias
- Convenciones de nombres

**Cuándo leer:** Primero, para entender los conceptos básicos

---

### 2. **TESTING_DETAILED_GUIDE.md**
- Respuestas detalladas a preguntas comunes
- Cómo testear Controladores sin acceder a Infrastructure
- Cómo testear UseCases sin acceder a Infrastructure
- Cómo testear DTOs
- Cómo usar Fixtures
- Estructura de carpetas detallada
- Patrón AAA con ejemplos
- Convenciones de nombres
- Verificación de Mocks
- Testear casos de error
- Ejecutar tests

**Cuándo leer:** Cuando necesites respuestas específicas

---

### 3. **TESTING_SUMMARY.md**
- Resumen ejecutivo
- El problema y la solución
- Tres niveles de testing
- Archivos creados
- Patrón AAA
- Convención de nombres
- Cómo ejecutar tests
- Próximos pasos
- Checklist para escribir buenos tests
- Dependencias disponibles
- Estructura de carpetas
- Ejemplo completo: Testing de Pacientes
- Ventajas del enfoque

**Cuándo leer:** Para una visión general rápida

---

### 4. **BEST_PRACTICES.md**
- Estructura de un test perfecto
- Checklist antes de escribir un test
- Tipos de tests (Unit, Integration)
- Patrones de Mocking
- Patrones de Verificación
- Assertions comunes
- Fixtures - Reutilizar datos
- Tests parametrizados
- Nombres de tests descriptivos
- Errores comunes a evitar
- Cobertura de tests
- Ejecutar tests
- Organización de carpetas
- Objetivo de cobertura
- Recursos útiles

**Cuándo leer:** Cuando escribas tests para seguir mejores prácticas

---

### 5. **IMPLEMENTATION_PLAN.md**
- Plan de acción paso a paso
- Fase 1: Entender la arquitectura
- Fase 2: Configurar el proyecto
- Fase 3: Crear estructura de carpetas
- Fase 4: Implementar tests
- Fase 5: Ejecutar y validar tests
- Fase 6: Aumentar cobertura
- Checklist de implementación
- Tiempo total estimado
- Próximos pasos inmediatos
- Archivos de referencia
- Preguntas frecuentes
- Recursos

**Cuándo leer:** Para planificar tu trabajo de testing

---

## 🧪 Tests de Ejemplo

### DTOs

#### **UnitTests/DTOs/PacienteDtoTests.cs**
- Tests para validar la estructura de PacienteDto
- Cómo testear propiedades
- Cómo testear valores nulos
- Cómo testear modificación de propiedades
- Cómo testear validaciones

**Patrón:** Crear instancia → Verificar propiedades

**Tiempo de lectura:** 5 minutos

---

### UseCases

#### **UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs**
- Tests para GetAllPacientesUseCase
- Cómo mockear repositorios
- Cómo mockear mappers
- Cómo testear casos exitosos
- Cómo testear casos vacíos
- Cómo testear excepciones

**Patrón:** Mock → Setup → Execute → Assert

**Tiempo de lectura:** 10 minutos

---

#### **UnitTests/UseCases/Pacientes/CreatePacienteUseCaseTests.cs**
- Tests para CreatePacienteUseCase
- Cómo testear creación de entidades
- Cómo testear validaciones
- Cómo testear duplicados
- Cómo usar Fixtures

**Patrón:** Fixture → Mock → Execute → Assert

**Tiempo de lectura:** 10 minutos

---

#### **UnitTests/UseCases/Citas/GetAllCitasUseCaseTests.cs**
- Tests para GetAllCitasUseCase
- Otro ejemplo de GetAll
- Cómo reutilizar patrones

**Patrón:** Igual a GetAllPacientesUseCaseTests

**Tiempo de lectura:** 5 minutos

---

#### **UnitTests/UseCases/Citas/CreateCitaUseCaseAdvancedTests.cs**
- Tests avanzados para CreateCitaUseCase
- Cómo testear validaciones complejas
- Cómo testear múltiples dependencias
- Cómo testear casos de error
- Cómo testear excepciones

**Patrón:** Mock múltiples repositorios → Validar → Execute → Assert

**Tiempo de lectura:** 15 minutos

---

### Controladores

#### **UnitTests/Controllers/PacientesControllerTests.cs**
- Tests para PacientesController
- Cómo mockear UseCases
- Cómo testear endpoints GET
- Cómo testear endpoints POST
- Cómo testear endpoints PUT
- Cómo testear códigos HTTP (200, 201, 400, 404)

**Patrón:** Mock UseCase → Execute → Assert HTTP Status

**Tiempo de lectura:** 15 minutos

---

#### **UnitTests/Controllers/CitasControllerAdvancedTests.cs**
- Tests avanzados para CitasController
- Cómo testear múltiples endpoints
- Cómo testear validaciones de IDs
- Cómo testear casos de error
- Cómo testear endpoints relacionados

**Patrón:** Mock UseCase → Execute → Assert HTTP Status + Data

**Tiempo de lectura:** 15 minutos

---

## 🔧 Utilidades

### Fixtures

#### **Fixtures/PacienteFixture.cs**
- Métodos para crear datos de prueba de Pacientes
- `CreateValidPaciente()` - Crea una entidad Paciente válida
- `CreateValidPacienteDto()` - Crea un DTO PacienteDto válido
- `CreateValidCreatePacienteDto()` - Crea un DTO CreatePacienteDto válido
- `CreateValidUpdatePacienteDto()` - Crea un DTO UpdatePacienteDto válido
- `CreateMultiplePacientes()` - Crea múltiples Pacientes
- `CreateMultiplePacientesDto()` - Crea múltiples PacientesDto

**Uso:** `var paciente = PacienteFixture.CreateValidPaciente();`

**Ventaja:** Reutilizable en múltiples tests

---

#### **Fixtures/CitaFixture.cs**
- Métodos para crear datos de prueba de Citas
- `CreateValidCita()` - Crea una entidad Cita válida
- `CreateValidCitaDto()` - Crea un DTO CitaDto válido
- `CreateMultipleCitas()` - Crea múltiples Citas
- `CreateMultipleCitasDto()` - Crea múltiples CitasDto

**Uso:** `var cita = CitaFixture.CreateValidCita();`

**Ventaja:** Reutilizable en múltiples tests

---

### Mocks

#### **Mocks/MockRepositories.cs**
- Métodos para crear mocks comunes de repositorios
- `CreateMockPacienteRepository()` - Mock de IPacienteRepository
- `CreateMockPacienteRepositoryWithData()` - Mock con datos predefinidos
- `CreateMockCitaRepository()` - Mock de ICitaRepository
- `CreateMockFisioterapeutaRepository()` - Mock de IFisioterapeutaRepository
- `CreateMockEspecialidadRepository()` - Mock de IEspecialidadRepository

**Uso:** `var mockRepo = MockRepositories.CreateMockPacienteRepository();`

**Ventaja:** Reutilizable en múltiples tests

---

## 📊 Estructura de Carpetas

```
FisioTrackWeb.Test/
├── 📄 TESTING_GUIDE.md                    ← Guía general
├── 📄 TESTING_DETAILED_GUIDE.md           ← Respuestas detalladas
├── 📄 TESTING_SUMMARY.md                  ← Resumen ejecutivo
├── 📄 BEST_PRACTICES.md                   ← Mejores prácticas
├── 📄 IMPLEMENTATION_PLAN.md              ← Plan de acción
├── 📄 INDEX.md                            ← Este archivo
│
├── 📁 UnitTests/
│   ├── 📁 Controllers/
│   │   ├── 📄 PacientesControllerTests.cs
│   │   └── 📄 CitasControllerAdvancedTests.cs
│   │
│   ├── 📁 UseCases/
│   │   ├── 📁 Pacientes/
│   │   │   ├── 📄 GetAllPacientesUseCaseTests.cs
│   │   │   └── 📄 CreatePacienteUseCaseTests.cs
│   │   │
│   │   └── 📁 Citas/
│   │       ├── 📄 GetAllCitasUseCaseTests.cs
│   │       └── 📄 CreateCitaUseCaseAdvancedTests.cs
│   │
│   └── 📁 DTOs/
│       └── 📄 PacienteDtoTests.cs
│
├── 📁 Fixtures/
│   ├── 📄 PacienteFixture.cs
│   └── 📄 CitaFixture.cs
│
└── 📁 Mocks/
    └── 📄 MockRepositories.cs
```

---

## 🚀 Cómo Empezar

### Paso 1: Leer la Documentación
1. Lee `TESTING_SUMMARY.md` (5 minutos)
2. Lee `TESTING_GUIDE.md` (10 minutos)
3. Lee `BEST_PRACTICES.md` (15 minutos)

**Total:** 30 minutos

---

### Paso 2: Entender los Ejemplos
1. Lee `UnitTests/DTOs/PacienteDtoTests.cs` (5 minutos)
2. Lee `UnitTests/UseCases/Pacientes/GetAllPacientesUseCaseTests.cs` (10 minutos)
3. Lee `UnitTests/Controllers/PacientesControllerTests.cs` (10 minutos)

**Total:** 25 minutos

---

### Paso 3: Ejecutar los Tests
```bash
cd C:\Users\KEINER ARIAS\source\repos\FisioTrackWeb
dotnet test
```

**Tiempo:** 1-2 minutos

---

### Paso 4: Crear Tus Propios Tests
1. Copia el patrón de un test de ejemplo
2. Adapta para tu caso de uso
3. Ejecuta `dotnet test`
4. Verifica que pase

**Tiempo:** 10-15 minutos por test

---

## 📋 Checklist de Lectura

- [ ] TESTING_SUMMARY.md
- [ ] TESTING_GUIDE.md
- [ ] BEST_PRACTICES.md
- [ ] PacienteDtoTests.cs
- [ ] GetAllPacientesUseCaseTests.cs
- [ ] PacientesControllerTests.cs
- [ ] IMPLEMENTATION_PLAN.md

---

## 🎯 Próximos Pasos

1. **Ejecutar los tests de ejemplo**
   ```bash
   dotnet test
   ```

2. **Crear tests para DTOs**
   - Copiar patrón de `PacienteDtoTests.cs`
   - Crear `CitaDtoTests.cs`, `FisioterapeutaDtoTests.cs`, etc.

3. **Crear Fixtures para otras entidades**
   - Copiar patrón de `PacienteFixture.cs`
   - Crear `FisioterapeutaFixture.cs`, `EspecialidadFixture.cs`, etc.

4. **Crear tests para UseCases**
   - Copiar patrón de `GetAllPacientesUseCaseTests.cs`
   - Crear tests para todos los UseCases

5. **Crear tests para Controladores**
   - Copiar patrón de `PacientesControllerTests.cs`
   - Crear tests para todos los Controladores

6. **Aumentar cobertura a 80%+**
   ```bash
   dotnet test /p:CollectCoverage=true
   ```

---

## 📞 Preguntas Frecuentes

**P: ¿Por dónde empiezo?**
R: Lee `TESTING_SUMMARY.md` y luego ejecuta `dotnet test`

**P: ¿Cómo creo un test?**
R: Copia el patrón de un test de ejemplo y adapta para tu caso

**P: ¿Qué es un Mock?**
R: Un objeto falso que simula el comportamiento de un objeto real

**P: ¿Por qué no acceder a Infrastructure?**
R: Porque los tests serían lentos, frágiles y difíciles de mantener

**P: ¿Cuántos tests debo escribir?**
R: Suficientes para cubrir casos exitosos, de error y validaciones

---

## 📚 Recursos Externos

- **xUnit Documentation:** https://xunit.net/
- **Moq Documentation:** https://github.com/moq/moq4
- **Unit Testing Best Practices:** https://docs.microsoft.com/en-us/dotnet/core/testing/unit-testing-best-practices
- **AAA Pattern:** https://www.arrangeactassert.com/

---

## ✅ Resumen

Tienes:
- ✅ 5 guías de documentación
- ✅ 6 tests de ejemplo
- ✅ 2 fixtures reutilizables
- ✅ 1 utilidad de mocks comunes
- ✅ Un plan de implementación completo

**Ahora es tu turno de crear más tests siguiendo estos patrones.**

¡Buena suerte! 🚀
