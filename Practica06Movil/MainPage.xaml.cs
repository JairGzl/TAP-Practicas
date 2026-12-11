using System.Collections.ObjectModel;

namespace Practica06Movil;

public partial class MainPage : ContentPage
{
    private Vuelo? selected;
    public ObservableCollection<Vuelo> Vuelos { get; } = [];

    public MainPage()
    {
        InitializeComponent();
        BindingContext = this;
    }

    private void OnSave(object? sender, EventArgs e)
    {
        string number = NumberEntry.Text?.Trim() ?? string.Empty;
        string origin = OriginEntry.Text?.Trim() ?? string.Empty;
        string destination = DestinationEntry.Text?.Trim() ?? string.Empty;
        string extra = ExtraEntry.Text?.Trim() ?? string.Empty;
        if (number.Length == 0 || origin.Length == 0 || destination.Length == 0 ||
            extra.Length == 0 || StatusPicker.SelectedItem is not string status)
        {
            MessageLabel.Text = "Completa todos los campos y selecciona un estado.";
            return;
        }
        if (string.Equals(origin, destination, StringComparison.OrdinalIgnoreCase))
        {
            MessageLabel.Text = "El origen y el destino deben ser diferentes.";
            return;
        }
        if (!int.TryParse(PassengersEntry.Text, out int passengers) || passengers is < 1 or > 300)
        {
            MessageLabel.Text = "Escribe un número entero de pasajeros entre 1 y 300.";
            return;
        }
        if (Vuelos.Any(v => !ReferenceEquals(v, selected) && string.Equals(v.Numero, number, StringComparison.OrdinalIgnoreCase)))
        {
            MessageLabel.Text = "Ya existe un vuelo con ese número.";
            return;
        }
        var flight = new Vuelo(number, origin, destination, status, passengers, extra);
        if (selected is null)
            Vuelos.Add(flight);
        else
        {
            int index = Vuelos.IndexOf(selected);
            if (index < 0)
                return;
            Vuelos[index] = flight;
        }
        CountLabel.Text = $"Vuelos: {Vuelos.Count}";
        ResetForm();
    }

    private void OnClear(object? sender, EventArgs e) => ResetForm();

    private void ResetForm()
    {
        FlightList.SelectedItem = null;
        SetSelection(null);
        NumberEntry.Text = string.Empty;
        OriginEntry.Text = string.Empty;
        DestinationEntry.Text = string.Empty;
        ExtraEntry.Text = string.Empty;
        PassengersEntry.Text = string.Empty;
        StatusPicker.SelectedIndex = -1;
        MessageLabel.Text = string.Empty;
    }

    private async void OnSelectionChanged(object? sender, SelectionChangedEventArgs e)
    {
        SetSelection(e.CurrentSelection.FirstOrDefault() as Vuelo);
        if (selected is not { } flight)
            return;
        NumberEntry.Text = flight.Numero;
        OriginEntry.Text = flight.Origen;
        DestinationEntry.Text = flight.Destino;
        ExtraEntry.Text = flight.Piloto;
        PassengersEntry.Text = flight.Pasajeros.ToString();
        StatusPicker.SelectedItem = flight.Estado;
        MessageLabel.Text = string.Empty;
        await FormScroll.ScrollToAsync(0, 0, false);
    }

    private void SetSelection(Vuelo? flight)
    {
        selected = flight;
        RegisterButton.IsEnabled = flight is null;
        UpdateButton.IsEnabled = flight is not null;
    }
}
