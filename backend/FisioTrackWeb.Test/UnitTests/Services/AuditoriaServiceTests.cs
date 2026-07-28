using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports.IRepositories;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Services
{
    public class AuditoriaServiceTests
    {
        private readonly Mock<ILogAuditoriaRepository> _mockRepository;
        private readonly AuditoriaService _service;

        public AuditoriaServiceTests()
        {
            _mockRepository = new Mock<ILogAuditoriaRepository>();
            _service = new AuditoriaService(_mockRepository.Object);
        }

        [Fact]
        public async Task RegistrarAccion_WithAllFields_CreatesLogEntry()
        {
            await _service.RegistrarAccion("CrearPlan", "PlanTratamiento", 1, 5, "Plan creado para paciente 1");

            _mockRepository.Verify(r => r.AddAsync(It.Is<LogAuditoria>(log =>
                log.Accion == "CrearPlan" &&
                log.Modulo == "PlanTratamiento" &&
                log.RegistroId == 1 &&
                log.UsuarioId == 5 &&
                log.Detalle == "Plan creado para paciente 1" &&
                log.Fecha != default)), Times.Once);
        }

        [Fact]
        public async Task RegistrarAccion_WithNullRegistroId_CreatesLogEntry()
        {
            await _service.RegistrarAccion("Pago", "PlanTratamiento", null, 3, null);

            _mockRepository.Verify(r => r.AddAsync(It.Is<LogAuditoria>(log =>
                log.Accion == "Pago" &&
                log.Modulo == "PlanTratamiento" &&
                log.RegistroId == null &&
                log.UsuarioId == 3 &&
                log.Detalle == null)), Times.Once);
        }

        [Fact]
        public async Task RegistrarAccion_WhenRepositoryThrows_PropagatesException()
        {
            _mockRepository
                .Setup(r => r.AddAsync(It.IsAny<LogAuditoria>()))
                .ThrowsAsync(new InvalidOperationException("DB error"));

            await Assert.ThrowsAsync<InvalidOperationException>(() =>
                _service.RegistrarAccion("Test", "Test", 1, 1));
        }
    }
}
