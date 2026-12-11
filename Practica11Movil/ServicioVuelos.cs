using System.Net.Http.Json;
using System.Text.Json;

namespace Practica11Movil;

public sealed class ServicioVuelos
{
    private static readonly HttpClient Client = new(new HttpClientHandler { AllowAutoRedirect = false })
    {
        Timeout = TimeSpan.FromSeconds(8)
    };

    public static bool TryGetBaseUri(string? text, out Uri address)
    {
        address = null!;
        if (!Uri.TryCreate(text?.Trim(), UriKind.Absolute, out var candidate) ||
            (candidate.Scheme != Uri.UriSchemeHttp && candidate.Scheme != Uri.UriSchemeHttps) ||
            string.IsNullOrEmpty(candidate.Host) || candidate.UserInfo.Length != 0 ||
            candidate.AbsolutePath != "/" || candidate.Query.Length != 0 || candidate.Fragment.Length != 0)
            return false;
        address = candidate;
        return true;
    }

    public async Task<List<Vuelo>> ConsultarAsync(Uri address, CancellationToken token) =>
        await Client.GetFromJsonAsync<List<Vuelo>>(new Uri(address, "api/vuelos"), token)
        ?? throw new JsonException("Se esperaba una lista de vuelos.");

    public static bool IsCommunicationError(Exception error) =>
        error is HttpRequestException or OperationCanceledException or JsonException or NotSupportedException;

    public async Task EnviarPosicionAsync(Uri address, PosicionVuelo position, CancellationToken token)
    {
        using var response = await Client.PostAsJsonAsync(new Uri(address, "api/posiciones"), position, token);
        response.EnsureSuccessStatusCode();
    }
}
