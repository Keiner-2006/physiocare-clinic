using System;
using Microsoft.EntityFrameworkCore.Migrations;
using Npgsql.EntityFrameworkCore.PostgreSQL.Metadata;

#nullable disable

namespace FisioTrackWeb.Infrastructure.Migrations
{
    /// <inheritdoc />
    public partial class MigracionPostgres : Migration
    {
        /// <inheritdoc />
        protected override void Up(MigrationBuilder migrationBuilder)
        {
            migrationBuilder.CreateTable(
                name: "Alergias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreAlergia = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Alergias", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Especialidades",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreEspecialidad = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Especialidades", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Estado_Civiles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    EstadoCivil = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Estado_Civiles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosCitas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreEstado = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosCitas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "EstadosPlanTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreEstadoTratamientos = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_EstadosPlanTratamiento", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Generos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre_Genero = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Generos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "LogsAuditoria",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Accion = table.Column<string>(type: "text", nullable: false),
                    Modulo = table.Column<string>(type: "text", nullable: false),
                    RegistroId = table.Column<int>(type: "integer", nullable: true),
                    UsuarioId = table.Column<int>(type: "integer", nullable: false),
                    Fecha = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Detalle = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_LogsAuditoria", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "RecursosTerapia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    imageUrl = table.Column<string>(type: "text", nullable: false),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    CantidadDisponible = table.Column<int>(type: "integer", nullable: false),
                    CantidadTotal = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_RecursosTerapia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Roles",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreRol = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Roles", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Salas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Tipo = table.Column<string>(type: "text", nullable: false),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    Ubicacion = table.Column<string>(type: "text", nullable: true),
                    Capacidad = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Salas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TipoDocumentoPersonas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoDocumento = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TipoDocumentoPersonas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposCitas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Nombre = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: true),
                    DuracionMinutos = table.Column<int>(type: "integer", nullable: false),
                    ColorHex = table.Column<string>(type: "text", nullable: true),
                    RequiereDiagnostico = table.Column<bool>(type: "boolean", nullable: false),
                    EsActivo = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposCitas", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDeSangre",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreTipo = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDeSangre", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposDocumentosClinicos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreDocumento = table.Column<string>(type: "text", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposDocumentosClinicos", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "TiposTerapia",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    NombreTerapia = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    Duracion_Estandar = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Materiales_Fijos = table.Column<string>(type: "text", nullable: false),
                    CostoBase = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TiposTerapia", x => x.Id);
                });

