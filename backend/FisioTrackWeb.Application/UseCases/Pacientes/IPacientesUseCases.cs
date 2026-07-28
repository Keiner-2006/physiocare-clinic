using FisioTrackWeb.Application.DTOs.Pacientes;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public interface IGetAllPacientesUseCase
    {
        Task<IEnumerable<PacienteDto>> ExecuteAsync();
    }

    public interface IGetPacienteByIdUseCase
    {
        Task<PacienteDto?> ExecuteAsync(int id);
    }

    public interface ICreatePacienteUseCase
    {
        Task<PacienteDto> ExecuteAsync(CreatePacienteDto dto);
    }

    public interface IUpdatePacienteUseCase
    {
        Task<PacienteDto> ExecuteAsync(UpdatePacienteDto dto);
    }

    public interface IGetDocumentosByPacienteUseCase
    {
        Task<IEnumerable<DocumentoClinicoDto>> ExecuteAsync(int pacienteId);
    }
}
