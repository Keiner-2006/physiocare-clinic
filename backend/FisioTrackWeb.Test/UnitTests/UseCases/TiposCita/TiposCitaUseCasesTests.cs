using AutoMapper;
using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Application.UseCases.TiposCita;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.TiposCita
{
    public class TiposCitaUseCasesTests
    {
        private readonly Mock<ITipoCitaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;

        public TiposCitaUseCasesTests()
        {
            _mockRepository = new Mock<ITipoCitaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region GetAllTiposCitaUseCase

        [Fact]
        public async Task GetAllTiposCitaUseCase_ShouldReturnList()
        {
            // Arrange
            var tipos = new List<TipoCita>
            {
                new TipoCita { Id = 1, Nombre = "Consulta" },
                new TipoCita { Id = 2, Nombre = "Seguimiento" }
            };

            var dtos = new List<TipoCitaDto>
            {
                new TipoCitaDto { Id = 1, Nombre = "Consulta" },
                new TipoCitaDto { Id = 2, Nombre = "Seguimiento" }
            };

            _mockRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(tipos);
            _mockMapper.Setup(x => x.Map<IEnumerable<TipoCitaDto>>(tipos)).Returns(dtos);

            var useCase = new GetAllTiposCitaUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region GetTipoCitaByIdUseCase

        [Fact]
        public async Task GetTipoCitaByIdUseCase_ShouldReturnItem()
        {
            // Arrange
            var tipo = new TipoCita { Id = 1, Nombre = "Consulta" };
            var dto = new TipoCitaDto { Id = 1, Nombre = "Consulta" };

            _mockRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tipo);
            _mockMapper.Setup(x => x.Map<TipoCitaDto>(tipo)).Returns(dto);

            var useCase = new GetTipoCitaByIdUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Consulta", result.Nombre);
        }

        [Fact]
        public async Task GetTipoCitaByIdUseCase_WhenNotFound_ShouldReturnNull()
        {
            // Arrange
            _mockRepository.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((TipoCita)null);

            var useCase = new GetTipoCitaByIdUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region CreateTipoCitaUseCase

        [Fact]
        public async Task CreateTipoCitaUseCase_ShouldCreate()
        {
            // Arrange
            var dto = new CreateTipoCitaDto
            {
                Nombre = "Nueva Consulta",
                Descripcion = "Consulta inicial"
            };

            var tipo = new TipoCita { Id = 1, Nombre = "Nueva Consulta" };
            var resultDto = new TipoCitaDto { Id = 1, Nombre = "Nueva Consulta" };

            _mockMapper.Setup(x => x.Map<TipoCita>(dto)).Returns(tipo);
            _mockRepository.Setup(x => x.AddAsync(tipo)).ReturnsAsync(tipo);
            _mockMapper.Setup(x => x.Map<TipoCitaDto>(tipo)).Returns(resultDto);

            var useCase = new CreateTipoCitaUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            _mockRepository.Verify(x => x.AddAsync(It.IsAny<TipoCita>()), Times.Once);
        }

        #endregion

        #region UpdateTipoCitaUseCase

        [Fact]
        public async Task UpdateTipoCitaUseCase_ShouldUpdate()
        {
            // Arrange
            var dto = new CreateTipoCitaDto
            {
                Nombre = "Consulta Actualizada",
                Descripcion = "Nueva descripción"
            };

            var existing = new TipoCita { Id = 1, Nombre = "Consulta" };
            var resultDto = new TipoCitaDto { Id = 1, Nombre = "Consulta Actualizada" };

            _mockRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(existing);
            _mockMapper.Setup(x => x.Map(dto, existing)).Returns(existing);
            _mockRepository.Setup(x => x.UpdateAsync(existing)).Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<TipoCitaDto>(existing)).Returns(resultDto);

            var useCase = new UpdateTipoCitaUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(1, dto);

            // Assert
            Assert.NotNull(result);
            _mockRepository.Verify(x => x.UpdateAsync(It.IsAny<TipoCita>()), Times.Once);
        }

        [Fact]
        public async Task UpdateTipoCitaUseCase_WhenNotFound_ShouldReturnNull()
        {
            // Arrange
            var dto = new CreateTipoCitaDto { Nombre = "Test" };

            _mockRepository.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((TipoCita)null);

            var useCase = new UpdateTipoCitaUseCase(_mockRepository.Object, _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(999, dto);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region DeleteTipoCitaUseCase

        [Fact]
        public async Task DeleteTipoCitaUseCase_ShouldSoftDelete()
        {
            // Arrange
            var tipo = new TipoCita { Id = 1, Nombre = "Consulta", EsActivo = true };

            _mockRepository.Setup(x => x.GetByIdAsync(1)).ReturnsAsync(tipo);
            _mockRepository.Setup(x => x.UpdateAsync(tipo)).Returns(Task.CompletedTask);

            var useCase = new DeleteTipoCitaUseCase(_mockRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.True(result);
            Assert.False(tipo.EsActivo);
        }

        [Fact]
        public async Task DeleteTipoCitaUseCase_WhenNotFound_ShouldReturnFalse()
        {
            // Arrange
            _mockRepository.Setup(x => x.GetByIdAsync(999)).ReturnsAsync((TipoCita)null);

            var useCase = new DeleteTipoCitaUseCase(_mockRepository.Object);

            // Act
            var result = await useCase.ExecuteAsync(999);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}