            migrationBuilder.CreateTable(
                name: "Persona",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoDocumentoId = table.Column<int>(type: "integer", nullable: false),
                    Numero_Documento = table.Column<string>(type: "text", nullable: false),
                    Primer_Nombre = table.Column<string>(type: "text", nullable: false),
                    Segundo_Nombre = table.Column<string>(type: "text", nullable: false),
                    Primer_Apellido = table.Column<string>(type: "text", nullable: false),
                    Segundo_Apellido = table.Column<string>(type: "text", nullable: false),
                    Telefono = table.Column<string>(type: "text", nullable: false),
                    EstadoCivilId = table.Column<int>(type: "integer", nullable: false),
                    TipoDeSangreId = table.Column<int>(type: "integer", nullable: true),
                    CorreoElectronico = table.Column<string>(type: "text", nullable: false),
                    ContactoEmergencia = table.Column<string>(type: "text", nullable: false),
                    FechaNacimiento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Direccion = table.Column<string>(type: "text", nullable: false),
                    GeneroId = table.Column<int>(type: "integer", nullable: false),
                    Eps = table.Column<string>(type: "text", nullable: true),
                    TieneSeguro = table.Column<bool>(type: "boolean", nullable: false),
                    NombreSeguro = table.Column<string>(type: "text", nullable: true),
                    Discriminator = table.Column<string>(type: "character varying(21)", maxLength: 21, nullable: false),
                    Diagnosticado = table.Column<bool>(type: "boolean", nullable: true),
                    ConsentimientoTratamiento = table.Column<bool>(type: "boolean", nullable: true),
                    ConsentimientoRIPS = table.Column<bool>(type: "boolean", nullable: true),
                    ConsentimientoInteroperabilidad = table.Column<bool>(type: "boolean", nullable: true),
                    FechaConsentimientos = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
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
                    table.ForeignKey(
                        name: "FK_Persona_TiposDeSangre_TipoDeSangreId",
                        column: x => x.TipoDeSangreId,
                        principalTable: "TiposDeSangre",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "TerapiaEspecialidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TipoTerapiaId = table.Column<int>(type: "integer", nullable: false),
                    EspecialidadId = table.Column<int>(type: "integer", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TerapiaEspecialidad", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TerapiaEspecialidad_Especialidades_EspecialidadId",
                        column: x => x.EspecialidadId,
                        principalTable: "Especialidades",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_TerapiaEspecialidad_TiposTerapia_TipoTerapiaId",
                        column: x => x.TipoTerapiaId,
                        principalTable: "TiposTerapia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "Citas",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    TerapeutaId = table.Column<int>(type: "integer", nullable: false),
                    FechaHoraInicio = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    FechaHoraFin = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                    MotivoCancelacion = table.Column<string>(type: "text", nullable: true),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    EstadoCitaId = table.Column<int>(type: "integer", nullable: false),
                    TipoCitaId = table.Column<int>(type: "integer", nullable: false),
                    FechaHoraDiagnostico = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EstadoDiagnostico = table.Column<string>(type: "text", nullable: true),
                    SalaId = table.Column<int>(type: "integer", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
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
                        name: "FK_Citas_Fisioterapeutas_TerapeutaId",
                        column: x => x.TerapeutaId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Citas_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Citas_Salas_SalaId",
                        column: x => x.SalaId,
                        principalTable: "Salas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                    table.ForeignKey(
                        name: "FK_Citas_TiposCitas_TipoCitaId",
                        column: x => x.TipoCitaId,
                        principalTable: "TiposCitas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "HistorialesEstaticosPacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    HistoriaBase = table.Column<string>(type: "text", nullable: true),
                    DiagnosticoActual = table.Column<string>(type: "text", nullable: false)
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
                });

            migrationBuilder.CreateTable(
                name: "Horarios_Disponibilidad",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TerapeutaId = table.Column<int>(type: "integer", nullable: false),
                    DiaSemana = table.Column<int>(type: "integer", nullable: false),
                    HoraInicio = table.Column<TimeSpan>(type: "interval", nullable: false),
                    HoraFin = table.Column<TimeSpan>(type: "interval", nullable: false),
                    Disponible = table.Column<bool>(type: "boolean", nullable: false)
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
                name: "ListaEsperaDiagnostico",
                columns: table => new
                {
                    Id = table.Column<long>(type: "bigint", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    Prioridad = table.Column<int>(type: "integer", nullable: false),
                    Notas = table.Column<string>(type: "text", nullable: true),
                    Estado = table.Column<string>(type: "text", nullable: false),
                    FisioterapeutaAsignadoId = table.Column<int>(type: "integer", nullable: true),
                    FechaAsignacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_ListaEsperaDiagnostico", x => x.Id);
                    table.ForeignKey(
                        name: "FK_ListaEsperaDiagnostico_Persona_FisioterapeutaAsignadoId",
                        column: x => x.FisioterapeutaAsignadoId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_ListaEsperaDiagnostico_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "PlanesTratamiento",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    TiposTerapiaId = table.Column<int>(type: "integer", nullable: false),
                    EstadoPlanTratamientoId = table.Column<int>(type: "integer", nullable: false),
                    FisioterapeutaResponsableId = table.Column<int>(type: "integer", nullable: false),
                    PermiteOtrosProfesionales = table.Column<bool>(type: "boolean", nullable: false),
                    EsCasoComplejo = table.Column<bool>(type: "boolean", nullable: false),
                    SesionesAntesReevaluacion = table.Column<int>(type: "integer", nullable: true),
                    SesionesProgramadas = table.Column<int>(type: "integer", nullable: false),
                    FrecuenciaSemanal = table.Column<int>(type: "integer", nullable: false),
                    FechaInicio = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaProyeccionFin = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaFinalizacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    FechaRealCierre = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    SesionesRealizadas = table.Column<int>(type: "integer", nullable: false),
                    ProximaReevaluacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RequiereReevaluacion = table.Column<bool>(type: "boolean", nullable: false),
                    ValorTotal = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    SaldoPendiente = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    EstadoPago = table.Column<int>(type: "integer", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_PlanesTratamiento", x => x.Id);
                    table.ForeignKey(
                        name: "FK_PlanesTratamiento_EstadosPlanTratamiento_EstadoPlanTratamie~",
                        column: x => x.EstadoPlanTratamientoId,
                        principalTable: "EstadosPlanTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_PlanesTratamiento_Persona_FisioterapeutaResponsableId",
                        column: x => x.FisioterapeutaResponsableId,
                        principalTable: "Persona",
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    TerapeutaId = table.Column<int>(type: "integer", nullable: false),
                    EspecialidadId = table.Column<int>(type: "integer", nullable: false)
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    Email = table.Column<string>(type: "text", nullable: false),
                    HashsContraseña = table.Column<string>(type: "text", nullable: false),
                    RolId = table.Column<int>(type: "integer", nullable: false),
                    PersonaId = table.Column<int>(type: "integer", nullable: false),
                    Activo = table.Column<bool>(type: "boolean", nullable: false)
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
                name: "Citas_Recursos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    RecursoTerapiaId = table.Column<int>(type: "integer", nullable: false),
                    CantidadPlanificada = table.Column<int>(type: "integer", nullable: false),
                    Usado = table.Column<bool>(type: "boolean", nullable: false)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Citas_Recursos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Citas_Recursos_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                    table.ForeignKey(
                        name: "FK_Citas_Recursos_RecursosTerapia_RecursoTerapiaId",
                        column: x => x.RecursoTerapiaId,
                        principalTable: "RecursosTerapia",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "HistorialesAlergias",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    HistorialEstaticoPacienteId = table.Column<int>(type: "integer", nullable: false),
                    Historial_Estatico_PacienteId = table.Column<int>(type: "integer", nullable: true),
                    AlergiaId = table.Column<int>(type: "integer", nullable: false),
                    Observaciones = table.Column<string>(type: "text", nullable: false)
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
                        name: "FK_HistorialesAlergias_HistorialesEstaticosPacientes_Historial~",
                        column: x => x.Historial_Estatico_PacienteId,
                        principalTable: "HistorialesEstaticosPacientes",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Diagnosticos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    PlanTratamientoId = table.Column<int>(type: "integer", nullable: true),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    Tipo = table.Column<int>(type: "integer", nullable: false),
                    DescripcionPresuntiva = table.Column<string>(type: "text", nullable: true),
                    DescripcionConfirmada = table.Column<string>(type: "text", nullable: true),
                    CodigoCIE10 = table.Column<string>(type: "text", nullable: true),
                    Evidencia = table.Column<string>(type: "text", nullable: true),
                    TipoExamen = table.Column<string>(type: "text", nullable: true),
                    FechaExamen = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    RutaDocumento = table.Column<string>(type: "text", nullable: true),
                    EstaActivo = table.Column<bool>(type: "boolean", nullable: false),
                    FechaRegistro = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaConfirmacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    Observaciones = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_Diagnosticos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_Diagnosticos_Citas_CitaId",
                        column: x => x.CitaId,
                        principalTable: "Citas",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Diagnosticos_Persona_PacienteId",
                        column: x => x.PacienteId,
                        principalTable: "Persona",
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Diagnosticos_PlanesTratamiento_PlanTratamientoId",
                        column: x => x.PlanTratamientoId,
                        principalTable: "PlanesTratamiento",
                        principalColumn: "Id");
                });

            migrationBuilder.CreateTable(
                name: "Sesiones",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    CitaId = table.Column<int>(type: "integer", nullable: false),
                    PlanTratamientoId = table.Column<int>(type: "integer", nullable: false),
                    TerapeutaId = table.Column<int>(type: "integer", nullable: false),
                    SalaId = table.Column<int>(type: "integer", nullable: false),
                    FechaHora = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    FechaHoraReal = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    CodigoProcedimiento = table.Column<string>(type: "text", nullable: true),
                    CodigoDiagnostico = table.Column<string>(type: "text", nullable: true),
                    Estado = table.Column<int>(type: "integer", nullable: false),
                    FechaHoraAtencion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    EvolucionPaciente = table.Column<string>(type: "text", nullable: true),
                    MotivoNoAsistencia = table.Column<string>(type: "text", nullable: true),
                    NotasSesion = table.Column<string>(type: "text", nullable: true),
                    ProgresoRealizado = table.Column<string>(type: "text", nullable: true),
                    Recomendaciones = table.Column<string>(type: "text", nullable: true),
                    Realizada = table.Column<bool>(type: "boolean", nullable: false),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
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
                        principalColumn: "Id");
                    table.ForeignKey(
                        name: "FK_Sesiones_Salas_SalaId",
                        column: x => x.SalaId,
                        principalTable: "Salas",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Restrict);
                });

            migrationBuilder.CreateTable(
                name: "TransaccionesPagos",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PlanTratamientoId = table.Column<int>(type: "integer", nullable: false),
                    Monto = table.Column<decimal>(type: "numeric(18,2)", precision: 18, scale: 2, nullable: false),
                    FechaPago = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    MetodoPago = table.Column<int>(type: "integer", nullable: false),
                    Nota = table.Column<string>(type: "text", nullable: true),
                    FechaCreacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    UsuarioCreacion = table.Column<string>(type: "text", nullable: true),
                    FechaModificacion = table.Column<DateTime>(type: "timestamp with time zone", nullable: true),
                    UsuarioModificacion = table.Column<string>(type: "text", nullable: true)
                },
                constraints: table =>
                {
                    table.PrimaryKey("PK_TransaccionesPagos", x => x.Id);
                    table.ForeignKey(
                        name: "FK_TransaccionesPagos_PlanesTratamiento_PlanTratamientoId",
                        column: x => x.PlanTratamientoId,
                        principalTable: "PlanesTratamiento",
                        principalColumn: "Id",
                        onDelete: ReferentialAction.Cascade);
                });

            migrationBuilder.CreateTable(
                name: "DocumentosClinicosPacientes",
                columns: table => new
                {
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    PacienteId = table.Column<int>(type: "integer", nullable: false),
                    TipoDocumentoClinico = table.Column<int>(type: "integer", nullable: false),
                    NombreArchivo = table.Column<string>(type: "text", nullable: false),
                    RutaDocumento = table.Column<string>(type: "text", nullable: false),
                    Descripcion = table.Column<string>(type: "text", nullable: false),
                    FechaSubidaDocumento = table.Column<DateTime>(type: "timestamp with time zone", nullable: false),
                    SubidoPorUsuarioId = table.Column<int>(type: "integer", nullable: false)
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
                        name: "FK_DocumentosClinicosPacientes_TiposDocumentosClinicos_TipoDoc~",
                        column: x => x.TipoDocumentoClinico,
                        principalTable: "TiposDocumentosClinicos",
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
                    Id = table.Column<int>(type: "integer", nullable: false)
                        .Annotation("Npgsql:ValueGenerationStrategy", NpgsqlValueGenerationStrategy.IdentityByDefaultColumn),
                    SesionId = table.Column<int>(type: "integer", nullable: false),
                    RecursoTerapiaId = table.Column<int>(type: "integer", nullable: false),
                    CantidadUtilizada = table.Column<int>(type: "integer", nullable: false)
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
                name: "IX_Citas_SalaId",
                table: "Citas",
                column: "SalaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_TerapeutaId",
                table: "Citas",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_TipoCitaId",
                table: "Citas",
                column: "TipoCitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_Recursos_CitaId",
                table: "Citas_Recursos",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Citas_Recursos_RecursoTerapiaId",
                table: "Citas_Recursos",
                column: "RecursoTerapiaId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnosticos_CitaId",
                table: "Diagnosticos",
                column: "CitaId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnosticos_PacienteId",
                table: "Diagnosticos",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Diagnosticos_PlanTratamientoId",
                table: "Diagnosticos",
                column: "PlanTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_PacienteId",
                table: "DocumentosClinicosPacientes",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_SubidoPorUsuarioId",
                table: "DocumentosClinicosPacientes",
                column: "SubidoPorUsuarioId");

            migrationBuilder.CreateIndex(
                name: "IX_DocumentosClinicosPacientes_TipoDocumentoClinico",
                table: "DocumentosClinicosPacientes",
                column: "TipoDocumentoClinico");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesAlergias_AlergiaId",
                table: "HistorialesAlergias",
                column: "AlergiaId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesAlergias_Historial_Estatico_PacienteId",
                table: "HistorialesAlergias",
                column: "Historial_Estatico_PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_HistorialesEstaticosPacientes_PacienteId",
                table: "HistorialesEstaticosPacientes",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Horarios_Disponibilidad_TerapeutaId",
                table: "Horarios_Disponibilidad",
                column: "TerapeutaId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaEsperaDiagnostico_FisioterapeutaAsignadoId",
                table: "ListaEsperaDiagnostico",
                column: "FisioterapeutaAsignadoId");

            migrationBuilder.CreateIndex(
                name: "IX_ListaEsperaDiagnostico_PacienteId",
                table: "ListaEsperaDiagnostico",
                column: "PacienteId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_EstadoCivilId",
                table: "Persona",
                column: "EstadoCivilId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_GeneroId",
                table: "Persona",
                column: "GeneroId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_TipoDeSangreId",
                table: "Persona",
                column: "TipoDeSangreId");

            migrationBuilder.CreateIndex(
                name: "IX_Persona_TipoDocumentoId",
                table: "Persona",
                column: "TipoDocumentoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanesTratamiento_EstadoPlanTratamientoId",
                table: "PlanesTratamiento",
                column: "EstadoPlanTratamientoId");

            migrationBuilder.CreateIndex(
                name: "IX_PlanesTratamiento_FisioterapeutaResponsableId",
                table: "PlanesTratamiento",
                column: "FisioterapeutaResponsableId");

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
                name: "IX_Sesiones_SalaId",
                table: "Sesiones",
                column: "SalaId");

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
                name: "IX_TerapiaEspecialidad_EspecialidadId",
                table: "TerapiaEspecialidad",
                column: "EspecialidadId");

            migrationBuilder.CreateIndex(
                name: "IX_TerapiaEspecialidad_TipoTerapiaId",
                table: "TerapiaEspecialidad",
                column: "TipoTerapiaId");

            migrationBuilder.CreateIndex(
                name: "IX_TransaccionesPagos_PlanTratamientoId",
                table: "TransaccionesPagos",
                column: "PlanTratamientoId");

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
                name: "Citas_Recursos");

            migrationBuilder.DropTable(
                name: "Diagnosticos");

            migrationBuilder.DropTable(
                name: "DocumentosClinicosPacientes");

            migrationBuilder.DropTable(
                name: "HistorialesAlergias");

            migrationBuilder.DropTable(
                name: "Horarios_Disponibilidad");

            migrationBuilder.DropTable(
                name: "ListaEsperaDiagnostico");

            migrationBuilder.DropTable(
                name: "LogsAuditoria");

            migrationBuilder.DropTable(
                name: "Sesiones_Recursos");

            migrationBuilder.DropTable(
                name: "TerapeutasEspecialidades");

            migrationBuilder.DropTable(
                name: "TerapiaEspecialidad");

            migrationBuilder.DropTable(
                name: "TransaccionesPagos");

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
                name: "Citas");

            migrationBuilder.DropTable(
                name: "PlanesTratamiento");

            migrationBuilder.DropTable(
                name: "EstadosCitas");

            migrationBuilder.DropTable(
                name: "Salas");

            migrationBuilder.DropTable(
                name: "TiposCitas");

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

            migrationBuilder.DropTable(
                name: "TiposDeSangre");
        }
    }
}
