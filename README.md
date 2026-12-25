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

## Drag files out of an archive

Open an archive, select one or more rows with Ctrl or Shift, and drag a selected name to the desktop, an Explorer folder, or an application that accepts files. Hold the mouse button while SuperZip prepares the selection. Windows copies the selected items and handles name conflicts. The source archive stays unchanged.

Preparation needs free space for the uncompressed selection. Temporary copies, including decrypted entries, are stored under %LOCALAPPDATA%\SuperZip\DragCache. Cancelled copies are removed immediately when possible. Successful drops are retained for asynchronous consumers and cleaned after a day or on a later launch.

## SZip

Select sz to use the supplied SZA1 engine. Fast, Normal and Ultra map to fast, normal and max. Identical file data is stored once. Extraction verifies file checksums. These archives have no password support and are incompatible with Snappy .sz files.

The first build downloads the SHA-256 pinned Windows embeddable Python 3.14.4 runtime from python.org. The app packages the runtime and license under Engine/SZip. The sources in szip-source/szip must be included in the repository. After build.bat, run dotnet run --project tests/ReleaseTests.csproj for release, archive and drag staging checks.

## Formats
Open/extract: sz, 7z, zip, rar, tar, gz, bz2, xz, iso, cab, wim, arj, lzh and others your 7-Zip supports.
Create SZ, ZIP, 7z, TAR, TAR.GZ, TAR.BZ2, TAR.XZ and WIM archives. GZip, BZip2 and XZ each compress a single file. Use a compressed TAR for folders or groups of files. Creating RAR files requires a separate WinRAR installation in Program Files. Passwords are available for ZIP, 7z and RAR.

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

## Appearance

Choose Appearance to preview five color themes and either the blue and teal or purple and orange toolbar icons. Save remembers both preferences per Windows user. The header, About dialog, shortcut and installer keep the original icon.png. Use Test to verify the open archive without extracting its files.
