using Microsoft.Maui.Devices.Sensors;

namespace Practica11Movil;

public partial class MainPage
{
    private CancellationTokenSource? locationOperation;
    private Window? watchedWindow;

    private void WatchWindow()
    {
        if (watchedWindow == Window) return;
        if (watchedWindow is not null) watchedWindow.Stopped -= OnWindowStopped;
        watchedWindow = Window;
        if (watchedWindow is not null) watchedWindow.Stopped += OnWindowStopped;
    }

    protected override void OnDisappearing()
    {
        locationOperation?.Cancel();
        if (watchedWindow is not null) watchedWindow.Stopped -= OnWindowStopped;
        watchedWindow = null;
        base.OnDisappearing();
    }

    private void OnWindowStopped(object? sender, EventArgs e) => locationOperation?.Cancel();

    private async void OnReadLocation(object? sender, EventArgs e) => await RunLocationAsync(null, null);

    private async void OnStartTracking(object? sender, EventArgs e)
    {
        if (locationOperation is not null) return;
        string number = TrackingNumberEntry.Text?.Trim().ToUpperInvariant() ?? "";
        if (number.Length is < 1 or > 20 || !char.IsAsciiLetterOrDigit(number[0]) ||
            number.Any(c => !char.IsAsciiLetterOrDigit(c) && c != '-'))
        {
            TrackingStatus.Text = "Usa un número de vuelo de 1 a 20 caracteres (A–Z, 0–9 o guion).";
            return;
        }
        if (ReadServerAddress() is { } address)
            await RunLocationAsync(address, number);
    }

    private void OnStopTracking(object? sender, EventArgs e)
    {
        if (locationOperation is null) return;
        StopTrackingButton.IsEnabled = false;
        TrackingStatus.Text = "Deteniendo transmisión…";
        locationOperation.Cancel();
    }

    private async Task RunLocationAsync(Uri? address, string? number)
    {
        if (locationOperation is not null) return;
        using var operation = new CancellationTokenSource();
        locationOperation = operation;
        var token = operation.Token;
        ReadLocationButton.IsEnabled = StartTrackingButton.IsEnabled = false;
        StopTrackingButton.IsEnabled = address is not null;
        try
        {
            if (address is not null && !await DisplayAlert("GPS de laboratorio",
                    $"Se enviará la ubicación de este dispositivo a {address}. Usa únicamente una ubicación ficticia.",
                    "Iniciar", "Cancelar"))
            {
                TrackingStatus.Text = "Transmisión no iniciada.";
                return;
            }
            token.ThrowIfCancellationRequested();
            if (await Permissions.RequestAsync<Permissions.LocationWhenInUse>() != PermissionStatus.Granted)
            {
                TrackingStatus.Text = "Permiso de ubicación no concedido.";
                return;
            }
            token.ThrowIfCancellationRequested();
            do
            {
                TrackingStatus.Text = "Obteniendo coordenadas…";
                var position = await Geolocation.Default.GetLocationAsync(
                    new GeolocationRequest(GeolocationAccuracy.Medium, TimeSpan.FromSeconds(10)), token);
                token.ThrowIfCancellationRequested();
                if (position is null)
                {
                    TrackingStatus.Text = "No se obtuvo ubicación. Revisa el GPS.";
                    return;
                }
                LatitudeLabel.Text = $"Latitud: {position.Latitude:F6}";
                LongitudeLabel.Text = $"Longitud: {position.Longitude:F6}";
                if (address is null)
                {
                    TrackingStatus.Text = "Coordenadas obtenidas, no enviadas.";
                    return;
                }
                try
                {
                    await service.EnviarPosicionAsync(address,
                        new PosicionVuelo(number!, position.Latitude, position.Longitude, DateTimeOffset.UtcNow), token);
                    token.ThrowIfCancellationRequested();
                    TrackingStatus.Text = $"Transmisión activa · {number} enviado.";
                }
                catch (Exception error) when (!token.IsCancellationRequested && ServicioVuelos.IsCommunicationError(error))
                {
                    TrackingStatus.Text = "No se pudo enviar. Reintentando en cinco segundos…";
                }
                await Task.Delay(TimeSpan.FromSeconds(5), token);
            } while (!token.IsCancellationRequested);
        }
        catch (OperationCanceledException) when (token.IsCancellationRequested)
        {
            TrackingStatus.Text = "Transmisión detenida.";
        }
        catch (Exception error) when (error is FeatureNotSupportedException or FeatureNotEnabledException or PermissionException)
        {
            TrackingStatus.Text = "Ubicación no disponible. Revisa el GPS y los permisos.";
        }
        finally
        {
            if (token.IsCancellationRequested) TrackingStatus.Text = "Transmisión detenida.";
            locationOperation = null;
            ReadLocationButton.IsEnabled = StartTrackingButton.IsEnabled = true;
            StopTrackingButton.IsEnabled = false;
        }
    }
}
