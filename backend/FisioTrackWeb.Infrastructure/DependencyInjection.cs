using FisioTrackWeb.Domain.Ports;
using FisioTrackWeb.Domain.Ports.IRepositories;
using FisioTrackWeb.Domain.Ports.IServices;
using FisioTrackWeb.Infrastructure.Data;
using FisioTrackWeb.Infrastructure.Repositories;
using FisioTrackWeb.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace FisioTrackWeb.Infrastructure
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddInfrastructure(this IServiceCollection services, IConfiguration configuration)
        {
            services.AddDbContext<FisioTrackDbContext>(options =>
                options.UseNpgsql(configuration.GetConnectionString("DefaultConnection")));

            // Repositories
            services.AddScoped<IUsuarioRepository, UsuarioRepository>();
            services.AddScoped<ICitaRepository, CitaRepository>();
            services.AddScoped<IPacienteRepository, PacienteRepository>();
            services.AddScoped<IRecepcionistaRepository, RecepcionistaRepository>();
            services.AddScoped<IFisioterapeutaRepository, FisioterapeutaRepository>();
            services.AddScoped<IEspecialidadRepository, EspecialidadRepository>();
            services.AddScoped<IHorarioDisponibilidadRepository, HorarioDisponibilidadRepository>();
            services.AddScoped<IPlanTratamientoRepository, PlanTratamientoRepository>();
            services.AddScoped<ISesionRepository, SesionRepository>();
            services.AddScoped<IAlergiaRepository, AlergiaRepository>();
            services.AddScoped<IHistorialAlergiasRepository, HistorialAlergiasRepository>();
            services.AddScoped<IHistorialEstaticoPacienteRepository, HistorialEstaticoPacienteRepository>();
            services.AddScoped<IRecursoTerapiaRepository, RecursoTerapiaRepository>();
            services.AddScoped<IPersonaRepository, PersonaRepository>();
            services.AddScoped<IDocumentosClinicosRepository, DocumentosClinicosRepository>();
            services.AddScoped<ITiposTerapiaRepository, TiposTerapiaRepository>();
            services.AddScoped<ITiposDocumentoClinicoRepository, TiposDocumentoClinicoRepository>();
            services.AddScoped<IGeneroRepository, GeneroRepository>();
            services.AddScoped<IEstadoCivilRepository, EstadoCivilRepository>();
            services.AddScoped<ITipoDeSangreRepository, TipoDeSangreRepository>();
            services.AddScoped<ITipoDocumentoPersonaRepository, TipoDocumentoPersonaRepository>();
            services.AddScoped<IEstadoCitasRepository, EstadoCitasRepository>();
            services.AddScoped<IEstadoPlanTratamientoRepository, EstadoPlanTratamientoRepository>();
            services.AddScoped<ITipoCitaRepository, TipoCitaRepository>();
            services.AddScoped<IListaEsperaDiagnosticoRepository, ListaEsperaDiagnosticoRepository>();
            services.AddScoped<ITransaccionPagoRepository, TransaccionPagoRepository>();
            services.AddScoped<IDiagnosticoRepository, DiagnosticoRepository>();
            services.AddScoped<ILogAuditoriaRepository, LogAuditoriaRepository>();
            services.AddScoped<ISalaRepository, SalaRepository>();
            
            // Services
            services.AddScoped<IJwtTokenGenerator, JwtTokenGenerator>();
            services.AddScoped<IEmailService, EmailService>();
            services.AddScoped<INotificationService, NotificationService>();
            services.AddScoped<ICitaRecursosService, CitaRecursosService>();
            services.AddScoped<ISesionRecursosService, SesionRecursosService>();

            return services;
        }
    }
}
