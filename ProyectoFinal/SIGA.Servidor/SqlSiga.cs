using Microsoft.Data.SqlClient;

namespace SIGA.Servidor;

internal sealed class SqlSiga(string? connectionString)
{
    public async Task<SqlConnection> OpenAsync(CancellationToken token)
    {
        SqlConnection? connection = null;
        try
        {
            connection = new SqlConnection(connectionString);
            await connection.OpenAsync(token);
            return connection;
        }
        catch (Exception ex) when (ex is SqlException or ArgumentException or InvalidOperationException)
        {
            if (connection is not null)
                await connection.DisposeAsync();
            throw new ConexionSqlException(ex);
        }
        catch
        {
            if (connection is not null)
                await connection.DisposeAsync();
            throw;
        }
    }

    // Como en P10/P11, no devolver la cadena de conexión ni detalles del proveedor.
    public static async ValueTask<object?> HandleUnavailableAsync(EndpointFilterInvocationContext context,
        EndpointFilterDelegate next)
    {
        try
        {
            return await next(context);
        }
        catch (Exception ex) when (ex is SqlException or ConexionSqlException)
        {
            var cause = ex is ConexionSqlException ? ex.InnerException! : ex;
            var logger = context.HttpContext.RequestServices.GetRequiredService<ILogger<SqlSiga>>();
            logger.LogError("Error de base de datos: {Tipo} (código SQL: {Codigo}).",
                cause.GetType().Name, (cause as SqlException)?.Number);
            return Results.Problem(statusCode: StatusCodes.Status503ServiceUnavailable,
                title: "No se pudo acceder a la base de datos de SIGA.");
        }
    }

    private sealed class ConexionSqlException(Exception cause) : Exception("No se pudo abrir SQL.", cause);
}
