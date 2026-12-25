namespace SuperZip;

public sealed partial class AboutDialog : Microsoft.UI.Xaml.Controls.ContentDialog
{
    public AboutDialog()
    {
        InitializeComponent();
        VersionLabel.Text = $"Version {typeof(App).Assembly.GetName().Version?.ToString(3)}  ·  Windows x64";
    }
}
