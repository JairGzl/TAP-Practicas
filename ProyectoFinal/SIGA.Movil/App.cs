namespace SIGA.Movil;

public sealed class App : Application
{
    protected override Window CreateWindow(IActivationState? activationState)
    {
        Resources = Ui.CreateStyles();
        return new Window(new NavigationPage(new InicioPage(new EstadoApp()))
        {
            BarBackgroundColor = Ui.Navy, BarTextColor = Colors.White
        });
    }
}

internal sealed class EstadoApp
{
    private const string HostKey = "siga-host";
    private const string PortKey = "siga-port";
    private const string HttpsKey = "siga-https";
    public BaseDatos Database { get; } = new();
    public ServicioSiga Api { get; } = new();
    public string Host => Preferences.Default.Get(HostKey, "10.0.2.2");
    public string Port => Preferences.Default.Get(PortKey, "5001");
    public bool Https => Preferences.Default.Get(HttpsKey, false);
    public Uri Address => Reglas.TryAddress(Host, Port, Https, out var address) ? address : new Uri("http://10.0.2.2:5001/");
    public string ServerStatus { get; set; } = "Sin verificar";
    public Vuelo? Selected { get; set; }
    public string GpsStatus { get; set; } = "Inactivo";
    public DateTimeOffset? LastPosition { get; set; }

    public void SetAddress(string host, string port, bool https)
    {
        var previous = Address;
        Preferences.Default.Set(HostKey, host.Trim());
        Preferences.Default.Set(PortKey, port.Trim());
        Preferences.Default.Set(HttpsKey, https);
        if (previous != Address)
        {
            Selected = null;
            LastPosition = null;
            ServerStatus = "Sin verificar";
            GpsStatus = "Inactivo";
        }
    }
}
