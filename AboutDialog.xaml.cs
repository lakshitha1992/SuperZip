namespace SuperZip;

public sealed partial class AboutDialog : Microsoft.UI.Xaml.Controls.ContentDialog
{
    public AboutDialog(Microsoft.UI.Xaml.Media.ImageSource icon)
    {
        InitializeComponent();
        Logo.Source = icon;
        VersionLabel.Text = $"Version {typeof(App).Assembly.GetName().Version?.ToString(3)}  ·  Windows x64";
    }
}
