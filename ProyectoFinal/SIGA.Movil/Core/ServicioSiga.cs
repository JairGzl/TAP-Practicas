using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using System.Text.Json.Serialization;

namespace SIGA.Movil;

internal sealed class ServicioSiga(HttpClient? client = null)
{
    private static readonly HttpClient DefaultClient = new(new HttpClientHandler { AllowAutoRedirect = false })
        { Timeout = TimeSpan.FromSeconds(8) };
    private HttpClient Client => client ?? DefaultClient;

    public async Task CheckHealthAsync(Uri address, CancellationToken token)
    {
        var health = await Client.GetFromJsonAsync(new Uri(address, "api/health"), SigaJson.Default.Health, token);
        if (health?.Servicio != "SIGA") throw new JsonException("Respuesta de salud no reconocida.");
    }

    public async Task<List<Vuelo>> GetFlightsAsync(Uri address, CancellationToken token)
    {
        var rows = await Client.GetFromJsonAsync(new Uri(address, "api/vuelos"), SigaJson.Default.ListVuelo, token);
        if (rows is null || rows.Any(row => row is null || row.Id <= 0 ||
            string.IsNullOrWhiteSpace(row.Numero) || string.IsNullOrWhiteSpace(row.Origen) ||
            string.IsNullOrWhiteSpace(row.Destino) || string.IsNullOrWhiteSpace(row.Aerolinea) ||
            string.IsNullOrWhiteSpace(row.Piloto) || !Reglas.Estados.Contains(row.Estado) ||
            row.Pasajeros is < 1 or > 300 || row.FechaRegistro == default) ||
            rows.Select(row => row.Id).Distinct().Count() != rows.Count)
            throw new JsonException("Lista de vuelos inválida.");
        return rows;
    }

    public async Task PostPositionAsync(Uri address, PosicionVuelo position, CancellationToken token)
    {
        using var response = await Client.PostAsJsonAsync(new Uri(address, "api/posiciones"),
            position, SigaJson.Default.PosicionVuelo, token);
        if (response.StatusCode != HttpStatusCode.Created)
            throw new HttpRequestException("La posición no fue confirmada.", null, response.StatusCode);
    }

    public static bool IsCommunicationError(Exception error) =>
        error is HttpRequestException or OperationCanceledException or JsonException or NotSupportedException;

    public static string Describe(Exception error) => error switch
    {
        HttpRequestException { StatusCode: { } status } => $"El servidor respondió HTTP {(int)status}.",
        HttpRequestException => "Sin conexión con el servidor. Revisa IP, puerto y red.",
        OperationCanceledException => "El servidor no respondió a tiempo.",
        _ => "La respuesta del servidor no cumple el formato SIGA."
    };
}

internal sealed record Health(string Servicio);

[JsonSourceGenerationOptions(JsonSerializerDefaults.Web)]
[JsonSerializable(typeof(Health))]
[JsonSerializable(typeof(List<Vuelo>))]
[JsonSerializable(typeof(PosicionVuelo))]
internal sealed partial class SigaJson : JsonSerializerContext;
