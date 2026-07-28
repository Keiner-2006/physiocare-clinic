using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class FisioterapeutasControllerTests
    {
        private readonly Mock<IGetAllFisioterapeutasUseCase> _mockGetAllFisioterapeutasUseCase;
        private readonly Mock<IGetFisioterapeutaByIdUseCase> _mockGetFisioterapeutaByIdUseCase;
        private readonly Mock<ICreateFisioterapeutaUseCase> _mockCreateFisioterapeutaUseCase;
        private readonly Mock<IFisioterapeutaRepository> _mockFisioterapeutaRepository;
        private readonly FisioterapeutasController _controller;

        public FisioterapeutasControllerTests()
        {
            _mockGetAllFisioterapeutasUseCase = new Mock<IGetAllFisioterapeutasUseCase>();
            _mockGetFisioterapeutaByIdUseCase = new Mock<IGetFisioterapeutaByIdUseCase>();
            _mockCreateFisioterapeutaUseCase = new Mock<ICreateFisioterapeutaUseCase>();
            _mockFisioterapeutaRepository = new Mock<IFisioterapeutaRepository>();
            
            _controller = new FisioterapeutasController(
                _mockGetAllFisioterapeutasUseCase.Object,
                _mockGetFisioterapeutaByIdUseCase.Object,
                _mockCreateFisioterapeutaUseCase.Object,
                _mockFisioterapeutaRepository.Object);
        }

        #region GetFisioterapeutas (GetAll)

        [Fact]
        public async Task GetFisioterapeutas_DeberiaRetornarFisioterapeutas_WhenExistenFisioterapeutas()
        {
            // Arrange
            var fisioterapeutas = new List<FisioterapeutaDto>
            {
                new FisioterapeutaDto
                {
                    Id = 1,
                    Numero_Documento = "12345678",
                    Primer_Nombre = "Juan",
                    Segundo_Nombre = "Carlos",
                    Primer_Apellido = "Pérez",
                    Segundo_Apellido = "García",
                    Telefono = "3001234567",
                    CorreoElectronico = "juan@example.com",
                    Especialidades = new List<FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>
                    {
                        new FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto { Id = 1, NombreEspecialidad = "Fisioterapia Deportiva" }
                    }
                },
                new FisioterapeutaDto
                {
                    Id = 2,
                    Numero_Documento = "87654321",
                    Primer_Nombre = "María",
                    Primer_Apellido = "López",
                    Telefono = "3009876543",
                    CorreoElectronico = "maria@example.com",
                    Especialidades = new List<FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>()
                }
            };

            _mockGetAllFisioterapeutasUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(fisioterapeutas);

            // Act
            var result = await _controller.GetFisioterapeutas();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedFisioterapeutas = okResult.Value.Should().BeAssignableTo<IEnumerable<FisioterapeutaDto>>().Subject;
            returnedFisioterapeutas.Should().HaveCount(2);
            _mockGetAllFisioterapeutasUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetFisioterapeutas_DeberiaRetornarListaVacia_WhenNoExistenFisioterapeutas()
        {
            // Arrange
            var fisioterapeutas = new List<FisioterapeutaDto>();

            _mockGetAllFisioterapeutasUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(fisioterapeutas);

            // Act
            var result = await _controller.GetFisioterapeutas();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedFisioterapeutas = okResult.Value.Should().BeAssignableTo<IEnumerable<FisioterapeutaDto>>().Subject;
            returnedFisioterapeutas.Should().BeEmpty();
            _mockGetAllFisioterapeutasUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region GetFisioterapeuta (GetById)

        [Fact]
        public async Task GetFisioterapeuta_DeberiaRetornarFisioterapeuta_WhenExiste()
        {
            // Arrange
            int id = 1;
            var fisioterapeuta = new FisioterapeutaDto
            {
                Id = id,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Pérez",
                Telefono = "3001234567",
                CorreoElectronico = "juan@example.com",
                Especialidades = new List<FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>()
            };

            _mockGetFisioterapeutaByIdUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync(fisioterapeuta);

            // Act
            var result = await _controller.GetFisioterapeuta(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedFisio = okResult.Value.Should().BeOfType<FisioterapeutaDto>().Subject;
            returnedFisio.Id.Should().Be(id);
            returnedFisio.Primer_Nombre.Should().Be("Juan");
            _mockGetFisioterapeutaByIdUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetFisioterapeuta_DeberiaRetornarNotFound_WhenNoExiste()
        {
            // Arrange
            int id = 99;

            _mockGetFisioterapeutaByIdUseCase
                .Setup(x => x.ExecuteAsync(id))
                .ReturnsAsync((FisioterapeutaDto?)null);

            // Act
            var result = await _controller.GetFisioterapeuta(id);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
            _mockGetFisioterapeutaByIdUseCase.Verify(x => x.ExecuteAsync(id), Times.Once);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_DeberiaRetornarCreated_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Nuevo",
                Segundo_Nombre = "Fisio",
                Primer_Apellido = "Terapeuta",
                Segundo_Apellido = "Nuevo",
                Telefono = "3001234567",
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                CorreoElectronico = "nuevo@fisio.com",
                FechaNacimiento = new System.DateTime(1990, 1, 1),
                GeneroId = 1,
                EspecialidadesIds = new List<int> { 1, 2 }
            };

            var fisioterapeutaCreado = new FisioterapeutaDto
            {
                Id = 10,
                Numero_Documento = dto.Numero_Documento,
                Primer_Nombre = dto.Primer_Nombre,
                Segundo_Nombre = dto.Segundo_Nombre,
                Primer_Apellido = dto.Primer_Apellido,
                Segundo_Apellido = dto.Segundo_Apellido,
                Telefono = dto.Telefono,
                CorreoElectronico = dto.CorreoElectronico,
                Especialidades = new List<FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>()
            };

            _mockCreateFisioterapeutaUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .ReturnsAsync(fisioterapeutaCreado);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result.Result!;
            createdResult.ActionName.Should().Be(nameof(FisioterapeutasController.GetFisioterapeuta));
            createdResult.RouteValues!["id"].Should().Be(fisioterapeutaCreado.Id);
            
            var returnedFisio = createdResult.Value.Should().BeOfType<FisioterapeutaDto>().Subject;
            returnedFisio.Id.Should().Be(fisioterapeutaCreado.Id);
            returnedFisio.Primer_Nombre.Should().Be(fisioterapeutaCreado.Primer_Nombre);
            
            _mockCreateFisioterapeutaUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_WithValidId_ReturnsNoContent()
        {
            var existing = new FisioTrackWeb.Domain.Entities.Fisioterapeuta { Id = 1, Primer_Nombre = "Old", Primer_Apellido = "Name" };
            var dto = new CreateFisioterapeutaDto { Primer_Nombre = "New", Primer_Apellido = "Name" };

            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

            var result = await _controller.Update(1, dto);

            result.Should().BeOfType<NoContentResult>();
            _mockFisioterapeutaRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
            _mockFisioterapeutaRepository.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((FisioTrackWeb.Domain.Entities.Fisioterapeuta)null);

            var result = await _controller.Update(999, new CreateFisioterapeutaDto());

            result.Should().BeOfType<NotFoundResult>();
            _mockFisioterapeutaRepository.Verify(r => r.GetByIdAsync(999), Times.Once);
            _mockFisioterapeutaRepository.Verify(r => r.UpdateAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Fisioterapeuta>()), Times.Never);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            var existing = new FisioTrackWeb.Domain.Entities.Fisioterapeuta { Id = 1 };
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(existing);

            var result = await _controller.Delete(1);

            result.Should().BeOfType<NoContentResult>();
            _mockFisioterapeutaRepository.Verify(r => r.GetByIdAsync(1), Times.Once);
            _mockFisioterapeutaRepository.Verify(r => r.DeleteAsync(existing), Times.Once);
        }

        [Fact]
        public async Task Delete_WithInvalidId_ReturnsNotFound()
        {
            _mockFisioterapeutaRepository.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((FisioTrackWeb.Domain.Entities.Fisioterapeuta)null);

            var result = await _controller.Delete(999);

            result.Should().BeOfType<NotFoundResult>();
            _mockFisioterapeutaRepository.Verify(r => r.DeleteAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Fisioterapeuta>()), Times.Never);
        }

        #endregion
    }
}
