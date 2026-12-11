using System.Globalization;

namespace SIGA.Movil;

internal static class Reglas
{
    public static IReadOnlyList<string> Estados { get; } = Array.AsReadOnly(new[]
        { "Programado", "En vuelo", "Aterrizado", "Cancelado" });

    public static bool TryNormalize(Vuelo input, out Vuelo flight, out string error)
    {
        flight = input with
        {
            Numero = input.Numero.Trim().ToUpperInvariant(), Aerolinea = input.Aerolinea.Trim(),
            Piloto = input.Piloto.Trim(), Origen = input.Origen.Trim(), Destino = input.Destino.Trim()
        };
        var number = flight.Numero;
        var required = new[] { flight.Aerolinea, flight.Piloto, flight.Origen, flight.Destino };
        error = number.Length is < 1 or > 20 || !char.IsAsciiLetterOrDigit(number[0]) ||
                number.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-')
            ? "Número: usa de 1 a 20 caracteres (A–Z, 0–9 o guion)."
            : required.Any(string.IsNullOrEmpty)
            ? "Completa aerolínea, piloto, origen y destino."
            : required.Any(value => value.Length > 100) ? "Usa hasta 100 caracteres por campo."
            : string.Equals(flight.Origen, flight.Destino, StringComparison.OrdinalIgnoreCase)
            ? "El origen y el destino deben ser diferentes."
            : flight.Pasajeros is < 1 or > 300 ? "Indica de 1 a 300 pasajeros."
            : !Estados.Contains(flight.Estado) ? "Selecciona un estado." : "";
        return error.Length == 0;
    }

    public static string SearchTerm(string text) =>
        "%" + text.Trim().Replace("!", "!!").Replace("%", "!%").Replace("_", "!_") + "%";

    public static bool TryAddress(string? host, string? port, bool https, out Uri address)
    {
        address = null!;
        string value = host?.Trim() ?? "";
        if (value.StartsWith('[') && value.EndsWith(']')) value = value[1..^1];
        if (Uri.CheckHostName(value) == UriHostNameType.Unknown ||
            !int.TryParse(port?.Trim(), NumberStyles.None, CultureInfo.InvariantCulture, out int number) ||
            number is < 1 or > 65535) return false;
        address = new UriBuilder(https ? "https" : "http", value, number).Uri;
        return true;
    }
}
