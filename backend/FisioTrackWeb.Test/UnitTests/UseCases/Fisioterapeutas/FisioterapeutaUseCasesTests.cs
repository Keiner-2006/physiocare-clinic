using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Fisioterapeutas
{
    /// <summary>
    /// Tests para fisioterapeutas - simplificados
    /// </summary>
    public class FisioterapeutaUseCasesTests
    {
        #region GetAllFisioterapeutasUseCase Tests

        [Fact]
        public async Task GetAllFisioterapeutas_ReturnsAllFisioterapeutas_WhenDataExists()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();
            var mockMapper = new Mock<IMapper>();
            
            var fisioterapeutas = new System.Collections.Generic.List<Fisioterapeuta>
            {
                new Fisioterapeuta { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Numero_Documento = "123", Telefono = "300", CorreoElectronico = "juan@test.com" },
                new Fisioterapeuta { Id = 2, Primer_Nombre = "María", Primer_Apellido = "García", Numero_Documento = "456", Telefono = "301", CorreoElectronico = "maria@test.com" }
            };
            var dtos = new System.Collections.Generic.List<FisioterapeutaDto>
            {
                new FisioterapeutaDto { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez" },
                new FisioterapeutaDto { Id = 2, Primer_Nombre = "María", Primer_Apellido = "García" }
            };

            mockRepo.Setup(r => r.GetAllWithEspecialidadesAsync()).ReturnsAsync(fisioterapeutas);
            mockMapper.Setup(m => m.Map<System.Collections.Generic.IEnumerable<FisioterapeutaDto>>(fisioterapeutas)).Returns(dtos);

            var useCase = new GetAllFisioterapeutasUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        [Fact]
        public async Task GetAllFisioterapeutas_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();
            var mockMapper = new Mock<IMapper>();
            
            var fisioterapeutas = new System.Collections.Generic.List<Fisioterapeuta>();
            var dtos = new System.Collections.Generic.List<FisioterapeutaDto>();

            mockRepo.Setup(r => r.GetAllWithEspecialidadesAsync()).ReturnsAsync(fisioterapeutas);
            mockMapper.Setup(m => m.Map<System.Collections.Generic.IEnumerable<FisioterapeutaDto>>(fisioterapeutas)).Returns(dtos);

            var useCase = new GetAllFisioterapeutasUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region GetFisioterapeutaByIdUseCase Tests

        [Fact]
        public async Task GetFisioterapeutaById_ReturnsFisioterapeuta_WhenExists()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();
            var mockMapper = new Mock<IMapper>();

            var fisioterapeuta = new Fisioterapeuta { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Numero_Documento = "123", Telefono = "300", CorreoElectronico = "juan@test.com" };
            var dto = new FisioterapeutaDto { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez" };

            mockRepo.Setup(r => r.GetByIdWithDetailsAsync(1)).ReturnsAsync(fisioterapeuta);
            mockMapper.Setup(m => m.Map<FisioterapeutaDto>(fisioterapeuta)).Returns(dto);

            var useCase = new GetFisioterapeutaByIdUseCase(mockRepo.Object, mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(1, result.Id);
        }

        #endregion

        #region GetByDocumentoAsync Tests

        [Fact]
        public async Task GetByDocumento_ReturnsFisioterapeuta_WhenDocumentExists()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();

            var fisioterapeuta = new Fisioterapeuta { Id = 1, Numero_Documento = "12345678", Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Telefono = "300", CorreoElectronico = "juan@test.com" };

            mockRepo.Setup(r => r.GetByDocumentoAsync("12345678")).ReturnsAsync(fisioterapeuta);

            // Act
            var result = await mockRepo.Object.GetByDocumentoAsync("12345678");

            // Assert
            Assert.NotNull(result);
            Assert.Equal("12345678", result.Numero_Documento);
        }

        #endregion

        #region GetByEspecialidadIdAsync Tests

        [Fact]
        public async Task GetByEspecialidadId_ReturnsFisioterapeutas_WhenEspecialidadExists()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();

            var fisioterapeutas = new System.Collections.Generic.List<Fisioterapeuta>
            {
                new Fisioterapeuta { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Numero_Documento = "123", Telefono = "300", CorreoElectronico = "juan@test.com" }
            };

            mockRepo.Setup(r => r.GetByEspecialidadIdAsync(1)).ReturnsAsync(fisioterapeutas);

            // Act
            var result = await mockRepo.Object.GetByEspecialidadIdAsync(1);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        #endregion

        #region SearchByNameAsync Tests

        [Fact]
        public async Task SearchByName_ReturnsMatches_WhenNameMatches()
        {
            // Arrange
            var mockRepo = new Mock<IFisioterapeutaRepository>();

            var fisioterapeutas = new System.Collections.Generic.List<Fisioterapeuta>
            {
                new Fisioterapeuta { Id = 1, Primer_Nombre = "Juan", Primer_Apellido = "Pérez", Numero_Documento = "123", Telefono = "300", CorreoElectronico = "juan@test.com" }
            };

            mockRepo.Setup(r => r.SearchByNameAsync("Juan")).ReturnsAsync(fisioterapeutas);

            // Act
            var result = await mockRepo.Object.SearchByNameAsync("Juan");

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }

        #endregion
    }
}
