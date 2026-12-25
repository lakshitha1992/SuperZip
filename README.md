# SuperZip (C#, WinUI 3)

## Requirements
1. Windows 10 (2004 or later) or Windows 11, 64-bit
2. .NET 10 SDK: https://dotnet.microsoft.com/download
3. 7-Zip 64-bit: https://www.7-zip.org (the compression engine)

## Build and run
1. Right-click the zip > Extract All.
2. Double-click `build.bat` (the first run needs internet to download packages).
3. Run `publish\SuperZip.exe`. Keep the whole `publish` folder together.

Developers can also use `dotnet run -p:Platform=x64`, or open the .csproj in Visual Studio
with the "WinUI application development" workload.

## Using the app
- **Open archive**: lists the contents. For encrypted files, type the password first.
- **Extract all**: choose a folder; files go into a new `name_extracted` subfolder.
- **Compress files / folder**: choose format, level and password, then where to save.
- **Drag and drop**: one archive opens it; anything else is compressed.
- **.tar.gz**: extract once to get the .tar, then open the .tar and extract again.

## Formats
Open/extract: 7z, zip, rar, tar, gz, bz2, xz, iso, cab, wim, arj, lzh and others your 7-Zip supports.
Create ZIP, 7z, TAR, TAR.GZ, TAR.BZ2, TAR.XZ and WIM archives. GZip, BZip2 and XZ each compress a single file. Use a compressed TAR for folders or groups of files. Creating RAR files requires a separate WinRAR installation in Program Files. Passwords are available for ZIP, 7z and RAR.

## Smallest files
Use **7z + Ultra**. It is slow and can use a few GB of RAM. Photos, videos, MP3s and existing
archives are already compressed, so they will barely shrink.
Zip passwords use AES-256, which Windows Explorer cannot open.

## Portable use (optional)
Put `7z.exe` and `7z.dll` from your 7-Zip folder into an `Engine` folder next to the .csproj
before building. Include 7-Zip's License.txt if you share the app.

## Icons
Segoe Fluent Icons, the Windows icon font (Windows 10 shows the similar Segoe MDL2 set).

## GitHub updates

Push to main to publish a Windows x64 installer at https://github.com/lakshitha1992/SuperZip/releases. Every new untagged commit pushed as the tip of main triggers a release. Use a feature branch for work in progress. The workflow picks the higher of the project version and the next patch after the latest stable tag. Set Version in SuperZip.csproj for a larger jump. Local builds use the project version.

Install the release on each PC once. On normal launch SuperZip checks GitHub for a newer stable release. About > Check for updates also checks on demand. Accepting the prompt downloads the installer, verifies the GitHub SHA-256 digest and runs Setup automatically. Setup reopens SuperZip after installation. Older versions may require completing Setup manually once. Explorer compression and extraction launches skip automatic checks.

Keep the repository public and restrict release and main branch write access. The installer is unsigned and the checksum comes from the same GitHub release. Windows may display a security prompt.
## Super Compress

Enable Explorer commands during setup. On Windows 11 use Show more options.
Select files and folders, then choose Super Compress > Compress as one ZIP to save Archive.zip alongside the selection. Existing names receive a numbered suffix. Compress... lets you choose a filename. Compress individually creates a separate ZIP per item. Supported archives also offer extraction to a new folder.

## Optional OpenAI assistant

Set SUPERZIP_ENV_FILE in Windows user variables to the absolute path of a private .env file containing just your key or an OPENAI_API_KEY assignment. SuperZip reads this file for each request. Without this setting it uses OPENAI_API_KEY from the environment. Restart SuperZip from a process that has the updated environment. Each user supplies their own API key. Never ship a shared key in an installer. Open AI assistant > Settings to change the model ID (default gpt-4.1-mini) or privacy mode. Use a model compatible with Responses structured outputs. Settings are stored in %LOCALAPPDATA%\SuperZip\assistant.json and contain only the model and privacy preference.

- Open an archive and choose Summary and release notes. The draft describes the inventory. It cannot establish changes since an earlier release.
- Select files or folders in the browser before compression and choose Suggest patterns. Copy and review the globs. They are advisory and never change the selection.
- After a compression or extraction failure, choose Explain last error. Only a locally assigned error category and operation are sent. The original error stays local.

No request runs until you choose an action. The assistant uses a separate cancellation token and a 45-second timeout. Closing its panel cancels the request. Ordinary archive operations work offline without a key.

Privacy mode defaults to on. Directory prefixes are removed, but file and folder names can still reveal sensitive information. Turning it off can send full paths. Requests include up to 120 sample names and sizes, item totals and the top 40 extension counts. Folder suggestions examine at most 2,000 items and 12 subdirectory levels, skipping inaccessible items and links. No file contents, passwords or raw exception messages are included. The API uses store=false. API charges and provider data policies apply.

### Service and wiring

ArchiveAssistant.cs defines IAarchiveAssistantService, OpenAIArchiveAssistant, AssistantSettings, ArchiveItem, ArchiveFailure and AssistantReply. App.xaml.cs injects the service into MainWindow. AssistantPanel.cs maps the existing 7-Zip entry list to metadata only after a click. For example, inside an async UI handler with an open archive and a CancellationToken named token:

```csharp
var metadata = entries.Select(e => new ArchiveItem(e.Name, e.Size, e.Folder));
var reply = await assistant.AskAsync(AssistantTask.Summary, metadata, null, preferences, token);
Answer.Text = reply.Summary + "\n\n" + reply.ReleaseNotes;
```

Run the offline HTTP simulation with `dotnet run --project tests/AssistantTests.csproj`. It uses a fake handler and requires no key.
