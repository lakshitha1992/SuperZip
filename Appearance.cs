using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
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
    static readonly string[] IconFiles = ["icon.png", "MintFolder.png", "ArchiveStack.png"];
    static readonly string[] IconNames = ["Shuffle on startup", "Blue box", "Mint folder", "Archive stack"];
    readonly int shuffleIcon = Random.Shared.Next(IconFiles.Length);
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
                if (parts.Length == 2 && int.TryParse(parts[0], out int theme) && int.TryParse(parts[1], out int icon)
                    && (uint)theme < Palettes.Length && (uint)icon < IconNames.Length)
                    (paletteIndex, iconChoice) = (theme, icon);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) { }
        ApplyAppearance(paletteIndex, iconChoice);
    }

    static BitmapImage IconSource(int choice) =>
        new(new Uri("ms-appx:///" + IconFiles[choice]));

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
        Pack.Background = accent;
        Pack.Foreground = new SolidColorBrush(Tint(palette.Mode == ElementTheme.Dark ? 0x111321u : 0xFFFFFFu));
        BrandIcon.Source = IconSource(icon == 0 ? shuffleIcon : icon - 1);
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
        var icons = new ComboBox { Header = "App icon", ItemsSource = IconNames, SelectedIndex = iconChoice,
            HorizontalAlignment = HorizontalAlignment.Stretch };
        var preview = new Image { Width = 88, Height = 88, Source = BrandIcon.Source };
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
            preview.Source = BrandIcon.Source;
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
            File.WriteAllText(AppearanceFile, $"{paletteIndex},{iconChoice}");
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Show("Appearance changed for this session only. Settings could not be saved.", InfoBarSeverity.Warning); }
    }
}
