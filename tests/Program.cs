using SuperZip;
using System.Net;
using System.Text.Json;

static void Assert(bool condition)
{
    if (!condition) throw new Exception("Assistant test failed.");
}

using var releases = JsonDocument.Parse("""
[
  {"tag_name":"v1.3.1","draft":false,"prerelease":false},
  {"tag_name":"v1.4.0","draft":false,"prerelease":false},
  {"tag_name":"v1.5.0","draft":true,"prerelease":false},
  {"tag_name":"v2.0.0","draft":false,"prerelease":true},
  {"tag_name":"v1.2.2","draft":false,"prerelease":false}
]
""");
var best = StableRelease.Highest(releases.RootElement)!;
Assert(best.Tag == "v1.4.0" && best.Version > new Version("1.3.0.0"));
Assert(best.Version <= new Version("1.4.0.0"));
using var nextPage = JsonDocument.Parse("""[{"tag_name":"v1.10.0","draft":false,"prerelease":false}]""");
Assert(StableRelease.Highest(nextPage.RootElement, best)!.Tag == "v1.10.0");
if (args.Contains("--live"))
{
    using var client = new HttpClient();
    var live = await StableRelease.FindAsync(client, "lakshitha1992/SuperZip", new Version("1.3.0.0"));
    Console.WriteLine($"1.3.0 -> {live?.Tag}");
}
Console.WriteLine("Release selection checks passed.");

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
