using Microsoft.Maui.ApplicationModel;
using Microsoft.Maui.Devices.Sensors;

namespace SIGA.Movil;

internal sealed class TrackingPage : ForegroundPage
{
    private static readonly TimeSpan Interval = TimeSpan.FromSeconds(5);
    private readonly EstadoApp state;
    private readonly Label selected = Ui.Text(), status = Ui.Text(), last = Ui.Text(), coordinates = Ui.Text("Sin muestras en esta pantalla.");
    private readonly Button manual, start, demo, stop, choose;
    private CancellationTokenSource? operation;
    private bool navigating;

    public TrackingPage(EstadoApp state)
    {
        this.state = state;
        Title = "GPS y demostración";
        choose = Ui.Action("Elegir vuelo del servidor", SelectFlightAsync);
        manual = Ui.Action("Enviar ubicación una vez", () => RunAsync(Mode.Manual));
        start = Ui.Action("Iniciar GPS periódico", () => RunAsync(Mode.Periodic));
        demo = Ui.Action("Iniciar demostración", () => RunAsync(Mode.Demo));
        stop = Ui.Action("Detener", () => { StopWork(); return Task.CompletedTask; });
        Ui.Body(this, Ui.Heading("Transmisión de posiciones"),
            Ui.Card(Ui.Section("GPS del dispositivo"), selected, choose,
                Ui.Text("Solo para vuelos registrados en el servidor. Envía la ubicación de este dispositivo mientras esta pantalla esté visible."), manual, start),
            Ui.Card(Ui.Section("Demostración · datos ficticios"),
                Ui.Text("Envía posiciones simuladas para SIGA101 y SIGA202 en el mismo ciclo. No solicita permisos de ubicación."), demo),
            stop, Ui.Card(Ui.Section("Resultado"), status, coordinates, last));
        SetControls();
    }

    protected override void OnAppearing()
    {
        base.OnAppearing();
        selected.Text = $"Vuelo remoto: {state.Selected?.Resumen ?? "ninguno"}";
        status.Text = state.GpsStatus;
        RenderLast();
        SetControls();
    }

    private async Task SelectFlightAsync()
    {
        if (operation is not null || navigating) return;
        navigating = true;
        SetControls();
        try { await Navigation.PushAsync(new RemotePage(state)); }
        finally { navigating = false; SetControls(); }
    }

    protected override void StopWork()
    {
        if (operation is null || operation.IsCancellationRequested) return;
        Report("Transmisión detenida.");
        operation.Cancel();
        SetControls();
    }

    private void SetControls()
    {
        bool idle = operation is null && !navigating;
        manual.IsEnabled = start.IsEnabled = idle && state.Selected is not null;
        demo.IsEnabled = choose.IsEnabled = idle;
        stop.IsEnabled = operation is { IsCancellationRequested: false };
    }

    private void RenderLast() => last.Text = $"Último envío confirmado: {Ui.When(state.LastPosition)}";

    private void Report(string message) => status.Text = state.GpsStatus = message;

