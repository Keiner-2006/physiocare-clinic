using AutoMapper;
using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico;
using FisioTrackWeb.Domain.Ports;
using Moq;
using System.Threading.Tasks;
using Xunit;
using DomainListaEspera = FisioTrackWeb.Domain.Entities.ListaEsperaDiagnostico;

namespace FisioTrackWeb.Test.UnitTests.UseCases.ListaEsperaDiagnostico
{
    /// <summary>
    /// Tests para ListaEsperaDiagnostico UseCases
    /// </summary>
    public class ListaEsperaDiagnosticoUseCasesTests
    {
        #region GetAllListaEsperaDiagnosticoUseCase Tests

        [Fact]
        public async Task GetAll_ReturnsAllItems_WhenDataExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();
            
            var lista = new System.Collections.Generic.List<DomainListaEspera>
            {
                new DomainListaEspera { Id = 1, PacienteId = 1, Prioridad = 1, Estado = "Pendiente" },
                new DomainListaEspera { Id = 2, PacienteId = 2, Prioridad = 2, Estado = "Pendiente" }
            };
            var dtos = new System.Collections.Generic.List<ListaEsperaDiagnosticoDto>
            {
                new ListaEsperaDiagnosticoDto { Id = 1, PacienteId = 1, Prioridad = 1, Estado = "Pendiente" },
                new ListaEsperaDiagnosticoDto { Id = 2, PacienteId = 2, Prioridad = 2, Estado = "Pendiente" }
            };

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(lista);
            mockMapper.Setup(m => m.Map<System.Collections.Generic.IEnumerable<ListaEsperaDiagnosticoDto>>(lista)).Returns(dtos);

            var useCase = new GetAllListaEsperaDiagnosticoUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();
            
            var lista = new System.Collections.Generic.List<DomainListaEspera>();
            var dtos = new System.Collections.Generic.List<ListaEsperaDiagnosticoDto>();

            mockRepo.Setup(r => r.GetAllAsync()).ReturnsAsync(lista);
            mockMapper.Setup(m => m.Map<System.Collections.Generic.IEnumerable<ListaEsperaDiagnosticoDto>>(lista)).Returns(dtos);

            var useCase = new GetAllListaEsperaDiagnosticoUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetListaEsperaByIdUseCase Tests

        [Fact]
        public async Task GetById_ReturnsItem_WhenExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();

            var lista = new DomainListaEspera { Id = 1, PacienteId = 1, Prioridad = 1, Estado = "Pendiente" };
            var dto = new ListaEsperaDiagnosticoDto { Id = 1, PacienteId = 1, Prioridad = 1, Estado = "Pendiente" };

            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(lista);
            mockMapper.Setup(m => m.Map<ListaEsperaDiagnosticoDto>(lista)).Returns(dto);

            var useCase = new GetListaEsperaByIdUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        [Fact]
        public async Task GetById_ReturnsNull_WhenNotExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();

            mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((DomainListaEspera?)null);

            var useCase = new GetListaEsperaByIdUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(999);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region GetListaEsperaByEstadoUseCase Tests

        [Fact]
        public async Task GetByEstado_ReturnsItems_WhenEstadoMatches()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();
            
            var lista = new System.Collections.Generic.List<DomainListaEspera>
            {
                new DomainListaEspera { Id = 1, PacienteId = 1, Estado = "Pendiente" },
                new DomainListaEspera { Id = 2, PacienteId = 2, Estado = "Pendiente" }
            };
            var dtos = new System.Collections.Generic.List<ListaEsperaDiagnosticoDto>
            {
                new ListaEsperaDiagnosticoDto { Id = 1, PacienteId = 1, Estado = "Pendiente" },
                new ListaEsperaDiagnosticoDto { Id = 2, PacienteId = 2, Estado = "Pendiente" }
            };

            mockRepo.Setup(r => r.GetByEstadoAsync("Pendiente")).ReturnsAsync(lista);
            mockMapper.Setup(m => m.Map<System.Collections.Generic.IEnumerable<ListaEsperaDiagnosticoDto>>(lista)).Returns(dtos);

            var useCase = new GetListaEsperaByEstadoUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync("Pendiente");

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region CreateListaEsperaDiagnosticoUseCase Tests

        [Fact]
        public async Task Create_ReturnsCreatedItem_WhenDataIsValid()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();

            var createDto = new CreateListaEsperaDiagnosticoDto 
            { 
                PacienteId = 1, 
                Prioridad = 1, 
                Notas = "Paciente con dolor lumbar" 
            };
            
            var lista = new DomainListaEspera 
            { 
                Id = 1, 
                PacienteId = 1, 
                Prioridad = 1, 
                Notas = "Paciente con dolor lumbar",
                Estado = "Pendiente"
            };
            var dto = new ListaEsperaDiagnosticoDto 
            { 
                Id = 1, 
                PacienteId = 1, 
                Prioridad = 1, 
                Estado = "Pendiente"
            };

            mockMapper.Setup(m => m.Map<DomainListaEspera>(createDto)).Returns(lista);
            mockRepo.Setup(r => r.AddAsync(lista)).ReturnsAsync(lista);
            mockMapper.Setup(m => m.Map<ListaEsperaDiagnosticoDto>(lista)).Returns(dto);

            var useCase = new CreateListaEsperaDiagnosticoUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Pendiente", result.Estado);
        }

        #endregion

        #region AsignarFisioterapeutaListaEsperaUseCase Tests

        [Fact]
        public async Task AsignarFisioterapeuta_ReturnsUpdatedItem_WhenExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();

            var lista = new DomainListaEspera 
            { 
                Id = 1, 
                PacienteId = 1, 
                Estado = "Pendiente" 
            };
            var dto = new ListaEsperaDiagnosticoDto 
            { 
                Id = 1, 
                PacienteId = 1, 
                Estado = "Asignado",
                FisioterapeutaAsignadoId = 5
            };
            var asignarDto = new AsignarFisioterapeutaDto { FisioterapeutaId = 5 };

            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(lista);
            mockRepo.Setup(r => r.UpdateAsync(lista)).Returns(Task.CompletedTask);
            mockMapper.Setup(m => m.Map<ListaEsperaDiagnosticoDto>(lista)).Returns(dto);

            var useCase = new AsignarFisioterapeutaListaEsperaUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(1, asignarDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("Asignado", result.Estado);
        }

        [Fact]
        public async Task AsignarFisioterapeuta_ReturnsNull_WhenNotExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();
            var mockMapper = new Mock<IMapper>();
            var asignarDto = new AsignarFisioterapeutaDto { FisioterapeutaId = 5 };

            mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((DomainListaEspera?)null);

            var useCase = new AsignarFisioterapeutaListaEsperaUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(999, asignarDto);

            // Assert
            Assert.Null(result);
        }

        #endregion

        #region DeleteListaEsperaDiagnosticoUseCase Tests

        [Fact]
        public async Task Delete_ReturnsTrue_WhenExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();

            var lista = new DomainListaEspera 
            { 
                Id = 1, 
                PacienteId = 1, 
                Estado = "Pendiente" 
            };

            mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(lista);
            mockRepo.Setup(r => r.UpdateAsync(lista)).Returns(Task.CompletedTask);

            var useCase = new DeleteListaEsperaDiagnosticoUseCase(mockRepo.Object);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.True(result);
            Assert.Equal("Cancelado", lista.Estado);
        }

        [Fact]
        public async Task Delete_ReturnsFalse_WhenNotExists()
        {
            // Arrange
            var mockRepo = new Mock<IListaEsperaDiagnosticoRepository>();

            mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((DomainListaEspera?)null);

            var useCase = new DeleteListaEsperaDiagnosticoUseCase(mockRepo.Object);

            // Act
            var result = await useCase.ExecuteAsync(999);

            // Assert
            Assert.False(result);
        }

        #endregion
    }
}
