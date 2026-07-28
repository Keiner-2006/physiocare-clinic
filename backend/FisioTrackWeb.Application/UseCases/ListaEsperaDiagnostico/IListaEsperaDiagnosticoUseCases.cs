using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;

namespace FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico
{
    public interface IGetAllListaEsperaDiagnosticoUseCase
    {
        Task<IEnumerable<ListaEsperaDiagnosticoDto>> ExecuteAsync();
    }

    public interface IGetListaEsperaByIdUseCase
    {
        Task<ListaEsperaDiagnosticoDto?> ExecuteAsync(long id);
    }

    public interface IGetListaEsperaByEstadoUseCase
    {
        Task<IEnumerable<ListaEsperaDiagnosticoDto>> ExecuteAsync(string estado);
    }

    public interface ICreateListaEsperaDiagnosticoUseCase
    {
        Task<ListaEsperaDiagnosticoDto> ExecuteAsync(CreateListaEsperaDiagnosticoDto createDto);
    }

    public interface IAsignarFisioterapeutaListaEsperaUseCase
    {
        Task<ListaEsperaDiagnosticoDto?> ExecuteAsync(long id, AsignarFisioterapeutaDto dto);
    }

    public interface IDeleteListaEsperaDiagnosticoUseCase
    {
        Task<bool> ExecuteAsync(long id);
    }
}
