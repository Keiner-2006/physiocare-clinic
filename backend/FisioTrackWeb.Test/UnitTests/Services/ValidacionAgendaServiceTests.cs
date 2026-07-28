using FisioTrackWeb.Application.Ports.IServices;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Ports;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Services
{
    public class ValidacionAgendaServiceTests
    {
        private readonly Mock<ISesionRepository> _mockSesionRepository;
        private readonly ValidacionAgendaService _service;

        public ValidacionAgendaServiceTests()
        {
            _mockSesionRepository = new Mock<ISesionRepository>();
            _service = new ValidacionAgendaService(_mockSesionRepository.Object);
        }

        [Fact]
        public async Task ValidarDisponibilidad_WhenFisioterapeutaAndSalaAvailable_ReturnsOk()
        {
            _mockSesionRepository
                .Setup(r => r.EstaFisioterapeutaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(true);
            _mockSesionRepository
                .Setup(r => r.EstaSalaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(true);

            var result = await _service.ValidarDisponibilidad(1, 1, DateTime.Now, 60);

            Assert.True(result.EsValido);
            Assert.Null(result.MensajeError);
        }

        [Fact]
        public async Task ValidarDisponibilidad_WhenFisioterapeutaNotAvailable_ReturnsError()
        {
            _mockSesionRepository
                .Setup(r => r.EstaFisioterapeutaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(false);

            var result = await _service.ValidarDisponibilidad(1, 1, DateTime.Now, 60);

            Assert.False(result.EsValido);
            Assert.Contains("no está disponible", result.MensajeError);
        }

        [Fact]
        public async Task ValidarDisponibilidad_WhenSalaNotAvailable_ReturnsError()
        {
            _mockSesionRepository
                .Setup(r => r.EstaFisioterapeutaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(true);
            _mockSesionRepository
                .Setup(r => r.EstaSalaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(false);

            var result = await _service.ValidarDisponibilidad(1, 1, DateTime.Now, 60);

            Assert.False(result.EsValido);
            Assert.Contains("sala no está disponible", result.MensajeError);
        }

        [Fact]
        public async Task ValidarDisponibilidad_WithZeroDuration_UsesDefault60Minutes()
        {
            _mockSesionRepository
                .Setup(r => r.EstaFisioterapeutaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(true);
            _mockSesionRepository
                .Setup(r => r.EstaSalaDisponible(1, It.IsAny<DateTime>(), 60))
                .Returns(true);

            var result = await _service.ValidarDisponibilidad(1, 1, DateTime.Now, 0);

            Assert.True(result.EsValido);
            _mockSesionRepository.Verify(r => r.EstaFisioterapeutaDisponible(1, It.IsAny<DateTime>(), 60), Times.Once);
        }
    }
}
