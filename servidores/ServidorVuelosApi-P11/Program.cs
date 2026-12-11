using System.Collections.Concurrent;
using Siga.Servidor;

var app = WebApplication.CreateBuilder(args).Build();
var posiciones = new ConcurrentDictionary<string, Posicion>(StringComparer.Ordinal);

app.UseStaticFiles();
app.MapGet("/", () => Results.Redirect("/torre.html"));
app.MapVuelos();
app.MapGet("/api/posiciones", (HttpContext context) =>
{
    context.Response.Headers.CacheControl = "no-store";
    return posiciones.Values.OrderBy(p => p.Numero, StringComparer.Ordinal).ToArray();
});
app.MapPost("/api/posiciones", (PosicionSolicitud solicitud) =>
{
    var numero = solicitud.Numero?.Trim();
    var errores = new Dictionary<string, string[]>();
    if (string.IsNullOrEmpty(numero) || numero.Length > 20 || numero.Any(char.IsControl))
        errores["numero"] = ["Indica un número de vuelo de 1 a 20 caracteres sin caracteres de control."];
    if (!CoordenadaValida(solicitud.Latitud, 90))
        errores["latitud"] = ["La latitud debe estar entre -90 y 90."];
    if (!CoordenadaValida(solicitud.Longitud, 180))
        errores["longitud"] = ["La longitud debe estar entre -180 y 180."];
    if (solicitud.Fecha is null || solicitud.Fecha == default(DateTimeOffset))
        errores["fecha"] = ["Indica una fecha válida en formato ISO 8601."];
    if (errores.Count > 0)
        return Results.ValidationProblem(errores);

    var clave = numero!.ToUpperInvariant();
    var posicion = new Posicion(clave, solicitud.Latitud!.Value, solicitud.Longitud!.Value, DateTimeOffset.UtcNow);
    // Una solicitud retrasada no puede sobrescribir una recepción más reciente.
    var actual = posiciones.AddOrUpdate(clave, posicion, (_, anterior) =>
        anterior.Fecha > posicion.Fecha ? anterior : posicion);
    return Results.Ok(actual);
});
app.Run();

static bool CoordenadaValida(double? valor, double limite) =>
    valor is double v && double.IsFinite(v) && v >= -limite && v <= limite;

internal sealed record PosicionSolicitud(string? Numero, double? Latitud, double? Longitud, DateTimeOffset? Fecha);
internal sealed record Posicion(string Numero, double Latitud, double Longitud, DateTimeOffset Fecha);
