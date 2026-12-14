; Sticky42 installer — per-user, no admin rights required.
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif

[Setup]
AppId={{8F3A2C41-6B7D-4E9A-A1C2-5D4E6F7A8B9C}
AppName=Sticky42
AppVersion={#MyAppVersion}
AppPublisher=agentfortytwo
DefaultDirName={localappdata}\Programs\SimpleSticky
DefaultGroupName=Sticky42
DisableProgramGroupPage=yes
PrivilegesRequired=lowest
OutputDir=..\artifacts
OutputBaseFilename=SimpleSticky-Setup
Compression=lzma2
SolidCompression=yes
WizardStyle=modern
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
MinVersion=10.0
UninstallDisplayName=Sticky42
SetupIconFile=..\src\SimpleSticky\Assets\app.ico

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
Source: "..\publish\SimpleSticky.exe"; DestDir: "{app}"; Flags: ignoreversion

[Icons]
Name: "{autoprograms}\Sticky42"; Filename: "{app}\SimpleSticky.exe"
Name: "{autodesktop}\Sticky42"; Filename: "{app}\SimpleSticky.exe"; Tasks: desktopicon

[Run]
Filename: "{app}\SimpleSticky.exe"; Description: "{cm:LaunchProgram,Sticky42}"; Flags: nowait postinstall skipifsilent

; Note: uninstalling removes the program but intentionally keeps the user's
; stickies in %AppData%\SimpleSticky, so reinstalling restores them.
