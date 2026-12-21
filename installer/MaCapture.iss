[Setup]
AppId=Trucabule.MaCapture
AppName=Ma Capture
AppVersion={#LabelVersion}
AppPublisher=Trucabule
VersionInfoVersion={#NumericVersion}
VersionInfoProductVersion={#NumericVersion}
VersionInfoProductTextVersion={#LabelVersion}
VersionInfoTextVersion={#LabelVersion}
DefaultDirName={localappdata}\Programs\MaCapture
PrivilegesRequired=lowest
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
DisableProgramGroupPage=yes
DisableDirPage=yes
DisableWelcomePage=no
DisableFinishedPage=no
UsePreviousTasks=yes
AppMutex=Local\McSkys.MaCapture
CloseApplications=no
SetupIconFile=Iris\Windows\MaCapture.ico
UninstallDisplayIcon={app}\MaCapture.exe
WizardStyle=modern
WizardImageFile=Iris\Assistant\Peche-*.png
WizardSmallImageFile=Iris\Assistant\Iris-*.png
LicenseFile=Notice.txt
Compression=lzma2/fast
SolidCompression=yes
OutputBaseFilename=MaCapture Setup

[Languages]
Name: "fr"; MessagesFile: "compiler:Languages\French.isl"

[Messages]
FinishedLabel=L'installation de [name] est terminée. Vous pouvez ouvrir l'application depuis le menu Démarrer.

[Tasks]
Name: "desktopicon"; Description: "Créer un raccourci sur le Bureau"

[Files]
Source: "{#Payload}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs
Source: "Notice.txt"; DestDir: "{app}"; Flags: ignoreversion
Source: "Apache-2.0.txt"; DestDir: "{app}\Licences"; Flags: ignoreversion

[InstallDelete]
Type: files; Name: "{userdesktop}\Ma Capture.lnk"; Tasks: not desktopicon

[Icons]
Name: "{userprograms}\Ma Capture"; Filename: "{app}\MaCapture.exe"
Name: "{userdesktop}\Ma Capture"; Filename: "{app}\MaCapture.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\MaCapture.exe"; Description: "Lancer Ma Capture"; Flags: postinstall nowait skipifsilent
