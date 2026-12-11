using System.Data;
using Microsoft.Data.SqlClient;

namespace SIGA.Servidor;

internal static class VuelosEndpoints
{
    private const string Columnas = "Id, Numero, Aerolinea, Piloto, Origen, Destino, Pasajeros, Estado, FechaRegistro";
    private const string Salida = "INSERTED.Id, INSERTED.Numero, INSERTED.Aerolinea, INSERTED.Piloto, " +
        "INSERTED.Origen, INSERTED.Destino, INSERTED.Pasajeros, INSERTED.Estado, INSERTED.FechaRegistro";
    private static readonly string[] Estados = ["Programado", "En vuelo", "Aterrizado", "Cancelado"];

    internal static void MapVuelos(this RouteGroupBuilder api)
    {
        var vuelos = api.MapGroup("/vuelos");
        vuelos.MapGet("", Listar);
        vuelos.MapGet("/{id:int}", Consultar).WithName("ConsultarVuelo");
        vuelos.MapPost("", (VueloSolicitud solicitud, SqlSiga db, CancellationToken token) =>
            Guardar(null, solicitud, db, token));
        vuelos.MapPut("/{id:int}", (int id, VueloSolicitud solicitud, SqlSiga db, CancellationToken token) =>
            Guardar(id, solicitud, db, token));
        vuelos.MapDelete("/{id:int}", Eliminar);
    }

    private static async Task<IResult> Listar(SqlSiga db, CancellationToken token)
    {
        await using var connection = await db.OpenAsync(token);
        await using var command = new SqlCommand($"SELECT {Columnas} FROM dbo.Vuelos ORDER BY Id", connection);
        await using var reader = await command.ExecuteReaderAsync(token);
        var vuelos = new List<Vuelo>();
        while (await reader.ReadAsync(token))
            vuelos.Add(LeerVuelo(reader));
        return Results.Ok(vuelos);
    }

    private static async Task<IResult> Consultar(int id, SqlSiga db, CancellationToken token)
    {
        await using var connection = await db.OpenAsync(token);
        await using var command = new SqlCommand($"SELECT {Columnas} FROM dbo.Vuelos WHERE Id = @Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        await using var reader = await command.ExecuteReaderAsync(token);
        return await reader.ReadAsync(token) ? Results.Ok(LeerVuelo(reader)) : NoExiste();
    }

    private static async Task<IResult> Guardar(int? id, VueloSolicitud solicitud, SqlSiga db, CancellationToken token)
    {
        var errores = new Dictionary<string, string[]>();
        var numero = Validacion.Numero(solicitud.Numero);
        if (numero is null)
            errores["numero"] = ["Usa de 1 a 20 caracteres (A–Z, 0–9 o guion), empezando por una letra o un dígito."];
        var aerolinea = Texto("aerolinea", solicitud.Aerolinea, errores);
        var piloto = Texto("piloto", solicitud.Piloto, errores);
        var origen = Texto("origen", solicitud.Origen, errores);
        var destino = Texto("destino", solicitud.Destino, errores);
        if (!errores.ContainsKey("origen") && !errores.ContainsKey("destino") &&
            string.Equals(origen, destino, StringComparison.OrdinalIgnoreCase))
            errores["destino"] = ["El origen y el destino deben ser diferentes."];
        if (solicitud.Pasajeros is null or < 1 or > 300)
            errores["pasajeros"] = ["Indica de 1 a 300 pasajeros."];
        var estado = solicitud.Estado?.Trim();
        if (!Estados.Contains(estado, StringComparer.Ordinal))
            errores["estado"] = ["Selecciona Programado, En vuelo, Aterrizado o Cancelado."];
        if (errores.Count != 0)
            return Results.ValidationProblem(errores);

        await using var connection = await db.OpenAsync(token);
        await using var command = connection.CreateCommand();
        command.CommandText = id is null
            ? $"""
                INSERT dbo.Vuelos (Numero, Aerolinea, Piloto, Origen, Destino, Pasajeros, Estado)
                OUTPUT {Salida}
                VALUES (@Numero, @Aerolinea, @Piloto, @Origen, @Destino, @Pasajeros, @Estado);
                """
            : $"""
                UPDATE dbo.Vuelos SET Numero = @Numero, Aerolinea = @Aerolinea, Piloto = @Piloto,
                    Origen = @Origen, Destino = @Destino, Pasajeros = @Pasajeros, Estado = @Estado
                OUTPUT {Salida}
                WHERE Id = @Id;
                """;
        if (id is int key)
            command.Parameters.Add("@Id", SqlDbType.Int).Value = key;
        command.Parameters.Add("@Numero", SqlDbType.NVarChar, 20).Value = numero!;
        command.Parameters.Add("@Aerolinea", SqlDbType.NVarChar, 100).Value = aerolinea;
        command.Parameters.Add("@Piloto", SqlDbType.NVarChar, 100).Value = piloto;
        command.Parameters.Add("@Origen", SqlDbType.NVarChar, 100).Value = origen;
        command.Parameters.Add("@Destino", SqlDbType.NVarChar, 100).Value = destino;
        command.Parameters.Add("@Pasajeros", SqlDbType.Int).Value = solicitud.Pasajeros!.Value;
        command.Parameters.Add("@Estado", SqlDbType.NVarChar, 30).Value = estado!;
        try
        {
            await using var reader = await command.ExecuteReaderAsync(token);
            if (!await reader.ReadAsync(token))
                return NoExiste();
            var vuelo = LeerVuelo(reader);
            return id is null
                ? Results.CreatedAtRoute("ConsultarVuelo", new { id = vuelo.Id }, vuelo)
                : Results.Ok(vuelo);
        }
        catch (SqlException ex) when (ex.Number is 2601 or 2627)
        {
            return Results.Problem(statusCode: 409, title: "Ya existe un vuelo con ese número.");
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Results.Problem(statusCode: 400, title: "Los datos del vuelo incumplen las reglas de registro.");
        }
    }

    private static async Task<IResult> Eliminar(int id, SqlSiga db, CancellationToken token)
    {
        await using var connection = await db.OpenAsync(token);
        await using var command = new SqlCommand("DELETE FROM dbo.Vuelos WHERE Id = @Id", connection);
        command.Parameters.Add("@Id", SqlDbType.Int).Value = id;
        try
        {
            return await command.ExecuteNonQueryAsync(token) == 0 ? NoExiste() : Results.NoContent();
        }
        catch (SqlException ex) when (ex.Number == 547)
        {
            return Results.Problem(statusCode: 409, title: "No se puede eliminar un vuelo con historial de posiciones.");
        }
    }

    internal static IResult NoExiste() => Results.Problem(statusCode: 404, title: "El vuelo no existe.");

    private static Vuelo LeerVuelo(SqlDataReader reader) => new(reader.GetInt32(0), reader.GetString(1),
        reader.GetString(2), reader.GetString(3), reader.GetString(4), reader.GetString(5), reader.GetInt32(6),
        reader.GetString(7), reader.GetDateTimeOffset(8));

    private static string Texto(string campo, string? valor, Dictionary<string, string[]> errores)
    {
        var texto = valor?.Trim() ?? "";
        if (texto.Length is < 1 or > 100 || texto.Any(char.IsControl))
            errores[campo] = ["Usa de 1 a 100 caracteres sin caracteres de control."];
        return texto;
    }
}
