using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Infrastructure.Data;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Services
{
    public interface ICitaRecursosService
    {
        Task<RecursoPlanificadoDto> AddRecursoToCitaAsync(int citaId, CreateRecursoPlanificadoDto dto);
        Task<List<RecursoPlanificadoDto>> GetRecursosByCitaAsync(int citaId);
        Task<RecursoPlanificadoDto> UpdateRecursoPlanificadoAsync(int id, UpdateRecursoPlanificadoDto dto);
        Task DeleteRecursoPlanificadoAsync(int id);
    }

    public class CitaRecursosService : ICitaRecursosService
    {
        private readonly FisioTrackDbContext _context;

        public CitaRecursosService(FisioTrackDbContext context)
        {
            _context = context;
        }

        public async Task<RecursoPlanificadoDto> AddRecursoToCitaAsync(int citaId, CreateRecursoPlanificadoDto dto)
        {
            var cita = await _context.Citas.FindAsync(citaId);
            if (cita == null)
                throw new Exception("Cita no encontrada");

            var recurso = await _context.RecursosTerapia.FindAsync(dto.RecursoTerapiaId);
            if (recurso == null)
                throw new Exception("Recurso de terapia no encontrado");

            var citaRecurso = new Cita_Recursos
            {
                CitaId = citaId,
                RecursoTerapiaId = dto.RecursoTerapiaId,
                CantidadPlanificada = dto.CantidadPlanificada,
                Usado = false
            };

            _context.Citas_Recursos.Add(citaRecurso);
            await _context.SaveChangesAsync();

            return new RecursoPlanificadoDto
            {
                Id = citaRecurso.Id,
                RecursoTerapiaId = citaRecurso.RecursoTerapiaId,
                NombreRecurso = recurso.Nombre,
                CantidadPlanificada = citaRecurso.CantidadPlanificada,
                Usado = citaRecurso.Usado
            };
        }

        public async Task<List<RecursoPlanificadoDto>> GetRecursosByCitaAsync(int citaId)
        {
            var recursos = await _context.Citas_Recursos
                .Include(cr => cr.RecursoTerapia)
                .Where(cr => cr.CitaId == citaId)
                .ToListAsync();

            return recursos.Select(cr => new RecursoPlanificadoDto
            {
                Id = cr.Id,
                RecursoTerapiaId = cr.RecursoTerapiaId,
                NombreRecurso = cr.RecursoTerapia?.Nombre,
                CantidadPlanificada = cr.CantidadPlanificada,
                Usado = cr.Usado
            }).ToList();
        }

        public async Task<RecursoPlanificadoDto> UpdateRecursoPlanificadoAsync(int id, UpdateRecursoPlanificadoDto dto)
        {
            var citaRecurso = await _context.Citas_Recursos
                .Include(cr => cr.RecursoTerapia)
                .FirstOrDefaultAsync(cr => cr.Id == id);

            if (citaRecurso == null)
                throw new Exception("Recurso planificado no encontrado");

            citaRecurso.CantidadPlanificada = dto.CantidadPlanificada;
            citaRecurso.Usado = dto.Usado;

            await _context.SaveChangesAsync();

            return new RecursoPlanificadoDto
            {
                Id = citaRecurso.Id,
                RecursoTerapiaId = citaRecurso.RecursoTerapiaId,
                NombreRecurso = citaRecurso.RecursoTerapia?.Nombre,
                CantidadPlanificada = citaRecurso.CantidadPlanificada,
                Usado = citaRecurso.Usado
            };
        }

        public async Task DeleteRecursoPlanificadoAsync(int id)
        {
            var citaRecurso = await _context.Citas_Recursos.FindAsync(id);
            if (citaRecurso == null)
                throw new Exception("Recurso planificado no encontrado");

            _context.Citas_Recursos.Remove(citaRecurso);
            await _context.SaveChangesAsync();
        }
    }
}
