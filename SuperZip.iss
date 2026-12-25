[Setup]
AppId=Pulseware.SuperZip
AppName=SuperZip
AppVersion={#GetStringFileInfo("publish\SuperZip.exe", "ProductVersion")}
AppPublisher=Pulseware
AppPublisherURL=https://pulseware.online/
DefaultDirName={localappdata}\Programs\SuperZip
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0.19041
DisableProgramGroupPage=yes
ChangesAssociations=yes
WizardStyle=modern
SetupIconFile=obj\SuperZip.ico
UninstallDisplayIcon={app}\SuperZip.exe
OutputDir=Installer
OutputBaseFilename=SuperZip-Setup-x64
Compression=lzma2/fast
SolidCompression=yes
[Tasks]
Name: "desktopicon"; Description: "Create a desktop shortcut"; Flags: unchecked
Name: "explorer"; Description: "Add compression and extraction commands to File Explorer"
[Files]
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb,.env,.env.*"
[Icons]
Name: "{userprograms}\SuperZip"; Filename: "{app}\SuperZip.exe"
Name: "{userdesktop}\SuperZip"; Filename: "{app}\SuperZip.exe"; Tasks: desktopicon
[Registry]
Root: HKCU; Subkey: "Software\Classes\Pulseware.SuperZip"; ValueType: string; ValueData: "SuperZip archive"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Classes\Pulseware.SuperZip\DefaultIcon"; ValueType: string; ValueData: """{app}\SuperZip.exe"",0"
Root: HKCU; Subkey: "Software\Classes\Pulseware.SuperZip\shell\open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities"; ValueType: string; ValueName: "ApplicationName"; ValueData: "SuperZip"; Flags: uninsdeletekey
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities"; ValueType: string; ValueName: "ApplicationDescription"; ValueData: "Browse, compress and extract archives"
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities"; ValueType: string; ValueName: "ApplicationIcon"; ValueData: """{app}\SuperZip.exe"",0"
Root: HKCU; Subkey: "Software\RegisteredApplications"; ValueType: string; ValueName: "SuperZip"; ValueData: "Software\Pulseware\SuperZip\Capabilities"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Classes\.zip\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".zip"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.7z\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".7z"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.rar\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".rar"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.tar\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".tar"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.gz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".gz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.tgz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".tgz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.bz2\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".bz2"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.xz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".xz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.zst\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".zst"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.iso\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".iso"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.cab\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".cab"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.wim\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".wim"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.arj\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".arj"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.lzh\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".lzh"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\.sz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".sz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\Directory\shell\SuperZip.Pack"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\*\shell\SuperZip.Pack"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Open"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Extract"; Flags: deletekey
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Super Compress"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress"; ValueType: string; ValueName: "SubCommands"; ValueData: ""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\01"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Compress..."; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\01"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\01\DropTarget"; ValueType: string; ValueName: "CLSID"; ValueData: "{{761F60AD-FD45-4BDF-A123-08453C070001}"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070001}"; ValueType: string; ValueName: ""; ValueData: "Compress..."; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070001}\LocalServer32"; ValueType: string; ValueName: ""; ValueData: """{app}\SuperZip.exe"" --shell-1"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\02"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Compress as one ZIP"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\02"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\02\DropTarget"; ValueType: string; ValueName: "CLSID"; ValueData: "{{761F60AD-FD45-4BDF-A123-08453C070002}"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070002}"; ValueType: string; ValueName: ""; ValueData: "Compress as one ZIP"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070002}\LocalServer32"; ValueType: string; ValueName: ""; ValueData: """{app}\SuperZip.exe"" --shell-2"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\03"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Compress individually"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\03"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\03\DropTarget"; ValueType: string; ValueName: "CLSID"; ValueData: "{{761F60AD-FD45-4BDF-A123-08453C070003}"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070003}"; ValueType: string; ValueName: ""; ValueData: "Compress individually"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070003}\LocalServer32"; ValueType: string; ValueName: ""; ValueData: """{app}\SuperZip.exe"" --shell-3"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\04"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Extract to folder"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\04"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Player"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\04"; ValueType: string; ValueName: "AppliesTo"; ValueData: "(System.FileExtension:=.sz OR System.FileExtension:=.zip OR System.FileExtension:=.7z OR System.FileExtension:=.rar OR System.FileExtension:=.tar OR System.FileExtension:=.gz OR System.FileExtension:=.tgz OR System.FileExtension:=.bz2 OR System.FileExtension:=.xz OR System.FileExtension:=.zst OR System.FileExtension:=.iso OR System.FileExtension:=.cab OR System.FileExtension:=.wim OR System.FileExtension:=.arj OR System.FileExtension:=.lzh) AND NOT System.Kind:=folder"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\04\DropTarget"; ValueType: string; ValueName: "CLSID"; ValueData: "{{761F60AD-FD45-4BDF-A123-08453C070004}"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070004}"; ValueType: string; ValueName: ""; ValueData: "Extract to folder"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\CLSID\{{761F60AD-FD45-4BDF-A123-08453C070004}\LocalServer32"; ValueType: string; ValueName: ""; ValueData: """{app}\SuperZip.exe"" --shell-4"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\05"; ValueType: string; ValueName: "MUIVerb"; ValueData: "Open in SuperZip"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\05"; ValueType: string; ValueName: "MultiSelectModel"; ValueData: "Single"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\05\command"; ValueType: string; ValueName: ""; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\AllFilesystemObjects\shell\SuperCompress\shell\05"; ValueType: string; ValueName: "AppliesTo"; ValueData: "(System.FileExtension:=.sz OR System.FileExtension:=.zip OR System.FileExtension:=.7z OR System.FileExtension:=.rar OR System.FileExtension:=.tar OR System.FileExtension:=.gz OR System.FileExtension:=.tgz OR System.FileExtension:=.bz2 OR System.FileExtension:=.xz OR System.FileExtension:=.zst OR System.FileExtension:=.iso OR System.FileExtension:=.cab OR System.FileExtension:=.wim OR System.FileExtension:=.arj OR System.FileExtension:=.lzh) AND NOT System.Kind:=folder"; Tasks: explorer
[Run]
Filename: "ms-settings:defaultapps"; Description: "Choose SuperZip for .zip in Windows Default Apps"; Flags: postinstall shellexec nowait skipifsilent
Filename: "{app}\SuperZip.exe"; Description: "Launch SuperZip"; Flags: postinstall nowait skipifsilent
Filename: "{app}\SuperZip.exe"; Flags: nowait skipifnotsilent; Check: IsSuperZipUpdate

[Code]
function IsSuperZipUpdate: Boolean;
begin
  Result := ExpandConstant('{param:SUPERZIPUPDATE|0}') = '1';
end;