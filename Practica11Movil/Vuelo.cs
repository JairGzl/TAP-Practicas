using SQLite;

namespace Practica11Movil;

[Table("Vuelos")]
public sealed class Vuelo
{
    [PrimaryKey, AutoIncrement]
    public int Id { get; set; }
    public string Numero { get; set; } = string.Empty;
    public string Origen { get; set; } = string.Empty;
    public string Destino { get; set; } = string.Empty;
    public string Estado { get; set; } = string.Empty;
}
