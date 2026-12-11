using System.Reflection;

var cases = new (string Name, string Type, object?[] Inputs, string Expected)[]
{
    ("03-01 ejemplo", "FlightQuery", ["MX101"], "Consultando vuelo: MX101"),
    ("03-02 vacío", "FlightQuery", [""], "Escribe el número de vuelo."),
    ("03-03 solo espacios", "FlightQuery", ["   "], "Escribe el número de vuelo."),
    ("03-04 recorte", "FlightQuery", ["  MX101  "], "Consultando vuelo: MX101"),
    ("03-05 nulo", "FlightQuery", [null], "Escribe el número de vuelo."),
    ("04 número obligatorio", "FlightRegistration", [" ", "Saltillo", "Monterrey", "Programado", "1"], "Completa todos los campos y selecciona un estado."),
    ("04 origen obligatorio", "FlightRegistration", ["MX101", " ", "Monterrey", "Programado", "1"], "Completa todos los campos y selecciona un estado."),
    ("04 destino obligatorio", "FlightRegistration", ["MX101", "Saltillo", " ", "Programado", "1"], "Completa todos los campos y selecciona un estado."),
    ("04 estado obligatorio", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", null, "1"], "Completa todos los campos y selecciona un estado."),
    ("04 pasajeros obligatorio", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Programado", " "], "Completa todos los campos y selecciona un estado."),
    ("04 ciudades iguales", "FlightRegistration", ["MX101", " Saltillo ", "sAlTiLLo", "Programado", "1"], "El origen y el destino deben ser diferentes."),
    ("04 pasajeros 0", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Programado", "0"], "Escribe un número entero de pasajeros entre 1 y 300."),
    ("04 pasajeros 1", "FlightRegistration", [" MX101 ", " Saltillo ", "Monterrey", "Programado", "1"], "Vuelo: MX101\nOrigen: Saltillo\nDestino: Monterrey\nEstado: Programado\nPasajeros: 1"),
    ("04 pasajeros 300", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "En vuelo", "300"], "Vuelo: MX101\nOrigen: Saltillo\nDestino: Monterrey\nEstado: En vuelo\nPasajeros: 300"),
    ("04 pasajeros 301", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Programado", "301"], "Escribe un número entero de pasajeros entre 1 y 300."),
    ("04 pasajeros texto", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Programado", "abc"], "Escribe un número entero de pasajeros entre 1 y 300."),
    ("04 pasajeros decimal", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Programado", "1.5"], "Escribe un número entero de pasajeros entre 1 y 300."),
    ("04 estado Aterrizado", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Aterrizado", "12"], "Vuelo: MX101\nOrigen: Saltillo\nDestino: Monterrey\nEstado: Aterrizado\nPasajeros: 12"),
    ("04 estado Cancelado", "FlightRegistration", ["MX101", "Saltillo", "Monterrey", "Cancelado", "12"], "Vuelo: MX101\nOrigen: Saltillo\nDestino: Monterrey\nEstado: Cancelado\nPasajeros: 12")
};

int passed = 0;
int total = 0;
foreach (var test in cases.Where(test => args.Length == 0 || test.Name.StartsWith(args[0], StringComparison.Ordinal)))
{
    total++;
    // Permite ejecutar el arnés antes de que exista cada clase (fase roja).
    string ns = test.Name.StartsWith("03", StringComparison.Ordinal) ? "Practica03Movil" : "Practica04Movil";
    var method = Assembly.GetExecutingAssembly().GetType($"{ns}.{test.Type}")?.GetMethod("Describe");
    if (method is null)
    {
        Console.WriteLine($"FAIL {test.Name}: falta {test.Type}.Describe");
        continue;
    }

    var actual = (string?)method.Invoke(null, test.Inputs);
    if (actual == test.Expected)
    {
        passed++;
        Console.WriteLine($"PASS {test.Name}");
    }
    else
    {
        Console.WriteLine($"FAIL {test.Name}: esperado [{test.Expected}], obtenido [{actual}]");
    }
}

Console.WriteLine($"{passed}/{total} casos correctos");
return total > 0 && passed == total ? 0 : 1;
