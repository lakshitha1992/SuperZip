using SuperZip;
using System.Net;
using System.Text.Json;

static void Assert(bool condition)
{
    if (!condition) throw new Exception("Assistant test failed.");
}

var config = Path.GetTempFileName();
try
{
    File.WriteAllText(config, "sample-token\n");
    Assert(AssistantKey.ReadFile(config) == "sample-token");
    File.WriteAllText(config, "# comment\nOTHER=ignore\nOPENAI_API_KEY = \"new-token\"");
    Assert(AssistantKey.ReadFile(config) == "new-token");
    File.WriteAllText(config, "OTHER=ignore");
    try { AssistantKey.ReadFile(config); throw new Exception("Unexpected variable accepted"); }
    catch (AssistantException) { }
}
finally { File.Delete(config); }

var handler = new FakeHandler();
using var http = new HttpClient(handler);
var service = new OpenAIArchiveAssistant(http, () => "test-only");
ArchiveItem[] items = [new(@"C:\Private\report.csv", "3 KB", false), new("Private/notes.csv", "1 KB", false)];
var error = ArchiveFailure.From("Extraction", new IOException(@"CRC error C:\Private\secret"));
Task<AssistantReply> Ask(AssistantTask task, CancellationToken token = default) =>
    service.AskAsync(task, items, error, new(), token);

foreach (var task in Enum.GetValues<AssistantTask>())
{
    var answer = await Ask(task);
    Assert(answer.Summary == "ok" && !handler.Input.Contains("Private") && !handler.Input.Contains("secret"));
    if (task == AssistantTask.Explain) Assert(!handler.Input.Contains("report") && handler.Input.Contains("integrity"));
    else Assert(handler.Input.Contains("report.csv") && handler.Input.Contains("\".csv\":2"));
}
foreach (var pair in new[] { (401, "API key"), (429, "usage limit"), (400, "model"), (500, "unavailable"), (0, "internet") })
{
    handler.Code = pair.Item1;
    try { await Ask(AssistantTask.Summary); throw new Exception("Expected failure"); }
    catch (AssistantException e) { Assert(e.Message.Contains(pair.Item2)); }
}
using var cancel = new CancellationTokenSource();
handler.Code = -1;
var pending = Ask(AssistantTask.Patterns, cancel.Token);
cancel.CancelAfter(25);
try { await pending; throw new Exception("Expected cancellation"); }
catch (OperationCanceledException) when (cancel.IsCancellationRequested) {}
Console.WriteLine("Assistant checks passed.");

sealed class FakeHandler : HttpMessageHandler
{
    public string Input = "";
    public int Code = 200;
    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken token)
    {
        if (Code == 0) throw new HttpRequestException();
        if (Code == -1) await Task.Delay(Timeout.Infinite, token);
        using var doc = JsonDocument.Parse(await request.Content!.ReadAsStringAsync(token));
        var body = doc.RootElement;
        if (request.RequestUri!.AbsoluteUri != "https://api.openai.com/v1/responses" ||
            body.GetProperty("store").GetBoolean() ||
            !body.GetProperty("text").GetProperty("format").GetProperty("strict").GetBoolean())
            throw new Exception("Invalid request");
        Input = body.GetProperty("input").GetString()!;
        string text = JsonSerializer.Serialize(new AssistantReply("ok", "", [], [], ""));
        var message = new { type = "message", content = new[] { new { type = "output_text", text } } };
        return new HttpResponseMessage((HttpStatusCode)Code)
        {
            Content = new StringContent(JsonSerializer.Serialize(new { status = "completed", output = new[] { message } }))
        };
    }
}
