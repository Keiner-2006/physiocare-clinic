using FisioTrackWeb.Application.DTOs.PlanesTratamiento;

namespace FisioTrackWeb.Application.UseCases.PlanesTratamiento
{
    public interface ICreatePlanTratamientoUseCase
    {
        Task<PlanTratamientoDto> ExecuteAsync(CreatePlanTratamientoDto dto, int usuarioId);
    }

    public interface IUpdatePlanTratamientoUseCase
    {
        Task<PlanTratamientoDto> ExecuteAsync(UpdatePlanTratamientoDto dto, int usuarioId = 0, bool esCierre = false);
    }

    public interface IGetPlanesByPacienteUseCase
    {
        Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync(int pacienteId);
    }

    public interface IGetPlanesParaReevaluacionUseCase
    {
        Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync();
    }

    public interface IGetPlanesByFisioterapeutaUseCase
    {
        Task<IEnumerable<PlanTratamientoDto>> ExecuteAsync(int fisioterapeutaId);
    }
}
