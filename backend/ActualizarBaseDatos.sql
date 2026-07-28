-- Script para agregar las nuevas funcionalidades a la base de datos
-- Ejecutar en SQL Server Management Studio o Azure Data Studio

USE FisioTrackWebDB;
GO

-- =====================================================
-- 1. AGREGAR COLUMNAS A LA TABLA SESIONES
-- =====================================================

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'Estado')
BEGIN
    ALTER TABLE Sesiones ADD Estado INT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'FechaHoraReal')
BEGIN
    ALTER TABLE Sesiones ADD FechaHoraReal DATETIME2;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'FechaHoraAtencion')
BEGIN
    ALTER TABLE Sesiones ADD FechaHoraAtencion DATETIME2;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'CodigoDiagnostico')
BEGIN
    ALTER TABLE Sesiones ADD CodigoDiagnostico NVARCHAR(MAX);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'CodigoProcedimiento')
BEGIN
    ALTER TABLE Sesiones ADD CodigoProcedimiento NVARCHAR(MAX);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'EvolucionPaciente')
BEGIN
    ALTER TABLE Sesiones ADD EvolucionPaciente NVARCHAR(MAX);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Sesiones') AND name = 'MotivoNoAsistencia')
BEGIN
    ALTER TABLE Sesiones ADD MotivoNoAsistencia NVARCHAR(MAX);
END
GO

-- =====================================================
-- 2. AGREGAR COLUMNAS A LA TABLA PLANES DE TRATAMIENTO
-- =====================================================

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'FisioterapeutaResponsableId')
BEGIN
    ALTER TABLE PlanesTratamiento ADD FisioterapeutaResponsableId INT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'EsCasoComplejo')
BEGIN
    ALTER TABLE PlanesTratamiento ADD EsCasoComplejo BIT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'PermiteOtrosProfesionales')
BEGIN
    ALTER TABLE PlanesTratamiento ADD PermiteOtrosProfesionales BIT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'SesionesRealizadas')
BEGIN
    ALTER TABLE PlanesTratamiento ADD SesionesRealizadas INT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'SesionesAntesReevaluacion')
BEGIN
    ALTER TABLE PlanesTratamiento ADD SesionesAntesReevaluacion INT;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'RequiereReevaluacion')
BEGIN
    ALTER TABLE PlanesTratamiento ADD RequiereReevaluacion BIT NOT NULL DEFAULT 0;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'ProximaReevaluacion')
BEGIN
    ALTER TABLE PlanesTratamiento ADD ProximaReevaluacion DATETIME2;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'FechaRealCierre')
BEGIN
    ALTER TABLE PlanesTratamiento ADD FechaRealCierre DATETIME2;
END
GO

-- Renombrar columna si existe el nombre viejo
IF EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'FechaFin')
BEGIN
    IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('PlanesTratamiento') AND name = 'FechaProyeccionFin')
    BEGIN
        EXEC sp_rename 'PlanesTratamiento.FechaFin', 'FechaProyeccionFin', 'COLUMN';
    END
END
GO

-- =====================================================
-- 3. AGREGAR COLUMNAS A LA TABLA PERSONA (Consentimientos)
-- =====================================================

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Persona') AND name = 'ConsentimientoTratamiento')
BEGIN
    ALTER TABLE Persona ADD ConsentimientoTratamiento BIT;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Persona') AND name = 'ConsentimientoRIPS')
BEGIN
    ALTER TABLE Persona ADD ConsentimientoRIPS BIT;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Persona') AND name = 'ConsentimientoInteroperabilidad')
BEGIN
    ALTER TABLE Persona ADD ConsentimientoInteroperabilidad BIT;
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.columns WHERE object_id = OBJECT_ID('Persona') AND name = 'FechaConsentimientos')
BEGIN
    ALTER TABLE Persona ADD FechaConsentimientos DATETIME2;
END
GO

