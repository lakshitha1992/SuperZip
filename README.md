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
Create: 7z and zip.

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

Create an empty public GitHub repo and enable Actions. From this folder, replace OWNER/REPO with your repository.

```powershell
git remote add origin https://github.com/OWNER/REPO.git
git add .
git commit -m "Add SuperZip with GitHub updates"
git push -u origin main
```

The first push publishes v1.2.0. Install SuperZip-Setup-x64.exe from Releases once on each PC. Older builds cannot check for updates. For each later release increase Version in SuperZip.csproj (for example 1.2.1), commit and push to main. Existing tags are skipped. Keep the repository public and protect write access. The installer is unsigned and the checksum comes from the same GitHub release.

Normal startup checks the latest release. About > Check for updates runs a manual check. Approve the download and follow Setup. For local builds set $env:GITHUB_REPOSITORY = "OWNER/REPO" before running build.bat to enable checks.

## Super Compress

Enable Explorer commands during setup. On Windows 11 use Show more options.
Select files and folders, then choose Super Compress > Compress as one ZIP to save Archive.zip alongside the selection. Existing names receive a numbered suffix. Compress... lets you choose a filename. Compress individually creates a separate ZIP per item. Supported archives also offer extraction to a new folder.
