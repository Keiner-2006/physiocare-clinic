using FisioTrackWeb.Application.DTOs.Sesiones;

namespace FisioTrackWeb.Application.UseCases.Sesiones
{
    public interface ICreateSesionUseCase
    {
        Task<SesionDto> ExecuteAsync(CreateSesionDto dto);
    }

    public interface IGetSesionesByPlanUseCase
    {
        Task<IEnumerable<SesionDto>> ExecuteAsync(int planId);
    }

    public interface IUpdateSesionUseCase
    {
        Task<SesionDto> ExecuteAsync(UpdateSesionDto dto);
    }

    public interface IFinalizarSesionUseCase
    {
        Task<SesionDto> ExecuteAsync(int sesionId, FinalizarSesionDto dto, int usuarioId = 0);
    }
}