-- =====================================================
-- 4. CREAR TABLA DE DIAGNÓSTICOS
-- =====================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[Diagnosticos]') AND type in (N'U'))
BEGIN
    CREATE TABLE [Diagnosticos] (
        [Id] INT NOT NULL IDENTITY(1,1),
        [PacienteId] INT NOT NULL,
        [PlanTratamientoId] INT,
        [CitaId] INT NOT NULL,
        [Tipo] INT NOT NULL,  -- 0=Presuntivo, 1=Confirmado
        [DescripcionPresuntiva] NVARCHAR(MAX),
        [DescripcionConfirmada] NVARCHAR(MAX),
        [CodigoCIE10] NVARCHAR(MAX),
        [Evidencia] NVARCHAR(MAX),
        [TipoExamen] NVARCHAR(MAX),
        [FechaExamen] DATETIME2,
        [RutaDocumento] NVARCHAR(MAX),
        [EstaActivo] BIT NOT NULL DEFAULT 1,
        [FechaRegistro] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [FechaConfirmacion] DATETIME2,
        [Observaciones] NVARCHAR(MAX),
        [FechaCreacion] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UsuarioCreacion] NVARCHAR(MAX),
        [FechaModificacion] DATETIME2,
        [UsuarioModificacion] NVARCHAR(MAX),
        CONSTRAINT [PK_Diagnosticos] PRIMARY KEY ([Id])
    );
    
    -- Agregar foreign keys
    ALTER TABLE [Diagnosticos] ADD CONSTRAINT [FK_Diagnosticos_Persona_PacienteId] 
        FOREIGN KEY ([PacienteId]) REFERENCES [Persona]([Id]);
        
    ALTER TABLE [Diagnosticos] ADD CONSTRAINT [FK_Diagnosticos_Citas_CitaId] 
        FOREIGN KEY ([CitaId]) REFERENCES [Citas]([Id]);
        
    ALTER TABLE [Diagnosticos] ADD CONSTRAINT [FK_Diagnosticos_PlanesTratamiento_PlanTratamientoId] 
        FOREIGN KEY ([PlanTratamientoId]) REFERENCES [PlanesTratamiento]([Id]);
END
GO

-- =====================================================
-- 5. CREAR TABLA DE LOGS DE AUDITORÍA
-- =====================================================

IF NOT EXISTS (SELECT * FROM sys.objects WHERE object_id = OBJECT_ID(N'[LogsAuditoria]') AND type in (N'U'))
BEGIN
    CREATE TABLE [LogsAuditoria] (
        [Id] INT NOT NULL IDENTITY(1,1),
        [Accion] NVARCHAR(MAX) NOT NULL,
        [Modulo] NVARCHAR(MAX) NOT NULL,
        [RegistroId] INT,
        [UsuarioId] INT NOT NULL,
        [Fecha] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [Detalle] NVARCHAR(MAX),
        [FechaCreacion] DATETIME2 NOT NULL DEFAULT GETUTCDATE(),
        [UsuarioCreacion] NVARCHAR(MAX),
        [FechaModificacion] DATETIME2,
        [UsuarioModificacion] NVARCHAR(MAX),
        CONSTRAINT [PK_LogsAuditoria] PRIMARY KEY ([Id])
    );
END
GO

-- =====================================================
-- 6. AGREGAR ÍNDICES
-- =====================================================

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_PlanesTratamiento_FisioterapeutaResponsableId' AND object_id = OBJECT_ID('PlanesTratamiento'))
BEGIN
    CREATE INDEX IX_PlanesTratamiento_FisioterapeutaResponsableId ON PlanesTratamiento(FisioterapeutaResponsableId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Diagnosticos_PacienteId' AND object_id = OBJECT_ID('Diagnosticos'))
BEGIN
    CREATE INDEX IX_Diagnosticos_PacienteId ON Diagnosticos(PacienteId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Diagnosticos_CitaId' AND object_id = OBJECT_ID('Diagnosticos'))
BEGIN
    CREATE INDEX IX_Diagnosticos_CitaId ON Diagnosticos(CitaId);
END
GO

IF NOT EXISTS (SELECT 1 FROM sys.indexes WHERE name = 'IX_Diagnosticos_PlanTratamientoId' AND object_id = OBJECT_ID('Diagnosticos'))
BEGIN
    CREATE INDEX IX_Diagnosticos_PlanTratamientoId ON Diagnosticos(PlanTratamientoId);
END
GO

PRINT 'Script de migración completado exitosamente!';
GO
