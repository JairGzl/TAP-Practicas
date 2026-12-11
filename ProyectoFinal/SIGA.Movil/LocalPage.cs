namespace SIGA.Movil;

internal sealed class LocalPage : ContentPage
{
    private readonly BaseDatos database;
    private readonly SearchBar search = new() { Placeholder = "Número, ruta, aerolínea o piloto" };
    private readonly Picker filter = new() { Title = "Estado" };
    private readonly Label status = Ui.Text();
    private readonly CollectionView list = FlightList.Create();
    private bool loading, opening;

    public LocalPage(EstadoApp state)
    {
        database = state.Database;
        Title = "Vuelos locales";
        filter.ItemsSource = new[] { "Todos los estados" }.Concat(Reglas.Estados).ToArray();
        filter.SelectedIndex = 0;
        filter.SelectedIndexChanged += async (_, _) => await ReloadAsync();
        search.SearchButtonPressed += async (_, _) => await ReloadAsync();
        var header = Ui.Stack(Ui.Heading("Vuelos locales"), Ui.Text("SQLite · disponible sin conexión"),
            Ui.Action("Registrar vuelo", () => OpenAsync(null)), search, filter, Ui.Action("Buscar", ReloadAsync), status);
        FlightList.Layout(this, header, list);
        list.SelectionChanged += async (_, args) =>
        {
            if (args.CurrentSelection.FirstOrDefault() is Vuelo flight)
            {
                list.SelectedItem = null;
                await OpenAsync(flight);
            }
        };
    }

    protected override async void OnAppearing() { base.OnAppearing(); await ReloadAsync(); }

    private async Task OpenAsync(Vuelo? flight)
    {
        if (loading || opening) return;
        opening = true;
        try { await Navigation.PushAsync(new EditFlightPage(database, flight)); }
        finally { opening = false; }
    }

    private async Task ReloadAsync()
    {
        if (loading) return;
        loading = true;
        search.IsEnabled = filter.IsEnabled = list.IsEnabled = false;
        try
        {
            search.Unfocus();
            var rows = await database.SearchAsync(search.Text ?? "", filter.SelectedIndex > 0 ? filter.SelectedItem as string : null);
            list.ItemsSource = rows;
            status.Text = rows.Count == 0 ? "No hay vuelos con estos filtros." : $"{rows.Count} vuelo(s) · toca un vuelo para editarlo";
        }
        catch (Exception ex) when (ex is SQLite.SQLiteException or IOException)
        {
            list.ItemsSource = null;
            status.Text = "No se pudo leer el almacenamiento local.";
        }
        finally { search.IsEnabled = filter.IsEnabled = list.IsEnabled = true; loading = false; }
    }
}

internal sealed class EditFlightPage : ContentPage
{
    private readonly BaseDatos database;
    private readonly Vuelo? current;
    private readonly Entry number = new() { MaxLength = 20 }, airline = new() { MaxLength = 100 }, pilot = new() { MaxLength = 100 },
        origin = new() { MaxLength = 100 }, destination = new() { MaxLength = 100 }, passengers = new() { Keyboard = Keyboard.Numeric, MaxLength = 3 };
    private readonly Picker statusPicker = new() { Title = "Selecciona un estado" };
    private readonly Label message = Ui.Text();
    private bool busy;

    public EditFlightPage(BaseDatos database, Vuelo? current)
    {
        this.database = database;
        this.current = current;
        Title = current is null ? "Registro local" : "Edición local";
        statusPicker.ItemsSource = Reglas.Estados.ToArray();
        if (current is not null)
        {
            number.Text = current.Numero; airline.Text = current.Aerolinea; pilot.Text = current.Piloto;
            origin.Text = current.Origen; destination.Text = current.Destino;
            passengers.Text = current.Pasajeros.ToString(); statusPicker.SelectedItem = current.Estado;
        }
        var actions = Ui.Stack(Ui.Action("Guardar vuelo", SaveAsync));
        if (current is not null) actions.Children.Add(Ui.Action("Eliminar vuelo", DeleteAsync));
        Ui.Body(this, Ui.Heading(Title), Ui.Text(current is null ? "Este registro no se enviará al servidor." :
            $"Fecha de registro: {Ui.When(current.FechaRegistro)}"),
            Ui.Card(Field("Número de vuelo", number), Field("Aerolínea", airline), Field("Piloto", pilot),
                Field("Origen", origin), Field("Destino", destination), Field("Pasajeros (1–300)", passengers),
                Ui.Section("Estado"), statusPicker), actions, message);
    }

    private static View Field(string label, Entry input)
    {
        input.Placeholder = label;
        SemanticProperties.SetDescription(input, label);
        return Ui.Stack(Ui.Section(label), input);
    }

    private Task SaveAsync() => RunAsync(async () =>
    {
        _ = int.TryParse(passengers.Text, out int count);
        var draft = new Vuelo(current?.Id ?? 0, number.Text ?? "", airline.Text ?? "", pilot.Text ?? "",
            origin.Text ?? "", destination.Text ?? "", count, statusPicker.SelectedItem as string ?? "",
            current?.FechaRegistro ?? DateTimeOffset.UtcNow);
        if (!Reglas.TryNormalize(draft, out var flight, out var error)) { message.Text = error; return; }
        if (await database.ExistsAsync(flight.Numero, flight.Id)) { message.Text = "Ese número ya existe en este dispositivo."; return; }
        if (await database.SaveAsync(flight) != 1) { message.Text = "No se guardó el vuelo esperado."; return; }
        if (Navigation.NavigationStack.LastOrDefault() == this) await Navigation.PopAsync();
    });

    private Task DeleteAsync() => RunAsync(async () =>
    {
        if (current is null || !await DisplayAlert("Eliminar vuelo local", $"¿Eliminar {current.Numero}?", "Eliminar", "Cancelar")) return;
        if (await database.DeleteAsync(current.Id) != 1) { message.Text = "El vuelo no está disponible."; return; }
        if (Navigation.NavigationStack.LastOrDefault() == this) await Navigation.PopAsync();
    });

    private async Task RunAsync(Func<Task> task)
    {
        if (busy) return;
        busy = true;
        message.Text = "";
        try { await task(); }
        catch (Exception ex) when (ex is SQLite.SQLiteException or IOException)
        { message.Text = "No se pudo cambiar el registro. Revisa que el número sea único y vuelve a intentar."; }
        finally { busy = false; }
    }
}

internal static class FlightList
{
    public static CollectionView Create() => new()
    {
        SelectionMode = SelectionMode.Single,
        ItemTemplate = new DataTemplate(() =>
        {
            var title = Ui.Section("");
            var detail = Ui.Text();
            var row = new ContentView { Content = Ui.Card(title, detail), Padding = new Thickness(0, 0, 0, 8) };
            row.BindingContextChanged += (_, _) =>
            {
                var flight = row.BindingContext as Vuelo;
                title.Text = flight?.Resumen ?? "";
                detail.Text = flight?.Detalle ?? "";
            };
            return row;
        })
    };

    public static void Layout(ContentPage page, View header, CollectionView list)
    {
        list.Header = new ContentView { Content = header, Padding = new Thickness(0, 0, 0, 14) };
        page.Content = new ContentView { Padding = new Thickness(16, 12), BackgroundColor = Color.FromArgb("#F3F6FB"), Content = list };
    }
}
