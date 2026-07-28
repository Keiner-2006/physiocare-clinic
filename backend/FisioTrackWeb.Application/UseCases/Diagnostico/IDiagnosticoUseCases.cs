using FisioTrackWeb.Application.DTOs.Diagnostico;

namespace FisioTrackWeb.Application.UseCases.Diagnostico
{
    public interface ICreateDiagnosticoUseCase
    {
        Task<DiagnosticoDto> ExecuteAsync(CreateDiagnosticoDto dto);
    }

    public interface IConfirmarDiagnosticoUseCase
    {
        Task<DiagnosticoDto> ExecuteAsync(ConfirmarDiagnosticoDto dto);
    }

    public interface IGetDiagnosticosByPacienteUseCase
    {
        Task<IEnumerable<DiagnosticoDto>> ExecuteAsync(int pacienteId);
    }

    public interface IGetUltimoDiagnosticoUseCase
    {
        Task<DiagnosticoDto?> ExecuteAsync(int pacienteId);
    }
}
