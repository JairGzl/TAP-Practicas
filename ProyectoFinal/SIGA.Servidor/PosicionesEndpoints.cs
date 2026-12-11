using System.Data;
using Microsoft.Data.SqlClient;

namespace SIGA.Servidor;

internal static class PosicionesEndpoints
{
    private const string Columnas = "p.Id, v.Id, v.Numero, p.Latitud, p.Longitud, p.FechaHora, p.EsSimulada";

    internal static void MapPosiciones(this RouteGroupBuilder api)
    {
        var posiciones = api.MapGroup("/posiciones");
        posiciones.MapGet("", ListarUltimas);
        posiciones.MapGet("/{numeroVuelo}", Historial).WithName("HistorialPosiciones");
        posiciones.MapPost("", Registrar);
    }

    private static async Task<IResult> ListarUltimas(HttpContext context, SqlSiga db, CancellationToken token)
    {
        context.Response.Headers.CacheControl = "no-store";
        await using var connection = await db.OpenAsync(token);
        await using var command = new SqlCommand($"""
            SELECT {Columnas}
            FROM dbo.Vuelos AS v
            OUTER APPLY (
                SELECT TOP (1) Id, Latitud, Longitud, FechaHora, EsSimulada
                FROM dbo.PosicionesVuelo WHERE VueloId = v.Id
                ORDER BY FechaHora DESC, Id DESC
            ) AS p
            ORDER BY v.Numero;
            """, connection);
        await using var reader = await command.ExecuteReaderAsync(token);
        var posiciones = new List<Posicion>();
        while (await reader.ReadAsync(token))
            posiciones.Add(LeerPosicion(reader));
        return Results.Ok(posiciones);
    }

    private static async Task<IResult> Historial(string numeroVuelo, HttpContext context, SqlSiga db,
        CancellationToken token)
    {
        context.Response.Headers.CacheControl = "no-store";
        var numero = Validacion.Numero(numeroVuelo);
        if (numero is null)
            return Results.ValidationProblem(new Dictionary<string, string[]>
                { ["numeroVuelo"] = ["Indica un número de vuelo válido."] });
        await using var connection = await db.OpenAsync(token);
        await using var command = new SqlCommand($"""
            SELECT {Columnas}
            FROM dbo.Vuelos AS v
            LEFT JOIN dbo.PosicionesVuelo AS p ON p.VueloId = v.Id
            WHERE v.Numero = @Numero
            ORDER BY p.FechaHora DESC, p.Id DESC;
            """, connection);
        command.Parameters.Add("@Numero", SqlDbType.NVarChar, 20).Value = numero;
        await using var reader = await command.ExecuteReaderAsync(token);
        if (!await reader.ReadAsync(token))
            return VuelosEndpoints.NoExiste();
        var posiciones = new List<Posicion>();
        do
        {
            if (!reader.IsDBNull(0))
                posiciones.Add(LeerPosicion(reader));
        } while (await reader.ReadAsync(token));
        return Results.Ok(posiciones);
    }

    private static async Task<IResult> Registrar(PosicionSolicitud solicitud, SqlSiga db, CancellationToken token)
    {
        var errores = new Dictionary<string, string[]>();
        var numero = Validacion.Numero(solicitud.NumeroVuelo);
        var fecha = Validacion.FechaUtc(solicitud.FechaHora);
        if (solicitud.VueloId is null or <= 0)
            errores["vueloId"] = ["Indica el identificador del vuelo."];
        if (numero is null)
            errores["numeroVuelo"] = ["Indica un número de vuelo válido."];
        if (!Validacion.Coordenada(solicitud.Latitud, 90))
            errores["latitud"] = ["La latitud debe estar entre -90 y 90."];
        if (!Validacion.Coordenada(solicitud.Longitud, 180))
            errores["longitud"] = ["La longitud debe estar entre -180 y 180."];
        if (fecha is null)
            errores["fechaHora"] = ["Indica una fecha ISO 8601 UTC (Z o +00:00)."];
        if (solicitud.EsSimulada is null)
            errores["esSimulada"] = ["Indica si la posición es simulada."];
        if (errores.Count != 0)
            return Results.ValidationProblem(errores);

        var vueloId = solicitud.VueloId!.Value;
        await using var connection = await db.OpenAsync(token);
        // Mantener estable la identidad del vuelo hasta insertar la posición, incluso bajo PUT o DELETE concurrente.
        await using var transaction = (SqlTransaction)await connection.BeginTransactionAsync(IsolationLevel.RepeatableRead, token);
        await using var vuelo = new SqlCommand("SELECT Numero FROM dbo.Vuelos WHERE Id = @Id", connection, transaction);
        vuelo.Parameters.Add("@Id", SqlDbType.Int).Value = vueloId;
        if (await vuelo.ExecuteScalarAsync(token) is not string numeroActual)
            return VuelosEndpoints.NoExiste();
        if (!string.Equals(numeroActual, numero, StringComparison.Ordinal))
            return Results.Problem(statusCode: 409, title: "El identificador y el número no corresponden al mismo vuelo.");

        await using var command = new SqlCommand("""
            INSERT dbo.PosicionesVuelo (VueloId, Latitud, Longitud, FechaHora, EsSimulada)
            OUTPUT INSERTED.Id
            VALUES (@VueloId, @Latitud, @Longitud, @FechaHora, @EsSimulada);
            """, connection, transaction);
        command.Parameters.Add("@VueloId", SqlDbType.Int).Value = vueloId;
        command.Parameters.Add("@Latitud", SqlDbType.Float).Value = solicitud.Latitud!.Value;
        command.Parameters.Add("@Longitud", SqlDbType.Float).Value = solicitud.Longitud!.Value;
        command.Parameters.Add("@FechaHora", SqlDbType.DateTimeOffset).Value = fecha!.Value;
        command.Parameters.Add("@EsSimulada", SqlDbType.Bit).Value = solicitud.EsSimulada!.Value;
        var id = (int)(await command.ExecuteScalarAsync(token))!;
        await transaction.CommitAsync(token);
        var posicion = new Posicion(id, vueloId, numeroActual, solicitud.Latitud, solicitud.Longitud, fecha, solicitud.EsSimulada);
        return Results.CreatedAtRoute("HistorialPosiciones", new { numeroVuelo = numeroActual }, posicion);
    }

    private static Posicion LeerPosicion(SqlDataReader reader) => reader.IsDBNull(0)
        ? new(null, reader.GetInt32(1), reader.GetString(2), null, null, null, null)
        : new(reader.GetInt32(0), reader.GetInt32(1), reader.GetString(2), reader.GetDouble(3), reader.GetDouble(4),
            reader.GetDateTimeOffset(5), reader.GetBoolean(6));
}
