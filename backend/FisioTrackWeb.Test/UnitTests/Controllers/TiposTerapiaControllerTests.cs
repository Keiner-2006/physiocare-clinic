using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class TiposTerapiaControllerTests
    {
        private readonly Mock<IGetAllTiposTerapiaUseCase> _mockGetAllTiposTerapiaUseCase;
        private readonly Mock<ICreateTipoTerapiaUseCase> _mockCreateTipoTerapiaUseCase;
        private readonly Mock<IUpdateTipoTerapiaUseCase> _mockUpdateTipoTerapiaUseCase;
        private readonly Mock<ITiposTerapiaRepository> _mockTiposTerapiaRepository;
        private readonly TiposTerapiaController _controller;

        public TiposTerapiaControllerTests()
        {
            _mockGetAllTiposTerapiaUseCase = new Mock<IGetAllTiposTerapiaUseCase>();
            _mockCreateTipoTerapiaUseCase = new Mock<ICreateTipoTerapiaUseCase>();
            _mockUpdateTipoTerapiaUseCase = new Mock<IUpdateTipoTerapiaUseCase>();
            _mockTiposTerapiaRepository = new Mock<ITiposTerapiaRepository>();
            
            _controller = new TiposTerapiaController(
                _mockGetAllTiposTerapiaUseCase.Object,
                _mockCreateTipoTerapiaUseCase.Object,
                _mockUpdateTipoTerapiaUseCase.Object,
                _mockTiposTerapiaRepository.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_DeberiaRetornarTiposTerapia_WhenExistenTipos()
        {
            // Arrange
            var tipos = new List<TipoTerapiaDto>
            {
                new TipoTerapiaDto
                {
                    Id = 1,
                    NombreTerapia = "Terapia Física",
                    Descripcion = "Terapia física para rehabilitación",
                    Duracion_Estandar = TimeSpan.FromMinutes(60),
                    Materiales_Fijos = "Camilla, bandas elásticas",
                    CostoBase = 50.00m
                },
                new TipoTerapiaDto
                {
                    Id = 2,
                    NombreTerapia = "Masoterapia",
                    Descripcion = "Masaje terapéutico",
                    Duracion_Estandar = TimeSpan.FromMinutes(45),
                    Materiales_Fijos = "Aceites de masaje",
                    CostoBase = 40.00m
                }
            };

            _mockGetAllTiposTerapiaUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tipos);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoTerapiaDto>>().Subject;
            returnedTipos.Should().HaveCount(2);
            _mockGetAllTiposTerapiaUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAll_DeberiaRetornarListaVacia_WhenNoExistenTipos()
        {
            // Arrange
            var tipos = new List<TipoTerapiaDto>();

            _mockGetAllTiposTerapiaUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(tipos);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipos = okResult.Value.Should().BeAssignableTo<IEnumerable<TipoTerapiaDto>>().Subject;
            returnedTipos.Should().BeEmpty();
            _mockGetAllTiposTerapiaUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_DeberiaRetornarCreated_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateTipoTerapiaDto
            {
                NombreTerapia = "Terapia Ocupacional",
                Descripcion = "Terapia ocupacional para pacientes",
                Duracion_Estandar = TimeSpan.FromMinutes(50),
                Materiales_Fijos = "Tableros, pelotas"
            };

            var tipoCreado = new TipoTerapiaDto
            {
                Id = 10,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                Materiales_Fijos = dto.Materiales_Fijos,
                CostoBase = 45.00m
            };

            _mockCreateTipoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .ReturnsAsync(tipoCreado);

            // Act
            var result = await _controller.Create(dto);

            // Assert
            result.Result.Should().BeOfType<CreatedAtActionResult>();
            var createdResult = (CreatedAtActionResult)result.Result!;
            createdResult.ActionName.Should().Be(nameof(TiposTerapiaController.GetAll));
            createdResult.RouteValues!["id"].Should().Be(tipoCreado.Id);
            
            var returnedTipo = createdResult.Value.Should().BeOfType<TipoTerapiaDto>().Subject;
            returnedTipo.Id.Should().Be(tipoCreado.Id);
            returnedTipo.NombreTerapia.Should().Be(tipoCreado.NombreTerapia);
            
            _mockCreateTipoTerapiaUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_DeberiaRetornarOk_WhenDatosValidos()
        {
            // Arrange
            int id = 1;
            var dto = new UpdateTipoTerapiaDto
            {
                Id = id,
                NombreTerapia = "Terapia Física Actualizada",
                Descripcion = "Nueva descripción",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Camilla, bandas"
            };

            var tipoActualizado = new TipoTerapiaDto
            {
                Id = dto.Id,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                Materiales_Fijos = dto.Materiales_Fijos,
                CostoBase = 55.00m
            };

            _mockUpdateTipoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .ReturnsAsync(tipoActualizado);

            // Act
            var result = await _controller.Update(id, dto);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipo = okResult.Value.Should().BeOfType<TipoTerapiaDto>().Subject;
            returnedTipo.Id.Should().Be(id);
            returnedTipo.NombreTerapia.Should().Be(dto.NombreTerapia);
            
            _mockUpdateTipoTerapiaUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        [Fact]
        public async Task Update_DeberiaRetornarBadRequest_WhenIdsNoCoinciden()
        {
            // Arrange
            int id = 1;
            var dto = new UpdateTipoTerapiaDto
            {
                Id = 2, // Diferente del ID en la ruta
                NombreTerapia = "Terapia Física",
                Descripcion = "Descripción",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Materiales"
            };

            // Act
            var result = await _controller.Update(id, dto);

            // Assert
            result.Result.Should().BeOfType<BadRequestObjectResult>();
            _mockUpdateTipoTerapiaUseCase.Verify(x => x.ExecuteAsync(It.IsAny<UpdateTipoTerapiaDto>()), Times.Never);
        }

        [Fact]
        public async Task Update_DeberiaRetornarNotFound_WhenTipoNoExiste()
        {
            // Arrange
            int id = 99;
            var dto = new UpdateTipoTerapiaDto
            {
                Id = id,
                NombreTerapia = "Terapia Inexistente",
                Descripcion = "Descripción",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Materiales"
            };

            _mockUpdateTipoTerapiaUseCase
                .Setup(x => x.ExecuteAsync(dto))
                .Throws(new KeyNotFoundException("Tipo de terapia no encontrado"));

            // Act
            var result = await _controller.Update(id, dto);

            // Assert
            result.Result.Should().BeOfType<NotFoundObjectResult>();
            var notFoundResult = (NotFoundObjectResult)result.Result!;
            notFoundResult.Value.Should().NotBeNull();
            
            _mockUpdateTipoTerapiaUseCase.Verify(x => x.ExecuteAsync(dto), Times.Once);
        }

        #endregion

        #region GetById

        [Fact]
        public async Task GetById_DeberiaRetornarTipo_WhenExiste()
        {
            // Arrange
            int id = 1;
            var entity = new TiposTerapia
            {
                Id = id,
                NombreTerapia = "Terapia Física",
                Descripcion = "Terapia física para rehabilitación",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Camilla, bandas elásticas",
                CostoBase = 50.00m
            };

            _mockTiposTerapiaRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(entity);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Result.Should().BeOfType<OkObjectResult>();
            var okResult = (OkObjectResult)result.Result!;
            var returnedTipo = okResult.Value.Should().BeOfType<TipoTerapiaDto>().Subject;
            returnedTipo.Id.Should().Be(entity.Id);
            returnedTipo.NombreTerapia.Should().Be(entity.NombreTerapia);
            returnedTipo.Descripcion.Should().Be(entity.Descripcion);
            returnedTipo.Duracion_Estandar.Should().Be(entity.Duracion_Estandar);
            returnedTipo.CostoBase.Should().Be(entity.CostoBase);
            _mockTiposTerapiaRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetById_DeberiaRetornarNotFound_WhenNoExiste()
        {
            // Arrange
            int id = 99;

            _mockTiposTerapiaRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((TiposTerapia?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
            _mockTiposTerapiaRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_DeberiaRetornarNoContent_WhenExiste()
        {
            // Arrange
            int id = 1;
            var entity = new TiposTerapia
            {
                Id = id,
                NombreTerapia = "Terapia Física",
                Descripcion = "Terapia física para rehabilitación",
                Duracion_Estandar = TimeSpan.FromMinutes(60),
                Materiales_Fijos = "Camilla, bandas elásticas",
                CostoBase = 50.00m
            };

            _mockTiposTerapiaRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(entity);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockTiposTerapiaRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockTiposTerapiaRepository.Verify(r => r.DeleteAsync(entity), Times.Once);
        }

        [Fact]
        public async Task Delete_DeberiaRetornarNotFound_WhenNoExiste()
        {
            // Arrange
            int id = 99;

            _mockTiposTerapiaRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((TiposTerapia?)null);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockTiposTerapiaRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockTiposTerapiaRepository.Verify(r => r.DeleteAsync(It.IsAny<TiposTerapia>()), Times.Never);
        }

        #endregion
    }
}
