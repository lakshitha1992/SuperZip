using Microsoft.UI.Xaml;
namespace SuperZip;

public partial class App : Application
{
    static readonly System.Net.Http.HttpClient AssistantHttp = new(new System.Net.Http.HttpClientHandler { AllowAutoRedirect = false });
    private Window? _window;
    public App() => InitializeComponent();
    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        IAarchiveAssistantService service = new OpenAIArchiveAssistant(AssistantHttp,
            AssistantKey.Read);
        _window = new MainWindow(service);
        _window.Activate();
    }
}
