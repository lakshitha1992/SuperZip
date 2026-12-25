using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using Windows.ApplicationModel.DataTransfer;
using Windows.Storage;

namespace SuperZip;

public sealed partial class MainWindow
{
    static string DragCache => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SuperZip", "DragCache");
    string? activeDrag;

    static void CleanDragCache()
    {
        try
        {
            if (!Directory.Exists(DragCache)) return;
            foreach (var directory in new DirectoryInfo(DragCache).EnumerateDirectories())
            {
                if (!Guid.TryParseExact(directory.Name, "N", out _) ||
                    directory.Attributes.HasFlag(System.IO.FileAttributes.ReparsePoint) ||
                    directory.LastWriteTimeUtc > DateTime.UtcNow.AddDays(-1)) continue;
                RemoveStage(directory.FullName);
            }
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) {}
    }

    static void RemoveStage(string stage)
    {
        try { Directory.Delete(stage, true); }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException) {}
    }

    async void StartArchiveDrag(UIElement sender, DragStartingEventArgs args)
    {
        if (_archive == null || _cancel != null || activeDrag != null ||
            sender is not FrameworkElement { DataContext: BrowserRow row })
        {
            args.Cancel = true;
            return;
        }
        var selection = Items.SelectedItems.Contains(row)
            ? Items.SelectedItems.Cast<BrowserRow>().ToArray() : new[] { row };
        var archive = _archive;
        var password = Password.Password;
        var stage = Path.Combine(DragCache, Guid.NewGuid().ToString("N"));
        var deferral = args.GetDeferral();
        var ready = false;
        try
        {
            activeDrag = stage;
            using var cancel = _cancel = new CancellationTokenSource();
            Progress.IsIndeterminate = archive.EndsWith(".sz", StringComparison.OrdinalIgnoreCase);
            Progress.Value = 0;
            Progress.Visibility = CancelButton.Visibility = Visibility.Visible;
            Show($"Preparing {selection.Length} selected item(s) for copying...", InfoBarSeverity.Informational);
            Directory.CreateDirectory(stage);
            var names = selection.Select(item => item.Full).ToArray();
            await ArchiveEngine.Extract(archive, stage, names, password,
                new Progress<int>(value => Progress.Value = value), cancel.Token);
            var items = new List<IStorageItem>();
            foreach (var item in selection)
            {
                cancel.Token.ThrowIfCancellationRequested();
                var path = DragPath.Resolve(stage, item.Full);
                if (item.Folder) items.Add(await StorageFolder.GetFolderFromPathAsync(path));
                else items.Add(await StorageFile.GetFileFromPathAsync(path));
            }
            cancel.Token.ThrowIfCancellationRequested();
            args.AllowedOperations = DataPackageOperation.Copy;
            args.Data.RequestedOperation = DataPackageOperation.Copy;
            args.Data.SetStorageItems(items, true);
            ready = true;
            Status.IsOpen = false;
        }
        catch (OperationCanceledException) { Show("Copy cancelled.", InfoBarSeverity.Informational); }
        catch (Exception ex) { Show("Unable to copy entries. " + ex.Message, InfoBarSeverity.Error); }
        finally
        {
            _cancel = null;
            Progress.IsIndeterminate = false;
            Progress.Visibility = CancelButton.Visibility = Visibility.Collapsed;
            if (!ready)
            {
                args.Cancel = true;
                activeDrag = null;
                _ = Task.Run(() => RemoveStage(stage));
            }
            deferral.Complete();
        }
    }

    void FinishArchiveDrag(UIElement sender, DropCompletedEventArgs args)
    {
        var stage = activeDrag;
        activeDrag = null;
        if (stage == null) return;
        // Explorer may still be reading the files after reporting a successful drop.
        if (args.DropResult == DataPackageOperation.None) _ = Task.Run(() => RemoveStage(stage));
        else _ = Task.Run(async () =>
        {
            await Task.Delay(TimeSpan.FromDays(1));
            RemoveStage(stage);
        });
    }
}
