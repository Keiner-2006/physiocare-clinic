using AutoMapper;
using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Application.Services;
using FisioTrackWeb.Application.UseCases.Pagos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Pagos
{
    public class RegistrarPagoUseCaseTests
    {
        private readonly Mock<ITransaccionPagoRepository> _mockPagoRepository;
        private readonly Mock<IPlanTratamientoRepository> _mockPlanRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly Mock<IAuditoriaService> _mockAuditoriaService;
        private readonly RegistrarPagoUseCase _useCase;

        public RegistrarPagoUseCaseTests()
        {
            _mockPagoRepository = new Mock<ITransaccionPagoRepository>();
            _mockPlanRepository = new Mock<IPlanTratamientoRepository>();
            _mockMapper = new Mock<IMapper>();
            _mockAuditoriaService = new Mock<IAuditoriaService>();

            _useCase = new RegistrarPagoUseCase(
                _mockPagoRepository.Object,
                _mockPlanRepository.Object,
                _mockMapper.Object,
                _mockAuditoriaService.Object
            );
        }

        [Fact]
        public async Task RegistrarPago_ValidPlan_ReturnsPagoDto_UpdatesPlanSaldo()
        {
            // Arrange
            var createDto = PagoFixture.CreateValidCreateTransaccionPagoDto();
            var plan = PagoFixture.CreateValidPlanTratamiento();
            var pagoEntity = PagoFixture.CreateValidTransaccionPago();
            var pagoDto = PagoFixture.CreateValidTransaccionPagoDto();

            _mockPlanRepository.Setup(repo => repo.GetByIdAsync(createDto.PlanTratamientoId))
                .ReturnsAsync(plan);

            _mockMapper.Setup(m => m.Map<TransaccionPago>(createDto)).Returns(pagoEntity);
            
            _mockPagoRepository.Setup(repo => repo.AddAsync(It.IsAny<TransaccionPago>()))
                .ReturnsAsync(pagoEntity);

            _mockMapper.Setup(m => m.Map<TransaccionPagoDto>(pagoEntity)).Returns(pagoDto);

            // Act
            var result = await _useCase.ExecuteAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(pagoDto.Id, result.Id);
            Assert.Equal(100000m, plan.SaldoPendiente);
            Assert.Equal(EstadoPago.Parcial, plan.EstadoPago);

            _mockPlanRepository.Verify(repo => repo.UpdateAsync(plan), Times.Once);
            _mockPagoRepository.Verify(repo => repo.AddAsync(It.IsAny<TransaccionPago>()), Times.Once);
            _mockAuditoriaService.Verify(s => s.RegistrarAccion("Pago", "PlanTratamiento", plan.Id, 1, It.IsAny<string>()), Times.Once);
        }

        [Fact]
        public async Task RegistrarPago_FullPayment_UpdatesPlanEstadoPagoToPagado()
        {
            // Arrange
            var createDto = PagoFixture.CreateValidCreateTransaccionPagoDto();
            createDto.Monto = 150000m; // Full payment
            
            var plan = PagoFixture.CreateValidPlanTratamiento();
            var pagoEntity = PagoFixture.CreateValidTransaccionPago();
            var pagoDto = PagoFixture.CreateValidTransaccionPagoDto();

            _mockPlanRepository.Setup(repo => repo.GetByIdAsync(createDto.PlanTratamientoId))
                .ReturnsAsync(plan);

            _mockMapper.Setup(m => m.Map<TransaccionPago>(createDto)).Returns(pagoEntity);
            
            _mockPagoRepository.Setup(repo => repo.AddAsync(It.IsAny<TransaccionPago>()))
                .ReturnsAsync(pagoEntity);

            _mockMapper.Setup(m => m.Map<TransaccionPagoDto>(pagoEntity)).Returns(pagoDto);

            // Act
            var result = await _useCase.ExecuteAsync(createDto, 1);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(0, plan.SaldoPendiente);
            Assert.Equal(EstadoPago.Pagado, plan.EstadoPago);
        }

        [Fact]
        public async Task RegistrarPago_InvalidPlanId_ThrowsException()
        {
            // Arrange
            var createDto = PagoFixture.CreateValidCreateTransaccionPagoDto();

            _mockPlanRepository.Setup(repo => repo.GetByIdAsync(createDto.PlanTratamientoId))
                .ReturnsAsync((PlanTratamiento)null); // Plan not found

            // Act & Assert
            await Assert.ThrowsAsync<Exception>(() => _useCase.ExecuteAsync(createDto));
            
            _mockPlanRepository.Verify(repo => repo.UpdateAsync(It.IsAny<PlanTratamiento>()), Times.Never);
            _mockPagoRepository.Verify(repo => repo.AddAsync(It.IsAny<TransaccionPago>()), Times.Never);
        }
    }
}
