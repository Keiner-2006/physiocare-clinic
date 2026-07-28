using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Application.UseCases.Especialidades;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Microsoft.AspNetCore.Mvc;
using Moq;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class EspecialidadesControllerTests
    {
        private readonly Mock<IGetAllEspecialidadesUseCase> _mockGetAllUseCase;
        private readonly Mock<ICreateEspecialidadUseCase> _mockCreateUseCase;
        private readonly Mock<IEspecialidadRepository> _mockEspecialidadRepository;
        private readonly FisioTrackWeb.Api.Controllers.EspecialidadesController _controller;

        public EspecialidadesControllerTests()
        {
            _mockGetAllUseCase = new Mock<IGetAllEspecialidadesUseCase>();
            _mockCreateUseCase = new Mock<ICreateEspecialidadUseCase>();
            _mockEspecialidadRepository = new Mock<IEspecialidadRepository>();

            _controller = new FisioTrackWeb.Api.Controllers.EspecialidadesController(
                _mockGetAllUseCase.Object,
                _mockCreateUseCase.Object,
                _mockEspecialidadRepository.Object);
        }

        [Fact]
        public async Task GetEspecialidades_ReturnsOkWithList()
        {
            var dtos = EspecialidadFixture.CreateMultipleEspecialidadesDto().ToList();

            _mockGetAllUseCase
                .Setup(u => u.ExecuteAsync())
                .ReturnsAsync(dtos);

            var result = await _controller.GetEspecialidades();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsAssignableFrom<IEnumerable<EspecialidadDto>>(okResult.Value);
            Assert.Equal(3, returned.Count());
            _mockGetAllUseCase.Verify(u => u.ExecuteAsync(), Times.Once);
        }

        [Fact]
        public async Task GetEspecialidades_WhenEmpty_ReturnsOkWithEmptyList()
        {
            _mockGetAllUseCase
                .Setup(u => u.ExecuteAsync())
                .ReturnsAsync(new List<EspecialidadDto>());

            var result = await _controller.GetEspecialidades();

            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returned = Assert.IsAssignableFrom<IEnumerable<EspecialidadDto>>(okResult.Value);
            Assert.Empty(returned);
        }

        [Fact]
        public async Task Create_WithValidDto_ReturnsCreatedAtAction()
        {
            var createDto = EspecialidadFixture.CreateCreateEspecialidadDto();
            var createdDto = EspecialidadFixture.CreateEspecialidadDto();

            _mockCreateUseCase
                .Setup(u => u.ExecuteAsync(createDto))
                .ReturnsAsync(createdDto);

            var result = await _controller.Create(createDto);

            var createdResult = Assert.IsType<CreatedAtActionResult>(result.Result);
            Assert.Equal(nameof(_controller.GetEspecialidades), createdResult.ActionName);
            var returned = Assert.IsType<EspecialidadDto>(createdResult.Value);
            Assert.Equal(1, returned.Id);
            _mockCreateUseCase.Verify(u => u.ExecuteAsync(createDto), Times.Once);
        }

        [Fact]
        public async Task GetEspecialidades_WhenUseCaseThrows_PropagatesException()
        {
            _mockGetAllUseCase
                .Setup(u => u.ExecuteAsync())
                .ThrowsAsync(new InvalidOperationException("Database error"));

            await Assert.ThrowsAsync<InvalidOperationException>(() => _controller.GetEspecialidades());
        }

        [Fact]
        public async Task Update_WithValidData_ReturnsNoContent()
        {
            var id = 1;
            var dto = EspecialidadFixture.CreateCreateEspecialidadDto();
            var existing = EspecialidadFixture.CreateEspecialidad(id);

            _mockEspecialidadRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(existing);

            var result = await _controller.Update(id, dto);

            Assert.IsType<NoContentResult>(result);
            _mockEspecialidadRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockEspecialidadRepository.Verify(r => r.UpdateAsync(existing), Times.Once);
        }

        [Fact]
        public async Task Update_WhenNotFound_ReturnsNotFound()
        {
            var id = 99;
            var dto = EspecialidadFixture.CreateCreateEspecialidadDto();

            _mockEspecialidadRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Especialidad?)null);

            var result = await _controller.Update(id, dto);

            Assert.IsType<NotFoundResult>(result);
            _mockEspecialidadRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockEspecialidadRepository.Verify(r => r.UpdateAsync(It.IsAny<Especialidad>()), Times.Never);
        }

        [Fact]
        public async Task Delete_WithValidId_ReturnsNoContent()
        {
            var id = 1;
            var existing = EspecialidadFixture.CreateEspecialidad(id);

            _mockEspecialidadRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync(existing);

            var result = await _controller.Delete(id);

            Assert.IsType<NoContentResult>(result);
            _mockEspecialidadRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockEspecialidadRepository.Verify(r => r.DeleteAsync(existing), Times.Once);
        }

        [Fact]
        public async Task Delete_WhenNotFound_ReturnsNotFound()
        {
            var id = 99;

            _mockEspecialidadRepository
                .Setup(r => r.GetByIdAsync(id))
                .ReturnsAsync((Especialidad?)null);

            var result = await _controller.Delete(id);

            Assert.IsType<NotFoundResult>(result);
            _mockEspecialidadRepository.Verify(r => r.GetByIdAsync(id), Times.Once);
            _mockEspecialidadRepository.Verify(r => r.DeleteAsync(It.IsAny<Especialidad>()), Times.Never);
        }
    }
}
