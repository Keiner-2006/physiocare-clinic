using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Recursos
{
    public class GetAllRecursosUseCaseTests
    {
        private readonly Mock<IRecursoTerapiaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;

        public GetAllRecursosUseCaseTests()
        {
            _mockRepository = new Mock<IRecursoTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task GetAllRecursos_WithoutTipo_ReturnsAllRecursos()
        {
            // Arrange
            var useCase = new GetAllRecursosUseCase(_mockRepository.Object, _mockMapper.Object);

            var recursos = RecursoTerapiaFixture.CreateValidRecursosRestauradosList();
            var recursosDto = new List<RecursoTerapiaDto> { RecursoTerapiaFixture.CreateValidRecursoTerapiaDto() };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(recursos);
            _mockMapper.Setup(m => m.Map<IEnumerable<RecursoTerapiaDto>>(recursos)).Returns(recursosDto);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockRepository.Verify(r => r.GetByTipoAsync(It.IsAny<int>()), Times.Never);
        }

        [Fact]
        public async Task GetAllRecursos_WithValidTipo_ReturnsFilteredRecursos()
        {
            // Arrange
            var useCase = new GetAllRecursosUseCase(_mockRepository.Object, _mockMapper.Object);

            var recursos = new List<RecursoTerapia> { RecursoTerapiaFixture.CreateValidRecursoTerapia() }; // Type=3
            var recursosDto = new List<RecursoTerapiaDto> { RecursoTerapiaFixture.CreateValidRecursoTerapiaDto() };

            _mockRepository.Setup(r => r.GetByTipoAsync(3)).ReturnsAsync(recursos);
            _mockMapper.Setup(m => m.Map<IEnumerable<RecursoTerapiaDto>>(recursos)).Returns(recursosDto);

            // Act
            var result = await useCase.ExecuteAsync("3");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            _mockRepository.Verify(r => r.GetByTipoAsync(3), Times.Once);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Never);
        }

        [Fact]
        public async Task GetAllRecursos_WithInvalidTipoFormat_ReturnsAllRecursos()
        {
            // Arrange
            var useCase = new GetAllRecursosUseCase(_mockRepository.Object, _mockMapper.Object);

            var recursos = RecursoTerapiaFixture.CreateValidRecursosRestauradosList();
            var recursosDto = new List<RecursoTerapiaDto> { RecursoTerapiaFixture.CreateValidRecursoTerapiaDto() };

            _mockRepository.Setup(r => r.GetAllAsync()).ReturnsAsync(recursos);
            _mockMapper.Setup(m => m.Map<IEnumerable<RecursoTerapiaDto>>(recursos)).Returns(recursosDto);

            // Act
            var result = await useCase.ExecuteAsync("INVALID");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockRepository.Verify(r => r.GetByTipoAsync(It.IsAny<int>()), Times.Never);
        }
    }
}
