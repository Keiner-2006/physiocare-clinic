using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;
using System;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class SalasControllerTests
    {
        private readonly Mock<ISalaRepository> _mockSalaRepository;
        private readonly SalasController _controller;

        public SalasControllerTests()
        {
            _mockSalaRepository = new Mock<ISalaRepository>();
            _controller = new SalasController(_mockSalaRepository.Object);
        }

        #region GetAll

        [Fact]
        public async Task GetAll_DeberiaRetornarSalas_WhenExistenSalas()
        {
            // Arrange
            var salas = new List<Sala>
            {
                new Sala { Id = 1, Nombre = "Sala 1", Tipo = "Fisioterapia", Estado = "Disponible" },
                new Sala { Id = 2, Nombre = "Sala 2", Tipo = "Psicología", Estado = "Disponible" }
            };

            _mockSalaRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(salas);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            _mockSalaRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAll_DeberiaRetornarListaVacia_WhenNoExistenSalas()
        {
            // Arrange
            var salas = new List<Sala>();
            _mockSalaRepository.Setup(x => x.GetAllAsync()).ReturnsAsync(salas);

            // Act
            var result = await _controller.GetAll();

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            _mockSalaRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        #endregion

        #region GetById

        [Fact]
        public async Task GetById_DeberiaRetornarSala_WhenExiste()
        {
            // Arrange
            int id = 1;
            var sala = new Sala { Id = id, Nombre = "Sala 1", Tipo = "Fisioterapia" };

            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(sala);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Should().BeOfType<OkObjectResult>();
            _mockSalaRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
        }

        [Fact]
        public async Task GetById_DeberiaRetornarNotFound_WhenNoExiste()
        {
            // Arrange
            int id = 99;
            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Sala?)null);

            // Act
            var result = await _controller.GetById(id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockSalaRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
        }

        #endregion

        #region Create

        [Fact]
        public async Task Create_DeberiaRetornarCreated_WhenDatosValidos()
        {
            // Arrange
            var sala = new Sala
            {
                Id = 1,
                Nombre = "Nueva Sala",
                Tipo = "Fisioterapia",
                Estado = "Disponible"
            };

            var salaCreada = new Sala
            {
                Id = 1,
                Nombre = "Nueva Sala",
                Tipo = "Fisioterapia",
                Estado = "Disponible"
            };

            _mockSalaRepository.Setup(x => x.AddAsync(It.IsAny<Sala>())).ReturnsAsync(salaCreada);

            // Act
            var result = await _controller.Create(sala);

            // Assert
            result.Should().BeOfType<CreatedAtActionResult>();
            _mockSalaRepository.Verify(x => x.AddAsync(It.IsAny<Sala>()), Times.Once);
        }

        [Fact]
        public async Task Create_DeberiaRetornarBadRequest_WhenModelStateInvalido()
        {
            // Arrange
            _controller.ModelState.AddModelError("Nombre", "El nombre es requerido");

            // Act
            var result = await _controller.Create(new Sala());

            // Assert
            result.Should().BeOfType<BadRequestObjectResult>();
            _mockSalaRepository.Verify(x => x.AddAsync(It.IsAny<Sala>()), Times.Never);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_DeberiaRetornarNoContent_WhenActualizacionExitosa()
        {
            // Arrange
            int id = 1;
            var sala = new Sala { Id = id, Nombre = "Sala Actualizada", Tipo = "Fisioterapia" };
            var salaExistente = new Sala { Id = id, Nombre = "Sala Original", Tipo = "Fisioterapia" };

            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(salaExistente);
            _mockSalaRepository.Setup(x => x.UpdateAsync(It.IsAny<Sala>())).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Update(id, sala);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockSalaRepository.Verify(x => x.UpdateAsync(It.IsAny<Sala>()), Times.Once);
        }

        [Fact]
        public async Task Update_DeberiaRetornarBadRequest_WhenIdsNoCoinciden()
        {
            // Arrange
            int id = 1;
            var sala = new Sala { Id = 2, Nombre = "Sala" };

            // Act
            var result = await _controller.Update(id, sala);

            // Assert
            result.Should().BeOfType<BadRequestResult>();
            _mockSalaRepository.Verify(x => x.UpdateAsync(It.IsAny<Sala>()), Times.Never);
        }

        [Fact]
        public async Task Update_DeberiaRetornarNotFound_WhenSalaNoExiste()
        {
            // Arrange
            int id = 99;
            var sala = new Sala { Id = id, Nombre = "Sala" };

            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Sala?)null);

            // Act
            var result = await _controller.Update(id, sala);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockSalaRepository.Verify(x => x.UpdateAsync(It.IsAny<Sala>()), Times.Never);
        }

        #endregion

        #region Delete

        [Fact]
        public async Task Delete_DeberiaRetornarNoContent_WhenEliminacionExitosa()
        {
            // Arrange
            int id = 1;
            var sala = new Sala { Id = id, Nombre = "Sala" };

            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync(sala);
            _mockSalaRepository.Setup(x => x.DeleteAsync(id)).Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockSalaRepository.Verify(x => x.DeleteAsync(id), Times.Once);
        }

        [Fact]
        public async Task Delete_DeberiaRetornarNotFound_WhenSalaNoExiste()
        {
            // Arrange
            int id = 99;
            _mockSalaRepository.Setup(x => x.GetByIdAsync(id)).ReturnsAsync((Sala?)null);

            // Act
            var result = await _controller.Delete(id);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockSalaRepository.Verify(x => x.DeleteAsync(It.IsAny<int>()), Times.Never);
        }

        #endregion
    }
}
