using FisioTrackWeb.Application.DTOs.Catalogos;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Catalogos
{
    public interface IGetCatalogosUseCase
    {
        Task<IEnumerable<CatalogoDto>> GetGenerosAsync();
        Task<IEnumerable<CatalogoDto>> GetEstadosCivilesAsync();
        Task<IEnumerable<CatalogoDto>> GetTiposSangreAsync();
        Task<IEnumerable<CatalogoDto>> GetTiposDocumentoAsync();
        Task<IEnumerable<CatalogoDto>> GetEstadosCitasAsync();
        Task<IEnumerable<CatalogoDto>> GetEstadosPlanAsync();
    }
}
