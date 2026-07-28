using FisioTrackWeb.Domain.Entities;
using Microsoft.EntityFrameworkCore;

namespace FisioTrackWeb.Infrastructure.Data
{
    public class FisioTrackDbContext : DbContext
    {
        public FisioTrackDbContext(DbContextOptions<FisioTrackDbContext> options) : base(options)
        {
        }

        public DbSet<Usuario> Usuarios { get; set; }
        public DbSet<Paciente> Pacientes { get; set; }
        public DbSet<Fisioterapeuta> Fisioterapeutas { get; set; }
        public DbSet<Administrador> Administradores { get; set; }
        public DbSet<Recepcionista> Recepcionistas { get; set; }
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
        public DbSet<Fisioterapeuta_Especialidad> FisioterapeutasEspecialidades { get; set; }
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
        public DbSet<Persona> Persona { get; set; }
        public DbSet<Cita_Recursos> Citas_Recursos { get; set; }
        public DbSet<TipoCita> TiposCitas { get; set; }
        public DbSet<ListaEsperaDiagnostico> ListaEsperaDiagnostico { get; set; }
        public DbSet<Sala> Salas { get; set; }
        public DbSet<TransaccionPago> TransaccionesPagos { get; set; }
        public DbSet<Diagnostico> Diagnosticos { get; set; }
        public DbSet<LogAuditoria> LogsAuditoria { get; set; }

        public override Task<int> SaveChangesAsync(CancellationToken cancellationToken = default)
        {
            foreach (var entry in ChangeTracker.Entries<FisioTrackWeb.Domain.Common.AuditableEntity>())
            {
                switch (entry.State)
                {
                    case EntityState.Added:
                        entry.Entity.FechaCreacion = DateTime.UtcNow;
                        // entry.Entity.UsuarioCreacion = ... (pendiente integración con Auth)
                        break;
                    case EntityState.Modified:
                        entry.Entity.FechaModificacion = DateTime.UtcNow;
                        // entry.Entity.UsuarioModificacion = ...
                        break;
                }
            }
            return base.SaveChangesAsync(cancellationToken);
        }

        protected override void OnModelCreating(ModelBuilder modelBuilder)
        {
            base.OnModelCreating(modelBuilder);

            modelBuilder.Entity<Persona>()
                .Property(p => p.Eps)
                .HasConversion<string>();

            // Configuración de Fisioterapeuta_Especialidad
            modelBuilder.Entity<Fisioterapeuta_Especialidad>()
                .ToTable("TerapeutasEspecialidades")
                .HasKey(te => te.Id);

            // Mapear nombres de columnas reales en BD
            modelBuilder.Entity<Fisioterapeuta_Especialidad>()
                .Property(te => te.FisioterapeutaId)
                .HasColumnName("TerapeutaId");

            modelBuilder.Entity<Fisioterapeuta_Especialidad>()
                .Property(te => te.EspecialidadId)
                .HasColumnName("EspecialidadId");

            modelBuilder.Entity<Fisioterapeuta_Especialidad>()
                .HasOne(te => te.Fisioterapeuta)
                .WithMany(f => f.Fisioterapeutas_Especialidades)
                .HasForeignKey(te => te.FisioterapeutaId)
                .OnDelete(DeleteBehavior.Cascade);

            modelBuilder.Entity<Fisioterapeuta_Especialidad>()
                .HasOne(te => te.Especialidad)
                .WithMany()
                .HasForeignKey(te => te.EspecialidadId)
                .OnDelete(DeleteBehavior.Cascade);

            // Evitar múltiples cascadas
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Paciente)
                .WithMany()
                .HasForeignKey(c => c.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Fisioterapeuta)
                .WithMany()
                .HasForeignKey(c => c.FisioterapeutaId)
                .HasConstraintName("FK_Citas_Fisioterapeutas_TerapeutaId")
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
                .HasOne(s => s.Fisioterapeuta)
                .WithMany()
                .HasForeignKey(s => s.TerapeutaId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<DocumentosClinicosPaciente>()
                .HasOne(d => d.SubidoPorUsuario)
                .WithMany()
                .OnDelete(DeleteBehavior.Restrict);

            // Configure relationship with TiposDocumentoClinico since foreign key is "TipoDocumentoClinico" not "TiposDocumentoClinicoId"
            modelBuilder.Entity<DocumentosClinicosPaciente>()
                .HasOne<TiposDocumentoClinico>()
                .WithMany()
                .HasForeignKey(d => d.TipoDocumentoClinico)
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

            // Configuración de TipoCita
            modelBuilder.Entity<Cita>()
                .HasOne(c => c.TipoCita)
                .WithMany()
                .HasForeignKey(c => c.TipoCitaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de ListaEsperaDiagnostico
            modelBuilder.Entity<ListaEsperaDiagnostico>()
                .HasOne(l => l.Paciente)
                .WithMany()
                .HasForeignKey(l => l.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<ListaEsperaDiagnostico>()
                .HasOne(l => l.FisioterapeutaAsignado)
                .WithMany()
                .HasForeignKey(l => l.FisioterapeutaAsignadoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Sala>()
                .HasMany(s => s.Sesiones)
                .WithOne(s => s.Sala)
                .HasForeignKey(s => s.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            modelBuilder.Entity<Cita>()
                .HasOne(c => c.Sala)
                .WithMany()
                .HasForeignKey(c => c.SalaId)
                .OnDelete(DeleteBehavior.Restrict);

            // Configuración de precisión para propiedades decimales
            modelBuilder.Entity<PlanTratamiento>()
                .Property(p => p.ValorTotal)
                .HasPrecision(18, 2);

            modelBuilder.Entity<PlanTratamiento>()
                .Property(p => p.SaldoPendiente)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TiposTerapia>()
                .Property(t => t.CostoBase)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TransaccionPago>()
                .Property(t => t.Monto)
                .HasPrecision(18, 2);

            modelBuilder.Entity<TransaccionPago>()
                .HasOne(t => t.PlanTratamiento)
                .WithMany(p => p.Pagos)
                .HasForeignKey(t => t.PlanTratamientoId)
                .OnDelete(DeleteBehavior.Cascade);

            // Configuración de Diagnostico
            modelBuilder.Entity<Diagnostico>()
                .HasOne(d => d.Paciente)
                .WithMany()
                .HasForeignKey(d => d.PacienteId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Diagnostico>()
                .HasOne(d => d.PlanTratamiento)
                .WithMany()
                .HasForeignKey(d => d.PlanTratamientoId)
                .OnDelete(DeleteBehavior.NoAction);

            modelBuilder.Entity<Diagnostico>()
                .HasOne(d => d.Cita)
                .WithMany()
                .HasForeignKey(d => d.CitaId)
                .OnDelete(DeleteBehavior.NoAction);
        }
    }
}
