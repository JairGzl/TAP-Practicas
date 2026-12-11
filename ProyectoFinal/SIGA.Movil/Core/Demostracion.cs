namespace SIGA.Movil;

internal static class Demostracion
{
    public static bool TryGetFlights(IEnumerable<Vuelo> rows, out (Vuelo First, Vuelo Second) flights)
    {
        var list = rows.ToList();
        var first = list.Find(row => row.Numero == "SIGA101");
        var second = list.Find(row => row.Numero == "SIGA202");
        flights = (first!, second!);
        return first is not null && second is not null;
    }

    public static IReadOnlyList<PosicionVuelo> Create((Vuelo First, Vuelo Second) flights, DateTimeOffset now, long step)
    {
        double phase = (step % 80) / 40.0;
        double fraction = phase <= 1 ? phase : 2 - phase;
        return new[]
        {
            new PosicionVuelo(flights.First.Id, flights.First.Numero, 19.44 + 1.26 * fraction,
                -99.07 - 4.24 * fraction, now.ToUniversalTime(), true),
            new PosicionVuelo(flights.Second.Id, flights.Second.Numero, 25.78 - 5.38 * fraction,
                -100.10 + 3.88 * fraction, now.ToUniversalTime(), true)
        };
    }
}
