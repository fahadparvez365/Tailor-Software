#define MyAppName "Rubab Tailors"
#define MyAppVersion "1.0"
#define MyAppExeName "Rubab_Tailors.exe"
#define SourceDir "E:\Rubab_Tailors\Rubab_Tailors\bin\Release\net10.0-windows\win-x64\publish"

[Setup]
AppId={{A1B2C3D4-E5F6-7890-ABCD-EF1234567890}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher=Rubab Tailors
DefaultDirName={autopf}\Rubab_Tailors
DefaultGroupName={#MyAppName}
OutputDir=E:\Rubab_Tailors\Installer
OutputBaseFilename=RubabTailors_Setup_v1.0
SetupIconFile=E:\Rubab_Tailors\Rubab_Tailors\tailor.ico
UninstallDisplayIcon={app}\{#MyAppExeName}
Compression=lzma2 
SolidCompression=yes
WizardStyle=modern
PrivilegesRequired=lowest
DisableProgramGroupPage=yes

[Tasks]
Name: desktopicon; Description: "Desktop par shortcut banao"

[Files]
Source: "{#SourceDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs
Source: "E:\Rubab_Tailors\Rubab_Tailors\tailor_database.db"; DestDir: "{app}"; Flags: ignoreversion onlyifdoesntexist

[Icons]
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon
Name: "{group}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{group}\Uninstall {#MyAppName}"; Filename: "{uninstallexe}"

[Run]
Filename: "{app}\{#MyAppExeName}"; Description: "Rubab Tailors abhi chalao"; Flags: nowait postinstall skipifsilent
