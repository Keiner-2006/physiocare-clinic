using AutoMapper;
using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.UseCases.Catalogos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Catalogos
{
    /// <summary>
    /// Tests para GetCatalogosUseCase - 6 métodos con 0% coverage
    /// </summary>
    public class GetCatalogosUseCaseTests
    {
        private readonly Mock<IGeneroRepository> _mockGeneroRepo;
        private readonly Mock<IEstadoCivilRepository> _mockEstadoCivilRepo;
        private readonly Mock<ITipoDeSangreRepository> _mockSangreRepo;
        private readonly Mock<ITipoDocumentoPersonaRepository> _mockTipoDocRepo;
        private readonly Mock<IEstadoCitasRepository> _mockEstadoCitaRepo;
        private readonly Mock<IEstadoPlanTratamientoRepository> _mockEstadoPlanRepo;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetCatalogosUseCase _useCase;

        public GetCatalogosUseCaseTests()
        {
            _mockGeneroRepo = new Mock<IGeneroRepository>();
            _mockEstadoCivilRepo = new Mock<IEstadoCivilRepository>();
            _mockSangreRepo = new Mock<ITipoDeSangreRepository>();
            _mockTipoDocRepo = new Mock<ITipoDocumentoPersonaRepository>();
            _mockEstadoCitaRepo = new Mock<IEstadoCitasRepository>();
            _mockEstadoPlanRepo = new Mock<IEstadoPlanTratamientoRepository>();
            _mockMapper = new Mock<IMapper>();

            _useCase = new GetCatalogosUseCase(
                _mockGeneroRepo.Object,
                _mockEstadoCivilRepo.Object,
                _mockSangreRepo.Object,
                _mockTipoDocRepo.Object,
                _mockEstadoCitaRepo.Object,
                _mockEstadoPlanRepo.Object,
                _mockMapper.Object);
        }

        #region GetGenerosAsync Tests

        [Fact]
        public async Task GetGenerosAsync_ReturnsGeneros_WhenDataExists()
        {
            // Arrange
            var dtos = CatalogoFixture.CreateMultipleCatalogosDto();

            _mockGeneroRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Genero>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Genero>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetGenerosAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockGeneroRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetGenerosAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockGeneroRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Genero>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Genero>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetGenerosAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockGeneroRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetGenerosAsync_CallsRepository_Once()
        {
            // Arrange
            _mockGeneroRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Genero>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Genero>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetGenerosAsync();

            // Assert
            _mockGeneroRepo.Verify(r => r.GetAllAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Genero>>()), Times.Once);
        }

        #endregion

        #region GetEstadosCivilesAsync Tests

        [Fact]
        public async Task GetEstadosCivilesAsync_ReturnsEstadosCiviles_WhenDataExists()
        {
            // Arrange
            var dtos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Soltero" },
                new CatalogoDto { Id = 2, Nombre = "Casado" }
            };

            _mockEstadoCivilRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Civil>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Civil>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetEstadosCivilesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockEstadoCivilRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosCivilesAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockEstadoCivilRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Civil>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Civil>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetEstadosCivilesAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockEstadoCivilRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosCivilesAsync_CallsRepository_Once()
        {
            // Arrange
            _mockEstadoCivilRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Civil>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Civil>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetEstadosCivilesAsync();

            // Assert
            _mockEstadoCivilRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetTiposSangreAsync Tests

        [Fact]
        public async Task GetTiposSangreAsync_ReturnsTiposSangre_WhenDataExists()
        {
            // Arrange
            var dtos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "A+" },
                new CatalogoDto { Id = 2, Nombre = "O+" }
            };

            _mockSangreRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDeSangre>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDeSangre>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetTiposSangreAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockSangreRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTiposSangreAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockSangreRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDeSangre>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDeSangre>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetTiposSangreAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockSangreRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTiposSangreAsync_CallsRepository_Once()
        {
            // Arrange
            _mockSangreRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDeSangre>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDeSangre>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetTiposSangreAsync();

            // Assert
            _mockSangreRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetTiposDocumentoAsync Tests

        [Fact]
        public async Task GetTiposDocumentoAsync_ReturnsTiposDocumento_WhenDataExists()
        {
            // Arrange
            var dtos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Cédula" },
                new CatalogoDto { Id = 2, Nombre = "Pasaporte" }
            };

            _mockTipoDocRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDocumentoPersona>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDocumentoPersona>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetTiposDocumentoAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockTipoDocRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTiposDocumentoAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockTipoDocRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDocumentoPersona>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDocumentoPersona>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetTiposDocumentoAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockTipoDocRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetTiposDocumentoAsync_CallsRepository_Once()
        {
            // Arrange
            _mockTipoDocRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<TipoDocumentoPersona>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<TipoDocumentoPersona>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetTiposDocumentoAsync();

            // Assert
            _mockTipoDocRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetEstadosCitasAsync Tests

        [Fact]
        public async Task GetEstadosCitasAsync_ReturnsEstadosCitas_WhenDataExists()
        {
            // Arrange
            var dtos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Programada" },
                new CatalogoDto { Id = 2, Nombre = "Completada" }
            };

            _mockEstadoCitaRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Citas>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Citas>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetEstadosCitasAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockEstadoCitaRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosCitasAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockEstadoCitaRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Citas>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Citas>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetEstadosCitasAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockEstadoCitaRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosCitasAsync_CallsRepository_Once()
        {
            // Arrange
            _mockEstadoCitaRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_Citas>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_Citas>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetEstadosCitasAsync();

            // Assert
            _mockEstadoCitaRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetEstadosPlanAsync Tests

        [Fact]
        public async Task GetEstadosPlanAsync_ReturnsEstadosPlan_WhenDataExists()
        {
            // Arrange
            var dtos = new List<CatalogoDto>
            {
                new CatalogoDto { Id = 1, Nombre = "Activo" },
                new CatalogoDto { Id = 2, Nombre = "Completado" }
            };

            _mockEstadoPlanRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_PlanTratamiento>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_PlanTratamiento>>())).Returns(dtos);

            // Act
            var result = await _useCase.GetEstadosPlanAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockEstadoPlanRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosPlanAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            _mockEstadoPlanRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_PlanTratamiento>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_PlanTratamiento>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            var result = await _useCase.GetEstadosPlanAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockEstadoPlanRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEstadosPlanAsync_CallsRepository_Once()
        {
            // Arrange
            _mockEstadoPlanRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(new List<Estado_PlanTratamiento>());
            _mockMapper.Setup(m => m.Map<IEnumerable<CatalogoDto>>(It.IsAny<IEnumerable<Estado_PlanTratamiento>>()))
                .Returns(new List<CatalogoDto>());

            // Act
            await _useCase.GetEstadosPlanAsync();

            // Assert
            _mockEstadoPlanRepo.Verify(r => r.GetAllAsync(), Times.Once);
        }

        #endregion
    }
}
