using FisioTrackWeb.Application.DTOs.Recursos;

namespace FisioTrackWeb.Application.UseCases.Recursos
{
    public interface IGetAllRecursosUseCase
    {
        Task<IEnumerable<RecursoTerapiaDto>> ExecuteAsync(string tipo = null);
    }

    public interface ICreateRecursoTerapiaUseCase
    {
        Task<RecursoTerapiaDto> ExecuteAsync(CreateRecursoTerapiaDto dto);
    }

    public interface IUpdateRecursoTerapiaUseCase
    {
        Task<RecursoTerapiaDto> ExecuteAsync(int id, CreateRecursoTerapiaDto dto);
    }
}
