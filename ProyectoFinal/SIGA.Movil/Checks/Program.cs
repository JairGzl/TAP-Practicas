using SIGA.Movil;

var valid = new Vuelo(0, " siga-1 ", " Aero ", " Piloto ", " SLW ", " MTY ", 1, "Programado", default);
void Check(bool pass, string name)
{
    if (!pass) throw new Exception(name);
    Console.WriteLine($"PASS: {name}");
}

Check(Reglas.TryNormalize(valid, out var normal, out _) && normal.Numero == "SIGA-1" && normal.Origen == "SLW", "normaliza captura válida");
Check(Reglas.TryNormalize(valid with { Pasajeros = 300 }, out _, out _), "acepta 300 pasajeros");
foreach (var (bad, name) in new[] {
    (valid with { Pasajeros = 0 }, "rechaza cero pasajeros"),
    (valid with { Pasajeros = 301 }, "rechaza exceso de pasajeros"),
    (valid with { Destino = "slw" }, "rechaza ruta idéntica"),
    (valid with { Aerolinea = " " }, "requiere aerolínea"),
    (valid with { Piloto = " " }, "requiere piloto"),
    (valid with { Estado = "Demorado" }, "valida estado"),
    (valid with { Numero = "@123" }, "valida número") })
    Check(!Reglas.TryNormalize(bad, out _, out _), name);
Check(Reglas.SearchTerm("!%_") == "%!!!%!_%", "escapa comodines SQLite");
Check(Reglas.TryAddress("10.0.2.2", "5001", false, out var address) && address.AbsoluteUri == "http://10.0.2.2:5001/", "dirección Android de laboratorio");
Check(Reglas.TryAddress("::1", "443", true, out var secure) && secure.AbsoluteUri == "https://[::1]/", "IPv6 y HTTPS");
Check(!Reglas.TryAddress("user@localhost/path", "5001", false, out _), "rechaza dirección con credenciales o ruta");
Check(!Reglas.TryAddress("localhost", "65536", false, out _), "rechaza puerto fuera de rango");

using var handler = new ContractHandler();
using var client = new HttpClient(handler);
var api = new ServicioSiga(client);
await api.CheckHealthAsync(address, default);
var rows = await api.GetFlightsAsync(address, default);
Check(rows.Count == 2 && rows[0].Id == 17 && rows[1].Numero == "SIGA202", "contrato de vuelos remotos");
var now = DateTimeOffset.Parse("2026-01-01T00:00:00Z");
Check(Demostracion.TryGetFlights(rows, out var demo), "encuentra vuelos demo remotos");
Check(!Demostracion.TryGetFlights(rows.Take(1), out _), "exige ambas semillas demo");
var positions = Demostracion.Create(demo, now, 0);
var moved = Demostracion.Create(demo, now.AddSeconds(5), 1);
Check(positions.Count == 2 && positions.All(p => p.EsSimulada && p.FechaHora == now) &&
    positions.Select(p => p.VueloId).SequenceEqual(new[] { 17, 39 }), "dos muestras simuladas con IDs remotos");
Check(positions.Zip(moved).All(pair => pair.First.Latitud != pair.Second.Latitud), "cada ruta avanza");
await Task.WhenAll(positions.Select(p => api.PostPositionAsync(address, p, default)));
Check(handler.Posts == 2, "POST JSON para ambas muestras");
handler.AcceptPosts = false;
try { await api.PostPositionAsync(address, positions[0], default); Check(false, "solo 201 confirma posición"); }
catch (HttpRequestException e) { Check(e.StatusCode == System.Net.HttpStatusCode.OK, "solo 201 confirma posición"); }
handler.Healthy = false;
try { await api.CheckHealthAsync(address, default); Check(false, "rechaza identidad de servicio distinta"); }
catch (System.Text.Json.JsonException) { Check(true, "rechaza identidad de servicio distinta"); }

sealed class ContractHandler : HttpMessageHandler
{
    private int posts;
    public int Posts => posts;
    public bool AcceptPosts { get; set; } = true;
    public bool Healthy { get; set; } = true;

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        string path = request.RequestUri!.AbsolutePath;
        if (request.Method == HttpMethod.Get && path == "/api/health")
            return new() { Content = new StringContent(Healthy ? "{\"servicio\":\"SIGA\"}" : "{\"servicio\":\"Otro\"}") };
        if (request.Method == HttpMethod.Get && path == "/api/vuelos")
            return new() { Content = new StringContent("""
            [{"id":17,"numero":"SIGA101","aerolinea":"Demo","piloto":"Uno","origen":"SLW","destino":"MTY","pasajeros":20,"estado":"Programado","fechaRegistro":"2026-01-01T00:00:00Z"},
             {"id":39,"numero":"SIGA202","aerolinea":"Demo","piloto":"Dos","origen":"MTY","destino":"MEX","pasajeros":30,"estado":"En vuelo","fechaRegistro":"2026-01-01T00:00:00Z"}]
            """) };
        if (request.Method != HttpMethod.Post || path != "/api/posiciones") throw new Exception("Ruta inesperada");
        if (request.Content!.Headers.ContentType?.MediaType != "application/json") throw new Exception("Content-Type inesperado");
        using var document = System.Text.Json.JsonDocument.Parse(await request.Content.ReadAsStringAsync(token));
        var json = document.RootElement;
        if (json.EnumerateObject().Count() != 6 || !json.GetProperty("esSimulada").GetBoolean() ||
            json.GetProperty("fechaHora").GetDateTimeOffset().Offset != TimeSpan.Zero ||
            json.GetProperty("latitud").GetDouble() is < -90 or > 90 ||
            json.GetProperty("longitud").GetDouble() is < -180 or > 180 ||
            (json.GetProperty("vueloId").GetInt32(), json.GetProperty("numeroVuelo").GetString())
             is not ((17, "SIGA101") or (39, "SIGA202"))) throw new Exception("Payload incorrecto");
        Interlocked.Increment(ref posts);
        return new(AcceptPosts ? System.Net.HttpStatusCode.Created : System.Net.HttpStatusCode.OK);
    }
}
