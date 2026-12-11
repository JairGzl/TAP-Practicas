namespace Practica09Movil;

public partial class MainPage : ContentPage
{
    private readonly BaseDatos database = new();
    private Vuelo? selected;
    private bool busy;

    public MainPage()
    {
        InitializeComponent();
        StateFilter.ItemsSource = new[] { "Todos" }.Concat(StatusPicker.Items).ToArray();
        StateFilter.SelectedIndex = 0;
    }

    protected override async void OnAppearing()
    {
        base.OnAppearing();
        await ExecuteAsync(ClearAndReloadAsync);
    }

    private async void OnSave(object? sender, EventArgs e) => await ExecuteAsync(async () =>
    {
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
        if (busy)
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

    private void SetRows(List<Vuelo> rows)
    {
        ResetForm();
        FlightList.ItemsSource = rows;
        CountLabel.Text = $"Vuelos: {rows.Count}";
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
        RegisterButton.IsEnabled = selected is null;
        UpdateButton.IsEnabled = selected is not null;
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
}
