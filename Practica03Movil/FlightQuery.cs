namespace Practica03Movil;

internal static class FlightQuery
{
    public static string Describe(string? flightNumber) =>
        string.IsNullOrWhiteSpace(flightNumber)
            ? "Escribe el número de vuelo."
            : $"Consultando vuelo: {flightNumber.Trim()}";
}
