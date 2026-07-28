using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Recursos
{
    public class UpdateRecursoTerapiaUseCaseTests
    {
        private readonly Mock<IRecursoTerapiaRepository> _mockRecursoTerapiaRepository;
        private readonly Mock<IMapper> _mockMapper;

        public UpdateRecursoTerapiaUseCaseTests()
        {
            _mockRecursoTerapiaRepository = new Mock<IRecursoTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region UpdateRecursoTerapiaUseCase

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_DeberiaActualizarRecurso_WhenExiste()
        {
            // Arrange
            int recursoId = 1;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Camilla Electrónica Actualizada",
                Descripcion = "Nueva descripción de la camilla",
                CantidadTotal = 5,
                Tipo = "EQUIPO",
                ImageUrl = "/images/camilla_new.jpg"
            };

            var recursoExistente = new RecursoTerapia
            {
                Id = recursoId,
                Nombre = "Camilla Electrónica",
                Descripcion = "Descripción antigua",
                CantidadTotal = 3,
                Tipo = 1, // CONSUMIBLE
                imageUrl = "/images/camilla_old.jpg"
            };

            var recursoDto = new RecursoTerapiaDto
            {
                Id = recursoId,
                NombreRecurso = dto.NombreRecurso,
                Descripcion = dto.Descripcion,
                CantidadTotal = dto.CantidadTotal,
                Tipo = "EQUIPO",
                ImageUrl = dto.ImageUrl
            };

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(recursoExistente);
            _mockRecursoTerapiaRepository.Setup(x => x.UpdateAsync(recursoExistente))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<RecursoTerapiaDto>(recursoExistente))
                .Returns(recursoDto);

            var useCase = new UpdateRecursoTerapiaUseCase(
                _mockRecursoTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(recursoId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.NombreRecurso, result.NombreRecurso);
            Assert.Equal("EQUIPO", result.Tipo);
            _mockRecursoTerapiaRepository.Verify(x => x.GetByIdAsync(recursoId), Times.Once);
            _mockRecursoTerapiaRepository.Verify(x => x.UpdateAsync(recursoExistente), Times.Once);
        }

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_DeberiaConvertirTipo_WhenTipoEsConsumible()
        {
            // Arrange
            int recursoId = 1;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Vendajes",
                Descripcion = "Descripción de vendajes",
                CantidadTotal = 100,
                Tipo = "CONSUMIBLE",
                ImageUrl = "/images/vendajes.jpg"
            };

            var recursoExistente = new RecursoTerapia
            {
                Id = recursoId,
                Nombre = "Vendajes Antiguos",
                Descripcion = "Descripción antigua",
                CantidadTotal = 50,
                Tipo = 2, // EQUIPO
                imageUrl = "/images/vendajes_old.jpg"
            };

            var recursoDto = new RecursoTerapiaDto
            {
                Id = recursoId,
                NombreRecurso = dto.NombreRecurso,
                Descripcion = dto.Descripcion,
                CantidadTotal = dto.CantidadTotal,
                Tipo = "CONSUMIBLE",
                ImageUrl = dto.ImageUrl
            };

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(recursoExistente);
            _mockRecursoTerapiaRepository.Setup(x => x.UpdateAsync(recursoExistente))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<RecursoTerapiaDto>(recursoExistente))
                .Returns(recursoDto);

            var useCase = new UpdateRecursoTerapiaUseCase(
                _mockRecursoTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(recursoId, dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal("CONSUMIBLE", result.Tipo);
            // Verificar que el tipo se convirtió correctamente a 1 (CONSUMIBLE)
            Assert.Equal(1, recursoExistente.Tipo);
        }

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_DeberiaConvertirTipo_WhenTipoEsEquipo()
        {
            // Arrange
            int recursoId = 1;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Bicicleta Estática",
                Descripcion = "Nueva bicicleta",
                CantidadTotal = 2,
                Tipo = "EQUIPO",
                ImageUrl = "/images/bicicleta.jpg"
            };

            var recursoExistente = new RecursoTerapia
            {
                Id = recursoId,
                Nombre = "Bicicleta Antigua",
                Descripcion = "Descripción antigua",
                CantidadTotal = 1,
                Tipo = 1, // CONSUMIBLE
                imageUrl = "/images/bicicleta_old.jpg"
            };

            var recursoDto = new RecursoTerapiaDto
            {
                Id = recursoId,
                NombreRecurso = dto.NombreRecurso,
                Descripcion = dto.Descripcion,
                CantidadTotal = dto.CantidadTotal,
                Tipo = "EQUIPO",
                ImageUrl = dto.ImageUrl
            };

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(recursoExistente);
            _mockRecursoTerapiaRepository.Setup(x => x.UpdateAsync(recursoExistente))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<RecursoTerapiaDto>(recursoExistente))
                .Returns(recursoDto);

            var useCase = new UpdateRecursoTerapiaUseCase(
                _mockRecursoTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(recursoId, dto);

            // Assert
            Assert.NotNull(result);
            // Verificar que el tipo se convirtió correctamente a 2 (EQUIPO)
            Assert.Equal(2, recursoExistente.Tipo);
        }

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_DeberiaLanzarExcepcion_WhenNoExiste()
        {
            // Arrange
            int recursoId = 999;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Recurso Inexistente",
                Descripcion = "Descripción"
            };

            RecursoTerapia recursoExistente = null;

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(recursoExistente);

            var useCase = new UpdateRecursoTerapiaUseCase(
                _mockRecursoTerapiaRepository.Object,
                _mockMapper.Object);

            // Act & Assert
            await Assert.ThrowsAsync<System.Exception>(() => useCase.ExecuteAsync(recursoId, dto));
        }

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_NoDeberiaActualizarCantidad_WhenEsCero()
        {
            // Arrange
            int recursoId = 1;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Camilla",
                Descripcion = "Nueva descripción",
                CantidadTotal = 0, // No debe actualizar
                Tipo = "EQUIPO"
            };

            var recursoExistente = new RecursoTerapia
            {
                Id = recursoId,
                Nombre = "Camilla Antigua",
                Descripcion = "Descripción antigua",
                CantidadTotal = 5,
                Tipo = 1,
                imageUrl = ""
            };

            var recursoDto = new RecursoTerapiaDto
            {
                Id = recursoId,
                NombreRecurso = dto.NombreRecurso,
                Descripcion = dto.Descripcion,
                CantidadTotal = 5, // Debe mantener el valor original
                Tipo = "EQUIPO"
            };

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId))
                .ReturnsAsync(recursoExistente);
            _mockRecursoTerapiaRepository.Setup(x => x.UpdateAsync(recursoExistente))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<RecursoTerapiaDto>(recursoExistente))
                .Returns(recursoDto);

            var useCase = new UpdateRecursoTerapiaUseCase(
                _mockRecursoTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(recursoId, dto);

            // Assert
            Assert.NotNull(result);
            // La cantidad no debe cambiar (se mantiene en 5)
            Assert.Equal(5, recursoExistente.CantidadTotal);
        }

        [Fact]
        public async Task UpdateRecursoTerapiaUseCase_DeberiaAsignarTipo1_WhenTipoNoReconocido()
        {
            int recursoId = 1;
            var dto = new CreateRecursoTerapiaDto
            {
                NombreRecurso = "Elemento Genérico",
                Descripcion = "Tipo desconocido",
                CantidadTotal = 1,
                Tipo = "OTRO",
                ImageUrl = ""
            };

            var recursoExistente = new RecursoTerapia
            {
                Id = recursoId, Nombre = "Antiguo", Descripcion = "Antigua", CantidadTotal = 1, Tipo = 2, imageUrl = ""
            };

            _mockRecursoTerapiaRepository.Setup(x => x.GetByIdAsync(recursoId)).ReturnsAsync(recursoExistente);
            _mockRecursoTerapiaRepository.Setup(x => x.UpdateAsync(recursoExistente)).Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<RecursoTerapiaDto>(recursoExistente)).Returns(new RecursoTerapiaDto());

            var useCase = new UpdateRecursoTerapiaUseCase(_mockRecursoTerapiaRepository.Object, _mockMapper.Object);

            var result = await useCase.ExecuteAsync(recursoId, dto);

            Assert.Equal(1, recursoExistente.Tipo);
        }

        #endregion
    }
}
