namespace SIGA.Movil;

public sealed partial class InicioPage : ForegroundPage
{
    private readonly EstadoApp state;
    private CancellationTokenSource? healthRequest;
    private bool navigating;

    internal InicioPage(EstadoApp state)
    {
        this.state = state;
        InitializeComponent();
    }

    private async void OnCheckServer(object? sender, EventArgs args) => await CheckServerAsync();
    private async void OnLocal(object? sender, EventArgs args) => await OpenAsync(() => new LocalPage(state));
    private async void OnRemote(object? sender, EventArgs args) => await OpenAsync(() => new RemotePage(state));
    private async void OnTracking(object? sender, EventArgs args) => await OpenAsync(() => new TrackingPage(state));
    private async void OnSettings(object? sender, EventArgs args) => await OpenAsync(() => new SettingsPage(state));

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        Render();
        try { count.Text = $"Vuelos en este dispositivo: {await state.Database.CountAsync()}"; }
        catch (SQLite.SQLiteException) { count.Text = "No se pudo leer el conteo local."; }
        catch (IOException) { count.Text = "El almacenamiento local no está disponible."; }
    }

    private void Render()
    {
        server.Text = $"{state.Address}\n{state.ServerStatus}";
        flight.Text = $"Vuelo remoto seleccionado: {state.Selected?.Numero ?? "ninguno"}";
        gps.Text = $"GPS: {state.GpsStatus}";
        last.Text = $"Último envío confirmado: {Ui.When(state.LastPosition)}";
    }

    private async Task OpenAsync(Func<Page> makePage)
    {
        if (navigating) return;
        navigating = true;
        try { await Navigation.PushAsync(makePage()); }
        finally { navigating = false; }
    }

    private async Task CheckServerAsync()
    {
        if (healthRequest is not null) return;
        using var request = new CancellationTokenSource();
        healthRequest = request;
        server.Text = $"{state.Address}\nComprobando…";
        try
        {
            await state.Api.CheckHealthAsync(state.Address, request.Token);
            if (!request.IsCancellationRequested) state.ServerStatus = "Disponible";
        }
        catch (Exception ex) when (ServicioSiga.IsCommunicationError(ex))
        {
            if (!request.IsCancellationRequested) state.ServerStatus = ServicioSiga.Describe(ex);
        }
        finally { healthRequest = null; Render(); }
    }

    protected override void StopWork() => healthRequest?.Cancel();
}
