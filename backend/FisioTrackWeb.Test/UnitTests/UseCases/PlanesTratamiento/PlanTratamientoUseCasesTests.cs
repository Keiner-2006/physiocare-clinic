using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.PlanesTratamiento
{
    public class PlanTratamientoUseCasesTests
    {
        private readonly Mock<IPlanTratamientoRepository> _mockRepository;
        private readonly Mock<ITiposTerapiaRepository> _mockTiposTerapiaRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAuditoriaService> _mockAuditoriaService;

        public PlanTratamientoUseCasesTests()
        {
            _mockRepository = new Mock<IPlanTratamientoRepository>();
            _mockTiposTerapiaRepository = new Mock<ITiposTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockAuditoriaService = new Mock<IAuditoriaService>();
        }

        [Fact]
        public async Task CreatePlanTratamiento_WithValidData_ReturnsPlanTratamientoDto()
        {
            // Arrange
            var useCase = new CreatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var createDto = PlanTratamientoFixture.CreateValidCreatePlanTratamientoDto();
            createDto.SesionesAntesReevaluacion = 5;
            
            var tipoTerapia = PlanTratamientoFixture.CreateValidTipoTerapia();
            var planEntity = PlanTratamientoFixture.CreateValidPlanTratamiento();
            var planDto = PlanTratamientoFixture.CreateValidPlanTratamientoDto();

            _mockTiposTerapiaRepository.Setup(r => r.GetByIdAsync(createDto.TiposTerapiaId))
                .ReturnsAsync(tipoTerapia);

            _mockMapper.Setup(m => m.Map<PlanTratamiento>(createDto)).Returns(planEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<PlanTratamiento>())).ReturnsAsync(planEntity);
            _mockMapper.Setup(m => m.Map<PlanTratamientoDto>(planEntity)).Returns(planDto);

            // Act
            var result = await useCase.ExecuteAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(planDto.Id, result.Id);
            Assert.True(planEntity.RequiereReevaluacion); // Because SesionesAntesReevaluacion > 0
            Assert.Equal(500000m, planEntity.ValorTotal); // 10 sesiones * 50000

            _mockRepository.Verify(r => r.AddAsync(It.IsAny<PlanTratamiento>()), Times.Once);
            _mockAuditoriaService.Verify(a => a.RegistrarAccion("CrearPlan", "PlanTratamiento", It.IsAny<int>(), 1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task CreatePlanTratamiento_WithoutReevaluacion_DisablesRequiereReevaluacion()
        {
            // Arrange
            var useCase = new CreatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var createDto = PlanTratamientoFixture.CreateValidCreatePlanTratamientoDto();
            createDto.SesionesAntesReevaluacion = null;

            var tipoTerapia = PlanTratamientoFixture.CreateValidTipoTerapia();
            var planEntity = PlanTratamientoFixture.CreateValidPlanTratamiento();
            var planDto = PlanTratamientoFixture.CreateValidPlanTratamientoDto();

            _mockTiposTerapiaRepository.Setup(r => r.GetByIdAsync(createDto.TiposTerapiaId))
                .ReturnsAsync(tipoTerapia);
            _mockMapper.Setup(m => m.Map<PlanTratamiento>(createDto)).Returns(planEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<PlanTratamiento>())).ReturnsAsync(planEntity);
            _mockMapper.Setup(m => m.Map<PlanTratamientoDto>(planEntity)).Returns(planDto);

            // Act
            var result = await useCase.ExecuteAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.False(planEntity.RequiereReevaluacion);
            Assert.Null(planEntity.ProximaReevaluacion);
        }

        [Fact]
        public async Task CreatePlanTratamiento_WhenTipoTerapiaNotFound_ThrowsException()
        {
            // Arrange
            var useCase = new CreatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var createDto = PlanTratamientoFixture.CreateValidCreatePlanTratamientoDto();

            _mockTiposTerapiaRepository.Setup(r => r.GetByIdAsync(createDto.TiposTerapiaId))
                .ReturnsAsync((TiposTerapia)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => useCase.ExecuteAsync(createDto, 1));
            _mockRepository.Verify(r => r.AddAsync(It.IsAny<PlanTratamiento>()), Times.Never);
        }

        [Fact]
        public async Task UpdatePlanTratamiento_WithValidData_ReturnsPlanTratamientoDto()
        {
            // Arrange
            var useCase = new UpdatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var planEntity = PlanTratamientoFixture.CreateValidPlanTratamiento();
            var updateDto = new UpdatePlanTratamientoDto
            {
                Id = planEntity.Id,
                FechaRealCierre = new DateTime(2026, 05, 01)
            };
            var planDto = PlanTratamientoFixture.CreateValidPlanTratamientoDto();

            _mockRepository.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync(planEntity);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<PlanTratamiento>())).Returns(Task.CompletedTask);
            _mockMapper.Setup(m => m.Map<PlanTratamientoDto>(planEntity)).Returns(planDto);

            // Act
            var result = await useCase.ExecuteAsync(updateDto, 1, true);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, planEntity.EstadoPlanTratamientoId); // Set closed
            Assert.Equal(updateDto.FechaRealCierre, planEntity.FechaRealCierre);

            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<PlanTratamiento>()), Times.Once);
            _mockAuditoriaService.Verify(a => a.RegistrarAccion("CerrarPlan", "PlanTratamiento", It.IsAny<int>(), 1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlanTratamiento_WithPartialUpdate_UpdatesOnlyProvidedFields()
        {
            // Arrange
            var useCase = new UpdatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var planEntity = PlanTratamientoFixture.CreateValidPlanTratamiento();
            var updateDto = new UpdatePlanTratamientoDto
            {
                Id = planEntity.Id,
                PermiteOtrosProfesionales = true,
                EsCasoComplejo = true,
                SesionesAntesReevaluacion = 5
            };
            var planDto = PlanTratamientoFixture.CreateValidPlanTratamientoDto();

            _mockRepository.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync(planEntity);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<PlanTratamiento>())).Returns(Task.CompletedTask);
            _mockMapper.Setup(m => m.Map<PlanTratamientoDto>(planEntity)).Returns(planDto);

            // Act
            var result = await useCase.ExecuteAsync(updateDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.True(planEntity.PermiteOtrosProfesionales);
            Assert.True(planEntity.EsCasoComplejo);
            Assert.Equal(5, planEntity.SesionesAntesReevaluacion);
            Assert.True(planEntity.RequiereReevaluacion);
            Assert.Null(planEntity.FechaRealCierre);

            _mockAuditoriaService.Verify(a => a.RegistrarAccion("ActualizarPlan", "PlanTratamiento", It.IsAny<int>(), 1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task UpdatePlanTratamiento_WithInvalidId_ThrowsException()
        {
            // Arrange
            var useCase = new UpdatePlanTratamientoUseCase(
                _mockRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );

            var updateDto = new UpdatePlanTratamientoDto { Id = 99 };

            _mockRepository.Setup(r => r.GetByIdAsync(99)).ReturnsAsync((PlanTratamiento)null);

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => useCase.ExecuteAsync(updateDto, 1));
            _mockRepository.Verify(r => r.UpdateAsync(It.IsAny<PlanTratamiento>()), Times.Never);
        }

        [Fact]
        public async Task GetPlanesParaReevaluacion_ReturnsListOfPlanes()
        {
            // Arrange
            var useCase = new GetPlanesParaReevaluacionUseCase(_mockRepository.Object, _mockMapper.Object);
            var planes = PlanTratamientoFixture.CreateValidPlanTratamientoList();
            var planesDto = new List<PlanTratamientoDto> { PlanTratamientoFixture.CreateValidPlanTratamientoDto() };

            _mockRepository.Setup(r => r.GetPlanesParaReevaluacionAsync()).ReturnsAsync(planes);
            _mockMapper.Setup(m => m.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetPlanesByFisioterapeuta_ReturnsListOfPlanes()
        {
            // Arrange
            var useCase = new GetPlanesByFisioterapeutaUseCase(_mockRepository.Object, _mockMapper.Object);
            var planes = PlanTratamientoFixture.CreateValidPlanTratamientoList();
            var planesDto = new List<PlanTratamientoDto> { PlanTratamientoFixture.CreateValidPlanTratamientoDto() };

            _mockRepository.Setup(r => r.GetByFisioterapeutaIdAsync(1)).ReturnsAsync(planes);
            _mockMapper.Setup(m => m.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        [Fact]
        public async Task GetPlanesByPaciente_WhenRepositoryNotInitialized_ThrowsException()
        {
            // Arrange - using parameterless constructor
            var useCase = new GetPlanesByPacienteUseCase();

            // Act & Assert
            await Assert.ThrowsAsync<InvalidOperationException>(() => useCase.ExecuteAsync(1));
        }

        [Fact]
        public async Task GetPlanesByPaciente_ReturnsListOfPlanes()
        {
            // Arrange
            var useCase = new GetPlanesByPacienteUseCase(_mockRepository.Object, _mockMapper.Object);
            var planes = PlanTratamientoFixture.CreateValidPlanTratamientoList();
            var planesDto = new List<PlanTratamientoDto> { PlanTratamientoFixture.CreateValidPlanTratamientoDto() };

            _mockRepository.Setup(r => r.GetByPacienteIdAsync(1)).ReturnsAsync(planes);
            _mockMapper.Setup(m => m.Map<IEnumerable<PlanTratamientoDto>>(planes)).Returns(planesDto);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }
    }
}
