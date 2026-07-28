using FisioTrackWeb.Application.DTOs.Auth;
using FisioTrackWeb.Application.DTOs.Usuarios;

namespace FisioTrackWeb.Application.UseCases.Usuarios
{
    public interface ILoginUseCase
    {
        Task<LoginResponseDto?> ExecuteAsync(LoginRequestDto dto);
    }

    public interface IGetAllUsersUseCase
    {
        Task<IEnumerable<UserDto>> ExecuteAsync();
    }

    public interface ICreateUsuarioUseCase
    {
        Task<UserDto> ExecuteAsync(CreateUsuarioDto dto);
    }
}
