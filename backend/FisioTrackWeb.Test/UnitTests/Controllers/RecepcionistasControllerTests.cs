using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using AutoMapper;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Application.UseCases.Recepcionistas;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Entities;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class RecepcionistasControllerTests
    {
        private readonly Mock<ICreateRecepcionistaUseCase> _mockCreateUseCase;
        private readonly Mock<IUpdateRecepcionistaUseCase> _mockUpdateUseCase;
        private readonly Mock<IGetAllRecepcionistasUseCase> _mockGetAllUseCase;
        private readonly Mock<IRecepcionistaRepository> _mockRecepcionistaRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly RecepcionistasController _controller;

        public RecepcionistasControllerTests()
        {
            _mockCreateUseCase = new Mock<ICreateRecepcionistaUseCase>();
            _mockUpdateUseCase = new Mock<IUpdateRecepcionistaUseCase>();
            _mockGetAllUseCase = new Mock<IGetAllRecepcionistasUseCase>();
            _mockRecepcionistaRepository = new Mock<IRecepcionistaRepository>();
            _mockMapper = new Mock<IMapper>();

            _controller = new RecepcionistasController(
                _mockCreateUseCase.Object,
                _mockUpdateUseCase.Object,
                _mockGetAllUseCase.Object,
                _mockRecepcionistaRepository.Object,
                _mockMapper.Object
            );
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ReturnsOkResult_WithListOfRecepcionistas()
        {
            // Arrange
            var recepcionistas = new List<RecepcionistaDto>
            {
                new RecepcionistaDto { Id = 1, Primer_Nombre = "Maria", Primer_Apellido = "Lopez", CorreoElectronico = "maria@test.com", Telefono = "1234567890" },
                new RecepcionistaDto { Id = 2, Primer_Nombre = "Juan", Primer_Apellido = "Perez", CorreoElectronico = "juan@test.com", Telefono = "0987654321" }
            };

            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(recepcionistas);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecepcionistas = okResult.Value.Should().BeAssignableTo<IEnumerable<RecepcionistaDto>>().Subject;
            returnedRecepcionistas.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoRecepcionistasExist()
        {
            // Arrange
            var recepcionistas = new List<RecepcionistaDto>();
            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(recepcionistas);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecepcionistas = okResult.Value.Should().BeAssignableTo<IEnumerable<RecepcionistaDto>>().Subject;
            returnedRecepcionistas.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAll_CallsUseCase_Once()
        {
            // Arrange
            _mockGetAllUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(new List<RecepcionistaDto>());

            // Act
            await _controller.GetAll();

            // Assert
            _mockGetAllUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region Create Tests

        [Fact]
        public async Task Create_ReturnsCreatedAtAction_WhenValidDto()
        {
            // Arrange
            var createDto = new CreateRecepcionistaDto
            {
                Primer_Nombre = "Ana",
                Primer_Apellido = "Garcia",
                CorreoElectronico = "ana@test.com",
                Telefono = "1234567890",
                Numero_Documento = "12345678",
                TipoDocumentoId = 1,
                EstadoCivilId = 1,
                GeneroId = 1,
                FechaNacimiento = new System.DateTime(1990, 1, 1)
            };

            var createdRecepcionista = new RecepcionistaDto
            {
                Id = 1,
                Primer_Nombre = "Ana",
                Primer_Apellido = "Garcia",
                CorreoElectronico = "ana@test.com",
                Telefono = "1234567890"
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(createdRecepcionista);

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var createdResult = result.Should().BeOfType<CreatedAtActionResult>().Subject;
            createdResult.ActionName.Should().Be(nameof(RecepcionistasController.GetAll));
            var recepcionista = createdResult.Value.Should().BeOfType<RecepcionistaDto>().Subject;
            recepcionista.Id.Should().Be(1);
            recepcionista.Primer_Nombre.Should().Be("Ana");
        }

        [Fact]
        public async Task Create_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var createDto = new CreateRecepcionistaDto
            {
                Primer_Nombre = "Test",
                CorreoElectronico = "test@test.com",
                Numero_Documento = "12345",
                TipoDocumentoId = 1,
                EstadoCivilId = 1,
                GeneroId = 1,
                Telefono = "123",
                FechaNacimiento = new System.DateTime(1990, 1, 1)
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ThrowsAsync(new Exception("Email already exists"));

            // Act
            var result = await _controller.Create(createDto);

            // Assert
            var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequestResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task Create_CallsUseCase_Once()
        {
            // Arrange
            var createDto = new CreateRecepcionistaDto
            {
                Primer_Nombre = "New",
                Primer_Apellido = "Recepcionista",
                CorreoElectronico = "new@test.com",
                Telefono = "123",
                Numero_Documento = "12345",
                TipoDocumentoId = 1,
                EstadoCivilId = 1,
                GeneroId = 1,
                FechaNacimiento = new System.DateTime(1990, 1, 1)
            };

            _mockCreateUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(new RecepcionistaDto { Id = 1 });

            // Act
            await _controller.Create(createDto);

            // Assert
            _mockCreateUseCase.Verify(x => x.ExecuteAsync(createDto), Times.Once);
        }

        #endregion

        #region Update Tests

        [Fact]
        public async Task Update_ReturnsOk_WhenRecepcionistaExists()
        {
            // Arrange
            int recepcionistaId = 1;
            var updateDto = new UpdateRecepcionistaDto
            {
                Id = recepcionistaId,
                Primer_Nombre = "Ana Updated",
                CorreoElectronico = "ana.updated@test.com",
                Telefono = "9999999999"
            };

            var updatedRecepcionista = new RecepcionistaDto
            {
                Id = recepcionistaId,
                Primer_Nombre = "Ana Updated",
                CorreoElectronico = "ana.updated@test.com",
                Telefono = "9999999999"
            };

            _mockUpdateUseCase
                .Setup(x => x.ExecuteAsync(updateDto))
                .ReturnsAsync(updatedRecepcionista);

            // Act
            var result = await _controller.Update(recepcionistaId, updateDto);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var recepcionista = okResult.Value.Should().BeOfType<RecepcionistaDto>().Subject;
            recepcionista.Primer_Nombre.Should().Be("Ana Updated");
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_WhenIdsMismatch()
        {
            // Arrange
            int routeId = 1;
            var updateDto = new UpdateRecepcionistaDto
            {
                Id = 2, // Different ID
                Primer_Nombre = "Test"
            };

            // Act
            var result = await _controller.Update(routeId, updateDto);

            // Assert
            var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequestResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task Update_ReturnsNotFound_WhenRecepcionistaNotFound()
        {
            // Arrange
            int recepcionistaId = 999;
            var updateDto = new UpdateRecepcionistaDto
            {
                Id = recepcionistaId,
                Primer_Nombre = "Non-existent"
            };

            _mockUpdateUseCase
                .Setup(x => x.ExecuteAsync(updateDto))
                .ThrowsAsync(new KeyNotFoundException($"Recepcionista with id {recepcionistaId} not found"));

            // Act
            var result = await _controller.Update(recepcionistaId, updateDto);

            // Assert
            var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
            notFoundResult.Value.Should().NotBeNull();
        }

        [Fact]
        public async Task Update_ReturnsBadRequest_WhenGeneralException()
        {
            // Arrange
            int recepcionistaId = 1;
            var updateDto = new UpdateRecepcionistaDto
            {
                Id = recepcionistaId,
                Primer_Nombre = "Test"
            };

            _mockUpdateUseCase
                .Setup(x => x.ExecuteAsync(updateDto))
                .ThrowsAsync(new Exception("General error"));

            // Act
            var result = await _controller.Update(recepcionistaId, updateDto);

            // Assert
            var badRequestResult = result.Should().BeOfType<BadRequestObjectResult>().Subject;
            badRequestResult.Value.Should().NotBeNull();
        }

        #endregion

        #region GetById Tests

        [Fact]
        public async Task GetById_ReturnsOk_WhenRecepcionistaExists()
        {
            // Arrange
            int recepcionistaId = 1;
            var entity = new Recepcionista { Id = recepcionistaId };
            var dto = new RecepcionistaDto { Id = recepcionistaId, Primer_Nombre = "Maria" };

            _mockRecepcionistaRepository
                .Setup(x => x.GetByIdWithDetailsAsync(recepcionistaId))
                .ReturnsAsync(entity);
            _mockMapper
                .Setup(x => x.Map<RecepcionistaDto>(entity))
                .Returns(dto);

            // Act
            var result = await _controller.GetById(recepcionistaId);

            // Assert
            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedRecepcionista = okResult.Value.Should().BeOfType<RecepcionistaDto>().Subject;
            returnedRecepcionista.Id.Should().Be(recepcionistaId);
        }

        [Fact]
        public async Task GetById_ReturnsNotFound_WhenRecepcionistaDoesNotExist()
        {
            // Arrange
            int recepcionistaId = 999;

            _mockRecepcionistaRepository
                .Setup(x => x.GetByIdWithDetailsAsync(recepcionistaId))
                .ReturnsAsync((Recepcionista?)null);

            // Act
            var result = await _controller.GetById(recepcionistaId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenRecepcionistaExists()
        {
            // Arrange
            int recepcionistaId = 1;
            var entity = new Recepcionista { Id = recepcionistaId };

            _mockRecepcionistaRepository
                .Setup(x => x.GetByIdAsync(recepcionistaId))
                .ReturnsAsync(entity);
            _mockRecepcionistaRepository
                .Setup(x => x.DeleteAsync(entity))
                .Returns(Task.CompletedTask);

            // Act
            var result = await _controller.Delete(recepcionistaId);

            // Assert
            result.Should().BeOfType<NoContentResult>();
            _mockRecepcionistaRepository.Verify(x => x.GetByIdAsync(recepcionistaId), Times.Once);
            _mockRecepcionistaRepository.Verify(x => x.DeleteAsync(entity), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenRecepcionistaDoesNotExist()
        {
            // Arrange
            int recepcionistaId = 999;

            _mockRecepcionistaRepository
                .Setup(x => x.GetByIdAsync(recepcionistaId))
                .ReturnsAsync((Recepcionista?)null);

            // Act
            var result = await _controller.Delete(recepcionistaId);

            // Assert
            result.Should().BeOfType<NotFoundResult>();
            _mockRecepcionistaRepository.Verify(x => x.GetByIdAsync(recepcionistaId), Times.Once);
            _mockRecepcionistaRepository.Verify(x => x.DeleteAsync(It.IsAny<Recepcionista>()), Times.Never);
        }

        #endregion
    }
}
