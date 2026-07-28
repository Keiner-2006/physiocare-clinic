using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Domain.Entities;
using Microsoft.AspNetCore.Mvc;

namespace FisioTrackWeb.Api.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class UsuariosController : ControllerBase
    {
        private readonly ILoginUseCase _loginUseCase;
        private readonly IGetAllUsersUseCase _getAllUsersUseCase;
        private readonly ICreateUsuarioUseCase _createUsuarioUseCase;

        public UsuariosController(
            ILoginUseCase loginUseCase, 
            IGetAllUsersUseCase getAllUsersUseCase,
            ICreateUsuarioUseCase createUsuarioUseCase)
        {
            _loginUseCase = loginUseCase;
            _getAllUsersUseCase = getAllUsersUseCase;
            _createUsuarioUseCase = createUsuarioUseCase;
        }

        [HttpGet]
        public async Task<ActionResult<IEnumerable<UserDto>>> GetUsuarios()
        {
            var usuarios = await _getAllUsersUseCase.ExecuteAsync();
            return Ok(usuarios);
        }

        [HttpPost("login")]
        public async Task<ActionResult> Login([FromBody] LoginRequestDto loginRequest)
        {
            var response = await _loginUseCase.ExecuteAsync(loginRequest);
            
            if (response == null)
            {
                return Unauthorized(new { message = "Credenciales incorrectas" });
            }

            return Ok(response);
        }

        [HttpPost]
        public async Task<ActionResult> PostUsuario([FromBody] CreateUsuarioDto dto)
        {
            try
            {
                var result = await _createUsuarioUseCase.ExecuteAsync(dto);
                return CreatedAtAction(nameof(GetUsuarios), new { id = result.Id }, result);
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
        }
    }
}
