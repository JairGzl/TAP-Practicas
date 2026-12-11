using System.Text.Json;

namespace SIGA.Servidor;

internal sealed record Vuelo(int Id, string Numero, string Aerolinea, string Piloto, string Origen,
    string Destino, int Pasajeros, string Estado, DateTimeOffset FechaRegistro);

internal sealed record VueloSolicitud(string? Numero, string? Aerolinea, string? Piloto, string? Origen,
    string? Destino, int? Pasajeros, string? Estado);

internal sealed record Posicion(int? Id, int VueloId, string NumeroVuelo, double? Latitud,
    double? Longitud, DateTimeOffset? FechaHora, bool? EsSimulada);

internal sealed record PosicionSolicitud(int? VueloId, string? NumeroVuelo, double? Latitud,
    double? Longitud, JsonElement FechaHora, bool? EsSimulada);

internal static class Validacion
{
    internal static string? Numero(string? valor)
    {
        var numero = valor?.Trim();
        return numero is { Length: >= 1 and <= 20 } && char.IsAsciiLetterOrDigit(numero[0])
            && numero.All(c => char.IsAsciiLetterOrDigit(c) || c == '-') ? numero.ToUpperInvariant() : null;
    }

    internal static bool Coordenada(double? valor, double limite) =>
        valor is double v && double.IsFinite(v) && v >= -limite && v <= limite;

    internal static DateTimeOffset? FechaUtc(JsonElement valor)
    {
        if (valor.ValueKind != JsonValueKind.String)
            return null;
        var texto = valor.GetString()!;
        return (texto.EndsWith('Z') || texto.EndsWith("+00:00", StringComparison.Ordinal))
            && valor.TryGetDateTimeOffset(out var fecha) && fecha != default && fecha.Offset == TimeSpan.Zero
            ? fecha : null;
    }
}
