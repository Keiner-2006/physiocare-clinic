using AutoMapper;
using FisioTrackWeb.Application.DTOs.Usuarios;
using FisioTrackWeb.Application.DTOs.Citas;
using FisioTrackWeb.Application.DTOs.Pacientes;
using FisioTrackWeb.Application.DTOs.Fisioterapeutas;
using FisioTrackWeb.Application.DTOs.Especialidades;
using FisioTrackWeb.Application.DTOs.PlanesTratamiento;
using FisioTrackWeb.Application.DTOs.Sesiones;
using FisioTrackWeb.Application.DTOs.Catalogos;
using FisioTrackWeb.Application.DTOs.Alergias;
using FisioTrackWeb.Application.DTOs.Recursos;
using FisioTrackWeb.Application.DTOs.TiposCita;
using FisioTrackWeb.Application.DTOs.ListaEsperaDiagnostico;
using FisioTrackWeb.Application.DTOs.Pagos;
using FisioTrackWeb.Domain.Entities;
using FisioTrackWeb.Domain.Common;
using FisioTrackWeb.Domain.Enums;

namespace FisioTrackWeb.Application.Mappings
{
    public class MappingProfile : Profile
    {
        public MappingProfile()
        {
            CreateMap<Usuario, UserDto>().ReverseMap();
            CreateMap<TransaccionPago, TransaccionPagoDto>()
                .ForMember(d => d.MetodoPago, o => o.MapFrom(s => s.MetodoPago.ToString()))
                .ReverseMap();
            CreateMap<CreateTransaccionPagoDto, TransaccionPago>();

            CreateMap<PlanTratamiento, PlanTratamientoDto>()
                .ForMember(d => d.EstadoPago, o => o.MapFrom(s => s.EstadoPago.ToString()))
                .ForMember(d => d.NombreFisioterapeutaResponsable, o => o.MapFrom(s => 
                    s.FisioterapeutaResponsable != null ? 
                    s.FisioterapeutaResponsable.Primer_Nombre + " " + s.FisioterapeutaResponsable.Primer_Apellido : null))
                .ForMember(d => d.FechaProyeccionFin, o => o.MapFrom(s => s.FechaProyeccionFin))
                .ReverseMap()
                .ForMember(d => d.FechaProyeccionFin, o => o.MapFrom(s => s.FechaProyeccionFin));
            CreateMap<CreatePlanTratamientoDto, PlanTratamiento>();
            CreateMap<UpdatePlanTratamientoDto, PlanTratamiento>();

            CreateMap<Cita, CitaDto>()
                .ForMember(dest => dest.FisioterapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId))
                .ForMember(dest => dest.FechaHoraInicio, opt => opt.MapFrom(src => src.FechaHoraInicio.DateTime))
                .ForMember(dest => dest.FechaHoraFin, opt => opt.MapFrom(src => (DateTime?)src.FechaHoraFin.DateTime))
                .ReverseMap()
                .ForMember(dest => dest.FisioterapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId));

