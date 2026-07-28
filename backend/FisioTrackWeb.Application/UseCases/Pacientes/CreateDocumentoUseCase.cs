using System;
using System.Threading.Tasks;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Ports;

namespace FisioTrackWeb.Application.UseCases.Pacientes
{
    public class CreateDocumentoUseCase : ICreateDocumentoUseCase
    {
        private readonly IDocumentosClinicosRepository _repository;

        public CreateDocumentoUseCase(IDocumentosClinicosRepository repository)
        {
            _repository = repository;
        }

        public async Task<DocumentoClinicoDto> ExecuteAsync(CreateDocumentoDto dto)
        {
            // Crear la entidad con la URL de Cloudinary
            var documento = new DocumentosClinicosPaciente
            {
                PacienteId = dto.PacienteId,
                TipoDocumentoClinico = dto.TipoDocumentoClinicoId,
                SubidoPorUsuarioId = dto.SubidoPorUsuarioId,
                Descripcion = dto.Descripcion,
                NombreArchivo = dto.NombreArchivo,
                RutaDocumento = dto.ArchivoUrl, // URL de Cloudinary
                FechaSubidaDocumento = DateTime.UtcNow
            };

            // Guardar en la base de datos
            var documentoGuardado = await _repository.AddAsync(documento);
            await _repository.SaveChangesAsync();

            // Retornar el DTO con los datos guardados
            return new DocumentoClinicoDto
            {
                Id = documentoGuardado.Id,
                PacienteId = documentoGuardado.PacienteId,
                TipoDocumentoClinico = documentoGuardado.TipoDocumentoClinico,
                NombreArchivo = documentoGuardado.NombreArchivo,
                RutaDocumento = documentoGuardado.RutaDocumento,
                Descripcion = documentoGuardado.Descripcion,
                FechaSubidaDocumento = documentoGuardado.FechaSubidaDocumento,
                SubidoPorUsuarioId = documentoGuardado.SubidoPorUsuarioId
            };
        }
    }
}
