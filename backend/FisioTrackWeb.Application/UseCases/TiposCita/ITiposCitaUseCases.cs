using FisioTrackWeb.Application.DTOs.TiposCita;

namespace FisioTrackWeb.Application.UseCases.TiposCita
{
    public interface IGetAllTiposCitaUseCase
    {
        Task<IEnumerable<TipoCitaDto>> ExecuteAsync();
    }

    public interface IGetTipoCitaByIdUseCase
    {
        Task<TipoCitaDto?> ExecuteAsync(int id);
    }

    public interface ICreateTipoCitaUseCase
    {
        Task<TipoCitaDto> ExecuteAsync(CreateTipoCitaDto createDto);
    }

    public interface IUpdateTipoCitaUseCase
    {
        Task<TipoCitaDto?> ExecuteAsync(int id, CreateTipoCitaDto updateDto);
    }

    public interface IDeleteTipoCitaUseCase
    {
        Task<bool> ExecuteAsync(int id);
    }
}
