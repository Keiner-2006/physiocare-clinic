using AutoMapper;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Usuarios
{
    public class GetAllUsersUseCase : IGetAllUsersUseCase
    {
        private readonly IUsuarioRepository _usuarioRepository;
        private readonly IMapper _mapper;

        public GetAllUsersUseCase(IUsuarioRepository usuarioRepository, IMapper mapper)
        {
            _usuarioRepository = usuarioRepository;
            _mapper = mapper;
        }

        public async Task<IEnumerable<UserDto>> ExecuteAsync()
        {
            var users = await _usuarioRepository.GetAllAsync();
            return _mapper.Map<IEnumerable<UserDto>>(users);
        }
    }
}
