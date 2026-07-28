using AutoMapper;
using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Application.UseCases.Alergias;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Alergias
{
    /// <summary>
    /// Tests para GetAllAlergiasUseCase
    /// </summary>
    public class GetAllAlergiasUseCaseTests
    {
        private readonly Mock<IAlergiaRepository> _mockAlergiaRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllAlergiasUseCase _useCase;

        public GetAllAlergiasUseCaseTests()
        {
            _mockAlergiaRepository = new Mock<IAlergiaRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetAllAlergiasUseCase(
                _mockAlergiaRepository.Object, 
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsAllAlergias_WhenDataExists()
        {
            // Arrange
            var alergias = AlergiaFixture.CreateMultipleAlergias().ToList();
            var alergiaDtos = AlergiaFixture.CreateMultipleAlergiasDto().ToList();

            _mockAlergiaRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(alergias);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<AlergiaDto>>(alergias))
                .Returns(alergiaDtos);

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockAlergiaRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<AlergiaDto>>(alergias), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var emptyList = new List<Alergia>();
            
            _mockAlergiaRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(emptyList);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<AlergiaDto>>(emptyList))
                .Returns(new List<AlergiaDto>());

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockAlergiaRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_CallsRepository_Once()
        {
            // Arrange
            _mockAlergiaRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Alergia>());

            _mockMapper
                .Setup(m => m.Map<IEnumerable<AlergiaDto>>(It.IsAny<IEnumerable<Alergia>>()))
                .Returns(new List<AlergiaDto>());

            // Act
            await _useCase.ExecuteAsync();

            // Assert
            _mockAlergiaRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_MapperIsCalled_WithCorrectData()
        {
            // Arrange
            var alergias = AlergiaFixture.CreateMultipleAlergias();
            
            _mockAlergiaRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(alergias);

            // Act
            await _useCase.ExecuteAsync();

            // Assert
            _mockMapper.Verify(
                m => m.Map<IEnumerable<AlergiaDto>>(alergias), 
                Times.Once);
        }
    }
}
