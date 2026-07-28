using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using System.Collections.Generic;
using System.Threading.Tasks;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class DisponibilidadControllerTests
    {
        private readonly Mock<IGetAllHorariosDisponibilidadUseCase> _mockGetAllHorariosUseCase;
        private readonly Mock<IGetHorarioDisponibilidadUseCase> _mockGetHorarioUseCase;
        private readonly Mock<ICreateHorarioUseCase> _mockCreateHorarioUseCase;
        private readonly Mock<IUpdateHorarioUseCase> _mockUpdateHorarioUseCase;
        private readonly Mock<IHorarioDisponibilidadRepository> _mockHorarioRepository;
        private readonly DisponibilidadController _controller;

        public DisponibilidadControllerTests()
        {
            _mockGetAllHorariosUseCase = new Mock<IGetAllHorariosDisponibilidadUseCase>();
            _mockGetHorarioUseCase = new Mock<IGetHorarioDisponibilidadUseCase>();
            _mockCreateHorarioUseCase = new Mock<ICreateHorarioUseCase>();
            _mockUpdateHorarioUseCase = new Mock<IUpdateHorarioUseCase>();
            _mockHorarioRepository = new Mock<IHorarioDisponibilidadRepository>();

            _controller = new DisponibilidadController(
                _mockGetAllHorariosUseCase.Object,
                _mockGetHorarioUseCase.Object,
                _mockCreateHorarioUseCase.Object,
                _mockUpdateHorarioUseCase.Object,
                _mockHorarioRepository.Object
            );
        }

        #region GetAll Tests

        [Fact]
        public async Task GetAll_ReturnsOk_WithListOfHorarios()
        {
            // Arrange
            var horarios = new List<HorarioDisponibilidadDto>
            {
                new HorarioDisponibilidadDto
                {
                    Id = 1,
                    FisioterapeutaId = 1,
                    NombreFisioterapeuta = "Dr. Juan",
                    DiaSemana = DayOfWeek.Monday,
                    HoraInicio = new TimeSpan(8, 0, 0),
                    HoraFin = new TimeSpan(12, 0, 0),
                    Disponible = true
                },
                new HorarioDisponibilidadDto
                {
                    Id = 2,
                    FisioterapeutaId = 1,
                    NombreFisioterapeuta = "Dr. Juan",
                    DiaSemana = DayOfWeek.Wednesday,
                    HoraInicio = new TimeSpan(14, 0, 0),
                    HoraFin = new TimeSpan(18, 0, 0),
                    Disponible = true
                }
            };

            _mockGetAllHorariosUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(horarios);

            // Act
            var result = await _controller.GetAll();

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorarios = okResult.Value.Should().BeAssignableTo<IEnumerable<HorarioDisponibilidadDto>>().Subject;
            returnedHorarios.Should().HaveCount(2);
        }

        [Fact]
        public async Task GetAll_ReturnsEmptyList_WhenNoHorariosExist()
        {
            // Arrange
            var horarios = new List<HorarioDisponibilidadDto>();
            _mockGetAllHorariosUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(horarios);

            // Act
            var result = await _controller.GetAll();

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorarios = okResult.Value.Should().BeAssignableTo<IEnumerable<HorarioDisponibilidadDto>>().Subject;
            returnedHorarios.Should().BeEmpty();
        }

        [Fact]
        public async Task GetAll_CallsUseCase_Once()
        {
            // Arrange
            _mockGetAllHorariosUseCase
                .Setup(x => x.ExecuteAsync())
                .ReturnsAsync(new List<HorarioDisponibilidadDto>());

            // Act
            await _controller.GetAll();

            // Assert
            _mockGetAllHorariosUseCase.Verify(x => x.ExecuteAsync(), Times.Once);
        }

        #endregion

        #region GetByFisioterapeuta Tests

        [Fact]
        public async Task GetByFisioterapeuta_ReturnsOk_WithListOfHorarios()
        {
            // Arrange
            var horarios = new List<HorarioDisponibilidadDto>
            {
                new HorarioDisponibilidadDto
                {
                    Id = 1,
                    FisioterapeutaId = 1,
                    NombreFisioterapeuta = "Dr. Juan",
                    DiaSemana = DayOfWeek.Monday,
                    HoraInicio = new TimeSpan(8, 0, 0),
                    HoraFin = new TimeSpan(12, 0, 0),
                    Disponible = true
                }
            };

            _mockGetHorarioUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(horarios);

            // Act
            var result = await _controller.GetByFisioterapeuta(1);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorarios = okResult.Value.Should().BeAssignableTo<IEnumerable<HorarioDisponibilidadDto>>().Subject;
            returnedHorarios.Should().HaveCount(1);
        }

        [Fact]
        public async Task GetByFisioterapeuta_ReturnsEmptyList_WhenNoHorariosExist()
        {
            // Arrange
            var horarios = new List<HorarioDisponibilidadDto>();
            _mockGetHorarioUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(horarios);

            // Act
            var result = await _controller.GetByFisioterapeuta(1);

            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorarios = okResult.Value.Should().BeAssignableTo<IEnumerable<HorarioDisponibilidadDto>>().Subject;
            returnedHorarios.Should().BeEmpty();
        }

        [Fact]
        public async Task GetByFisioterapeuta_CallsUseCase_Once()
        {
            // Arrange
            _mockGetHorarioUseCase
                .Setup(x => x.ExecuteAsync(1))
                .ReturnsAsync(new List<HorarioDisponibilidadDto>());

            // Act
            await _controller.GetByFisioterapeuta(1);

            // Assert
            _mockGetHorarioUseCase.Verify(x => x.ExecuteAsync(1), Times.Once);
        }

        #endregion

        #region Post Tests

        [Fact]
        public async Task Post_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateHorarioDto
            {
                FisioterapeutaId = 1,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(8, 0, 0),
                HoraFin = new TimeSpan(12, 0, 0),
                Disponible = true
            };

            var horarioDto = new HorarioDisponibilidadDto
            {
                Id = 1,
                FisioterapeutaId = 1,
                NombreFisioterapeuta = "Dr. Juan",
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(8, 0, 0),
                HoraFin = new TimeSpan(12, 0, 0),
                Disponible = true
            };

            _mockCreateHorarioUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(horarioDto);

            // Act
            var result = await _controller.Post(createDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorario = okResult.Value.Should().BeOfType<HorarioDisponibilidadDto>().Subject;
            returnedHorario.Id.Should().Be(1);
            returnedHorario.DiaSemana.Should().Be(DayOfWeek.Monday);
        }

        [Fact]
        public async Task Post_CallsUseCase_Once()
        {
            // Arrange
            var createDto = new CreateHorarioDto
            {
                FisioterapeutaId = 1,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(8, 0, 0),
                HoraFin = new TimeSpan(12, 0, 0),
                Disponible = true
            };

            _mockCreateHorarioUseCase
                .Setup(x => x.ExecuteAsync(createDto))
                .ReturnsAsync(new HorarioDisponibilidadDto { Id = 1 });

            // Act
            await _controller.Post(createDto);

            // Assert
            _mockCreateHorarioUseCase.Verify(x => x.ExecuteAsync(createDto), Times.Once);
        }

        #endregion

        #region Put Tests

        [Fact]
        public async Task Put_ReturnsOk_WhenSuccessful()
        {
            // Arrange
            var updateDto = new HorarioDisponibilidadDto
            {
                Id = 1,
                FisioterapeutaId = 1,
                NombreFisioterapeuta = "Dr. Juan",
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = new TimeSpan(9, 0, 0),
                HoraFin = new TimeSpan(13, 0, 0),
                Disponible = true
            };

            _mockUpdateHorarioUseCase
                .Setup(x => x.ExecuteAsync(1, updateDto))
                .ReturnsAsync(updateDto);

            // Act
            var result = await _controller.Put(1, updateDto);

            // Assert
            var okResult = result.Result.Should().BeOfType<OkObjectResult>().Subject;
            var returnedHorario = okResult.Value.Should().BeOfType<HorarioDisponibilidadDto>().Subject;
            returnedHorario.HoraInicio.Should().Be(new TimeSpan(9, 0, 0));
        }

        [Fact]
        public async Task Put_ReturnsNotFound_WhenHorarioNotFound()
        {
            // Arrange
            var updateDto = new HorarioDisponibilidadDto
            {
                Id = 1,
                FisioterapeutaId = 1
            };

            _mockUpdateHorarioUseCase
                .Setup(x => x.ExecuteAsync(1, updateDto))
                .ReturnsAsync((HorarioDisponibilidadDto?)null);

            // Act
            var result = await _controller.Put(1, updateDto);

            // Assert
            result.Result.Should().BeOfType<NotFoundResult>();
        }

        [Fact]
        public async Task Put_CallsUseCase_Once()
        {
            // Arrange
            var updateDto = new HorarioDisponibilidadDto
            {
                Id = 1,
                FisioterapeutaId = 1
            };

            _mockUpdateHorarioUseCase
                .Setup(x => x.ExecuteAsync(1, updateDto))
                .ReturnsAsync(new HorarioDisponibilidadDto { Id = 1 });

            // Act
            await _controller.Put(1, updateDto);

            // Assert
            _mockUpdateHorarioUseCase.Verify(x => x.ExecuteAsync(1, updateDto), Times.Once);
        }

        #endregion

        #region Delete Tests

        [Fact]
        public async Task Delete_ReturnsNoContent_WhenHorarioExists()
        {
            int horarioId = 1;
            var entity = new Horario_Disponibilidad { Id = horarioId };

            _mockHorarioRepository
                .Setup(x => x.GetByIdAsync(horarioId))
                .ReturnsAsync(entity);
            _mockHorarioRepository
                .Setup(x => x.DeleteAsync(entity))
                .Returns(Task.CompletedTask);

            var result = await _controller.Delete(horarioId);

            result.Should().BeOfType<NoContentResult>();
            _mockHorarioRepository.Verify(x => x.GetByIdAsync(horarioId), Times.Once);
            _mockHorarioRepository.Verify(x => x.DeleteAsync(entity), Times.Once);
        }

        [Fact]
        public async Task Delete_ReturnsNotFound_WhenHorarioDoesNotExist()
        {
            int horarioId = 999;

            _mockHorarioRepository
                .Setup(x => x.GetByIdAsync(horarioId))
                .ReturnsAsync((Horario_Disponibilidad?)null);

            var result = await _controller.Delete(horarioId);

            result.Should().BeOfType<NotFoundResult>();
            _mockHorarioRepository.Verify(x => x.GetByIdAsync(horarioId), Times.Once);
            _mockHorarioRepository.Verify(x => x.DeleteAsync(It.IsAny<Horario_Disponibilidad>()), Times.Never);
        }

        #endregion
    }
}
