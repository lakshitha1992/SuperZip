using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Controls;
using System.Text.Json;

namespace SuperZip;

public sealed partial class MainWindow
{
    readonly IAarchiveAssistantService assistant;
    CancellationTokenSource? assistantRequest;
    ArchiveFailure? lastFailure;
    AssistantSettings preferences = new();
    static string SettingsFile => Path.Combine(Environment.GetFolderPath(Environment.SpecialFolder.LocalApplicationData),
        "SuperZip", "assistant.json");

    void ToggleAssistant(object sender, RoutedEventArgs e)
    {
        if (AssistantPanel.Visibility == Visibility.Visible)
        {
            assistantRequest?.Cancel();
            AssistantPanel.Visibility = Visibility.Collapsed;
            return;
        }
        try
        {
            if (File.Exists(SettingsFile))
                preferences = JsonSerializer.Deserialize<AssistantSettings>(File.ReadAllText(SettingsFile)) ?? new();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException or JsonException)
        { preferences = new(); }
        UpdateDisclosure();
        AssistantPanel.Visibility = Visibility.Visible;
    }

    void UpdateDisclosure()
    {
        Disclosure.Text = $"OpenAI · {preferences.Model} · " +
            (preferences.Privacy ? "Privacy on: names only, no directory paths." : "Privacy off: paths may be sent.") +
            " Requests send names, sizes and counts or an error category. No file contents. API charges may apply.";
    }

    async void AssistantSettingsClick(object sender, RoutedEventArgs e)
    {
        var model = new TextBox { Header = "OpenAI model ID", Text = preferences.Model, MaxLength = 100 };
        var privacy = new ToggleSwitch { Header = "Privacy mode", IsOn = preferences.Privacy };
        var help = new TextBlock { TextWrapping = TextWrapping.Wrap,
            Text = "Privacy mode removes directory paths. File and folder names can still contain sensitive information. Set SUPERZIP_ENV_FILE to your .env path in Windows user settings, or use OPENAI_API_KEY." };
        var dialog = new ContentDialog { XamlRoot = Root.XamlRoot, Title = "Assistant settings",
            Content = new StackPanel { Width = 340, Spacing = 12, Children = { model, privacy, help } },
            PrimaryButtonText = "Save", CloseButtonText = "Cancel" };
        if (await dialog.ShowAsync() != ContentDialogResult.Primary) return;
        if (string.IsNullOrWhiteSpace(model.Text)) { Answer.Text = "Enter a model ID."; return; }
        var next = new AssistantSettings(model.Text.Trim(), privacy.IsOn);
        try
        {
            Directory.CreateDirectory(Path.GetDirectoryName(SettingsFile)!);
            File.WriteAllText(SettingsFile, JsonSerializer.Serialize(next));
            preferences = next;
            UpdateDisclosure();
        }
        catch (Exception ex) when (ex is IOException or UnauthorizedAccessException)
        { Answer.Text = "Could not save assistant settings."; }
    }

    static IEnumerable<ArchiveItem> SelectionMetadata(BrowserRow[] selection, CancellationToken token)
    {
        var options = new EnumerationOptions { RecurseSubdirectories = true, MaxRecursionDepth = 12,
            IgnoreInaccessible = true, AttributesToSkip = FileAttributes.ReparsePoint };
        foreach (var row in selection)
        {
            token.ThrowIfCancellationRequested();
            yield return new(row.Full, row.Size, row.Folder);
            if (!row.Folder || File.GetAttributes(row.Full).HasFlag(FileAttributes.ReparsePoint)) continue;
            foreach (var item in new DirectoryInfo(row.Full).EnumerateFileSystemInfos("*", options))
            {
                token.ThrowIfCancellationRequested();
                yield return new(item.FullName, item is FileInfo file ? BrowserRow.Bytes(file.Length) : "", item is DirectoryInfo);
            }
        }
    }

    void CancelAssistant(object sender, RoutedEventArgs e) => assistantRequest?.Cancel();

    async void AskAssistant(object sender, RoutedEventArgs e)
    {
        if (assistantRequest != null) return;
        var task = Enum.Parse<AssistantTask>((string)((Button)sender).Tag);
        var selected = Items.SelectedItems.Cast<BrowserRow>().ToArray();
        if (task == AssistantTask.Patterns && (_archive != null || selected.Length == 0))
        { Answer.Text = "Select files or folders in the file browser before compression."; return; }
        if (task == AssistantTask.Summary && _archive == null)
        { Answer.Text = "Open an archive first to summarize its entries."; return; }
        if (task == AssistantTask.Explain && lastFailure == null)
        { Answer.Text = "No compression or extraction error to explain yet."; return; }

        using var request = assistantRequest = new CancellationTokenSource();
        AssistantActions.Visibility = Visibility.Collapsed;
        StopAssistant.Visibility = Visibility.Visible;
        Answer.Text = "Preparing metadata and asking OpenAI...";
        try
        {
            IEnumerable<ArchiveItem> items = task switch
            {
                AssistantTask.Summary => entries.Select(x => new ArchiveItem(x.Name, x.Size, x.Folder)),
                AssistantTask.Patterns => SelectionMetadata(selected, request.Token).Take(2000),
                _ => Array.Empty<ArchiveItem>()
            };
            var reply = await assistant.AskAsync(task, items, lastFailure, preferences, request.Token);
            request.Token.ThrowIfCancellationRequested();
            Answer.Text = task switch
            {
                AssistantTask.Summary => $"{reply.Summary}\n\nDraft release notes\n{reply.ReleaseNotes}",
                AssistantTask.Patterns => $"{reply.Summary}\n\nInclude\n{string.Join("\n", reply.Include)}\n\nExclude\n{string.Join("\n", reply.Exclude)}\n\nSuggestions only. No files were changed.",
                _ => reply.Explanation
            };
        }
        catch (OperationCanceledException) { Answer.Text = "Assistant request cancelled."; }
        catch (AssistantException ex) { Answer.Text = ex.Message; }
        catch (Exception) { Answer.Text = "Could not prepare the request. Check the selection and settings."; }
        finally
        {
            assistantRequest = null;
            StopAssistant.Visibility = Visibility.Collapsed;
            AssistantActions.Visibility = Visibility.Visible;
        }
    }
}
