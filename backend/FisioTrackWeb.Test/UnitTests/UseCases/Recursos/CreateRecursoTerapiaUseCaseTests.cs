using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Recursos
{
    public class CreateRecursoTerapiaUseCaseTests
    {
        private readonly Mock<IRecursoTerapiaRepository> _mockRepository;
        private readonly Mock<IMapper> _mockMapper;

        public CreateRecursoTerapiaUseCaseTests()
        {
            _mockRepository = new Mock<IRecursoTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        private CreateRecursoTerapiaUseCase CreateUseCase()
        {
            return new CreateRecursoTerapiaUseCase(_mockRepository.Object, _mockMapper.Object);
        }

        private void SetupMocks(RecursoTerapia entity, RecursoTerapiaDto dto)
        {
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<RecursoTerapia>())).ReturnsAsync(entity);
            _mockMapper.Setup(m => m.Map<RecursoTerapiaDto>(entity)).Returns(dto);
        }

        [Fact]
        public async Task ExecuteAsync_WithCamillaType_MapsToTipo3()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "CAMILLA" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 3)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithConsumibleType_MapsToTipo1()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "CONSUMIBLE" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 1)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithEquipoType_MapsToTipo2()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "EQUIPO" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 2)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithMaquinaType_MapsToTipo4()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "MAQUINA" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 4)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithMobiliarioType_MapsToTipo5()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "MOBILIARIO" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 5)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithInstrumentoType_MapsToTipo6()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "INSTRUMENTO" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 6)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithOtroType_MapsToTipo7()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "OTRO" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 7)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_WithUnknownType_DefaultsToTipo7()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 5, Tipo = "UNKNOWN" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x => x.Tipo == 7)), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_SetsCantidadDisponibleEqualToTotal()
        {
            var dto = new CreateRecursoTerapiaDto { NombreRecurso = "Test", CantidadTotal = 10, Tipo = "EQUIPO" };
            SetupMocks(new RecursoTerapia(), new RecursoTerapiaDto());

            await CreateUseCase().ExecuteAsync(dto);

            _mockRepository.Verify(r => r.AddAsync(It.Is<RecursoTerapia>(x =>
                x.CantidadDisponible == 10 && x.CantidadTotal == 10)), Times.Once);
        }
    }
}
