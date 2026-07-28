using FisioTrackWeb.Application.DTOs.Pagos;

namespace FisioTrackWeb.Application.UseCases.Pagos
{
    public interface IRegistrarPagoUseCase
    {
        Task<TransaccionPagoDto> ExecuteAsync(CreateTransaccionPagoDto dto, int usuarioId = 0);
    }
}
