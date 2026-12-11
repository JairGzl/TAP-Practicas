namespace SIGA.Movil;

internal static class Ui
{
    public static readonly Color Navy = Color.FromArgb("#17365D");
    private static readonly Color Ink = Color.FromArgb("#142842");
    private static readonly Color Canvas = Color.FromArgb("#F3F6FB");

    public static ResourceDictionary CreateStyles()
    {
        var resources = new ResourceDictionary();
        Style StyleFor(Type type, params Setter[] setters)
        {
            var style = new Style(type);
            foreach (var setter in setters) style.Setters.Add(setter);
            resources.Add(style);
            return style;
        }
        StyleFor(typeof(Label), new Setter { Property = Label.TextColorProperty, Value = Ink });
        StyleFor(typeof(Button), new Setter { Property = Button.BackgroundColorProperty, Value = Navy },
            new Setter { Property = Button.TextColorProperty, Value = Colors.White },
            new Setter { Property = Button.CornerRadiusProperty, Value = 10 },
            new Setter { Property = Button.MinimumHeightRequestProperty, Value = 48d });
        StyleFor(typeof(Entry), new Setter { Property = Entry.TextColorProperty, Value = Ink },
            new Setter { Property = Entry.BackgroundColorProperty, Value = Colors.White });
        StyleFor(typeof(SearchBar), new Setter { Property = SearchBar.TextColorProperty, Value = Ink },
            new Setter { Property = SearchBar.BackgroundColorProperty, Value = Colors.White });
        StyleFor(typeof(Picker), new Setter { Property = Picker.TextColorProperty, Value = Ink },
            new Setter { Property = Picker.BackgroundColorProperty, Value = Colors.White });
        return resources;
    }

    public static Label Text(string text = "") => new() { Text = text, FontSize = 15 };
    public static Label Heading(string text) => new() { Text = text, TextColor = Navy, FontSize = 25, FontAttributes = FontAttributes.Bold };
    public static Label Section(string text) => new() { Text = text, TextColor = Navy, FontSize = 17, FontAttributes = FontAttributes.Bold };
    public static View Card(params View[] children) => new Border
    {
        BackgroundColor = Colors.White, Stroke = new SolidColorBrush(Color.FromArgb("#D6E1EF")),
        Padding = 14,
        StrokeShape = new Microsoft.Maui.Controls.Shapes.RoundRectangle { CornerRadius = 12 },
        Content = Stack(children)
    };

    public static VerticalStackLayout Stack(params View[] children)
    {
        var stack = new VerticalStackLayout { Spacing = 10 };
        foreach (var child in children) stack.Children.Add(child);
        return stack;
    }

    public static void Body(ContentPage page, params View[] children)
    {
        page.BackgroundColor = Canvas;
        var stack = Stack(children);
        stack.Padding = new Thickness(16, 16, 16, 24);
        page.Content = new ScrollView { Content = stack };
    }

    public static Button Action(string text, Func<Task> action)
    {
        var button = new Button { Text = text };
        button.Clicked += async (_, _) =>
        {
            if (!button.IsEnabled) return;
            await action();
        };
        return button;
    }

    public static string When(DateTimeOffset? value) => value is { } date ? $"{date.ToLocalTime():dd/MM/yyyy HH:mm:ss zzz}" : "—";
}

public abstract class ForegroundPage : ContentPage
{
    private Window? watched;
    protected override void OnAppearing()
    {
        base.OnAppearing();
        if (watched != Window)
        {
            if (watched is not null) watched.Stopped -= Stopped;
            watched = Window;
            if (watched is not null) watched.Stopped += Stopped;
        }
    }

    protected override void OnDisappearing()
    {
        StopWork();
        if (watched is not null) watched.Stopped -= Stopped;
        watched = null;
        base.OnDisappearing();
    }

    private void Stopped(object? sender, EventArgs args) => StopWork();
    protected abstract void StopWork();
}