    private async Task RunAsync(Mode mode)
    {
        if (operation is not null || navigating) return;
        var selectedFlight = state.Selected;
        if (mode != Mode.Demo && selectedFlight is null) return;
        var address = state.Address;
        using var cts = new CancellationTokenSource();
        operation = cts;
        var token = cts.Token;
        SetControls();
        coordinates.Text = "Sin muestras en esta operación.";
        try
        {
            bool confirmed = await DisplayAlert(mode == Mode.Demo ? "Demostración" : "Compartir ubicación",
                mode == Mode.Demo ? $"Se enviarán posiciones ficticias de SIGA101 y SIGA202 a {address}." :
                $"Se enviará la ubicación del dispositivo a {address} para el vuelo {selectedFlight!.Numero}.", "Continuar", "Cancelar");
            token.ThrowIfCancellationRequested();
            if (!confirmed) { Report("Operación cancelada."); return; }
            Report("Verificando vuelos del servidor…");
            var rows = await state.Api.GetFlightsAsync(address, token);
            token.ThrowIfCancellationRequested();
            state.ServerStatus = "Disponible";
            if (mode == Mode.Demo)
            {
                if (!Demostracion.TryGetFlights(rows, out var flights))
                { Report("La demostración requiere SIGA101 y SIGA202 registrados en el servidor."); return; }
                await DemoAsync(address, flights, token);
                return;
            }
            var flight = rows.Find(row => row.Id == selectedFlight!.Id && row.Numero == selectedFlight.Numero);
            if (flight is null)
            {
                state.Selected = null;
                selected.Text = "Vuelo remoto: ninguno";
                Report("El vuelo seleccionado ya no está registrado. Selecciona otro vuelo del servidor.");
                return;
            }
            token.ThrowIfCancellationRequested();
            var permission = await Permissions.RequestAsync<Permissions.LocationWhenInUse>();
            token.ThrowIfCancellationRequested();
            if (permission != PermissionStatus.Granted)
            { Report("Permiso de ubicación no concedido. Puedes habilitarlo en los ajustes de Android."); return; }
            await GpsAsync(address, flight, mode == Mode.Periodic, token);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested) { Report("Transmisión detenida."); }
        catch (Exception ex) when (ex is FeatureNotSupportedException or FeatureNotEnabledException or PermissionException)
        { if (!token.IsCancellationRequested) Report("Ubicación no disponible. Revisa el GPS y los permisos."); }
        catch (Exception ex) when (ServicioSiga.IsCommunicationError(ex))
        {
            if (!token.IsCancellationRequested) state.ServerStatus = status.Text = state.GpsStatus = ServicioSiga.Describe(ex);
        }
        finally
        {
            operation = null;
            SetControls();
        }
    }

    private async Task GpsAsync(Uri address, Vuelo flight, bool repeat, CancellationToken token)
    {
        using var timer = new PeriodicTimer(Interval);
        do
        {
            token.ThrowIfCancellationRequested();
            Report("Obteniendo ubicación…");
            var location = await Geolocation.Default.GetLocationAsync(
                new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)), token);
            token.ThrowIfCancellationRequested();
            if (location is not null)
            {
                var position = new PosicionVuelo(flight.Id, flight.Numero, location.Latitude, location.Longitude,
                    location.Timestamp.ToUniversalTime(), false);
                coordinates.Text = FormatPosition(position);
                var result = await SendAsync(address, position, token);
                token.ThrowIfCancellationRequested();
                Report(result.Message);
                if (result.PermanentFailure) return;
            }
            else Report("No se obtuvo ubicación. Revisa los servicios de ubicación de Android.");
        } while (repeat && await timer.WaitForNextTickAsync(token));
    }

    private async Task DemoAsync(Uri address, (Vuelo First, Vuelo Second) flights, CancellationToken token)
    {
        using var timer = new PeriodicTimer(Interval);
        long step = 0;
        do
        {
            token.ThrowIfCancellationRequested();
            var positions = Demostracion.Create(flights, DateTimeOffset.UtcNow, step++);
            coordinates.Text = string.Join("\n", positions.Select(FormatPosition));
            var results = await Task.WhenAll(positions.Select(position => SendAsync(address, position, token)));
            token.ThrowIfCancellationRequested();
            Report("Demostración · " + string.Join("\n", results.Select(result => result.Message)));
            if (results.Any(result => result.PermanentFailure)) return;
        } while (await timer.WaitForNextTickAsync(token));
    }

    private static string FormatPosition(PosicionVuelo position) =>
        $"{position.NumeroVuelo} · {(position.EsSimulada ? "Simulada" : "GPS")}\n" +
        $"Latitud {position.Latitud:F6} · Longitud {position.Longitud:F6}\nMuestra: {Ui.When(position.FechaHora)}";

    private async Task<(string Message, bool PermanentFailure)> SendAsync(Uri address, PosicionVuelo position, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        try
        {
            await state.Api.PostPositionAsync(address, position, token);
            token.ThrowIfCancellationRequested();
            state.LastPosition = DateTimeOffset.UtcNow;
            RenderLast();
            return ($"{position.NumeroVuelo}: posición confirmada (HTTP 201).", false);
        }
        catch (Exception ex) when (!token.IsCancellationRequested && ServicioSiga.IsCommunicationError(ex))
        {
            bool permanent = ex is HttpRequestException { StatusCode: { } code } &&
                (int)code is >= 400 and < 500 && (int)code is not (408 or 429);
            return ($"{position.NumeroVuelo}: {ServicioSiga.Describe(ex)}", permanent);
        }
    }

    private enum Mode { Manual, Periodic, Demo }
}