            CreateMap<CreateCitaDto, Cita>()
                .ForMember(dest => dest.FisioterapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId));

            CreateMap<Paciente, PacienteDto>()
                .ForMember(dest => dest.Genero, opt => opt.MapFrom(src => src.Genero))
                .ForMember(dest => dest.TipoDocumento, opt => opt.MapFrom(src => src.TipoDocumento))
                .ForMember(dest => dest.EstadoCivil, opt => opt.MapFrom(src => src.Estado_Civil));
            CreateMap<PacienteDto, Paciente>();
            CreateMap<CreatePacienteDto, Paciente>();
            CreateMap<UpdatePacienteDto, Paciente>();
            CreateMap<DocumentosClinicosPaciente, DocumentoClinicoDto>().ReverseMap();
            CreateMap<CreateDocumentoDto, DocumentosClinicosPaciente>()
                .ForMember(dest => dest.PacienteId, opt => opt.MapFrom(src => src.PacienteId))
                .ForMember(dest => dest.TipoDocumentoClinico, opt => opt.MapFrom(src => src.TipoDocumentoClinicoId))
                .ForMember(dest => dest.SubidoPorUsuarioId, opt => opt.MapFrom(src => src.SubidoPorUsuarioId))
                .ForMember(dest => dest.RutaDocumento, opt => opt.MapFrom(src => src.ArchivoUrl))
                .ForMember(dest => dest.FechaSubidaDocumento, opt => opt.MapFrom(src => DateTime.UtcNow));

            CreateMap<Recepcionista, FisioTrackWeb.Application.DTOs.Recepcionistas.RecepcionistaDto>()
                .ForMember(dest => dest.Genero, opt => opt.MapFrom(src => src.Genero));
            CreateMap<FisioTrackWeb.Application.DTOs.Recepcionistas.RecepcionistaDto, Recepcionista>();
            CreateMap<FisioTrackWeb.Application.DTOs.Recepcionistas.CreateRecepcionistaDto, Recepcionista>();
            CreateMap<FisioTrackWeb.Application.DTOs.Recepcionistas.UpdateRecepcionistaDto, Recepcionista>();
            
            CreateMap<Fisioterapeuta, FisioterapeutaDto>()
                .ForMember(dest => dest.Especialidades, opt => opt.MapFrom(src => 
                    src.Fisioterapeutas_Especialidades != null ? 
                    src.Fisioterapeutas_Especialidades.Select(te => te.Especialidad).ToList() : null))
                .ReverseMap();
            CreateMap<Especialidad, FisioTrackWeb.Application.DTOs.Especialidades.EspecialidadDto>().ReverseMap();
            CreateMap<CreateEspecialidadDto, Especialidad>();
            
            CreateMap<CreatePlanTratamientoDto, PlanTratamiento>();
            
            // Mapeos de Sesion - incluyendo nuevos campos
            CreateMap<Sesion, SesionDto>()
                .ForMember(dest => dest.FisioterapeutaId, opt => opt.MapFrom(src => src.TerapeutaId))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => src.Estado.ToString()))
                .ReverseMap()
                .ForMember(dest => dest.TerapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId));
            
            CreateMap<CreateSesionDto, Sesion>()
                .ForMember(dest => dest.TerapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId))
                .ForMember(dest => dest.FechaHora, opt => opt.MapFrom(src => src.Fecha))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => EstadoSesion.Programada));
            
            CreateMap<UpdateSesionDto, Sesion>();
            
            // Mapeo de FinalizarSesionDto a Sesion
            CreateMap<FinalizarSesionDto, Sesion>()
                .ForMember(dest => dest.Id, opt => opt.MapFrom(src => src.SesionId))
                .ForMember(dest => dest.FechaHoraReal, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.FechaHoraAtencion, opt => opt.MapFrom(src => DateTime.UtcNow))
                .ForMember(dest => dest.Realizada, opt => opt.MapFrom(src => src.Realizada))
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => 
                    src.Realizada ? EstadoSesion.Completada : EstadoSesion.NoAsistio));
            
            CreateMap<Horario_Disponibilidad, HorarioDisponibilidadDto>()
                .ForMember(dest => dest.FisioterapeutaId, opt => opt.MapFrom(src => src.TerapeutaId))
                .ForMember(dest => dest.NombreFisioterapeuta, opt => opt.MapFrom(src => src.Fisioterapeuta != null ? src.Fisioterapeuta.Primer_Nombre + " " + src.Fisioterapeuta.Primer_Apellido : null))
                .ReverseMap()
                .ForMember(dest => dest.TerapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId));

            CreateMap<Alergia, AlergiaDto>().ReverseMap();
            
            // Mapeo de RecursoTerapia con conversión de Tipo (int a string)
            CreateMap<RecursoTerapia, RecursoTerapiaDto>()
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo == 1 ? "CONSUMIBLE" : "EQUIPO"))
                .ForMember(dest => dest.NombreRecurso, opt => opt.MapFrom(src => src.Nombre))
                .ForMember(dest => dest.StockActual, opt => opt.MapFrom(src => src.CantidadDisponible))
                .ForMember(dest => dest.CantidadDisponible, opt => opt.MapFrom(src => src.CantidadDisponible))
                .ForMember(dest => dest.CantidadTotal, opt => opt.MapFrom(src => src.CantidadTotal))
                .ForMember(dest => dest.ImageUrl, opt => opt.MapFrom(src => src.imageUrl));
            
            CreateMap<RecursoTerapiaDto, RecursoTerapia>()
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo == "CONSUMIBLE" ? 1 : 2))
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.NombreRecurso))
                .ForMember(dest => dest.CantidadDisponible, opt => opt.MapFrom(src => src.StockActual))
                .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageUrl));
            
            CreateMap<CreateRecursoTerapiaDto, RecursoTerapia>()
                .ForMember(dest => dest.Tipo, opt => opt.MapFrom(src => src.Tipo == "CONSUMIBLE" ? 1 : 2))
                .ForMember(dest => dest.Nombre, opt => opt.MapFrom(src => src.NombreRecurso))
                .ForMember(dest => dest.CantidadDisponible, opt => opt.MapFrom(src => src.CantidadTotal))
                .ForMember(dest => dest.imageUrl, opt => opt.MapFrom(src => src.ImageUrl));
            
            CreateMap<TiposTerapia, TipoTerapiaDto>().ReverseMap();
            CreateMap<CreateTipoTerapiaDto, TiposTerapia>();
            CreateMap<UpdateTipoTerapiaDto, TiposTerapia>();
            CreateMap<CreateHorarioDto, Horario_Disponibilidad>()
                .ForMember(dest => dest.TerapeutaId, opt => opt.MapFrom(src => src.FisioterapeutaId));

            // Catalogo Mappings
            CreateMap<Genero, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.Nombre_Genero));
            CreateMap<Estado_Civil, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.EstadoCivil));
            CreateMap<TipoDeSangre, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.NombreTipo));
            CreateMap<TipoDocumentoPersona, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.TipoDocumento));
            CreateMap<Estado_Citas, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.NombreEstado));
            CreateMap<Estado_PlanTratamiento, CatalogoDto>()
                .ForMember(d => d.Nombre, o => o.MapFrom(s => s.NombreEstadoTratamientos));
            CreateMap<TiposDocumentoClinico, TipoDocumentoClinicoDto>().ReverseMap();

            // Mapeos de recursos
            CreateMap<Cita_Recursos, RecursoPlanificadoDto>()
                .ForMember(dest => dest.RecursoTerapiaId, opt => opt.MapFrom(src => src.RecursoTerapiaId))
                .ForMember(dest => dest.NombreRecurso, opt => opt.MapFrom(src => src.RecursoTerapia != null ? src.RecursoTerapia.Nombre : ""))
                .ForMember(dest => dest.CantidadPlanificada, opt => opt.MapFrom(src => src.CantidadPlanificada))
                .ForMember(dest => dest.Usado, opt => opt.MapFrom(src => src.Usado));

            CreateMap<Sesion_Recursos, RecursoUtilizadoDto>()
                .ForMember(dest => dest.RecursoTerapiaId, opt => opt.MapFrom(src => src.RecursoTerapiaId))
                .ForMember(dest => dest.NombreRecurso, opt => opt.MapFrom(src => src.RecursoTerapia != null ? src.RecursoTerapia.Nombre : ""))
                .ForMember(dest => dest.CantidadUtilizada, opt => opt.MapFrom(src => src.CantidadUtilizada));

            // Mapeos de Tipos de Cita
            CreateMap<TipoCita, TipoCitaDto>().ReverseMap();
            CreateMap<CreateTipoCitaDto, TipoCita>();

            // Mapeos de Lista de Espera Diagnóstico
            CreateMap<FisioTrackWeb.Domain.Entities.ListaEsperaDiagnostico, ListaEsperaDiagnosticoDto>()
                .ForMember(dest => dest.FisioterapeutaAsignadoNombre, opt => opt.MapFrom(src => 
                    src.FisioterapeutaAsignado != null ? 
                    src.FisioterapeutaAsignado.Primer_Nombre + " " + src.FisioterapeutaAsignado.Primer_Apellido : null));
            CreateMap<CreateListaEsperaDiagnosticoDto, FisioTrackWeb.Domain.Entities.ListaEsperaDiagnostico>()
                .ForMember(dest => dest.Estado, opt => opt.MapFrom(src => "Pendiente"));
        }
    }
}
