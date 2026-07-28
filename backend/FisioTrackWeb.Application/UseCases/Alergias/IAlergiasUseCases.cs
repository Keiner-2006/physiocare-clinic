using FisioTrackWeb.Application.DTOs.Alergias;

namespace FisioTrackWeb.Application.UseCases.Alergias
{
    public interface IGetAllAlergiasUseCase
    {
        Task<IEnumerable<AlergiaDto>> ExecuteAsync();
    }

    public interface ICreateAlergiaPacienteUseCase
    {
        Task<AlergiaDto> ExecuteAsync(CreateAlergiaPacienteDto dto);
    }
}
