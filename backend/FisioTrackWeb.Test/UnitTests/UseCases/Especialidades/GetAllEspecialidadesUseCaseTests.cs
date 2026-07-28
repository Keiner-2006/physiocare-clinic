using AutoMapper;
using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Application.UseCases.Especialidades;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Especialidades
{
    /// <summary>
    /// Tests para GetAllEspecialidadesUseCase
    /// </summary>
    public class GetAllEspecialidadesUseCaseTests
    {
        private readonly Mock<IEspecialidadRepository> _mockEspecialidadRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllEspecialidadesUseCase _useCase;

        public GetAllEspecialidadesUseCaseTests()
        {
            _mockEspecialidadRepository = new Mock<IEspecialidadRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetAllEspecialidadesUseCase(
                _mockEspecialidadRepository.Object, 
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsAllEspecialidades_WhenDataExists()
        {
            // Arrange
            var especialidades = EspecialidadFixture.CreateMultipleEspecialidades().ToList();
            var especialidadDtos = EspecialidadFixture.CreateMultipleEspecialidadesDto().ToList();

            _mockEspecialidadRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(especialidades);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<EspecialidadDto>>(especialidades))
                .Returns(especialidadDtos);

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockEspecialidadRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<EspecialidadDto>>(especialidades), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var emptyList = new List<Especialidad>();
            
            _mockEspecialidadRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(emptyList);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<EspecialidadDto>>(emptyList))
                .Returns(new List<EspecialidadDto>());

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockEspecialidadRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_CallsRepository_Once()
        {
            // Arrange
            _mockEspecialidadRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Especialidad>());

            _mockMapper
                .Setup(m => m.Map<IEnumerable<EspecialidadDto>>(It.IsAny<IEnumerable<Especialidad>>()))
                .Returns(new List<EspecialidadDto>());

            // Act
            await _useCase.ExecuteAsync();

            // Assert
            _mockEspecialidadRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }
    }
}
