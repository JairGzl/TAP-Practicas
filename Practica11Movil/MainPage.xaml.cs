namespace Practica11Movil;

public partial class MainPage : ContentPage
{
    private readonly BaseDatos database = new();
    private readonly ServicioVuelos service = new();
    private bool showingRemote;
    private Vuelo? selected;
    private bool busy;

    public MainPage()
    {
        InitializeComponent();
        ServerEntry.Text = Preferences.Default.Get("server", "http://127.0.0.1:5001");
        StateFilter.ItemsSource = new[] { "Todos" }.Concat(StatusPicker.Items).ToArray();
        StateFilter.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        WatchWindow();
        await ExecuteAsync(ClearAndReloadAsync);
    }

    private async void OnSave(object? sender, EventArgs e) => await ExecuteAsync(async () =>
    {
        if (showingRemote) return;
        string number = NumberEntry.Text?.Trim() ?? string.Empty;
        string origin = OriginEntry.Text?.Trim() ?? string.Empty;
        string destination = DestinationEntry.Text?.Trim() ?? string.Empty;
        if (number.Length == 0 || origin.Length == 0 || destination.Length == 0 ||
            StatusPicker.SelectedItem is not string state)
        {
            MessageLabel.Text = "Completa el número, origen, destino y estado.";
            return;
        }
        if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
        {
            MessageLabel.Text = "El origen y el destino deben ser diferentes.";
            return;
        }
        int id = selected?.Id ?? 0;
        var flight = new Vuelo { Id = id, Numero = number, Origen = origin, Destino = destination, Estado = state };
        int affected = id == 0 ? await database.InsertAsync(flight) : await database.UpdateAsync(flight);
        if (affected != 1)
            throw new InvalidOperationException("No se guardó el vuelo esperado.");
        await ClearAndReloadAsync();
        MessageLabel.Text = id == 0 ? "Vuelo registrado." : "Vuelo actualizado.";
    });

    private async void OnDelete(object? sender, EventArgs e) => await ExecuteAsync(async () =>
    {
        if (showingRemote) return;
        if (selected is not { } flight)
        {
            MessageLabel.Text = "Selecciona un vuelo para eliminar.";
            return;
        }
        if (!await DisplayAlert("Eliminar vuelo", $"¿Eliminar {flight.Numero}?", "Sí", "No"))
            return;
        if (await database.EliminarVuelo(flight.Id) != 1)
            throw new InvalidOperationException("No se eliminó el vuelo esperado.");
        await ClearAndReloadAsync();
        MessageLabel.Text = "Vuelo eliminado.";
    });

    private void OnClear(object? sender, EventArgs e)
    {
        if (!busy)
        {
            ResetForm();
            MessageLabel.Text = string.Empty;
        }
    }

    private void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        if (busy || showingRemote)
            return;
        selected = e.CurrentSelection.FirstOrDefault() as Vuelo;
        if (selected is not { } flight)
        {
            ResetForm();
            return;
        }
        NumberEntry.Text = flight.Numero;
        OriginEntry.Text = flight.Origen;
        DestinationEntry.Text = flight.Destino;
        StatusPicker.SelectedItem = flight.Estado;
        MessageLabel.Text = string.Empty;
        SetButtons();
    }

    private async Task ClearAndReloadAsync()
    {
        FlightSearch.Text = string.Empty;
        StateFilter.SelectedIndex = 0;
        SetRows(await database.ReadAsync());
        MessageLabel.Text = string.Empty;
    }

    private void SetRows(List<Vuelo> rows, bool remote = false)
    {
        showingRemote = remote;
        ResetForm();
        FlightList.SelectionMode = remote ? SelectionMode.None : SelectionMode.Single;
        FlightList.ItemsSource = rows;
        CountLabel.Text = $"Vuelos {(remote ? "del servidor · solo lectura" : "locales")}: {rows.Count}";
    }

    private void ResetForm()
    {
        selected = null;
        if (FlightList.SelectedItem is not null)
            FlightList.SelectedItem = null;
        NumberEntry.Text = OriginEntry.Text = DestinationEntry.Text = string.Empty;
        StatusPicker.SelectedIndex = -1;
        SetButtons();
    }

    private void SetButtons()
    {
        NumberEntry.IsEnabled = OriginEntry.IsEnabled = DestinationEntry.IsEnabled = StatusPicker.IsEnabled = !showingRemote;
        RegisterButton.IsEnabled = !showingRemote && selected is null;
        UpdateButton.IsEnabled = !showingRemote && selected is not null;
        DeleteButton.IsEnabled = !showingRemote;
    }

    private async Task ExecuteAsync(Func<Task> operation)
    {
        if (busy)
            return;
        busy = true;
        IsEnabled = false;
        try { await operation(); }
        catch (Exception error)
        {
            System.Diagnostics.Debug.WriteLine(error);
            MessageLabel.Text = "No se pudo completar la operación en SQLite.";
        }
        finally { busy = false; IsEnabled = true; }
    }

    private async void OnSearch(object? sender, EventArgs e) => await ExecuteAsync(ApplyFiltersAsync);

    private async void OnFilterChanged(object? sender, EventArgs e)
    {
        if (StateFilter.SelectedIndex >= 0)
            await ExecuteAsync(ApplyFiltersAsync);
    }

    private async Task ApplyFiltersAsync()
    {
        FlightSearch.Unfocus();
        var state = StateFilter.SelectedIndex > 0 ? StateFilter.SelectedItem as string : null;
        SetRows(await database.SearchAsync(FlightSearch.Text?.Trim() ?? string.Empty, state));
        MessageLabel.Text = string.Empty;
    }

    private async void OnShowAll(object? sender, EventArgs e) => await ExecuteAsync(ClearAndReloadAsync);

    private Uri? ReadServerAddress()
    {
        if (!ServicioVuelos.TryGetBaseUri(ServerEntry.Text, out Uri address))
        {
            ServerStatus.Text = "Escribe una URL base HTTP o HTTPS sin credenciales.";
            return null;
        }
        Preferences.Default.Set("server", address.AbsoluteUri);
        return address;
    }

    private async void OnConsultServer(object? sender, EventArgs e) => await ExecuteAsync(async () =>
    {
        if (ReadServerAddress() is not { } address) return;
        ServerStatus.Text = "Consultando servidor…";
        try
        {
            var rows = await service.ConsultarAsync(address, CancellationToken.None);
            SetRows(rows, remote: true);
            ServerStatus.Text = "Consulta al servidor completada.";
        }
        catch (Exception error) when (ServicioVuelos.IsCommunicationError(error))
        {
            ServerStatus.Text = "No se pudo consultar el servidor. Revisa la dirección y que esté iniciado.";
        }
    });
}
