using AutoMapper;
using FisioTrackWeb.Application.DTOs.Recepcionistas;
using FisioTrackWeb.Application.UseCases.Recepcionistas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Recepcionistas
{
    public class RecepcionistaCrudUseCasesTests
    {
        private readonly Mock<IRecepcionistaRepository> _mockRepository;
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IMapper> _mockMapper;

        public RecepcionistaCrudUseCasesTests()
        {
            _mockRepository = new Mock<IRecepcionistaRepository>();
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockMapper = new Mock<IMapper>();
        }

        [Fact]
        public async Task CreateRecepcionista_WithValidData_ReturnsRecepcionistaDto_AndCreatesUsuario()
        {
            // Arrange
            var useCase = new CreateRecepcionistaUseCase(_mockRepository.Object, _mockUsuarioRepository.Object, _mockMapper.Object);

            var createDto = RecepcionistaFixture.CreateValidCreateRecepcionistaDto();
            var recepcionistaEntity = RecepcionistaFixture.CreateValidRecepcionista();
            var recepcionistaDto = RecepcionistaFixture.CreateValidRecepcionistaDto();

            _mockMapper.Setup(m => m.Map<Recepcionista>(createDto)).Returns(recepcionistaEntity);
            _mockRepository.Setup(r => r.AddAsync(It.IsAny<Recepcionista>())).ReturnsAsync(recepcionistaEntity);
            _mockMapper.Setup(m => m.Map<RecepcionistaDto>(recepcionistaEntity)).Returns(recepcionistaDto);

            // Act
            var result = await useCase.ExecuteAsync(createDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(recepcionistaDto.Id, result.Id);

            _mockRepository.Verify(r => r.AddAsync(It.IsAny<Recepcionista>()), Times.Once);
            _mockUsuarioRepository.Verify(r => r.AddAsync(It.Is<Usuario>(u => 
                u.Email == createDto.CorreoElectronico && 
                u.RolId == createDto.RolId && 
                u.PersonaId == recepcionistaEntity.Id
            )), Times.Once);
        }

        [Fact]
        public async Task UpdateRecepcionista_WithValidData_ReturnsRecepcionistaDto()
        {
            // Arrange
            var useCase = new UpdateRecepcionistaUseCase(_mockRepository.Object, _mockMapper.Object);

            var existingEntity = RecepcionistaFixture.CreateValidRecepcionista();
            var updateDto = RecepcionistaFixture.CreateValidUpdateRecepcionistaDto();
            var recepcionistaDto = RecepcionistaFixture.CreateValidRecepcionistaDto();

            _mockRepository.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync(existingEntity);
            _mockMapper.Setup(m => m.Map(updateDto, existingEntity)).Returns(existingEntity);
            _mockRepository.Setup(r => r.UpdateAsync(It.IsAny<Recepcionista>())).Returns(Task.CompletedTask);
            _mockMapper.Setup(m => m.Map<RecepcionistaDto>(existingEntity)).Returns(recepcionistaDto);

            // Act
            var result = await useCase.ExecuteAsync(updateDto);

            // Assert
            Assert.NotNull(result);
            Assert.Equal(recepcionistaDto.Id, result.Id);

            _mockRepository.Verify(r => r.UpdateAsync(existingEntity), Times.Once);
        }

        [Fact]
        public async Task UpdateRecepcionista_NonExistent_ThrowsKeyNotFoundException()
        {
            // Arrange
            var useCase = new UpdateRecepcionistaUseCase(_mockRepository.Object, _mockMapper.Object);
            var updateDto = RecepcionistaFixture.CreateValidUpdateRecepcionistaDto();

            _mockRepository.Setup(r => r.GetByIdAsync(updateDto.Id)).ReturnsAsync((Recepcionista)null);

            // Act & Assert
            await Assert.ThrowsAsync<KeyNotFoundException>(() => useCase.ExecuteAsync(updateDto));
        }

        [Fact]
        public async Task GetAllRecepcionistas_ReturnsListOfRecepcionistas()
        {
            // Arrange
            var useCase = new GetAllRecepcionistasUseCase(_mockRepository.Object, _mockMapper.Object);

            var recepcionistasList = RecepcionistaFixture.CreateValidRecepcionistaList();
            var recepcionistasDtoList = new List<RecepcionistaDto> { RecepcionistaFixture.CreateValidRecepcionistaDto() };

            _mockRepository.Setup(r => r.GetAllWithDetailsAsync()).ReturnsAsync(recepcionistasList);
            _mockMapper.Setup(m => m.Map<IEnumerable<RecepcionistaDto>>(recepcionistasList)).Returns(recepcionistasDtoList);

            // Act
            var result = await useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Single(result);
        }
    }
}
