-- Base de laboratorio para P10/P11. No adopta bases existentes sin el marcador.
USE master;
SET NOCOUNT ON;
SET XACT_ABORT ON;

DECLARE @Nueva bit = 0;
IF DB_ID(N'ControlVuelos') IS NULL
BEGIN
    EXEC(N'CREATE DATABASE [ControlVuelos]');
    SET @Nueva = 1;
END;

EXEC [ControlVuelos].sys.sp_executesql N'
    BEGIN TRANSACTION;

    IF @Nueva = 1
    BEGIN
        EXEC sys.sp_addextendedproperty
            @name = N''TAP_Practicas_ControlVuelos'', @value = N''lab-v1'';

        CREATE TABLE dbo.Vuelos
        (
            Id int IDENTITY(1,1) NOT NULL CONSTRAINT PK_Vuelos PRIMARY KEY,
            Numero nvarchar(20) NOT NULL CONSTRAINT UQ_Vuelos_Numero UNIQUE,
            Origen nvarchar(100) NOT NULL,
            Destino nvarchar(100) NOT NULL,
            Estado nvarchar(30) NOT NULL
        );
    END
    ELSE IF NOT EXISTS
    (
        SELECT 1 FROM sys.extended_properties
        WHERE class = 0 AND name = N''TAP_Practicas_ControlVuelos''
          AND CONVERT(nvarchar(32), value) = N''lab-v1''
    )
        THROW 50001, N''ControlVuelos no tiene el marcador de laboratorio esperado. No se modificó.'', 1;

    INSERT INTO dbo.Vuelos (Numero, Origen, Destino, Estado)
    SELECT s.Numero, s.Origen, s.Destino, s.Estado
    FROM (VALUES
        (N''LAB101'', N''Ciudad de México'', N''Guadalajara'', N''Programado''),
        (N''LAB202'', N''Monterrey'', N''Cancún'', N''En vuelo''),
        (N''LAB303'', N''Mérida'', N''Puebla'', N''Aterrizado'')
    ) AS s(Numero, Origen, Destino, Estado)
    WHERE NOT EXISTS (SELECT 1 FROM dbo.Vuelos AS v WITH (UPDLOCK, HOLDLOCK) WHERE v.Numero = s.Numero);

    COMMIT TRANSACTION;
', N'@Nueva bit', @Nueva;
