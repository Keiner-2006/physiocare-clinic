using FisioTrackWeb.Application.DTOs.Pacientes;
using System.Threading.Tasks;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public interface ICreateDocumentoUseCase
    {
        Task<DocumentoClinicoDto> ExecuteAsync(CreateDocumentoDto dto);
    }
}
