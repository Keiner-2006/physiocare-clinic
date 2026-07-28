using FisioTrackWeb.Application.DTOs.Fisioterapeutas;

namespace FisioTrackWeb.Application.UseCases.Fisioterapeutas
{
    public interface ICreateFisioterapeutaUseCase
    {
        Task<FisioterapeutaDto> ExecuteAsync(CreateFisioterapeutaDto dto);
    }

    public interface IGetAllFisioterapeutasUseCase
    {
        Task<IEnumerable<FisioterapeutaDto>> ExecuteAsync();
    }

    public interface IGetFisioterapeutaByIdUseCase
    {
        Task<FisioterapeutaDto?> ExecuteAsync(int id);
    }

    public interface ICreateHorarioUseCase
    {
        Task<HorarioDisponibilidadDto> ExecuteAsync(CreateHorarioDto dto);
    }

    public interface IUpdateHorarioUseCase
    {
        Task<HorarioDisponibilidadDto> ExecuteAsync(int id, HorarioDisponibilidadDto dto);
    }

    public interface IGetAllHorariosDisponibilidadUseCase
    {
        Task<IEnumerable<HorarioDisponibilidadDto>> ExecuteAsync();
    }

    public interface IGetHorarioDisponibilidadUseCase
    {
        Task<IEnumerable<HorarioDisponibilidadDto>> ExecuteAsync(int fisioterapeutaId);
    }
}
