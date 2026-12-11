namespace SIGA.Movil;

internal sealed record Vuelo(int Id, string Numero, string Aerolinea, string Piloto,
    string Origen, string Destino, int Pasajeros, string Estado, DateTimeOffset FechaRegistro)
{
    public string Resumen => $"{Numero} · {Origen} → {Destino}";
    public string Detalle => $"{Aerolinea} · {Piloto} · {Pasajeros} pasajeros · {Estado}";
    public override string ToString() => Resumen;
}

internal sealed record PosicionVuelo(int VueloId, string NumeroVuelo, double Latitud,
    double Longitud, DateTimeOffset FechaHora, bool EsSimulada);
