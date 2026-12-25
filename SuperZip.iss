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
Source: "publish\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs; Excludes: "*.pdb"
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
Root: HKCU; Subkey: "Software\Classes\Directory\shell\SuperZip.Pack"; ValueType: string; ValueData: "Compress to ZIP with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\Directory\shell\SuperZip.Pack"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\Directory\shell\SuperZip.Pack\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --zip ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\*\shell\SuperZip.Pack"; ValueType: string; ValueData: "Compress to ZIP with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\*\shell\SuperZip.Pack"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\*\shell\SuperZip.Pack\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --zip ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.zip\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".zip"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zip\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.7z\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".7z"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.7z\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.rar\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".rar"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.rar\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.tar\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".tar"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tar\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.gz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".gz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.gz\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.tgz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".tgz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.tgz\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.bz2\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".bz2"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.bz2\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.xz\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".xz"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.xz\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.zst\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".zst"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.zst\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.iso\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".iso"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.iso\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.cab\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".cab"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.cab\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.wim\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".wim"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.wim\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.arj\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".arj"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.arj\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\.lzh\OpenWithProgids"; ValueType: string; ValueData: ""; ValueName: "Pulseware.SuperZip"; Flags: uninsdeletevalue
Root: HKCU; Subkey: "Software\Pulseware\SuperZip\Capabilities\FileAssociations"; ValueType: string; ValueName: ".lzh"; ValueData: "Pulseware.SuperZip"
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Open"; ValueType: string; ValueData: "Open with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Open"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Open\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" ""%1"""; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Extract"; ValueType: string; ValueData: "Extract to folder with SuperZip"; Flags: uninsdeletekey; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Extract"; ValueType: string; ValueName: "Icon"; ValueData: """{app}\SuperZip.exe"",0"; Tasks: explorer
Root: HKCU; Subkey: "Software\Classes\SystemFileAssociations\.lzh\shell\SuperZip.Extract\command"; ValueType: string; ValueData: """{app}\SuperZip.exe"" --extract ""%1"""; Tasks: explorer
[Run]
Filename: "ms-settings:defaultapps"; Description: "Choose SuperZip for .zip in Windows Default Apps"; Flags: postinstall shellexec nowait skipifsilent
Filename: "{app}\SuperZip.exe"; Description: "Launch SuperZip"; Flags: postinstall nowait skipifsilent

