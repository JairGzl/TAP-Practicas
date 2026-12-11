namespace SIGA.Movil;

internal sealed class RemotePage : ForegroundPage
{
    private readonly EstadoApp state;
    private readonly CollectionView list = FlightList.Create();
    private readonly Label status = Ui.Text(), selection = Ui.Text();
    private CancellationTokenSource? request;

    public RemotePage(EstadoApp state)
    {
        this.state = state;
        Title = "Vuelos del servidor";
        FlightList.Layout(this, Ui.Stack(Ui.Heading("Vuelos del servidor"),
            Ui.Text("Solo lectura · toca un vuelo para seleccionarlo para GPS."), Ui.Text(state.Address.AbsoluteUri),
            Ui.Action("Actualizar lista", ReloadAsync), selection, status), list);
        list.SelectionChanged += (_, args) =>
        {
            if (args.CurrentSelection.FirstOrDefault() is Vuelo flight)
            {
                state.Selected = flight;
                ShowSelection();
            }
        };
    }

    protected override async void OnAppearing() { base.OnAppearing(); ShowSelection(); await ReloadAsync(); }
    private void ShowSelection() => selection.Text = $"Seleccionado para GPS: {state.Selected?.Numero ?? "ninguno"}";

    private async Task ReloadAsync()
    {
        if (request is not null) return;
        using var operation = new CancellationTokenSource();
        request = operation;
        list.IsEnabled = false;
        status.Text = "Consultando vuelos…";
        try
        {
            var rows = await state.Api.GetFlightsAsync(state.Address, operation.Token);
            operation.Token.ThrowIfCancellationRequested();
            var previous = state.Selected;
            state.Selected = previous is null ? null : rows.Find(row => row.Id == previous.Id && row.Numero == previous.Numero);
            list.ItemsSource = rows;
            list.SelectedItem = state.Selected;
            ShowSelection();
            status.Text = rows.Count == 0 ? "El servidor no tiene vuelos registrados." : $"{rows.Count} vuelo(s) del servidor";
            state.ServerStatus = "Disponible";
        }
        catch (Exception ex) when (ServicioSiga.IsCommunicationError(ex))
        {
            if (operation.IsCancellationRequested) { status.Text = "Consulta cancelada."; return; }
            list.ItemsSource = null;
            state.ServerStatus = status.Text = ServicioSiga.Describe(ex);
        }
        finally { request = null; list.IsEnabled = true; }
    }

    protected override void StopWork() => request?.Cancel();
}
