using FisioTrackWeb.Application.DTOs.PlanesTratamiento;

namespace FisioTrackWeb.Application.UseCases.PlanesTratamiento
{
    public interface IGetAllTiposTerapiaUseCase
    {
        Task<IEnumerable<TipoTerapiaDto>> ExecuteAsync();
    }

    public interface ICreateTipoTerapiaUseCase
    {
        Task<TipoTerapiaDto> ExecuteAsync(CreateTipoTerapiaDto dto);
    }

    public interface IUpdateTipoTerapiaUseCase
    {
        Task<TipoTerapiaDto> ExecuteAsync(UpdateTipoTerapiaDto dto);
    }
}
