using Xunit;
using Moq;
using Microsoft.AspNetCore.Mvc;
using FisioTrackWeb.Api.Controllers;
using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.DTOs.Usuarios;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Test.UnitTests.Controllers
{
    public class UsuariosControllerTests
    {
        private readonly Mock<FisioTrackWeb.Application.UseCases.Usuarios.ILoginUseCase> _mockLoginUseCase;
        private readonly Mock<FisioTrackWeb.Application.UseCases.Usuarios.IGetAllUsersUseCase> _mockGetAllUsersUseCase;
        private readonly Mock<FisioTrackWeb.Application.UseCases.Usuarios.ICreateUsuarioUseCase> _mockCreateUsuarioUseCase;
        private readonly UsuariosController _controller;

        public UsuariosControllerTests()
        {
            _mockLoginUseCase = new Mock<FisioTrackWeb.Application.UseCases.Usuarios.ILoginUseCase>();
            _mockGetAllUsersUseCase = new Mock<FisioTrackWeb.Application.UseCases.Usuarios.IGetAllUsersUseCase>();
            _mockCreateUsuarioUseCase = new Mock<FisioTrackWeb.Application.UseCases.Usuarios.ICreateUsuarioUseCase>();
            
            _controller = new UsuariosController(
                _mockLoginUseCase.Object,
                _mockGetAllUsersUseCase.Object,
                _mockCreateUsuarioUseCase.Object);
        }

        [Fact]
        public async Task GetUsuarios_ReturnsOkResult_WithListOfUsers()
        {
            // Arrange
            var usuarios = new List<UserDto>
            {
                new UserDto { Id = 1, Email = "admin@fisiotrack.com", RolId = 1 },
                new UserDto { Id = 2, Email = "user@fisiotrack.com", RolId = 2 }
            };
            _mockGetAllUsersUseCase.Setup(x => x.ExecuteAsync()).ReturnsAsync(usuarios);

            // Act
            var result = await _controller.GetUsuarios();

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result.Result);
            var returnValue = Assert.IsType<List<UserDto>>(okResult.Value);
            Assert.Equal(2, returnValue.Count);
        }

        [Fact]
        public async Task Login_ReturnsOkResult_WhenSuccessful()
        {
            // Arrange
            var loginRequest = new LoginRequestDto 
            { 
                Email = "admin@fisiotrack.com",
                Password = "password123"
            };
            var loginResponse = new LoginResponseDto 
            { 
                Token = "jwt-token",
                RolId = 1,
                PersonaId = 1
            };
            _mockLoginUseCase.Setup(x => x.ExecuteAsync(loginRequest)).ReturnsAsync(loginResponse);

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            var okResult = Assert.IsType<OkObjectResult>(result);
            Assert.NotNull(okResult.Value);
        }

        [Fact]
        public async Task Login_ReturnsUnauthorized_WhenInvalidCredentials()
        {
            // Arrange
            var loginRequest = new LoginRequestDto 
            { 
                Email = "invalid@fisiotrack.com",
                Password = "wrongpassword"
            };
            _mockLoginUseCase.Setup(x => x.ExecuteAsync(loginRequest)).ReturnsAsync((LoginResponseDto?)null);

            // Act
            var result = await _controller.Login(loginRequest);

            // Assert
            Assert.IsType<UnauthorizedObjectResult>(result);
        }

        [Fact]
        public async Task PostUsuario_ReturnsCreatedResult_WhenSuccessful()
        {
            // Arrange
            var createDto = new CreateUsuarioDto 
            { 
                Email = "newuser@fisiotrack.com",
                Contrasena = "password123",
                RolId = 2,
                PersonaId = 1
            };
            var createdUser = new UserDto 
            { 
                Id = 1, 
                Email = "newuser@fisiotrack.com",
                RolId = 2,
                PersonaId = 1
            };
            _mockCreateUsuarioUseCase.Setup(x => x.ExecuteAsync(It.IsAny<CreateUsuarioDto>())).ReturnsAsync(createdUser);

            // Act
            var result = await _controller.PostUsuario(createDto);

            // Assert
            var createdResult = Assert.IsType<CreatedAtActionResult>(result);
            Assert.NotNull(createdResult.Value);
        }

        [Fact]
        public async Task PostUsuario_ReturnsBadRequest_WhenExceptionThrown()
        {
            // Arrange
            var createDto = new CreateUsuarioDto 
            { 
                Email = "existing@fisiotrack.com",
                Contrasena = "password123",
                RolId = 2,
                PersonaId = 1
            };
            _mockCreateUsuarioUseCase.Setup(x => x.ExecuteAsync(createDto))
                .ThrowsAsync(new InvalidOperationException("El usuario ya existe"));

            // Act
            var result = await _controller.PostUsuario(createDto);

            // Assert
            var badRequestResult = Assert.IsType<BadRequestObjectResult>(result);
            Assert.NotNull(badRequestResult.Value);
        }
    }
}
