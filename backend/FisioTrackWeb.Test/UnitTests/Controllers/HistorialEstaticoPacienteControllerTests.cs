using Xunit;
using Moq;
using FluentAssertions;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class HistorialEstaticoPacienteControllerTests
    {
        private readonly Mock<IHistorialEstaticoPacienteRepository> _mockRepo;
        private readonly HistorialEstaticoPacienteController _controller;

        public HistorialEstaticoPacienteControllerTests()
        {
            _mockRepo = new Mock<IHistorialEstaticoPacienteRepository>();
            _controller = new HistorialEstaticoPacienteController(_mockRepo.Object);
        }

        #region GetByPaciente

        [Fact]
        public async Task GetByPaciente_WithValidId_ReturnsOk()
        {
            var historial = new FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente
            {
                Id = 1,
                PacienteId = 1,
                HistoriaBase = "Historia base",
                DiagnosticoActual = "Diagnostico"
            };
            _mockRepo.Setup(r => r.GetByPacienteIdAsync(1)).ReturnsAsync(historial);

            var result = await _controller.GetByPaciente(1);

            var okResult = result.Should().BeOfType<OkObjectResult>().Subject;
            _mockRepo.Verify(r => r.GetByPacienteIdAsync(1), Times.Once);
        }

        [Fact]
        public async Task GetByPaciente_WithInvalidId_ReturnsNotFound()
        {
            _mockRepo.Setup(r => r.GetByPacienteIdAsync(999)).ReturnsAsync((FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente)null);

            var result = await _controller.GetByPaciente(999);

            var notFoundResult = result.Should().BeOfType<NotFoundObjectResult>().Subject;
            _mockRepo.Verify(r => r.GetByPacienteIdAsync(999), Times.Once);
        }

        #endregion

        #region Update

        [Fact]
        public async Task Update_WithValidId_ReturnsNoContent()
        {
            var historial = new FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente { Id = 1, HistoriaBase = "Old" };
            var request = new UpdateHistorialRequest { HistoriaBase = "New" };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(historial);

            var result = await _controller.Update(1, request);

            result.Should().BeOfType<NoContentResult>();
            _mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
            _mockRepo.Verify(r => r.UpdateAsync(historial), Times.Once);
        }

        [Fact]
        public async Task Update_WithInvalidId_ReturnsNotFound()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente)null);

            var result = await _controller.Update(999, new UpdateHistorialRequest());

            result.Should().BeOfType<NotFoundResult>();
            _mockRepo.Verify(r => r.GetByIdAsync(999), Times.Once);
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente>()), Times.Never);
        }

        [Fact]
        public async Task Update_WithOnlyHistoriaBase_UpdatesOnlyThatField()
        {
            var historial = new FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente
            {
                Id = 1,
                HistoriaBase = "Old Historia",
                DiagnosticoActual = "Old Diagnostico"
            };
            var request = new UpdateHistorialRequest { HistoriaBase = "New Historia", DiagnosticoActual = null };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(historial);

            var result = await _controller.Update(1, request);

            result.Should().BeOfType<NoContentResult>();
            Assert.Equal("New Historia", historial.HistoriaBase);
            Assert.Equal("Old Diagnostico", historial.DiagnosticoActual);
        }

        [Fact]
        public async Task Update_WithOnlyDiagnosticoActual_UpdatesOnlyThatField()
        {
            var historial = new FisioTrackWeb.Domain.Entities.Historial_Estatico_Paciente
            {
                Id = 1,
                HistoriaBase = "Old Historia",
                DiagnosticoActual = "Old Diagnostico"
            };
            var request = new UpdateHistorialRequest { HistoriaBase = null, DiagnosticoActual = "New Diagnostico" };

            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(historial);

            var result = await _controller.Update(1, request);

            result.Should().BeOfType<NoContentResult>();
            Assert.Equal("Old Historia", historial.HistoriaBase);
            Assert.Equal("New Diagnostico", historial.DiagnosticoActual);
        }

        #endregion
    }
}
