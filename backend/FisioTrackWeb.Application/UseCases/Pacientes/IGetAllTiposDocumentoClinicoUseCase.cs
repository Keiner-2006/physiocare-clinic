using FisioTrackWeb.Application.DTOs.Pacientes;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public interface IGetAllTiposDocumentoClinicoUseCase
    {
        Task<IEnumerable<TipoDocumentoClinicoDto>> ExecuteAsync();
    }
}
