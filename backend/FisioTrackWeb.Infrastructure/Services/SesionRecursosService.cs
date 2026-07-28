using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Services
{
    public interface ISesionRecursosService
    {
        Task<RecursoUtilizadoDto> AddRecursoToSesionAsync(int sesionId, CreateRecursoUtilizadoDto dto);
        Task<List<RecursoUtilizadoDto>> GetRecursosBySesionAsync(int sesionId);
        Task DeleteRecursoUtilizadoAsync(int id);
        Task<SesionConRecursosDto> GetSesionWithRecursosAsync(int sesionId);
    }

    public class SesionRecursosService : ISesionRecursosService
    {
        private readonly FisioTrackDbContext _context;

        public SesionRecursosService(FisioTrackDbContext context)
        {
            _context = context;
        }

        public async Task<RecursoUtilizadoDto> AddRecursoToSesionAsync(int sesionId, CreateRecursoUtilizadoDto dto)
        {
            var sesion = await _context.Sesiones.FindAsync(sesionId);
            if (sesion == null)
                throw new Exception("Sesión no encontrada");

            var recurso = await _context.RecursosTerapia.FindAsync(dto.RecursoTerapiaId);
            if (recurso == null)
                throw new Exception("Recurso de terapia no encontrado");

            var sesionRecurso = new Sesion_Recursos
            {
                SesionId = sesionId,
                RecursoTerapiaId = dto.RecursoTerapiaId,
                CantidadUtilizada = dto.CantidadUtilizada
            };

            _context.Sesiones_Recursos.Add(sesionRecurso);
            
            recurso.CantidadDisponible -= dto.CantidadUtilizada;
            
            await _context.SaveChangesAsync();

            return new RecursoUtilizadoDto
            {
                Id = sesionRecurso.Id,
                RecursoTerapiaId = sesionRecurso.RecursoTerapiaId,
                NombreRecurso = recurso.Nombre,
                CantidadUtilizada = sesionRecurso.CantidadUtilizada
            };
        }

        public async Task<List<RecursoUtilizadoDto>> GetRecursosBySesionAsync(int sesionId)
        {
            var recursos = await _context.Sesiones_Recursos
                .Include(sr => sr.RecursoTerapia)
                .Where(sr => sr.SesionId == sesionId)
                .ToListAsync();

            return recursos.Select(sr => new RecursoUtilizadoDto
            {
                Id = sr.Id,
                RecursoTerapiaId = sr.RecursoTerapiaId,
                NombreRecurso = sr.RecursoTerapia?.Nombre,
                CantidadUtilizada = sr.CantidadUtilizada
            }).ToList();
        }

        public async Task DeleteRecursoUtilizadoAsync(int id)
        {
            var sesionRecurso = await _context.Sesiones_Recursos
                .Include(sr => sr.RecursoTerapia)
                .FirstOrDefaultAsync(sr => sr.Id == id);

            if (sesionRecurso == null)
                throw new Exception("Recurso utilizado no encontrado");

            if (sesionRecurso.RecursoTerapia != null)
            {
                sesionRecurso.RecursoTerapia.CantidadDisponible += sesionRecurso.CantidadUtilizada;
            }

            _context.Sesiones_Recursos.Remove(sesionRecurso);
            await _context.SaveChangesAsync();
        }

        public async Task<SesionConRecursosDto> GetSesionWithRecursosAsync(int sesionId)
        {
            var sesion = await _context.Sesiones
                .Include(s => s.RecursosUtilizados)
                    .ThenInclude(r => r.RecursoTerapia)
                .FirstOrDefaultAsync(s => s.Id == sesionId);

            if (sesion == null)
                throw new Exception("Sesión no encontrada");

            return new SesionConRecursosDto
            {
                Id = sesion.Id,
                CitaId = sesion.CitaId,
                PlanTratamientoId = sesion.PlanTratamientoId,
                FisioterapeutaId = sesion.TerapeutaId,
                NotasSesion = sesion.NotasSesion,
                ProgresoRealizado = sesion.ProgresoRealizado,
                Recomendaciones = sesion.Recomendaciones,
                Realizada = sesion.Realizada,
                RecursosUtilizados = sesion.RecursosUtilizados?.Select(r => new RecursoUtilizadoDto
                {
                    Id = r.Id,
                    RecursoTerapiaId = r.RecursoTerapiaId,
                    NombreRecurso = r.RecursoTerapia?.Nombre,
                    CantidadUtilizada = r.CantidadUtilizada
                }).ToList()
            };
        }
    }
}
