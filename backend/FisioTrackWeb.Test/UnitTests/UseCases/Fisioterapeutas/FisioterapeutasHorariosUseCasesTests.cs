using Xunit;
using Moq;
using AutoMapper;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Fisioterapeutas
{
    public class FisioterapeutasHorariosUseCasesTests
    {
        private readonly Mock<IFisioterapeutaRepository> _mockFisioterapeutaRepository;
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IHorarioDisponibilidadRepository> _mockHorarioRepository;
        private readonly Mock<IMapper> _mockMapper;

        public FisioterapeutasHorariosUseCasesTests()
        {
            _mockFisioterapeutaRepository = new Mock<IFisioterapeutaRepository>();
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockHorarioRepository = new Mock<IHorarioDisponibilidadRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        #region CreateFisioterapeutaUseCase

        [Fact]
        public async Task CreateFisioterapeutaUseCase_DeberiaCrearFisioterapeuta_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez",
                CorreoElectronico = "juan@example.com",
                Telefono = "3001234567",
                GeneroId = 1,
                EstadoCivilId = 1,
                TipoDeSangreId = 1,
                FechaNacimiento = DateTime.UtcNow.AddYears(-30)
            };

            var fisioterapeuta = new Fisioterapeuta
            {
                Id = 1,
                TipoDocumentoId = dto.TipoDocumentoId,
                Numero_Documento = dto.Numero_Documento,
                Primer_Nombre = dto.Primer_Nombre,
                Primer_Apellido = dto.Primer_Apellido
            };

            var fisioterapeutaDto = new FisioterapeutaDto
            {
                Id = 1,
                Primer_Nombre = dto.Primer_Nombre,
                Primer_Apellido = dto.Primer_Apellido
            };

            _mockMapper.Setup(x => x.Map<Fisioterapeuta>(It.IsAny<CreateFisioterapeutaDto>()))
                .Returns(fisioterapeuta);
            _mockFisioterapeutaRepository.Setup(x => x.AddAsync(It.IsAny<Fisioterapeuta>()))
                .ReturnsAsync(fisioterapeuta);
            _mockUsuarioRepository.Setup(x => x.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync(new Usuario { Id = 1 });
            _mockMapper.Setup(x => x.Map<FisioterapeutaDto>(It.IsAny<Fisioterapeuta>()))
                .Returns(fisioterapeutaDto);

            var useCase = new CreateFisioterapeutaUseCase(
                _mockFisioterapeutaRepository.Object,
                _mockUsuarioRepository.Object,
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(dto.Primer_Nombre, result.Primer_Nombre);
            _mockFisioterapeutaRepository.Verify(x => x.AddAsync(It.IsAny<Fisioterapeuta>()), Times.Once);
            _mockUsuarioRepository.Verify(x => x.AddAsync(It.IsAny<Usuario>()), Times.Once);
        }

        [Fact]
        public async Task CreateFisioterapeutaUseCase_DeberiaAsociarEspecialidades_WhenProvided()
        {
            // Arrange
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez",
                CorreoElectronico = "juan@example.com",
                Telefono = "3001234567",
                GeneroId = 1,
                EstadoCivilId = 1,
                FechaNacimiento = DateTime.UtcNow.AddYears(-30),
                EspecialidadesIds = new List<int> { 1, 2, 3 }
            };

            var fisioterapeuta = new Fisioterapeuta { Id = 1 };
            var fisioterapeutaDto = new FisioterapeutaDto { Id = 1, Primer_Nombre = "Juan" };

            _mockFisioterapeutaRepository.Setup(x => x.AddAsync(It.IsAny<Fisioterapeuta>()))
                .ReturnsAsync(fisioterapeuta);
            _mockUsuarioRepository.Setup(x => x.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync(new Usuario { Id = 1 });
            _mockMapper.Setup(x => x.Map<FisioterapeutaDto>(fisioterapeuta))
                .Returns(fisioterapeutaDto);

            var useCase = new CreateFisioterapeutaUseCase(
                _mockFisioterapeutaRepository.Object,
                _mockUsuarioRepository.Object,
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            _mockFisioterapeutaRepository.Verify(x => x.AddAsync(It.Is<Fisioterapeuta>(f =>
                f.Fisioterapeutas_Especialidades.Count == 3)), Times.Once);
        }

        [Fact]
        public async Task CreateFisioterapeutaUseCase_DeberiaCrearHorariosPorDefecto()
        {
            // Arrange
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1,
                Numero_Documento = "12345678",
                Primer_Nombre = "Juan",
                Primer_Apellido = "Perez",
                CorreoElectronico = "juan@example.com",
                Telefono = "3001234567",
                GeneroId = 1,
                EstadoCivilId = 1,
                FechaNacimiento = DateTime.UtcNow.AddYears(-30)
            };

            var fisioterapeuta = new Fisioterapeuta { Id = 1 };
            var fisioterapeutaDto = new FisioterapeutaDto { Id = 1 };

            _mockFisioterapeutaRepository.Setup(x => x.AddAsync(It.IsAny<Fisioterapeuta>()))
                .ReturnsAsync(fisioterapeuta);
            _mockUsuarioRepository.Setup(x => x.AddAsync(It.IsAny<Usuario>()))
                .ReturnsAsync(new Usuario { Id = 1 });
            _mockMapper.Setup(x => x.Map<FisioterapeutaDto>(fisioterapeuta))
                .Returns(fisioterapeutaDto);

            var useCase = new CreateFisioterapeutaUseCase(
                _mockFisioterapeutaRepository.Object,
                _mockUsuarioRepository.Object,
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            await useCase.ExecuteAsync(dto);

            // Assert - 6 horarios: Mon-Fri + Sat
            _mockHorarioRepository.Verify(x => x.AddAsync(It.IsAny<Horario_Disponibilidad>()), Times.Exactly(6));
        }

        [Fact]
        public async Task CreateFisioterapeutaUseCase_WithNullEspecialidadesIds_SkipsAsociacion()
        {
            var dto = new CreateFisioterapeutaDto
            {
                TipoDocumentoId = 1, Numero_Documento = "12345678", Primer_Nombre = "Juan", Primer_Apellido = "Perez",
                CorreoElectronico = "juan@example.com", Telefono = "3001234567", GeneroId = 1, EstadoCivilId = 1,
                FechaNacimiento = DateTime.UtcNow.AddYears(-30)
            };
            dto.EspecialidadesIds = null;

            var fisioterapeuta = new Fisioterapeuta { Id = 1 };
            var fisioterapeutaDto = new FisioterapeutaDto { Id = 1, Primer_Nombre = "Juan" };

            _mockFisioterapeutaRepository.Setup(x => x.AddAsync(It.IsAny<Fisioterapeuta>())).ReturnsAsync(fisioterapeuta);
            _mockUsuarioRepository.Setup(x => x.AddAsync(It.IsAny<Usuario>())).ReturnsAsync(new Usuario { Id = 1 });
            _mockMapper.Setup(x => x.Map<FisioterapeutaDto>(fisioterapeuta)).Returns(fisioterapeutaDto);

            var useCase = new CreateFisioterapeutaUseCase(
                _mockFisioterapeutaRepository.Object, _mockUsuarioRepository.Object,
                _mockHorarioRepository.Object, _mockMapper.Object);

            var result = await useCase.ExecuteAsync(dto);

            Assert.NotNull(result);
            _mockFisioterapeutaRepository.Verify(x => x.AddAsync(It.Is<Fisioterapeuta>(f =>
                f.Fisioterapeutas_Especialidades.Count == 0)), Times.Once);
        }

        #endregion

        #region CreateHorarioUseCase

        [Fact]
        public async Task CreateHorarioUseCase_DeberiaCrearHorario_WhenDatosValidos()
        {
            // Arrange
            var dto = new CreateHorarioDto
            {
                FisioterapeutaId = 1,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = TimeSpan.FromHours(8),
                HoraFin = TimeSpan.FromHours(17),
                Disponible = true
            };

            var horario = new Horario_Disponibilidad
            {
                Id = 1,
                TerapeutaId = dto.FisioterapeutaId,
                DiaSemana = dto.DiaSemana,
                HoraInicio = dto.HoraInicio,
                HoraFin = dto.HoraFin
            };

            var horarioDto = new HorarioDisponibilidadDto
            {
                Id = 1,
                FisioterapeutaId = dto.FisioterapeutaId,
                DiaSemana = DayOfWeek.Monday
            };

            _mockMapper.Setup(x => x.Map<Horario_Disponibilidad>(dto))
                .Returns(horario);
            _mockHorarioRepository.Setup(x => x.AddAsync(horario))
                .ReturnsAsync(horario);
            _mockMapper.Setup(x => x.Map<HorarioDisponibilidadDto>(horario))
                .Returns(horarioDto);

            var useCase = new CreateHorarioUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(dto);

            // Assert
            Assert.NotNull(result);
            _mockHorarioRepository.Verify(x => x.AddAsync(It.IsAny<Horario_Disponibilidad>()), Times.Once);
        }

        #endregion

        #region UpdateHorarioUseCase

        [Fact]
        public async Task UpdateHorarioUseCase_DeberiaActualizarHorario_WhenExiste()
        {
            // Arrange
            int id = 1;
            var dto = new HorarioDisponibilidadDto
            {
                Id = id,
                FisioterapeutaId = 1,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = TimeSpan.FromHours(9),
                HoraFin = TimeSpan.FromHours(18),
                Disponible = true
            };

            var existingHorario = new Horario_Disponibilidad
            {
                Id = id,
                TerapeutaId = 1,
                DiaSemana = DayOfWeek.Monday,
                HoraInicio = TimeSpan.FromHours(8),
                HoraFin = TimeSpan.FromHours(17)
            };

            _mockHorarioRepository.Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync(existingHorario);
            _mockMapper.Setup(x => x.Map(dto, existingHorario));
            _mockHorarioRepository.Setup(x => x.UpdateAsync(existingHorario))
                .Returns(Task.CompletedTask);
            _mockMapper.Setup(x => x.Map<HorarioDisponibilidadDto>(existingHorario))
                .Returns(new HorarioDisponibilidadDto { Id = id });

            var useCase = new UpdateHorarioUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(id, dto);

            // Assert
            Assert.NotNull(result);
            _mockHorarioRepository.Verify(x => x.GetByIdAsync(id), Times.Once);
            _mockHorarioRepository.Verify(x => x.UpdateAsync(It.IsAny<Horario_Disponibilidad>()), Times.Once);
        }

        [Fact]
        public async Task UpdateHorarioUseCase_DeberiaRetornarNull_WhenNoExiste()
        {
            // Arrange
            int id = 99;
            var dto = new HorarioDisponibilidadDto { Id = id };

            _mockHorarioRepository.Setup(x => x.GetByIdAsync(id))
                .ReturnsAsync((Horario_Disponibilidad?)null);

            var useCase = new UpdateHorarioUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(id, dto);

            // Assert
            Assert.Null(result);
            _mockHorarioRepository.Verify(x => x.UpdateAsync(It.IsAny<Horario_Disponibilidad>()), Times.Never);
        }

        #endregion

        #region GetAllHorariosDisponibilidadUseCase

        [Fact]
        public async Task GetAllHorariosDisponibilidadUseCase_DeberiaRetornarLista_WhenExistenHorarios()
        {
            // Arrange
            var horarios = new List<Horario_Disponibilidad>
            {
                new Horario_Disponibilidad { Id = 1, DiaSemana = DayOfWeek.Monday },
                new Horario_Disponibilidad { Id = 2, DiaSemana = DayOfWeek.Tuesday }
            };

            var dtos = new List<HorarioDisponibilidadDto>
            {
                new HorarioDisponibilidadDto { Id = 1, DiaSemana = DayOfWeek.Monday },
                new HorarioDisponibilidadDto { Id = 2, DiaSemana = DayOfWeek.Tuesday }
            };

            _mockHorarioRepository.Setup(x => x.GetAllAsync())
                .ReturnsAsync(horarios);
            _mockMapper.Setup(x => x.Map<IEnumerable<HorarioDisponibilidadDto>>(horarios))
                .Returns(dtos);

            var useCase = new GetAllHorariosDisponibilidadUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(2, result.Count());
        }

        #endregion

        #region GetHorarioDisponibilidadUseCase

        [Fact]
        public async Task GetHorarioDisponibilidadUseCase_DeberiaRetornarHorarios_WhenExisten()
        {
            // Arrange
            int fisioterapeutaId = 1;
            var horarios = new List<Horario_Disponibilidad>
            {
                new Horario_Disponibilidad { Id = 1, TerapeutaId = fisioterapeutaId, DiaSemana = DayOfWeek.Monday }
            };

            var dtos = new List<HorarioDisponibilidadDto>
            {
                new HorarioDisponibilidadDto { Id = 1, FisioterapeutaId = fisioterapeutaId, DiaSemana = DayOfWeek.Monday }
            };

            _mockHorarioRepository.Setup(x => x.GetByFisioterapeutaIdAsync(fisioterapeutaId))
                .ReturnsAsync(horarios);
            _mockMapper.Setup(x => x.Map<IEnumerable<HorarioDisponibilidadDto>>(horarios))
                .Returns(dtos);

            var useCase = new GetHorarioDisponibilidadUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(fisioterapeutaId);

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
            _mockHorarioRepository.Verify(x => x.GetByFisioterapeutaIdAsync(fisioterapeutaId), Times.Once);
        }

        [Fact]
        public async Task GetHorarioDisponibilidadUseCase_DeberiaRetornarListaVacia_WhenNoExisten()
        {
            // Arrange
            int fisioterapeutaId = 1;
            var horarios = new List<Horario_Disponibilidad>();

            _mockHorarioRepository.Setup(x => x.GetByFisioterapeutaIdAsync(fisioterapeutaId))
                .ReturnsAsync(horarios);
            _mockMapper.Setup(x => x.Map<IEnumerable<HorarioDisponibilidadDto>>(horarios))
                .Returns(new List<HorarioDisponibilidadDto>());

            var useCase = new GetHorarioDisponibilidadUseCase(
                _mockHorarioRepository.Object,
                _mockMapper.Object);

            // Act
            var result = await useCase.ExecuteAsync(fisioterapeutaId);

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
        }

        #endregion
    }
}
