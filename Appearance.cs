using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Windows.UI;

namespace SuperZip;

public sealed partial class MainWindow
{
    record Palette(string Name, ElementTheme Mode, uint Start, uint End, uint Accent);
    static readonly Palette[] Palettes =
    [
        new("Glacier", ElementTheme.Light, 0xE3F0FF, 0xF6FAFF, 0x154FA5),
        new("Mint garden", ElementTheme.Light, 0xCFF2E4, 0xFAFBEF, 0x00674E),
        new("Peach sunrise", ElementTheme.Light, 0xFFDFD2, 0xFFF7DF, 0x933C22),
        new("Midnight", ElementTheme.Dark, 0x112D47, 0x0B101D, 0x77DAFF),
        new("Amethyst", ElementTheme.Dark, 0x40235B, 0x19132E, 0xE5B4FF)
    ];
    static readonly string[] IconNames = ["Blue and teal", "Purple and orange"];
    int paletteIndex, iconChoice;
    static string AppearanceFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SuperZip", "appearance.txt");

    static Color Tint(uint rgb) => Color.FromArgb(255, (byte)(rgb >> 16), (byte)(rgb >> 8), (byte)rgb);

    void LoadAppearance()
    {
        try
        {
            if (File.Exists(AppearanceFile))
            {
                var parts = File.ReadAllText(AppearanceFile).Split(',');
                if (int.TryParse(parts[0], out int theme) && (uint)theme < Palettes.Length)
                    paletteIndex = theme;
                // Earlier builds stored a randomized app logo choice in field two.
                if (parts.Length == 3 && parts[1] == "toolbar" && int.TryParse(parts[2], out int set)
                    && (uint)set < IconNames.Length) iconChoice = set;
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        ApplyAppearance(paletteIndex, iconChoice);
    }

    void ApplyAppearance(int theme, int icon)
    {
        var palette = Palettes[theme];
        Root.RequestedTheme = palette.Mode;
        Root.Background = new LinearGradientBrush
        {
            StartPoint = new(0, 0), EndPoint = new(1, 1),
            GradientStops =
            {
                new GradientStop { Color = Tint(palette.Start), Offset = 0 },
                new GradientStop { Color = Tint(palette.End), Offset = 1 }
            }
        };
        var accent = new SolidColorBrush(Tint(palette.Accent));
        BrandName.Foreground = accent;
        Progress.Foreground = accent;
        ApplyToolbar(icon);
    }

    void PreviewCards(StackPanel preview, int set)
    {
        preview.Children.Clear();
        foreach (int index in new[] { 0, 1, 3, 4, 6 })
            preview.Children.Add(new Border
            {
                CornerRadius = new CornerRadius(9), Padding = new Thickness(7),
                Background = new SolidColorBrush(Color.FromArgb(44, 128, 128, 128)),
                Child = OperationIcon(set, index, 44)
            });
    }

    async void Customize(object sender, RoutedEventArgs e)
    {
        var themes = new ComboBox { Header = "Theme", HorizontalAlignment = HorizontalAlignment.Stretch };
        foreach (var palette in Palettes)
        {
            var row = new StackPanel { Orientation = Orientation.Horizontal, Spacing = 10 };
            row.Children.Add(new Border { Background = new SolidColorBrush(Tint(palette.Start)),
                BorderBrush = new SolidColorBrush(Tint(palette.Accent)), BorderThickness = new Thickness(1),
                Width = 28, Height = 18, CornerRadius = new CornerRadius(5) });
            row.Children.Add(new TextBlock { Text = palette.Name });
            themes.Items.Add(new ComboBoxItem { Content = row });
        }
        themes.SelectedIndex = paletteIndex;
        var icons = new ComboBox { Header = "Toolbar icons", ItemsSource = IconNames, SelectedIndex = iconChoice,
            HorizontalAlignment = HorizontalAlignment.Stretch };
        var preview = new StackPanel { Spacing = 6, Orientation = Orientation.Horizontal };
        PreviewCards(preview, iconChoice);
        var dialog = new ContentDialog
        {
            Title = "Appearance", XamlRoot = Root.XamlRoot, RequestedTheme = Root.RequestedTheme,
            Content = new StackPanel { Width = 320, Spacing = 16, Children = { preview, themes, icons } },
            PrimaryButtonText = "Save", CloseButtonText = "Cancel"
        };
        void Preview(object sender, SelectionChangedEventArgs args)
        {
            if (themes.SelectedIndex < 0 || icons.SelectedIndex < 0) return;
            ApplyAppearance(themes.SelectedIndex, icons.SelectedIndex);
            PreviewCards(preview, icons.SelectedIndex);
            dialog.RequestedTheme = Root.RequestedTheme;
        }
        themes.SelectionChanged += Preview;
        icons.SelectionChanged += Preview;
        if (await dialog.ShowAsync() != ContentDialogResult.Primary)
        {
            ApplyAppearance(paletteIndex, iconChoice);
            return;
        }
        (paletteIndex, iconChoice) = (themes.SelectedIndex, icons.SelectedIndex);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(AppearanceFile)!);
            File.WriteAllText(AppearanceFile, $"{paletteIndex},toolbar,{iconChoice}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Show("Appearance changed for this session only. Settings could not be saved.", InfoBarSeverity.Warning); }
    }
}
