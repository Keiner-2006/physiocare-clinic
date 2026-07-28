using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Application.UseCases.Especialidades;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Especialidades
{
    public class EspecialidadesUseCasesTests
    {
        private readonly Mock<IEspecialidadRepository> _mockEspecialidadRepository;
        private readonly Mock<IMapper> _mockMapper;

        public EspecialidadesUseCasesTests()
        {
            _mockEspecialidadRepository = new Mock<IEspecialidadRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region GetAllEspecialidadesUseCase

        [Fact]
        public async Task GetAllEspecialidadesUseCase_DeberiaRetornarLista_WhenExistenEspecialidades()
        {
            // Arrange
            var especialidades = new List<Especialidad>
            {
                new Especialidad { Id = 1, NombreEspecialidad = "Fisioterapia Respiratoria" },
                new Especialidad { Id = 2, NombreEspecialidad = "Fisioterapia Neurológica" }
            };

            var dtos = new List<EspecialidadDto>
            {
                new EspecialidadDto { Id = 1, NombreEspecialidad = "Fisioterapia Respiratoria" },
                new EspecialidadDto { Id = 2, NombreEspecialidad = "Fisioterapia Neurológica" }
            };

            _mockEspecialidadRepository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(especialidades);
            _mockMapper.Setup(x => x.Map<IEnumerable<EspecialidadDto>>(especialidades))
                .Returns(dtos);

            var useCase = new GetAllEspecialidadesUseCase(
                _mockEspecialidadRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
            _mockEspecialidadRepository.Verify(x => x.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task GetAllEspecialidadesUseCase_DeberiaRetornarListaVacia_WhenNoExistenEspecialidades()
        {
            // Arrange
            var especialidades = new List<Especialidad>();

            _mockEspecialidadRepository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(especialidades);
            _mockMapper.Setup(x => x.Map<IEnumerable<EspecialidadDto>>(especialidades))
                .Returns(new List<EspecialidadDto>());

            var useCase = new GetAllEspecialidadesUseCase(
                _mockEspecialidadRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion

        #region CreateEspecialidadUseCase

        [Fact]
        public async Task CreateEspecialidadUseCase_DeberiaCrearEspecialidad_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateEspecialidadDto
            {
                NombreEspecialidad = "Fisioterapia Deportiva",
                Descripcion = "Tratamiento de lesiones deportivas"
            };

            var especialidad = new Especialidad
            {
                Id = 1,
                NombreEspecialidad = dto.NombreEspecialidad,
                Descripcion = dto.Descripcion
            };

            var especialidadDto = new EspecialidadDto
            {
                Id = 1,
                NombreEspecialidad = dto.NombreEspecialidad,
                Descripcion = dto.Descripcion
            };

            _mockMapper.Setup(x => x.Map<Especialidad>(dto))
                .Returns(especialidad);
            _mockEspecialidadRepository.Setup(x => x.AddAsync(especialidad))
                .ReturnsAsync(especialidad);
            _mockMapper.Setup(x => x.Map<EspecialidadDto>(especialidad))
                .Returns(especialidadDto);

            var useCase = new CreateEspecialidadUseCase(
                _mockEspecialidadRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.NombreEspecialidad, result.NombreEspecialidad);
            _mockEspecialidadRepository.Verify(x => x.AddAsync(It.IsAny<Especialidad>()), Times.Once);
        }

        [Fact]
        public async Task CreateEspecialidadUseCase_DeberiaLlamarMapper_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateEspecialidadDto
            {
                NombreEspecialidad = "Fisioterapia Pediátrica",
                Descripcion = "Tratamiento infantil"
            };

            var especialidad = new Especialidad { Id = 1 };

            _mockMapper.Setup(x => x.Map<Especialidad>(dto))
                .Returns(especialidad);
            _mockEspecialidadRepository.Setup(x => x.AddAsync(It.IsAny<Especialidad>()))
                .ReturnsAsync(especialidad);

            var useCase = new CreateEspecialidadUseCase(
                _mockEspecialidadRepository.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert
            _mockMapper.Verify(x => x.Map<Especialidad>(dto), Times.Once);
            _mockMapper.Verify(x => x.Map<EspecialidadDto>(It.IsAny<Especialidad>()), Times.Once);
        }

        #endregion
    }
}
