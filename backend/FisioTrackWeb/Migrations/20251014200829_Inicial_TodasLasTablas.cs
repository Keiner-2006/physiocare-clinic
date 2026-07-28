using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace FisioTrackWeb.Migrations
{
    /// <inheritdoc />
    public partial class Inicial_TodasLasTablas : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alergias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreAlergia = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alergias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEspecialidad = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estado_Civiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    EstadoCivil = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado_Civiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCitas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEstado = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCitas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosPlanTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreEstadoTratamientos = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPlanTratamiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre_Genero = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecursosTerapia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    CantidadDisponible = table.Column<int>(type: "int", nullable: false),
                    CantidadTotal = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecursosTerapia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreRol = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoDocumentoPersonas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoDocumento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentoPersonas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDeSangre",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTipo = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDeSangre", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDocumentosClinicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreDocumento = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumentosClinicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTerapia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    NombreTerapia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Duracion_Estandar = table.Column<TimeSpan>(type: "time", nullable: false),
                    Materiales_Fijos = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTerapia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Persona",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TipoDocumentoId = table.Column<int>(type: "int", nullable: false),
                    Numero_Documento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Primer_Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Segundo_Nombre = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Primer_Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Segundo_Apellido = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Telefono = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoCivilId = table.Column<int>(type: "int", nullable: false),
                    CorreoElectronico = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ContactoEmergencia = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    Direccion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    GeneroId = table.Column<int>(type: "int", nullable: false),
                    Discriminator = table.Column<string>(type: "nvarchar(13)", maxLength: 13, nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Persona", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Persona_Estado_Civiles_EstadoCivilId",
                        column: x => x.EstadoCivilId,
                        principalTable: "Estado_Civiles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Persona_Generos_GeneroId",
                        column: x => x.GeneroId,
                        principalTable: "Generos",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Persona_TipoDocumentoPersonas_TipoDocumentoId",
                        column: x => x.TipoDocumentoId,
                        principalTable: "TipoDocumentoPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    TerapeutaId = table.Column<int>(type: "int", nullable: false),
                    FechaHoraInicio = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    FechaHoraFin = table.Column<DateTimeOffset>(type: "datetimeoffset", nullable: false),
                    MotivoCancelacion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Notas = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    EstadoCitaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_EstadosCitas_EstadoCitaId",
                        column: x => x.EstadoCitaId,
                        principalTable: "EstadosCitas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Citas_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Citas_Persona_TerapeutaId",
                        column: x => x.TerapeutaId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "HistorialesEstaticosPacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    TipoDeSangreId = table.Column<int>(type: "int", nullable: false),
                    HistoriaBase = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    DiagnosticoActual = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialesEstaticosPacientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialesEstaticosPacientes_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistorialesEstaticosPacientes_TiposDeSangre_TipoDeSangreId",
                        column: x => x.TipoDeSangreId,
                        principalTable: "TiposDeSangre",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Horarios_Disponibilidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapeutaId = table.Column<int>(type: "int", nullable: false),
                    DiaSemana = table.Column<int>(type: "int", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "time", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "time", nullable: false),
                    Disponible = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Horarios_Disponibilidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Horarios_Disponibilidad_Persona_TerapeutaId",
                        column: x => x.TerapeutaId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "PlanesTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    TiposTerapiaId = table.Column<int>(type: "int", nullable: false),
                    EstadoPlanTratamientoId = table.Column<int>(type: "int", nullable: false),
                    SesionesProgramadas = table.Column<int>(type: "int", nullable: false),
                    FrecuenciaSemanal = table.Column<int>(type: "int", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFin = table.Column<DateTime>(type: "datetime2", nullable: false),
                    FechaFinalizacion = table.Column<DateTime>(type: "datetime2", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanesTratamiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanesTratamiento_EstadosPlanTratamiento_EstadoPlanTratamientoId",
                        column: x => x.EstadoPlanTratamientoId,
                        principalTable: "EstadosPlanTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlanesTratamiento_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlanesTratamiento_TiposTerapia_TiposTerapiaId",
                        column: x => x.TiposTerapiaId,
                        principalTable: "TiposTerapia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "TerapeutasEspecialidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    TerapeutaId = table.Column<int>(type: "int", nullable: false),
                    EspecialidadId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapeutasEspecialidades", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapeutasEspecialidades_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TerapeutasEspecialidades_Persona_TerapeutaId",
                        column: x => x.TerapeutaId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Usuarios",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    Email = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    HashsContraseña = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RolId = table.Column<int>(type: "int", nullable: false),
                    PersonaId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Usuarios", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Usuarios_Persona_PersonaId",
                        column: x => x.PersonaId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Usuarios_Roles_RolId",
                        column: x => x.RolId,
                        principalTable: "Roles",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialesAlergias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    HistorialEstaticoPacienteId = table.Column<int>(type: "int", nullable: false),
                    AlergiaId = table.Column<int>(type: "int", nullable: false),
                    Observaciones = table.Column<string>(type: "nvarchar(max)", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_HistorialesAlergias", x => x.Id);
                    table.ForeignKey(
                        name: "FK_HistorialesAlergias_Alergias_AlergiaId",
                        column: x => x.AlergiaId,
                        principalTable: "Alergias",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_HistorialesAlergias_HistorialesEstaticosPacientes_HistorialEstaticoPacienteId",
                        column: x => x.HistorialEstaticoPacienteId,
                        principalTable: "HistorialesEstaticosPacientes",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Sesiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    CitaId = table.Column<int>(type: "int", nullable: false),
                    PlanTratamientoId = table.Column<int>(type: "int", nullable: false),
                    TerapeutaId = table.Column<int>(type: "int", nullable: false),
                    NotasSesion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    ProgresoRealizado = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Recomendaciones = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Realizada = table.Column<bool>(type: "bit", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sesiones", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sesiones_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Sesiones_Persona_TerapeutaId",
                        column: x => x.TerapeutaId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Sesiones_PlanesTratamiento_PlanTratamientoId",
                        column: x => x.PlanTratamientoId,
                        principalTable: "PlanesTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "DocumentosClinicosPacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    PacienteId = table.Column<int>(type: "int", nullable: false),
                    TipoDocumentoPersonaId = table.Column<int>(type: "int", nullable: false),
                    NumeroDocumento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    NombreArchivo = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    RutaDocumento = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    Descripcion = table.Column<string>(type: "nvarchar(max)", nullable: false),
                    FechaSubidaDocumento = table.Column<DateTime>(type: "datetime2", nullable: false),
                    SubidoPorUsuarioId = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_DocumentosClinicosPacientes", x => x.Id);
                    table.ForeignKey(
                        name: "FK_DocumentosClinicosPacientes_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_DocumentosClinicosPacientes_TipoDocumentoPersonas_TipoDocumentoPersonaId",
                        column: x => x.TipoDocumentoPersonaId,
                        principalTable: "TipoDocumentoPersonas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_DocumentosClinicosPacientes_Usuarios_SubidoPorUsuarioId",
                        column: x => x.SubidoPorUsuarioId,
                        principalTable: "Usuarios",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "Sesiones_Recursos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "int", nullable: false)
                        .Annotation("SqlServer:Identity", "1, 1"),
                    SesionId = table.Column<int>(type: "int", nullable: false),
                    RecursoTerapiaId = table.Column<int>(type: "int", nullable: false),
                    CantidadUtilizada = table.Column<int>(type: "int", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Sesiones_Recursos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Sesiones_Recursos_RecursosTerapia_RecursoTerapiaId",
                        column: x => x.RecursoTerapiaId,
                        principalTable: "RecursosTerapia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Sesiones_Recursos_Sesiones_SesionId",
                        column: x => x.SesionId,
                        principalTable: "Sesiones",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateIndex(
                name: "IX_Citas_EstadoCitaId",
                table: "Citas",
                column: "EstadoCitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_PacienteId",
                table: "Citas",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_TerapeutaId",
                table: "Citas",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_PacienteId",
                table: "DocumentosClinicosPacientes",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_SubidoPorUsuarioId",
                table: "DocumentosClinicosPacientes",
                column: "SubidoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_TipoDocumentoPersonaId",
                table: "DocumentosClinicosPacientes",
                column: "TipoDocumentoPersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesAlergias_AlergiaId",
                table: "HistorialesAlergias",
                column: "AlergiaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesAlergias_HistorialEstaticoPacienteId",
                table: "HistorialesAlergias",
                column: "HistorialEstaticoPacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesEstaticosPacientes_PacienteId",
                table: "HistorialesEstaticosPacientes",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesEstaticosPacientes_TipoDeSangreId",
                table: "HistorialesEstaticosPacientes",
                column: "TipoDeSangreId");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_Disponibilidad_TerapeutaId",
                table: "Horarios_Disponibilidad",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_EstadoCivilId",
                table: "Persona",
                column: "EstadoCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_GeneroId",
                table: "Persona",
                column: "GeneroId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_TipoDocumentoId",
                table: "Persona",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanesTratamiento_EstadoPlanTratamientoId",
                table: "PlanesTratamiento",
                column: "EstadoPlanTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanesTratamiento_PacienteId",
                table: "PlanesTratamiento",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanesTratamiento_TiposTerapiaId",
                table: "PlanesTratamiento",
                column: "TiposTerapiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_CitaId",
                table: "Sesiones",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_PlanTratamientoId",
                table: "Sesiones",
                column: "PlanTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_TerapeutaId",
                table: "Sesiones",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_Recursos_RecursoTerapiaId",
                table: "Sesiones_Recursos",
                column: "RecursoTerapiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Sesiones_Recursos_SesionId",
                table: "Sesiones_Recursos",
                column: "SesionId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapeutasEspecialidades_EspecialidadId",
                table: "TerapeutasEspecialidades",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapeutasEspecialidades_TerapeutaId",
                table: "TerapeutasEspecialidades",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_PersonaId",
                table: "Usuarios",
                column: "PersonaId");

            migrationBuilder.CreateIndex(
                name: "IX_Usuarios_RolId",
                table: "Usuarios",
                column: "RolId");
        }

        /// <inheritdoc />
        protected override void Down(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.DropTable(
                name: "DocumentosClinicosPacientes");

            migrationBuilder.DropTable(
                name: "HistorialesAlergias");

            migrationBuilder.DropTable(
                name: "Horarios_Disponibilidad");

            migrationBuilder.DropTable(
                name: "Sesiones_Recursos");

            migrationBuilder.DropTable(
                name: "TerapeutasEspecialidades");

            migrationBuilder.DropTable(
                name: "TiposDocumentosClinicos");

            migrationBuilder.DropTable(
                name: "Usuarios");

            migrationBuilder.DropTable(
                name: "Alergias");

            migrationBuilder.DropTable(
                name: "HistorialesEstaticosPacientes");

            migrationBuilder.DropTable(
                name: "RecursosTerapia");

            migrationBuilder.DropTable(
                name: "Sesiones");

            migrationBuilder.DropTable(
                name: "Especialidades");

            migrationBuilder.DropTable(
                name: "Roles");

            migrationBuilder.DropTable(
                name: "TiposDeSangre");

            migrationBuilder.DropTable(
                name: "Citas");

            migrationBuilder.DropTable(
                name: "PlanesTratamiento");

            migrationBuilder.DropTable(
                name: "EstadosCitas");

            migrationBuilder.DropTable(
                name: "EstadosPlanTratamiento");

            migrationBuilder.DropTable(
                name: "Persona");

            migrationBuilder.DropTable(
                name: "TiposTerapia");

            migrationBuilder.DropTable(
                name: "Estado_Civiles");

            migrationBuilder.DropTable(
                name: "Generos");

            migrationBuilder.DropTable(
                name: "TipoDocumentoPersonas");
        }
    }
}
