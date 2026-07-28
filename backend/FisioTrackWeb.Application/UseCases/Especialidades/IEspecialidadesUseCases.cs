using FisioTrackWeb.Application.DTOs.Especialidades;

namespace FisioTrackWeb.Application.UseCases.Especialidades
{
    public interface IGetAllEspecialidadesUseCase
    {
        Task<IEnumerable<EspecialidadDto>> ExecuteAsync();
    }

    public interface ICreateEspecialidadUseCase
    {
        Task<EspecialidadDto> ExecuteAsync(CreateEspecialidadDto dto);
    }
}
