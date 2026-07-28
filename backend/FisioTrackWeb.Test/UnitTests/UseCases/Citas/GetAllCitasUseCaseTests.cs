using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using AutoMapper;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Citas
{
    /// <summary>
    /// Tests para GetAllCitasUseCase
    /// Demuestra cómo testear un UseCase que obtiene múltiples registros
    /// </summary>
    public class GetAllCitasUseCaseTests
    {
        private readonly Mock<FisioTrackWeb.Domain.Ports.ICitaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllCitasUseCase _useCase;

        public GetAllCitasUseCaseTests()
        {
            _mockRepository = new Mock<FisioTrackWeb.Domain.Ports.ICitaRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetAllCitasUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidData_ReturnsAllCitas()
        {
            // ARRANGE
            var citas = CitaFixture.CreateMultipleCitas(3);
            var citasDto = CitaFixture.CreateMultipleCitasDto(3);

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(citas);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<CitaDto>>(It.IsAny<IEnumerable<FisioTrackWeb.Domain.Entities.Cita>>()))
                .Returns(citasDto);

            // ACT
            var result = await _useCase.ExecuteAsync();

            // ASSERT
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            Assert.Equal(1, result.First().EstadoCitaId);

            _mockRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<CitaDto>>(It.IsAny<IEnumerable<FisioTrackWeb.Domain.Entities.Cita>>()), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithEmptyRepository_ReturnsEmptyList()
        {
            // ARRANGE
            var emptyCitas = new List<FisioTrackWeb.Domain.Entities.Cita>();
            var emptyDto = new List<CitaDto>();

            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(emptyCitas);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<CitaDto>>(It.IsAny<IEnumerable<FisioTrackWeb.Domain.Entities.Cita>>()))
                .Returns(emptyDto);

            // ACT
            var result = await _useCase.ExecuteAsync();

            // ASSERT
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        [Fact]
        public async Task ExecuteAsync_WhenRepositoryThrowsException_PropagatesException()
        {
            // ARRANGE
            _mockRepository
                .Setup(r => r.GetAllAsync())
                .ThrowsAsync(new InvalidOperationException("Database error"));

            // ACT & ASSERT
            await Assert.ThrowsAsync<InvalidOperationException>(() => _useCase.ExecuteAsync());
        }
    }
}
