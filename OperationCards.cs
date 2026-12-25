using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Automation;
using Microsoft.UI.Xaml.Controls;
using Microsoft.UI.Xaml.Media;
using Microsoft.UI.Xaml.Media.Imaging;
using Windows.ApplicationModel.DataTransfer;
using Windows.Foundation;

namespace SuperZip;

public sealed partial class MainWindow
{
    static readonly string[] SheetFiles =
    [
        "Glossy Archive Utility Icon Set-1.png",
        "Glossy Archive and File Management Icons-2.png"
    ];
    readonly BitmapImage?[] sheets = new BitmapImage?[SheetFiles.Length];

    // The artwork is not uniformly spaced. Clip each glyph in its original pixel coordinates.
    static readonly Rect[][] Regions =
    [
        [
            new(32,54,334,304), new(396,19,330,349), new(757,58,330,300), new(1115,38,361,320),
            new(24,395,326,307), new(389,401,359,287), new(775,407,329,283), new(1158,397,321,305),
            new(44,715,323,301), new(414,718,300,299), new(755,712,324,307), new(1124,711,391,306)
        ],
        [
            new(30,17,346,324), new(394,23,360,320), new(778,20,355,313), new(1184,4,328,333),
            new(14,360,355,319), new(404,365,350,308), new(787,390,340,265), new(1166,386,340,297),
            new(23,716,345,301), new(408,690,310,323), new(770,688,347,331), new(1144,692,374,329)
        ]
    ];

    Viewbox OperationIcon(int set, int index, int size)
    {
        var bounds = Regions[set][index];
        var source = sheets[set] ??= new BitmapImage(new Uri("ms-appx:///" + Uri.EscapeDataString(SheetFiles[set])));
        var image = new Image { Source = source, Width = 1536, Height = 1024, Stretch = Stretch.Fill };
        Canvas.SetLeft(image, -bounds.X);
        Canvas.SetTop(image, -bounds.Y);
        var canvas = new Canvas
        {
            Width = bounds.Width, Height = bounds.Height, Children = { image },
            Clip = new RectangleGeometry { Rect = new Rect(0, 0, bounds.Width, bounds.Height) }
        };
        return new Viewbox { Child = canvas, Width = size, Height = size, Stretch = Stretch.Uniform };
    }

    void ApplyToolbar(int set)
    {
        foreach (Button card in Operations.Children)
        {
            var index = int.Parse((string)card.Tag);
            var label = AutomationProperties.GetName(card);
            card.Content = new StackPanel
            {
                Spacing = 4, IsHitTestVisible = false,
                Children =
                {
                    OperationIcon(set, index, 44),
                    new TextBlock { Text = label, FontSize = 12, HorizontalAlignment = HorizontalAlignment.Center }
                }
            };
        }
    }

    void LayoutOperations(object sender, SizeChangedEventArgs args)
    {
        int columns = args.NewSize.Width >= 1020 ? 12 : args.NewSize.Width >= 492 ? 6 : 4;
        if (Operations.ColumnDefinitions.Count == columns) return;
        Operations.ColumnDefinitions.Clear();
        Operations.RowDefinitions.Clear();
        for (int i = 0; i < columns; i++) Operations.ColumnDefinitions.Add(new ColumnDefinition());
        for (int i = 0; i < Operations.Children.Count; i++)
        {
            if (i % columns == 0) Operations.RowDefinitions.Add(new RowDefinition { Height = GridLength.Auto });
            var card = (Button)Operations.Children[i];
            Grid.SetRow(card, i / columns);
            Grid.SetColumn(card, i % columns);
        }
    }

    void FocusPassword(object sender, RoutedEventArgs e) => Password.Focus(FocusState.Programmatic);
    void ClearSelection(object sender, RoutedEventArgs e) => Items.SelectedItems.Clear();

    void CopyLocation(object sender, RoutedEventArgs e)
    {
        try
        {
            var data = new DataPackage();
            data.SetText(_archive ?? here.Path);
            Clipboard.SetContent(data);
            Show("Path copied to the clipboard.", InfoBarSeverity.Success);
        }
        catch (Exception ex) { Show(ex.Message, InfoBarSeverity.Error); }
    }

    async void TestArchive(object sender, RoutedEventArgs e)
    {
        if (_archive is not string path) return;
        var password = Password.Password;
        await Work("Archive passed the integrity test.", (progress, token) =>
            ArchiveEngine.Test(path, password, progress, token));
    }
}
