using SIGA.Servidor;

var builder = WebApplication.CreateBuilder(args);
builder.Services.AddProblemDetails();
builder.Services.AddSingleton(new SqlSiga(builder.Configuration.GetConnectionString("ControlVuelos")));
var app = builder.Build();

app.UseExceptionHandler();
app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/torre.html"));

var api = app.MapGroup("/api");
api.AddEndpointFilter(SqlSiga.HandleUnavailableAsync);
api.MapGet("/health", async (SqlSiga db, CancellationToken token) =>
{
    await using var connection = await db.OpenAsync(token);
    await using var command = connection.CreateCommand();
    command.CommandText = "SELECT TOP (0) Id FROM dbo.Vuelos; SELECT TOP (0) Id FROM dbo.PosicionesVuelo;";
    await command.ExecuteNonQueryAsync(token);
    return Results.Ok(new { servicio = "SIGA", estado = "disponible" });
});
api.MapVuelos();
api.MapPosiciones();
app.Run();
