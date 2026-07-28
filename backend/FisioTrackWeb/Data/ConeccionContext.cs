using FisioTrackWeb.Model;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Data
{
    public class ConeccionContext : DbContext
    {
        public ConeccionContext(DbContextOptions<ConeccionContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Terapeuta> Terapeutas { get; set; }
        public DbSet<Cita> Citas { get; set; }
        public DbSet<Horario_Disponibilidad> Horarios_Disponibilidad { get; set; }
        public DbSet<PlanTratamiento> PlanesTratamiento { get; set; }
        public DbSet<Sesion> Sesiones { get; set; }
        public DbSet<Sesion_Recursos> Sesiones_Recursos { get; set; }
        public DbSet<RecursoTerapia> RecursosTerapia { get; set; }
        public DbSet<DocumentosClinicosPaciente> DocumentosClinicosPacientes { get; set; }
        public DbSet<Historial_Estatico_Paciente> HistorialesEstaticosPacientes { get; set; }
        public DbSet<Historial_Alergias> HistorialesAlergias { get; set; }
        public DbSet<TipoDeSangre> TiposDeSangre { get; set; }
        public DbSet<Alergia> Alergias { get; set; }
        public DbSet<Terapeuta_Especialidad> TerapeutasEspecialidades { get; set; }
        public DbSet<Especialidad> Especialidades { get; set; }
        public DbSet<Estado_Citas> EstadosCitas { get; set; }
        public DbSet<Estado_PlanTratamiento> EstadosPlanTratamiento { get; set; }
        public DbSet<TiposTerapia> TiposTerapia { get; set; }
        public DbSet<TipoDocumentoPersona> TipoDocumentoPersonas { get; set; }
        public DbSet<Genero> Generos { get; set; }
        public DbSet<Estado_Civil> Estado_Civiles { get; set; }
        public DbSet<Rol> Roles { get; set; }
        public DbSet<TiposDocumentoClinico> TiposDocumentosClinicos { get; set; }
        public DbSet<TerapiaEspecialidad> TerapiaEspecialidad { get; set; }
        public DbSet<Persona> Persona {  get; set; }
        public DbSet<Cita_Recursos> Citas_Recursos { get; set; }



        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            // Evitar múltiples cascadas
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany()
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Terapeuta)
                .WithMany()
                .HasForeignKey(c => c.TerapeutaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Sesion>()
                .HasOne(s => s.PlanTratamiento)
                .WithMany()
                .HasForeignKey(s => s.PlanTratamientoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Sesion>()
                .HasOne(s => s.Cita)
                .WithMany()
                .HasForeignKey(s => s.CitaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Sesion>()
                .HasOne(s => s.Terapeuta)
                .WithMany()
                .HasForeignKey(s => s.TerapeutaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Sesion>()
                .HasOne(s => s.PlanTratamiento)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Sesion>()
                .HasOne(s => s.PlanTratamiento)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

           
            modelBuilder.Entity<DocumentosClinicosPaciente>()
                .HasOne(d => d.SubidoPorUsuario)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de Cita_Recursos
            modelBuilder.Entity<Cita_Recursos>()
                .HasOne(cr => cr.Cita)
                .WithMany(c => c.RecursosPlanificados)
                .HasForeignKey(cr => cr.CitaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Cita_Recursos>()
                .HasOne(cr => cr.RecursoTerapia)
                .WithMany()
                .HasForeignKey(cr => cr.RecursoTerapiaId)
                .OnDelete(DeleteBehavior.Cascade);
        }
    }
    
}
