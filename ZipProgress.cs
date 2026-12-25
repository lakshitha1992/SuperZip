using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;

namespace SuperZip;

internal sealed class ZipProgress
{
    readonly ContentDialog dialog;
    readonly TextBlock name = new() { TextTrimming = TextTrimming.CharacterEllipsis };
    readonly TextBlock status = new();
    readonly ProgressBar bar = new() { Maximum = 100 };
    readonly int count;
    Task<ContentDialogResult>? shown;
    int active = -1;
    bool closing;

    public ZipProgress(XamlRoot root, int count, Action cancel)
    {
        this.count = count;
        dialog = new ContentDialog
        {
            XamlRoot = root,
            Title = "Compressing files",
            CloseButtonText = "Cancel",
            Content = new StackPanel
            {
                Spacing = 14, Width = 320,
                Children = { name, bar, status }
            }
        };
        dialog.Closing += (_, e) =>
        {
            if (closing) return;
            e.Cancel = true;
            if (active == count) return;
            active = -2;
            status.Text = "Cancelling...";
            cancel();
        };
    }

    public async Task ShowAsync()
    {
        var opened = new TaskCompletionSource(TaskCreationOptions.RunContinuationsAsynchronously);
        dialog.Opened += (_, _) => opened.TrySetResult();
        shown = dialog.ShowAsync().AsTask();
        if (await Task.WhenAny(opened.Task, shown) == shown)
        {
            await shown;
            throw new OperationCanceledException();
        }
    }

    public IProgress<int> BeginArchive(int index, string output)
    {
        active = index;
        name.Text = Path.GetFileName(output);
        void Report(int value)
        {
            if (active != index) return;
            int percent = (int)((index + Math.Clamp(value, 0, 99) / 100.0) * 100 / count);
            bar.Value = percent;
            status.Text = count == 1 ? $"{percent}%" : $"Archive {index + 1} of {count}  ·  {percent}% overall";
        }
        Report(0);
        return new Progress<int>(Report);
    }

    public async Task CompleteAsync()
    {
        active = count;
        bar.Value = 100;
        status.Text = "100% complete";
        dialog.CloseButtonText = "";
        await Task.Delay(450);
    }

    public async Task CloseAsync()
    {
        closing = true;
        if (shown is { IsCompleted: false })
        {
            dialog.Hide();
            await shown;
        }
    }
}
