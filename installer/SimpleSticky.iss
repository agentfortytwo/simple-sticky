; Sticky42 installer — per-user, no admin rights required.
#ifndef MyAppVersion
  #define MyAppVersion "0.1.0"
#endif

[Setup]
AppId={{8F3A2C41-6B7D-4E9A-A1C2-5D4E6F7A8B9C}
AppName=Sticky42
AppVersion={#MyAppVersion}
AppPublisher=AgentFortyTwo
AppPublisherURL=https://www.agentfortytwo.com/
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

[Registry]
; Remove the autostart entry the app may have created.
Root: HKCU; Subkey: "Software\Microsoft\Windows\CurrentVersion\Run"; ValueName: "SimpleSticky"; Flags: uninsdeletevalue

[Code]
// The user stays in control of their data: uninstalling deletes the
// stickies by default, but the user can explicitly choose to keep them.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  DataDir: string;
  DeleteData: Boolean;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    DataDir := ExpandConstant('{userappdata}\SimpleSticky');
    if DirExists(DataDir) then
    begin
      if UninstallSilent then
        DeleteData := True
      else
        DeleteData := MsgBox(
          'Delete your Sticky42 notes and settings as well?' + #13#10#13#10 +
          'Choose Yes to remove all stickies from this PC.' + #13#10 +
          'Choose No to keep them for a later reinstall.',
          mbConfirmation, MB_YESNO or MB_DEFBUTTON1) = IDYES;
      if DeleteData then
        DelTree(DataDir, True, True, True);
    end;
  end;
end;
