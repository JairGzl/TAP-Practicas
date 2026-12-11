using Microsoft.Maui.Storage;
using SQLite;

namespace SIGA.Movil;

// SQLite owns local IDs. They are never passed to ServicioSiga.
internal sealed class BaseDatos
{
    private readonly Lazy<Task<SQLiteAsyncConnection>> database = new(InitializeAsync);

    private static async Task<SQLiteAsyncConnection> InitializeAsync()
    {
        var connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "siga.db3"));
        await connection.CreateTableAsync<VueloLocal>();
        return connection;
    }

    public async Task<int> CountAsync() => await (await database.Value).Table<VueloLocal>().CountAsync();

    public async Task<List<Vuelo>> SearchAsync(string text, string? state)
    {
        string term = Reglas.SearchTerm(text);
        var rows = await (await database.Value).QueryAsync<VueloLocal>(
            "SELECT * FROM Vuelos WHERE (? IS NULL OR Estado = ?) AND " +
            "(Numero LIKE ? ESCAPE '!' OR Origen LIKE ? ESCAPE '!' OR Destino LIKE ? ESCAPE '!' OR " +
            "Aerolinea LIKE ? ESCAPE '!' OR Piloto LIKE ? ESCAPE '!') ORDER BY Id DESC",
            state, state, term, term, term, term, term);
        return rows.ConvertAll(row => row.ToFlight());
    }

    public async Task<bool> ExistsAsync(string number, int exceptId) =>
        await (await database.Value).Table<VueloLocal>().Where(row => row.Numero == number && row.Id != exceptId).CountAsync() > 0;

    public async Task<int> SaveAsync(Vuelo flight)
    {
        var connection = await database.Value;
        var row = new VueloLocal
        {
            Id = flight.Id, Numero = flight.Numero, Aerolinea = flight.Aerolinea, Piloto = flight.Piloto,
            Origen = flight.Origen, Destino = flight.Destino, Pasajeros = flight.Pasajeros, Estado = flight.Estado,
            FechaRegistro = flight.FechaRegistro.UtcDateTime
        };
        return flight.Id == 0 ? await connection.InsertAsync(row) : await connection.UpdateAsync(row);
    }

    public async Task<int> DeleteAsync(int id) => await (await database.Value).DeleteAsync<VueloLocal>(id);
}

[Table("Vuelos")]
internal sealed class VueloLocal
{
    public VueloLocal() { }
    [PrimaryKey, AutoIncrement] public int Id { get; set; }
    [Unique, NotNull, Collation("NOCASE")] public string Numero { get; set; } = "";
    public string Aerolinea { get; set; } = "";
    public string Piloto { get; set; } = "";
    public string Origen { get; set; } = "";
    public string Destino { get; set; } = "";
    public int Pasajeros { get; set; }
    public string Estado { get; set; } = "";
    public DateTime FechaRegistro { get; set; }
    public Vuelo ToFlight() => new(Id, Numero, Aerolinea, Piloto, Origen, Destino, Pasajeros, Estado,
        new DateTimeOffset(DateTime.SpecifyKind(FechaRegistro, DateTimeKind.Utc)));
}
