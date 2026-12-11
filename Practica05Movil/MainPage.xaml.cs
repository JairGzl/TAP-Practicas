using System.Collections.ObjectModel;

namespace Practica05Movil;

public partial class MainPage : ContentPage
{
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
        if (Vuelos.Any(v => string.Equals(v.Numero, number, StringComparison.OrdinalIgnoreCase)))
        {
            MessageLabel.Text = "Ya existe un vuelo con ese número.";
            return;
        }
        var flight = new Vuelo(number, origin, destination, status, passengers, extra);
        Vuelos.Add(flight);
        CountLabel.Text = $"Vuelos: {Vuelos.Count}";
        ResetForm();
    }

    private void OnClear(object? sender, EventArgs e) => ResetForm();

    private void ResetForm()
    {
        NumberEntry.Text = string.Empty;
        OriginEntry.Text = string.Empty;
        DestinationEntry.Text = string.Empty;
        ExtraEntry.Text = string.Empty;
        PassengersEntry.Text = string.Empty;
        StatusPicker.SelectedIndex = -1;
        MessageLabel.Text = string.Empty;
    }
}
