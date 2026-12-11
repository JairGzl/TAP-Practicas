using Microsoft.Maui.Storage;
using SQLite;

namespace Practica08Movil;

internal sealed class BaseDatos
{
    private readonly Lazy<Task<SQLiteAsyncConnection>> database = new(InitializeAsync);

    private static async Task<SQLiteAsyncConnection> InitializeAsync()
    {
        var connection = new SQLiteAsyncConnection(Path.Combine(FileSystem.AppDataDirectory, "vuelos.db3"));
        await connection.CreateTableAsync<Vuelo>();
        return connection;
    }

    public async Task<List<Vuelo>> ReadAsync() =>
        await (await database.Value).Table<Vuelo>().OrderBy(v => v.Id).ToListAsync();

    public async Task<int> InsertAsync(Vuelo flight) => await (await database.Value).InsertAsync(flight);
    public async Task<int> UpdateAsync(Vuelo flight) => await (await database.Value).UpdateAsync(flight);
    public async Task<int> EliminarVuelo(int id) => await (await database.Value).DeleteAsync<Vuelo>(id);
}
