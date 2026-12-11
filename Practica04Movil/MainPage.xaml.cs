namespace Practica04Movil;

public partial class MainPage : ContentPage
{
    public MainPage() => InitializeComponent();

    private void OnActionClicked(object? sender, EventArgs e) =>
        ResultLabel.Text = FlightRegistration.Describe(
            FlightNumberEntry.Text, OriginEntry.Text, DestinationEntry.Text,
            StatusPicker.SelectedItem as string, PassengersEntry.Text);

    private void OnClearClicked(object? sender, EventArgs e)
    {
        FlightNumberEntry.Text = string.Empty;
        OriginEntry.Text = string.Empty;
        DestinationEntry.Text = string.Empty;
        PassengersEntry.Text = string.Empty;
        StatusPicker.SelectedIndex = -1;
        ResultLabel.Text = string.Empty;
    }
}
