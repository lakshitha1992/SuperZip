using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Microsoft.Windows.Storage.Pickers;
using Windows.ApplicationModel.DataTransfer;
namespace SuperZip;

public sealed partial class MainWindow : Window
{
    static readonly string[] Archives = { ".zip", ".7z", ".rar", ".tar", ".gz", ".tgz", ".bz2", ".xz", ".zst", ".iso", ".cab", ".wim", ".arj", ".lzh" };
    string? _archive;
    CancellationTokenSource? _cancel;

    public MainWindow()
    {
        InitializeComponent();
        var iconPath = Path.Combine(AppContext.BaseDirectory, "SuperZip.ico");
        if (File.Exists(iconPath)) AppWindow.SetIcon(iconPath);
        Setup();
    }

    async Task Work(string done, Func<IProgress<int>, CancellationToken, Task> job)
    {
        if (_cancel != null) return;
        _cancel = new CancellationTokenSource();
        SetBusy(true);
        try
        {
            await job(new Progress<int>(p => Progress.Value = p), _cancel.Token);
            if(done.Length>0) Show(done, InfoBarSeverity.Success);
        }
        catch (OperationCanceledException) { Show("Cancelled.", InfoBarSeverity.Informational); }
        catch (Exception ex) { Show(ex.Message, InfoBarSeverity.Error); }
        finally { _cancel.Dispose(); _cancel = null; SetBusy(false); }
    }

    async void OnAbout(object sender, RoutedEventArgs e)
    {
        var dialog = new AboutDialog { XamlRoot = Root.XamlRoot };
        if (await dialog.ShowAsync() == ContentDialogResult.Primary)
            await CheckUpdates(true);
    }

    void SetBusy(bool busy)
    {
        Workspace.IsEnabled = !busy;
        UpdateActions();
        Progress.Value = 0;
        Progress.Visibility = CancelButton.Visibility = busy ? Visibility.Visible : Visibility.Collapsed;
        if (busy) Status.IsOpen = false;
    }

    void Show(string message, InfoBarSeverity severity)
    {
        Status.Message = message;
        Status.Severity = severity;
        Status.IsOpen = true;
    }

    async void OnOpen(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker(AppWindow.Id);
        picker.FileTypeFilter.Add("*");
        var file = await picker.PickSingleFileAsync();
        if (file != null) await Open(file.Path);
    }

    async void OnCompressFiles(object sender, RoutedEventArgs e)
    {
        var picker = new FileOpenPicker(AppWindow.Id);
        picker.FileTypeFilter.Add("*");
        var files = await picker.PickMultipleFilesAsync();
        if (files.Count > 0) await Compress(files.Select(f => f.Path).ToList());
    }

    async void OnCompressFolder(object sender, RoutedEventArgs e)
    {
        var folder = await new FolderPicker(AppWindow.Id).PickSingleFolderAsync();
        if (folder != null) await Compress(new List<string> { folder.Path });
    }

    async void PackEach(object sender, RoutedEventArgs e) =>
        await Compress(Items.SelectedItems.Cast<BrowserRow>().Select(row => row.Full).ToList(), individual:true);

    async Task Compress(List<string> inputs, string? quick=null, bool individual=false, bool shell=false)
    {
        if (inputs.Count == 0) return;
        var type = (string)Format.SelectedItem;
        string output;
        if (individual) output = Unique(inputs[0], "." + type);
        else if (quick != null) output = quick;
        else {
        var picker = new FileSavePicker(AppWindow.Id) { SuggestedFileName = inputs.Count > 1 ? "Archive" : Path.GetFileNameWithoutExtension(inputs[0]) };
        picker.FileTypeChoices.Add(type + " archive", new List<string> { "." + type });
        var file = await picker.PickSaveFileAsync();
        if (file == null) return;

        output=file.Path;
        }
        if(inputs.Any(p=>output.Equals(p,StringComparison.OrdinalIgnoreCase) || Directory.Exists(p) && output.StartsWith(Path.TrimEndingDirectorySeparator(p)+"\\",StringComparison.OrdinalIgnoreCase))){
            Show("Save the archive outside the selected folder.",InfoBarSeverity.Warning); return;
        }
        var args = new List<string> { "a", "-t" + type };
        if (Level.SelectedIndex == 0) args.Add("-mx=1");
        else if (Level.SelectedIndex == 1) args.Add("-mx=5");
        else if (type == "7z") args.AddRange(new[] { "-mx=9", "-m0=lzma2", "-mfb=273", "-md=128m", "-ms=on", "-mmt=2" });
        else args.AddRange(new[] { "-mx=9", "-mfb=258", "-mpass=15" });
        if (Password.Password.Length > 0)
        {
            args.Add("-p" + Password.Password);
            args.Add(type == "7z" ? "-mhe=on" : "-mem=AES256");
        }

        args.Add("-scsUTF-8");
        int count = individual ? inputs.Count : 1;
        bool saved = false;
        await Work("", async (progress, token) =>
        {
            var dialog = shell ? new ZipProgress(Root.XamlRoot, count, () => _cancel?.Cancel()) : null;
            try
            {
                if (dialog != null) await dialog.ShowAsync();
                for (int index = 0; index < count; index++)
                {
                    token.ThrowIfCancellationRequested();
                    if (individual) output = Unique(inputs[index], "." + type);
                    var current = dialog?.BeginArchive(index, output) ?? progress;
                    IEnumerable<string> sources = individual ? new[] { inputs[index] } : inputs;
                    await SaveArchive(args, sources, output, !individual && quick == null, current, token);
                }
                saved = true;
                if (dialog != null) await dialog.CompleteAsync();
            }
            finally
            {
                if (dialog != null) await dialog.CloseAsync();
            }
        });
        if (saved)
        {
            await Open(Path.GetDirectoryName(output)!);
            Show(individual ? $"Created {count} separate archives." : "Saved " + output, InfoBarSeverity.Success);
        }
    }

    static async Task SaveArchive(List<string> options, IEnumerable<string> sources, string output,
        bool overwrite, IProgress<int> progress, CancellationToken token)
    {
        var temp = output + "." + Guid.NewGuid().ToString("N") + ".tmp";
        var list = Path.Combine(Path.GetTempPath(), Guid.NewGuid().ToString("N") + ".txt");
        try
        {
            await File.WriteAllLinesAsync(list, sources, token);
            await SevenZip.Run(new List<string>(options) { temp, "@" + list }, progress, token);
            token.ThrowIfCancellationRequested();
            File.Move(temp, output, overwrite);
        }
        finally { File.Delete(list); File.Delete(temp); }
    }

    void OnCancel(object sender, RoutedEventArgs e) => _cancel?.Cancel();

    void OnDragOver(object sender, DragEventArgs e) => e.AcceptedOperation = DataPackageOperation.Copy;

    async void OnDrop(object sender, DragEventArgs e)
    {
        if (_cancel != null || !e.DataView.Contains(StandardDataFormats.StorageItems)) return;
        var paths = (await e.DataView.GetStorageItemsAsync()).Select(i => i.Path).Where(p => p.Length > 0).ToList();
        if (paths.Count == 1 && Archives.Contains(Path.GetExtension(paths[0]).ToLowerInvariant())) await Open(paths[0]);
        else if (paths.Count > 0) await Compress(paths);
    }
}
