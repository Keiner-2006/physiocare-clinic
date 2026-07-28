namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public interface IMarcarPacienteDiagnosticadoUseCase
    {
        Task ExecuteAsync(int pacienteId);
    }
}
