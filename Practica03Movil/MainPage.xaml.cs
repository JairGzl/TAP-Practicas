namespace Practica03Movil;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private void OnActionClicked(object? sender, EventArgs e) =>
        ResultLabel.Text = FlightQuery.Describe(FlightNumberEntry.Text);

    private void OnClearClicked(object? sender, EventArgs e)
    {
        FlightNumberEntry.Text = string.Empty;
        ResultLabel.Text = string.Empty;
    }

    private async void OnInformationClicked(object? sender, EventArgs e) =>
        await DisplayAlert("Información", "Sistema de control de vuelos - Versión 1.0", "Aceptar");
}
