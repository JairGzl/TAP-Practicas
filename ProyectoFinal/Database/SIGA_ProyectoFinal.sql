-- Ejecutar con sqlcmd -b -f 65001 (o SSMS) en la instancia de laboratorio.
-- No adopta ni modifica una base existente sin el marcador de este proyecto.
USE master;
SET NOCOUNT ON;
SET XACT_ABORT ON;

-- Serializa dos ejecuciones simultáneas de este script en la misma instancia.
DECLARE @LockResult int;
EXEC @LockResult = sys.sp_getapplock @Resource = N'TAP_SIGA_ProyectoFinal_setup',
    @LockMode = 'Exclusive', @LockOwner = 'Session', @LockTimeout = 15000;
IF @LockResult < 0
    THROW 50000, N'No se pudo obtener el bloqueo de inicialización de SIGA.', 1;

BEGIN TRY
    DECLARE @Nueva bit = 0;
    IF DB_ID(N'SIGA_ProyectoFinal') IS NULL
    BEGIN
        EXEC(N'CREATE DATABASE [SIGA_ProyectoFinal]');
        SET @Nueva = 1;
    END;

    EXEC [SIGA_ProyectoFinal].sys.sp_executesql N'
        BEGIN TRANSACTION;

        IF @Nueva = 1
        BEGIN
            EXEC sys.sp_addextendedproperty
                @name = N''TAP_SIGA_ProyectoFinal'', @value = N''lab-v1'';

            CREATE TABLE dbo.Vuelos
            (
                Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SIGA_Vuelos PRIMARY KEY,
                Numero nvarchar(20) COLLATE Latin1_General_100_BIN2 NOT NULL
                    CONSTRAINT UQ_SIGA_Vuelos_Numero UNIQUE,
                Aerolinea nvarchar(100) NOT NULL,
                Piloto nvarchar(100) NOT NULL,
                Origen nvarchar(100) NOT NULL,
                Destino nvarchar(100) NOT NULL,
                Pasajeros int NOT NULL CONSTRAINT CK_SIGA_Vuelos_Pasajeros CHECK (Pasajeros BETWEEN 1 AND 300),
                Estado nvarchar(30) NOT NULL CONSTRAINT CK_SIGA_Vuelos_Estado
                    CHECK (Estado COLLATE Latin1_General_100_BIN2 IN (N''Programado'', N''En vuelo'', N''Aterrizado'', N''Cancelado'')),
                FechaRegistro datetimeoffset(7) NOT NULL CONSTRAINT DF_SIGA_Vuelos_FechaRegistro
                    DEFAULT TODATETIMEOFFSET(SYSUTCDATETIME(), 0),
                CONSTRAINT CK_SIGA_Vuelos_FechaUTC CHECK (DATEPART(TZOFFSET, FechaRegistro) = 0),
                CONSTRAINT CK_SIGA_Vuelos_Textos CHECK
                    (LEN(TRIM(Numero)) > 0 AND Numero = UPPER(Numero) COLLATE Latin1_General_100_BIN2
                     AND LEN(TRIM(Aerolinea)) > 0 AND LEN(TRIM(Piloto)) > 0
                     AND LEN(TRIM(Origen)) > 0 AND LEN(TRIM(Destino)) > 0
                     AND TRIM(Origen) COLLATE Latin1_General_100_CI_AS <> TRIM(Destino) COLLATE Latin1_General_100_CI_AS)
            );

            CREATE TABLE dbo.PosicionesVuelo
            (
                Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_SIGA_Posiciones PRIMARY KEY,
                VueloId int NOT NULL CONSTRAINT FK_SIGA_Posiciones_Vuelos REFERENCES dbo.Vuelos (Id),
                Latitud float NOT NULL CONSTRAINT CK_SIGA_Posiciones_Latitud CHECK (Latitud BETWEEN -90 AND 90),
                Longitud float NOT NULL CONSTRAINT CK_SIGA_Posiciones_Longitud CHECK (Longitud BETWEEN -180 AND 180),
                FechaHora datetimeoffset(7) NOT NULL CONSTRAINT CK_SIGA_Posiciones_FechaUTC
                    CHECK (DATEPART(TZOFFSET, FechaHora) = 0),
                EsSimulada bit NOT NULL
            );

            CREATE INDEX IX_SIGA_Posiciones_Vuelo_Fecha
                ON dbo.PosicionesVuelo (VueloId, FechaHora DESC, Id DESC)
                INCLUDE (Latitud, Longitud, EsSimulada);
        END
        ELSE IF NOT EXISTS
        (
            SELECT 1 FROM sys.extended_properties
            WHERE class = 0 AND name = N''TAP_SIGA_ProyectoFinal''
              AND CONVERT(nvarchar(32), value) = N''lab-v1''
        )
            THROW 50001, N''SIGA_ProyectoFinal no tiene el marcador esperado. No se modificó.'', 1;

        INSERT INTO dbo.Vuelos (Numero, Aerolinea, Piloto, Origen, Destino, Pasajeros, Estado)
        SELECT s.Numero, s.Aerolinea, s.Piloto, s.Origen, s.Destino, s.Pasajeros, s.Estado
        FROM (VALUES
            (N''SIGA101'', N''Aerolínea Demo'', N''Piloto Demo 1'', N''Ciudad de México'', N''Guadalajara'', 120, N''Programado''),
            (N''SIGA202'', N''Aerolínea Demo'', N''Piloto Demo 2'', N''Monterrey'', N''Cancún'', 90, N''En vuelo'')
        ) AS s(Numero, Aerolinea, Piloto, Origen, Destino, Pasajeros, Estado)
        WHERE NOT EXISTS (SELECT 1 FROM dbo.Vuelos AS v WITH (UPDLOCK, HOLDLOCK) WHERE v.Numero = s.Numero);

        COMMIT TRANSACTION;
    ', N'@Nueva bit', @Nueva;
END TRY
BEGIN CATCH
    IF XACT_STATE() <> 0 ROLLBACK TRANSACTION;
    EXEC sys.sp_releaseapplock @Resource = N'TAP_SIGA_ProyectoFinal_setup', @LockOwner = 'Session';
    THROW;
END CATCH;

EXEC sys.sp_releaseapplock @Resource = N'TAP_SIGA_ProyectoFinal_setup', @LockOwner = 'Session';
