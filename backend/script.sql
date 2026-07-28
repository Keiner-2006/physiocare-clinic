IF OBJECT_ID(N'[__EFMigrationsHistory]') IS NULL
BEGIN
    CREATE TABLE [__EFMigrationsHistory] (
        [MigrationId] nvarchar(150) NOT NULL,
        [ProductVersion] nvarchar(32) NOT NULL,
        CONSTRAINT [PK___EFMigrationsHistory] PRIMARY KEY ([MigrationId])
    );
END;
GO

BEGIN TRANSACTION;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Alergias] (
        [Id] int NOT NULL IDENTITY,
        [NombreAlergia] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Alergias] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Especialidades] (
        [Id] int NOT NULL IDENTITY,
        [NombreEspecialidad] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Especialidades] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Estado_Civiles] (
        [Id] int NOT NULL IDENTITY,
        [EstadoCivil] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Estado_Civiles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [EstadosCitas] (
        [Id] int NOT NULL IDENTITY,
        [NombreEstado] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EstadosCitas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [EstadosPlanTratamiento] (
        [Id] int NOT NULL IDENTITY,
        [NombreEstadoTratamientos] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_EstadosPlanTratamiento] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Generos] (
        [Id] int NOT NULL IDENTITY,
        [Nombre_Genero] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Generos] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [RecursosTerapia] (
        [Id] int NOT NULL IDENTITY,
        [imageUrl] nvarchar(max) NOT NULL,
        [Nombre] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [CantidadDisponible] int NOT NULL,
        [CantidadTotal] int NOT NULL,
        CONSTRAINT [PK_RecursosTerapia] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Roles] (
        [Id] int NOT NULL IDENTITY,
        [NombreRol] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_Roles] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [TipoDocumentoPersonas] (
        [Id] int NOT NULL IDENTITY,
        [TipoDocumento] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_TipoDocumentoPersonas] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [TiposDeSangre] (
        [Id] int NOT NULL IDENTITY,
        [NombreTipo] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_TiposDeSangre] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [TiposDocumentosClinicos] (
        [Id] int NOT NULL IDENTITY,
        [NombreDocumento] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_TiposDocumentosClinicos] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [TiposTerapia] (
        [Id] int NOT NULL IDENTITY,
        [NombreTerapia] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [Duracion_Estandar] time NOT NULL,
        [Materiales_Fijos] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_TiposTerapia] PRIMARY KEY ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Persona] (
        [Id] int NOT NULL IDENTITY,
        [TipoDocumentoId] int NOT NULL,
        [Numero_Documento] nvarchar(max) NOT NULL,
        [Primer_Nombre] nvarchar(max) NOT NULL,
        [Segundo_Nombre] nvarchar(max) NOT NULL,
        [Primer_Apellido] nvarchar(max) NOT NULL,
        [Segundo_Apellido] nvarchar(max) NOT NULL,
        [Telefono] nvarchar(max) NOT NULL,
        [EstadoCivilId] int NOT NULL,
        [TipoDeSangreId] int NULL,
        [CorreoElectronico] nvarchar(max) NOT NULL,
        [ContactoEmergencia] nvarchar(max) NOT NULL,
        [FechaNacimiento] datetime2 NOT NULL,
        [Direccion] nvarchar(max) NOT NULL,
        [GeneroId] int NOT NULL,
        [Discriminator] nvarchar(21) NOT NULL,
        CONSTRAINT [PK_Persona] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Persona_Estado_Civiles_EstadoCivilId] FOREIGN KEY ([EstadoCivilId]) REFERENCES [Estado_Civiles] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Persona_Generos_GeneroId] FOREIGN KEY ([GeneroId]) REFERENCES [Generos] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Persona_TipoDocumentoPersonas_TipoDocumentoId] FOREIGN KEY ([TipoDocumentoId]) REFERENCES [TipoDocumentoPersonas] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Persona_TiposDeSangre_TipoDeSangreId] FOREIGN KEY ([TipoDeSangreId]) REFERENCES [TiposDeSangre] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [TerapiaEspecialidad] (
        [Id] int NOT NULL IDENTITY,
        [TipoTerapiaId] int NOT NULL,
        [EspecialidadId] int NOT NULL,
        CONSTRAINT [PK_TerapiaEspecialidad] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_TerapiaEspecialidad_Especialidades_EspecialidadId] FOREIGN KEY ([EspecialidadId]) REFERENCES [Especialidades] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_TerapiaEspecialidad_TiposTerapia_TipoTerapiaId] FOREIGN KEY ([TipoTerapiaId]) REFERENCES [TiposTerapia] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Citas] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [TerapeutaId] int NOT NULL,
        [FechaHoraInicio] datetimeoffset NOT NULL,
        [FechaHoraFin] datetimeoffset NOT NULL,
        [MotivoCancelacion] nvarchar(max) NULL,
        [Notas] nvarchar(max) NULL,
        [EstadoCitaId] int NOT NULL,
        CONSTRAINT [PK_Citas] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Citas_EstadosCitas_EstadoCitaId] FOREIGN KEY ([EstadoCitaId]) REFERENCES [EstadosCitas] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Citas_Fisioterapeutas_TerapeutaId] FOREIGN KEY ([TerapeutaId]) REFERENCES [Persona] ([Id]),
        CONSTRAINT [FK_Citas_Persona_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Persona] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [FisioterapeutasEspecialidades] (
        [Id] int NOT NULL IDENTITY,
        [FisioterapeutaId] int NOT NULL,
        [EspecialidadId] int NOT NULL,
        CONSTRAINT [PK_FisioterapeutasEspecialidades] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_FisioterapeutasEspecialidades_Especialidades_EspecialidadId] FOREIGN KEY ([EspecialidadId]) REFERENCES [Especialidades] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_FisioterapeutasEspecialidades_Persona_FisioterapeutaId] FOREIGN KEY ([FisioterapeutaId]) REFERENCES [Persona] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [HistorialesEstaticosPacientes] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [HistoriaBase] nvarchar(max) NULL,
        [DiagnosticoActual] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_HistorialesEstaticosPacientes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HistorialesEstaticosPacientes_Persona_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Persona] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Horarios_Disponibilidad] (
        [Id] int NOT NULL IDENTITY,
        [TerapeutaId] int NOT NULL,
        [FisioterapeutaId] int NULL,
        [DiaSemana] int NOT NULL,
        [HoraInicio] time NOT NULL,
        [HoraFin] time NOT NULL,
        [Disponible] bit NOT NULL,
        CONSTRAINT [PK_Horarios_Disponibilidad] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Horarios_Disponibilidad_Persona_FisioterapeutaId] FOREIGN KEY ([FisioterapeutaId]) REFERENCES [Persona] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [PlanesTratamiento] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [TiposTerapiaId] int NOT NULL,
        [EstadoPlanTratamientoId] int NOT NULL,
        [SesionesProgramadas] int NOT NULL,
        [FrecuenciaSemanal] int NOT NULL,
        [FechaInicio] datetime2 NOT NULL,
        [FechaFin] datetime2 NOT NULL,
        [FechaFinalizacion] datetime2 NULL,
        CONSTRAINT [PK_PlanesTratamiento] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_PlanesTratamiento_EstadosPlanTratamiento_EstadoPlanTratamientoId] FOREIGN KEY ([EstadoPlanTratamientoId]) REFERENCES [EstadosPlanTratamiento] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PlanesTratamiento_Persona_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Persona] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_PlanesTratamiento_TiposTerapia_TiposTerapiaId] FOREIGN KEY ([TiposTerapiaId]) REFERENCES [TiposTerapia] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Usuarios] (
        [Id] int NOT NULL IDENTITY,
        [Email] nvarchar(max) NOT NULL,
        [HashsContraseña] nvarchar(max) NOT NULL,
        [RolId] int NOT NULL,
        [PersonaId] int NOT NULL,
        [Activo] bit NOT NULL,
        CONSTRAINT [PK_Usuarios] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Usuarios_Persona_PersonaId] FOREIGN KEY ([PersonaId]) REFERENCES [Persona] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Usuarios_Roles_RolId] FOREIGN KEY ([RolId]) REFERENCES [Roles] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Citas_Recursos] (
        [Id] int NOT NULL IDENTITY,
        [CitaId] int NOT NULL,
        [RecursoTerapiaId] int NOT NULL,
        [CantidadPlanificada] int NOT NULL,
        [Usado] bit NOT NULL,
        CONSTRAINT [PK_Citas_Recursos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Citas_Recursos_Citas_CitaId] FOREIGN KEY ([CitaId]) REFERENCES [Citas] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Citas_Recursos_RecursosTerapia_RecursoTerapiaId] FOREIGN KEY ([RecursoTerapiaId]) REFERENCES [RecursosTerapia] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [HistorialesAlergias] (
        [Id] int NOT NULL IDENTITY,
        [HistorialEstaticoPacienteId] int NOT NULL,
        [Historial_Estatico_PacienteId] int NULL,
        [AlergiaId] int NOT NULL,
        [Observaciones] nvarchar(max) NOT NULL,
        CONSTRAINT [PK_HistorialesAlergias] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_HistorialesAlergias_Alergias_AlergiaId] FOREIGN KEY ([AlergiaId]) REFERENCES [Alergias] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_HistorialesAlergias_HistorialesEstaticosPacientes_Historial_Estatico_PacienteId] FOREIGN KEY ([Historial_Estatico_PacienteId]) REFERENCES [HistorialesEstaticosPacientes] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Sesiones] (
        [Id] int NOT NULL IDENTITY,
        [CitaId] int NOT NULL,
        [PlanTratamientoId] int NOT NULL,
        [TerapeutaId] int NOT NULL,
        [NotasSesion] nvarchar(max) NULL,
        [ProgresoRealizado] nvarchar(max) NULL,
        [Recomendaciones] nvarchar(max) NULL,
        [Realizada] bit NOT NULL,
        CONSTRAINT [PK_Sesiones] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Sesiones_Citas_CitaId] FOREIGN KEY ([CitaId]) REFERENCES [Citas] ([Id]),
        CONSTRAINT [FK_Sesiones_Persona_TerapeutaId] FOREIGN KEY ([TerapeutaId]) REFERENCES [Persona] ([Id]),
        CONSTRAINT [FK_Sesiones_PlanesTratamiento_PlanTratamientoId] FOREIGN KEY ([PlanTratamientoId]) REFERENCES [PlanesTratamiento] ([Id])
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [DocumentosClinicosPacientes] (
        [Id] int NOT NULL IDENTITY,
        [PacienteId] int NOT NULL,
        [TipoDocumentoClinico] int NOT NULL,
        [TiposDocumentoClinicoId] int NULL,
        [NombreArchivo] nvarchar(max) NOT NULL,
        [RutaDocumento] nvarchar(max) NOT NULL,
        [Descripcion] nvarchar(max) NOT NULL,
        [FechaSubidaDocumento] datetime2 NOT NULL,
        [SubidoPorUsuarioId] int NOT NULL,
        CONSTRAINT [PK_DocumentosClinicosPacientes] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_DocumentosClinicosPacientes_Persona_PacienteId] FOREIGN KEY ([PacienteId]) REFERENCES [Persona] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_DocumentosClinicosPacientes_TiposDocumentosClinicos_TiposDocumentoClinicoId] FOREIGN KEY ([TiposDocumentoClinicoId]) REFERENCES [TiposDocumentosClinicos] ([Id]),
        CONSTRAINT [FK_DocumentosClinicosPacientes_Usuarios_SubidoPorUsuarioId] FOREIGN KEY ([SubidoPorUsuarioId]) REFERENCES [Usuarios] ([Id]) ON DELETE NO ACTION
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE TABLE [Sesiones_Recursos] (
        [Id] int NOT NULL IDENTITY,
        [SesionId] int NOT NULL,
        [RecursoTerapiaId] int NOT NULL,
        [CantidadUtilizada] int NOT NULL,
        CONSTRAINT [PK_Sesiones_Recursos] PRIMARY KEY ([Id]),
        CONSTRAINT [FK_Sesiones_Recursos_RecursosTerapia_RecursoTerapiaId] FOREIGN KEY ([RecursoTerapiaId]) REFERENCES [RecursosTerapia] ([Id]) ON DELETE CASCADE,
        CONSTRAINT [FK_Sesiones_Recursos_Sesiones_SesionId] FOREIGN KEY ([SesionId]) REFERENCES [Sesiones] ([Id]) ON DELETE CASCADE
    );
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Citas_EstadoCitaId] ON [Citas] ([EstadoCitaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Citas_PacienteId] ON [Citas] ([PacienteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Citas_TerapeutaId] ON [Citas] ([TerapeutaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Citas_Recursos_CitaId] ON [Citas_Recursos] ([CitaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Citas_Recursos_RecursoTerapiaId] ON [Citas_Recursos] ([RecursoTerapiaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_DocumentosClinicosPacientes_PacienteId] ON [DocumentosClinicosPacientes] ([PacienteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_DocumentosClinicosPacientes_SubidoPorUsuarioId] ON [DocumentosClinicosPacientes] ([SubidoPorUsuarioId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_DocumentosClinicosPacientes_TiposDocumentoClinicoId] ON [DocumentosClinicosPacientes] ([TiposDocumentoClinicoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_FisioterapeutasEspecialidades_EspecialidadId] ON [FisioterapeutasEspecialidades] ([EspecialidadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_FisioterapeutasEspecialidades_FisioterapeutaId] ON [FisioterapeutasEspecialidades] ([FisioterapeutaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_HistorialesAlergias_AlergiaId] ON [HistorialesAlergias] ([AlergiaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_HistorialesAlergias_Historial_Estatico_PacienteId] ON [HistorialesAlergias] ([Historial_Estatico_PacienteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_HistorialesEstaticosPacientes_PacienteId] ON [HistorialesEstaticosPacientes] ([PacienteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Horarios_Disponibilidad_FisioterapeutaId] ON [Horarios_Disponibilidad] ([FisioterapeutaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Persona_EstadoCivilId] ON [Persona] ([EstadoCivilId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Persona_GeneroId] ON [Persona] ([GeneroId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Persona_TipoDeSangreId] ON [Persona] ([TipoDeSangreId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Persona_TipoDocumentoId] ON [Persona] ([TipoDocumentoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_PlanesTratamiento_EstadoPlanTratamientoId] ON [PlanesTratamiento] ([EstadoPlanTratamientoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_PlanesTratamiento_PacienteId] ON [PlanesTratamiento] ([PacienteId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_PlanesTratamiento_TiposTerapiaId] ON [PlanesTratamiento] ([TiposTerapiaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Sesiones_CitaId] ON [Sesiones] ([CitaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Sesiones_PlanTratamientoId] ON [Sesiones] ([PlanTratamientoId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Sesiones_TerapeutaId] ON [Sesiones] ([TerapeutaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Sesiones_Recursos_RecursoTerapiaId] ON [Sesiones_Recursos] ([RecursoTerapiaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Sesiones_Recursos_SesionId] ON [Sesiones_Recursos] ([SesionId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_TerapiaEspecialidad_EspecialidadId] ON [TerapiaEspecialidad] ([EspecialidadId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_TerapiaEspecialidad_TipoTerapiaId] ON [TerapiaEspecialidad] ([TipoTerapiaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Usuarios_PersonaId] ON [Usuarios] ([PersonaId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    CREATE INDEX [IX_Usuarios_RolId] ON [Usuarios] ([RolId]);
END;
GO

IF NOT EXISTS (
    SELECT * FROM [__EFMigrationsHistory]
    WHERE [MigrationId] = N'20260221153849_AgregarRecursosYCitaFisioterapeuta'
)
BEGIN
    INSERT INTO [__EFMigrationsHistory] ([MigrationId], [ProductVersion])
    VALUES (N'20260221153849_AgregarRecursosYCitaFisioterapeuta', N'8.0.0');
END;
GO

COMMIT;
GO

