namespace Practica04Movil;

internal static class FlightRegistration
{
    public static string Describe(string? number, string? origin, string? destination,
        string? status, string? passengerText)
    {
        if (string.IsNullOrWhiteSpace(number) || string.IsNullOrWhiteSpace(origin) ||
            string.IsNullOrWhiteSpace(destination) || string.IsNullOrWhiteSpace(status) ||
            string.IsNullOrWhiteSpace(passengerText))
            return "Completa todos los campos y selecciona un estado.";

        origin = origin.Trim();
        destination = destination.Trim();
        if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
            return "El origen y el destino deben ser diferentes.";

        if (!int.TryParse(passengerText, out int passengers) || passengers is < 1 or > 300)
            return "Escribe un número entero de pasajeros entre 1 y 300.";

        return $"Vuelo: {number.Trim()}\nOrigen: {origin}\nDestino: {destination}\nEstado: {status}\nPasajeros: {passengers}";
    }
}
