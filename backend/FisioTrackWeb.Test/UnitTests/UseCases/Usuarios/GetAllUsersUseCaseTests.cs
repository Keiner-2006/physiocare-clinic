using AutoMapper;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Test.Fixtures;
using Moq;
using Xunit;

namespace FisioTrackWeb.Test.UnitTests.UseCases.Usuarios
{
    /// <summary>
    /// Tests para GetAllUsersUseCase
    /// </summary>
    public class GetAllUsersUseCaseTests
    {
        private readonly Mock<IUsuarioRepository> _mockUsuarioRepository;
        private readonly Mock<IMapper> _mockMapper;
        private readonly GetAllUsersUseCase _useCase;

        public GetAllUsersUseCaseTests()
        {
            _mockUsuarioRepository = new Mock<IUsuarioRepository>();
            _mockMapper = new Mock<IMapper>();
            _useCase = new GetAllUsersUseCase(
                _mockUsuarioRepository.Object, 
                _mockMapper.Object);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsAllUsers_WhenDataExists()
        {
            // Arrange
            var usuarios = UsuarioFixture.CreateMultipleUsuarios().ToList();
            var userDtos = UsuarioFixture.CreateMultipleUserDtos().ToList();

            _mockUsuarioRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(usuarios);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<UserDto>>(usuarios))
                .Returns(userDtos);

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Equal(3, result.Count());
            _mockUsuarioRepository.Verify(r => r.GetAllAsync(), Times.Once);
            _mockMapper.Verify(m => m.Map<IEnumerable<UserDto>>(usuarios), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_ReturnsEmptyList_WhenNoDataExists()
        {
            // Arrange
            var emptyList = new List<Usuario>();
            
            _mockUsuarioRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(emptyList);

            _mockMapper
                .Setup(m => m.Map<IEnumerable<UserDto>>(emptyList))
                .Returns(new List<UserDto>());

            // Act
            var result = await _useCase.ExecuteAsync();

            // Assert
            Assert.NotNull(result);
            Assert.Empty(result);
            _mockUsuarioRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_CallsRepository_Once()
        {
            // Arrange
            _mockUsuarioRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(new List<Usuario>());

            _mockMapper
                .Setup(m => m.Map<IEnumerable<UserDto>>(It.IsAny<IEnumerable<Usuario>>()))
                .Returns(new List<UserDto>());

            // Act
            await _useCase.ExecuteAsync();

            // Assert
            _mockUsuarioRepository.Verify(r => r.GetAllAsync(), Times.Once);
        }

        [Fact]
        public async Task ExecuteAsync_MapperIsCalled_WithCorrectData()
        {
            // Arrange
            var usuarios = UsuarioFixture.CreateMultipleUsuarios();
            
            _mockUsuarioRepository
                .Setup(r => r.GetAllAsync())
                .ReturnsAsync(usuarios);

            // Act
            await _useCase.ExecuteAsync();

            // Assert
            _mockMapper.Verify(
                m => m.Map<IEnumerable<UserDto>>(usuarios), 
                Times.Once);
        }
    }
}
