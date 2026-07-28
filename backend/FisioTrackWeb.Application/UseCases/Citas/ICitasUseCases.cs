using FisioTrackWeb.Application.DTOs.Citas;

namespace FisioTrackWeb.Application.UseCases.Citas
{
    public interface IGetAllCitasUseCase
    {
        Task<IEnumerable<CitaDto>> ExecuteAsync();
    }

    public interface IGetCitasByPacienteUseCase
    {
        Task<IEnumerable<CitaDto>> ExecuteAsync(int pacienteId);
    }

    public interface IGetCitaByIdUseCase
    {
        Task<CitaDto?> ExecuteAsync(int id);
    }

    public interface ICreateCitaUseCase
    {
        Task<CitaDto> ExecuteAsync(CreateCitaDto dto);
    }

    public interface IUpdateCitaStatusUseCase
    {
        Task<CitaDto> ExecuteAsync(int citaId, UpdateCitaStatusDto dto);
    }

    public interface IUpdateDiagnosticoUseCase
    {
        Task<CitaDto> ExecuteAsync(int citaId, UpdateDiagnosticoDto dto);
    }
}
