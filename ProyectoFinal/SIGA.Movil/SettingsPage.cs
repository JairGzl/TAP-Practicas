namespace SIGA.Movil;

internal sealed class SettingsPage : ForegroundPage
{
    private readonly EstadoApp state;
    private readonly Entry host, port;
    private readonly Switch tls;
    private readonly Label status = Ui.Text();
    private CancellationTokenSource? request;

    public SettingsPage(EstadoApp state)
    {
        this.state = state;
        Title = "Configuración";
        host = new Entry { Text = state.Host, Placeholder = "10.0.2.2", Keyboard = Keyboard.Url };
        port = new Entry { Text = state.Port, Placeholder = "5001", Keyboard = Keyboard.Numeric };
        tls = new Switch { IsToggled = state.Https };
        SemanticProperties.SetDescription(host, "IP o nombre del servidor");
        SemanticProperties.SetDescription(port, "Puerto del servidor");
        SemanticProperties.SetDescription(tls, "Usar HTTPS");
        Ui.Body(this, Ui.Heading("Servidor SIGA"),
            Ui.Card(Ui.Section("IP o nombre del servidor"), host, Ui.Section("Puerto"), port,
                Ui.Section("Usar HTTPS"), tls),
            Ui.Text("10.0.2.2 apunta al equipo anfitrión en el emulador Android estándar. En un teléfono, usa la IP del servidor en la red. HTTP solo para laboratorio; para otros entornos, usa HTTPS con un certificado válido."),
            Ui.Action("Guardar dirección", SaveAsync), Ui.Action("Probar conexión", ProbeAsync), status);
    }

    private bool TryRead(out Uri address)
    {
        if (Reglas.TryAddress(host.Text, port.Text, tls.IsToggled, out address)) return true;
        status.Text = "Indica una IP o un nombre sin ruta y un puerto entre 1 y 65535.";
        return false;
    }

    private Task SaveAsync()
    {
        if (request is null && TryRead(out var address))
        {
            state.SetAddress(host.Text!, port.Text!, tls.IsToggled);
            status.Text = $"Guardado: {address}";
        }
        return Task.CompletedTask;
    }

    private async Task ProbeAsync()
    {
        if (request is not null || !TryRead(out var address)) return;
        using var operation = new CancellationTokenSource();
        request = operation;
        status.Text = $"Comprobando {address}…";
        try
        {
            await state.Api.CheckHealthAsync(address, operation.Token);
            if (!operation.IsCancellationRequested) Report("Disponible · servicio SIGA");
        }
        catch (Exception ex) when (ServicioSiga.IsCommunicationError(ex))
        { if (!operation.IsCancellationRequested) Report(ServicioSiga.Describe(ex)); }
        finally { request = null; }

        void Report(string result)
        {
            status.Text = $"{address}\n{result}";
            if (address == state.Address) state.ServerStatus = result;
        }
    }

    protected override void StopWork() => request?.Cancel();
}
