using Microsoft.Data.SqlClient;

namespace Siga.Servidor;

internal static class VuelosEndpoints
{
    internal static void MapVuelos(this WebApplication app)
    {
        var connectionString = app.Configuration.GetConnectionString("ControlVuelos");
        var logger = app.Logger;
        app.MapGet("/api/vuelos", async (CancellationToken cancellationToken) =>
        {
            try
            {
                if (string.IsNullOrWhiteSpace(connectionString))
                    throw new InvalidOperationException("Falta ConnectionStrings:ControlVuelos.");

                await using var connection = new SqlConnection(connectionString);
                await connection.OpenAsync(cancellationToken);
                await using var command = new SqlCommand(
                    "SELECT Id, Numero, Origen, Destino, Estado FROM dbo.Vuelos ORDER BY Id", connection);
                await using var reader = await command.ExecuteReaderAsync(cancellationToken);
                var vuelos = new List<Vuelo>();
                while (await reader.ReadAsync(cancellationToken))
                {
                    vuelos.Add(new Vuelo(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                        reader.GetString(3), reader.GetString(4)));
                }

                return Results.Ok(vuelos);
            }
            catch (Exception ex) when (ex is SqlException or InvalidOperationException or ArgumentException)
            {
                // No incluir la cadena de conexión ni detalles internos en la respuesta HTTP.
                logger.LogError("Error al consultar vuelos: {Tipo} (código SQL: {Codigo}).",
                    ex.GetType().Name, (ex as SqlException)?.Number);
                return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                    title: "No se pudo consultar la base de datos de vuelos.");
            }
        });
    }

    private sealed record Vuelo(int Id, string Numero, string Origen, string Destino, string Estado);
}
