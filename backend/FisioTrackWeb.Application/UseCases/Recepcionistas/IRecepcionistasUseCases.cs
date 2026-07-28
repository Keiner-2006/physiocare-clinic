using FisioTrackWeb.Application.DTOs.Recepcionistas;

namespace FisioTrackWeb.Application.UseCases.Recepcionistas
{
    public interface ICreateRecepcionistaUseCase
    {
        Task<RecepcionistaDto> ExecuteAsync(CreateRecepcionistaDto dto);
    }

    public interface IUpdateRecepcionistaUseCase
    {
        Task<RecepcionistaDto> ExecuteAsync(UpdateRecepcionistaDto dto);
    }

    public interface IGetAllRecepcionistasUseCase
    {
        Task<IEnumerable<RecepcionistaDto>> ExecuteAsync();
    }
}
