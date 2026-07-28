using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.PlanesTratamiento
{
    public class TiposTerapiaUseCasesTests
    {
        private readonly Mock<ITiposTerapiaRepository> _mockTiposTerapiaRepository;
        private readonly Mock<IMapper> _mockMapper;

        public TiposTerapiaUseCasesTests()
        {
            _mockTiposTerapiaRepository = new Mock<ITiposTerapiaRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region GetAllTiposTerapiaUseCase

        [Fact]
        public async Task GetAllTiposTerapiaUseCase_DeberiaRetornarLista_WhenExistenTerapias()
        {
            // Arrange
            var tiposTerapia = new List<TiposTerapia>
            {
                new TiposTerapia 
                { 
                    Id = 1, 
                    NombreTerapia = "Fisioterapia Respiratoria", 
                    Descripcion = "Tratamiento para enfermedades respiratorias",
                    Duracion_Estandar = TimeSpan.FromMinutes(45),
                    CostoBase = 50000m
                },
                new TiposTerapia 
                { 
                    Id = 2, 
                    NombreTerapia = "Fisioterapia Neurológica", 
                    Descripcion = "Tratamiento de condiciones neurológicas",
                    Duracion_Estandar = TimeSpan.FromMinutes(60),
                    CostoBase = 65000m
                }
            };

            var dtos = new List<TipoTerapiaDto>
            {
                new TipoTerapiaDto 
                { 
                    Id = 1, 
                    NombreTerapia = "Fisioterapia Respiratoria", 
                    Descripcion = "Tratamiento para enfermedades respiratorias",
                    Duracion_Estandar = TimeSpan.FromMinutes(45),
                    CostoBase = 50000m
                },
                new TipoTerapiaDto 
                { 
                    Id = 2, 
                    NombreTerapia = "Fisioterapia Neurológica", 
                    Descripcion = "Tratamiento de condiciones neurológicas",
                    Duracion_Estandar = TimeSpan.FromMinutes(60),
                    CostoBase = 65000m
                }
            };

            _mockTiposTerapiaRepository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(tiposTerapia);
            _mockMapper.Setup(x => x.Map<IEnumerable<TipoTerapiaDto>>(tiposTerapia))
                .Returns(dtos);

            var useCase = new GetAllTiposTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockTiposTerapiaRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllTiposTerapiaUseCase_DeberiaRetornarListaVacia_WhenNoExistenTerapias()
        {
            // Arrange
            var tiposTerapia = new List<TiposTerapia>();

            _mockTiposTerapiaRepository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(tiposTerapia);
            _mockMapper.Setup(x => x.Map<IEnumerable<TipoTerapiaDto>>(tiposTerapia))
                .Returns(new List<TipoTerapiaDto>());

            var useCase = new GetAllTiposTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region CreateTipoTerapiaUseCase

        [Fact]
        public async Task CreateTipoTerapiaUseCase_DeberiaCrearTipoTerapia_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateTipoTerapiaDto
            {
                NombreTerapia = "Fisioterapia Deportiva",
                Descripcion = "Tratamiento de lesiones deportivas",
                Duracion_Estandar = TimeSpan.FromMinutes(50),
                Materiales_Fijos = "Pelotas, Bandas elásticas"
            };

            var tipoTerapia = new TiposTerapia
            {
                Id = 1,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                Materiales_Fijos = dto.Materiales_Fijos
            };

            var tipoTerapiaDto = new TipoTerapiaDto
            {
                Id = 1,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                CostoBase = 55000m
            };

            _mockMapper.Setup(x => x.Map<TiposTerapia>(dto))
                .Returns(tipoTerapia);
            _mockTiposTerapiaRepository.Setup(x => x.AddAsync(tipoTerapia))
                .ReturnsAsync(tipoTerapia);
            _mockMapper.Setup(x => x.Map<TipoTerapiaDto>(tipoTerapia))
                .Returns(tipoTerapiaDto);

            var useCase = new CreateTipoTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.NombreTerapia, result.NombreTerapia);
            _mockTiposTerapiaRepository.Verify(x => x.AddAsync(It.IsAny<TiposTerapia>()), Times.Once);
        }

        [Fact]
        public async Task CreateTipoTerapiaUseCase_DeberiaLlamarMapper_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateTipoTerapiaDto
            {
                NombreTerapia = "Fisioterapia Pediátrica",
                Descripcion = "Tratamiento infantil",
                Duracion_Estandar = TimeSpan.FromMinutes(30)
            };

            var tipoTerapia = new TiposTerapia { Id = 1 };

            _mockMapper.Setup(x => x.Map<TiposTerapia>(dto))
                .Returns(tipoTerapia);
            _mockTiposTerapiaRepository.Setup(x => x.AddAsync(It.IsAny<TiposTerapia>()))
                .ReturnsAsync(tipoTerapia);

            var useCase = new CreateTipoTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            _mockMapper.Verify(x => x.Map<TiposTerapia>(dto), Times.Once);
            _mockMapper.Verify(x => x.Map<TipoTerapiaDto>(It.IsAny<TiposTerapia>()), Times.Once);
        }

        #endregion

        #region UpdateTipoTerapiaUseCase

        [Fact]
        public async Task UpdateTipoTerapiaUseCase_DeberiaActualizarTipoTerapia_WhenExiste()
        {
            // Arrange
            var dto = new UpdateTipoTerapiaDto
            {
                Id = 1,
                NombreTerapia = "Fisioterapia Respiratoria Actualizada",
                Descripcion = "Nueva descripción",
                Duracion_Estandar = TimeSpan.FromMinutes(50),
                Materiales_Fijos = "Nuevos materiales"
            };

            var tipoTerapiaExistente = new TiposTerapia
            {
                Id = dto.Id,
                NombreTerapia = "Fisioterapia Respiratoria",
                Descripcion = "Descripción antigua",
                Duracion_Estandar = TimeSpan.FromMinutes(45)
            };

            var tipoTerapiaActualizado = new TiposTerapia
            {
                Id = dto.Id,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                Materiales_Fijos = dto.Materiales_Fijos
            };

            var tipoTerapiaDto = new TipoTerapiaDto
            {
                Id = dto.Id,
                NombreTerapia = dto.NombreTerapia,
                Descripcion = dto.Descripcion,
                Duracion_Estandar = dto.Duracion_Estandar,
                CostoBase = 55000m
            };

            _mockTiposTerapiaRepository.Setup(x => x.GetByIdAsync(dto.Id))
                .ReturnsAsync(tipoTerapiaExistente);
            _mockMapper.Setup(x => x.Map(dto, tipoTerapiaExistente))
                .Returns(tipoTerapiaActualizado);
            _mockTiposTerapiaRepository.Setup(x => x.UpdateAsync(tipoTerapiaExistente))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<TipoTerapiaDto>(tipoTerapiaExistente))
                .Returns(tipoTerapiaDto);

            var useCase = new UpdateTipoTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.NombreTerapia, result.NombreTerapia);
            _mockTiposTerapiaRepository.Verify(x => x.GetByIdAsync(dto.Id), Times.Once);
            _mockTiposTerapiaRepository.Verify(x => x.UpdateAsync(tipoTerapiaExistente), Times.Once);
        }

        [Fact]
        public async Task UpdateTipoTerapiaUseCase_DeberiaLanzarExcepcion_WhenNoExiste()
        {
            // Arrange
            var dto = new UpdateTipoTerapiaDto
            {
                Id = 999,
                NombreTerapia = "Terapia Inexistente",
                Descripcion = "Descripción"
            };

            TiposTerapia tipoTerapiaExistente = null;

            _mockTiposTerapiaRepository.Setup(x => x.GetByIdAsync(dto.Id))
                .ReturnsAsync(tipoTerapiaExistente);

            var useCase = new UpdateTipoTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecuteAsync(dto));
        }

        [Fact]
        public async Task UpdateTipoTerapiaUseCase_NoDeberiaActualizar_WhenNoExiste()
        {
            // Arrange
            var dto = new UpdateTipoTerapiaDto
            {
                Id = 999,
                NombreTerapia = "Terapia Inexistente"
            };

            _mockTiposTerapiaRepository.Setup(x => x.GetByIdAsync(dto.Id))
                .ReturnsAsync((TiposTerapia)null);

            var useCase = new UpdateTipoTerapiaUseCase(
                _mockTiposTerapiaRepository.Object,
                _mockMapper.Object);

            // Act
            try
            {
                await useCase.ExecuteAsync(dto);
            }
            catch (KeyNotFoundException)
            {
                // Se esperaba la excepción
            }

            // Assert
            _mockTiposTerapiaRepository.Verify(x => x.UpdateAsync(It.IsAny<TiposTerapia>()), Times.Never);
        }

        #endregion
    }
}
