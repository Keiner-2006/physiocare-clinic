using FisioTrackWeb.Application.UseCases.Usuarios;
using FisioTrackWeb.Application.UseCases.Citas;
using FisioTrackWeb.Application.UseCases.Pacientes;
using FisioTrackWeb.Application.UseCases.Fisioterapeutas;
using FisioTrackWeb.Application.UseCases.Especialidades;
using FisioTrackWeb.Application.UseCases.PlanesTratamiento;
using FisioTrackWeb.Application.UseCases.Sesiones;
using FisioTrackWeb.Application.UseCases.Alergias;
using FisioTrackWeb.Application.UseCases.Recursos;
using FisioTrackWeb.Application.UseCases.Catalogos;
using FisioTrackWeb.Application.UseCases.TiposCita;
using FisioTrackWeb.Application.UseCases.ListaEsperaDiagnostico;
using FisioTrackWeb.Application.UseCases.Pagos;
using FisioTrackWeb.Application.UseCases.Diagnostico;
using FisioTrackWeb.Application.UseCases.Recepcionistas;
using FisioTrackWeb.Application.Ports.IServices;
using FisioTrackWeb.Application.Services;
using Microsoft.Extensions.DependencyInjection;
using System.Reflection;

namespace FisioTrackWeb.Application
{
    public static class DependencyInjection
    {
        public static IServiceCollection AddApplication(this IServiceCollection services)
        {
            services.AddAutoMapper(Assembly.GetExecutingAssembly());

            // Use Cases - Usuarios
            services.AddScoped<ILoginUseCase, LoginUseCase>();
            services.AddScoped<IGetAllUsersUseCase, GetAllUsersUseCase>();
            services.AddScoped<ICreateUsuarioUseCase, CreateUsuarioUseCase>();
            
            // Use Cases - Citas
            services.AddScoped<IGetAllCitasUseCase, GetAllCitasUseCase>();
            services.AddScoped<IGetCitasByPacienteUseCase, GetCitasByPacienteUseCase>();
            services.AddScoped<ICreateCitaUseCase, CreateCitaUseCase>();
            services.AddScoped<IGetCitaByIdUseCase, GetCitaByIdUseCase>();
            services.AddScoped<IUpdateCitaStatusUseCase, UpdateCitaStatusUseCase>();
            services.AddScoped<IUpdateDiagnosticoUseCase, UpdateDiagnosticoUseCase>();
            
            services.AddScoped<IGetAllPacientesUseCase, GetAllPacientesUseCase>();
            services.AddScoped<IGetPacienteByIdUseCase, GetPacienteByIdUseCase>();
            services.AddScoped<ICreatePacienteUseCase, CreatePacienteUseCase>();
            services.AddScoped<IUpdatePacienteUseCase, UpdatePacienteUseCase>();
            services.AddScoped<IGetDocumentosByPacienteUseCase, GetDocumentosByPacienteUseCase>();
            services.AddScoped<ICreateDocumentoUseCase, CreateDocumentoUseCase>();
            services.AddScoped<IMarcarPacienteDiagnosticadoUseCase, MarcarPacienteDiagnosticadoUseCase>();

            // Use Cases - Recepcionistas
            services.AddScoped<ICreateRecepcionistaUseCase, CreateRecepcionistaUseCase>();
            services.AddScoped<IUpdateRecepcionistaUseCase, UpdateRecepcionistaUseCase>();
            services.AddScoped<IGetAllRecepcionistasUseCase, GetAllRecepcionistasUseCase>();
            
            services.AddScoped<IGetAllFisioterapeutasUseCase, GetAllFisioterapeutasUseCase>();
            services.AddScoped<IGetFisioterapeutaByIdUseCase, GetFisioterapeutaByIdUseCase>();
            services.AddScoped<ICreateFisioterapeutaUseCase, CreateFisioterapeutaUseCase>();
            services.AddScoped<IGetAllHorariosDisponibilidadUseCase, GetAllHorariosDisponibilidadUseCase>();
            services.AddScoped<IGetHorarioDisponibilidadUseCase, GetHorarioDisponibilidadUseCase>();
            services.AddScoped<ICreateHorarioUseCase, CreateHorarioUseCase>();
            services.AddScoped<IUpdateHorarioUseCase, UpdateHorarioUseCase>();
            
            services.AddScoped<IGetAllEspecialidadesUseCase, GetAllEspecialidadesUseCase>();
            services.AddScoped<ICreateEspecialidadUseCase, CreateEspecialidadUseCase>();
            services.AddScoped<ICreatePlanTratamientoUseCase, CreatePlanTratamientoUseCase>();
            services.AddScoped<IGetPlanesByPacienteUseCase, GetPlanesByPacienteUseCase>();
            services.AddScoped<IUpdatePlanTratamientoUseCase, UpdatePlanTratamientoUseCase>();
            services.AddScoped<IGetPlanesParaReevaluacionUseCase, GetPlanesParaReevaluacionUseCase>();
            services.AddScoped<IGetPlanesByFisioterapeutaUseCase, GetPlanesByFisioterapeutaUseCase>();
            
            services.AddScoped<IGetAllTiposTerapiaUseCase, GetAllTiposTerapiaUseCase>();
            services.AddScoped<ICreateTipoTerapiaUseCase, CreateTipoTerapiaUseCase>();
            services.AddScoped<IUpdateTipoTerapiaUseCase, UpdateTipoTerapiaUseCase>();

            services.AddScoped<ICreateSesionUseCase, CreateSesionUseCase>();
            services.AddScoped<IGetSesionesByPlanUseCase, GetSesionesByPlanUseCase>();
            services.AddScoped<IUpdateSesionUseCase, UpdateSesionUseCase>();
            services.AddScoped<IFinalizarSesionUseCase, FinalizarSesionUseCase>();

            services.AddScoped<IGetAllAlergiasUseCase, GetAllAlergiasUseCase>();
            services.AddScoped<ICreateAlergiaPacienteUseCase, CreateAlergiaPacienteUseCase>();
            
            // Recursos
            services.AddScoped<IGetAllRecursosUseCase, GetAllRecursosUseCase>();
            services.AddScoped<ICreateRecursoTerapiaUseCase, CreateRecursoTerapiaUseCase>();
            services.AddScoped<IUpdateRecursoTerapiaUseCase, UpdateRecursoTerapiaUseCase>();
            
            // Catalogos
            services.AddScoped<IGetCatalogosUseCase, GetCatalogosUseCase>();
            services.AddScoped<IGetAllTiposDocumentoClinicoUseCase, GetAllTiposDocumentoClinicoUseCase>();

            // Use Cases - Tipos de Cita
            services.AddScoped<IGetAllTiposCitaUseCase, GetAllTiposCitaUseCase>();
            services.AddScoped<IGetTipoCitaByIdUseCase, GetTipoCitaByIdUseCase>();
            services.AddScoped<ICreateTipoCitaUseCase, CreateTipoCitaUseCase>();
            services.AddScoped<IUpdateTipoCitaUseCase, UpdateTipoCitaUseCase>();
            services.AddScoped<IDeleteTipoCitaUseCase, DeleteTipoCitaUseCase>();

            // Use Cases - Lista de Espera Diagnóstico
            services.AddScoped<IGetAllListaEsperaDiagnosticoUseCase, GetAllListaEsperaDiagnosticoUseCase>();
            services.AddScoped<IGetListaEsperaByIdUseCase, GetListaEsperaByIdUseCase>();
            services.AddScoped<IGetListaEsperaByEstadoUseCase, GetListaEsperaByEstadoUseCase>();
            services.AddScoped<ICreateListaEsperaDiagnosticoUseCase, CreateListaEsperaDiagnosticoUseCase>();
            services.AddScoped<IAsignarFisioterapeutaListaEsperaUseCase, AsignarFisioterapeutaListaEsperaUseCase>();
            services.AddScoped<IDeleteListaEsperaDiagnosticoUseCase, DeleteListaEsperaDiagnosticoUseCase>();

            // Use Cases - Pagos
            services.AddScoped<IRegistrarPagoUseCase, RegistrarPagoUseCase>();

            // Use Cases - Diagnóstico
            services.AddScoped<ICreateDiagnosticoUseCase, CreateDiagnosticoUseCase>();
            services.AddScoped<IConfirmarDiagnosticoUseCase, ConfirmarDiagnosticoUseCase>();
            services.AddScoped<IGetDiagnosticosByPacienteUseCase, GetDiagnosticosByPacienteUseCase>();
            services.AddScoped<IGetUltimoDiagnosticoUseCase, GetUltimoDiagnosticoUseCase>();

            // Servicios de validación
            services.AddScoped<IValidacionAgendaService, ValidacionAgendaService>();
            
            // Servicio de Auditoría
            services.AddScoped<IAuditoriaService, AuditoriaService>();

            return services;
        }
    }
}
