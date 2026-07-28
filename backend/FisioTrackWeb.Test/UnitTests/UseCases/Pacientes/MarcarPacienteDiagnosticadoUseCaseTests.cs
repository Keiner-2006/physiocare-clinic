using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pacientes
{
    public class MarcarPacienteDiagnosticadoUseCaseTests
    {
        private readonly Mock<IPacienteRepository> _mockRepo;
        private readonly MarcarPacienteDiagnosticadoUseCase _useCase;

        public MarcarPacienteDiagnosticadoUseCaseTests()
        {
            _mockRepo = new Mock<IPacienteRepository>();
            _useCase = new MarcarPacienteDiagnosticadoUseCase(_mockRepo.Object);
        }

        [Fact]
        public async Task ExecuteAsync_WithValidId_MarksAsDiagnosticado()
        {
            var paciente = new Paciente { Id = 1, Diagnosticado = false };
            _mockRepo.Setup(r => r.GetByIdAsync(1)).ReturnsAsync(paciente);

            await _useCase.ExecuteAsync(1);

            Assert.True(paciente.Diagnosticado);
            _mockRepo.Verify(r => r.GetByIdAsync(1), Times.Once);
            _mockRepo.Verify(r => r.UpdateAsync(paciente), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInvalidId_ThrowsKeyNotFoundException()
        {
            _mockRepo.Setup(r => r.GetByIdAsync(999)).ReturnsAsync((Paciente)null);

            await Assert.ThrowsAsync<KeyNotFoundException>(() => _useCase.ExecuteAsync(999));
            _mockRepo.Verify(r => r.UpdateAsync(It.IsAny<Paciente>()), Times.Never);
        }
    }
}
