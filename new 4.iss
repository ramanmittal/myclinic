; Script for MyClinic App - Inno Setup
; Includes silent Access Database Engine install (32-bit), ProgramData files, permissions

#define MyAppName "MyClinic"
#define MyAppVersion "1.5"
#define MyAppPublisher "Raman"
#define MyAppExeName "MyClinicApp.exe"

[Setup]
AppId={{B305AD2F-F72E-4911-9D96-4A7DAC9C8C85}
AppName={#MyAppName}
AppVersion={#MyAppVersion}
AppPublisher={#MyAppPublisher}
DefaultDirName={autopf}\{#MyAppName}
UninstallDisplayIcon={app}\{#MyAppExeName}
ChangesAssociations=yes
DisableProgramGroupPage=yes
OutputBaseFilename=mysetup
SetupIconFile=C:\Users\garis\source\repos\shanu\app.ico
SolidCompression=yes
WizardStyle=modern
Compression=lzma2

[Dirs]
Name: "{commonappdata}\MyClinic"; Permissions: users-modify

[Languages]
Name: "english"; MessagesFile: "compiler:Default.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"; Flags: unchecked

[Files]
; Main app files from build output
Source: "C:\Users\garis\source\repos\shanu\bin\Release\net40\{#MyAppExeName}"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\garis\source\repos\shanu\bin\Release\net40\McA.xml"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\garis\source\repos\shanu\bin\Release\net40\MyClinic.MDB"; DestDir: "{app}"; Flags: ignoreversion
Source: "C:\Users\garis\source\repos\shanu\bin\Release\net40\MyClinicApp.exe.config"; DestDir: "{app}"; Flags: ignoreversion

; Templates (.docx) to ProgramData
Source: "C:\Users\garis\source\repos\shanu\Templates\*"; DestDir: "{commonappdata}\MyClinic"; Flags: ignoreversion onlyifdoesntexist recursesubdirs

; Access Database Engine 64-bit (since Prefer 64-bit is checked)
;Source: "C:\InnoFiles\aceengine32.exe"; DestDir: "{tmp}"; Flags: deleteafterinstall nocompression

[Icons]
Name: "{autoprograms}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"
Name: "{autodesktop}\{#MyAppName}"; Filename: "{app}\{#MyAppExeName}"; Tasks: desktopicon

[Run]
; Silent install Access Engine if missing (runs early)
;Filename: "{tmp}\accessdatabaseengine.exe"; Parameters: "/quiet /norestart /passive"; WorkingDir: "{tmp}"; Flags: waituntilterminated; StatusMsg: "Installing required database support..."; Check: NeedsAccessEngine

; Optional: Launch app after install (keep if you want)
Filename: "{app}\{#MyAppExeName}"; Description: "{cm:LaunchProgram,{#StringChange(MyAppName, '&', '&&')}}"; Flags: nowait postinstall skipifsilent

[Registry]
; Your file association entries (unchanged)
Root: HKA; Subkey: "Software\Classes\.myp\OpenWithProgids"; ValueType: string; ValueName: "MyClinicFile"; ValueData: ""; Flags: uninsdeletevalue
Root: HKA; Subkey: "Software\Classes\MyClinicFile"; ValueType: string; ValueName: ""; ValueData: "MyClinic File"; Flags: uninsdeletekey
Root: HKA; Subkey: "Software\Classes\MyClinicFile\DefaultIcon"; ValueType: string; ValueName: ""; ValueData: "{app}\{#MyAppExeName},0"
Root: HKA; Subkey: "Software\Classes\MyClinicFile\shell\open\command"; ValueType: string; ValueName: ""; ValueData: """{app}\{#MyAppExeName}"" ""%1"""

[Code]
function NeedsAccessEngine: Boolean;
var
  Success: Boolean;
begin
  // Check if ACE provider is registered
  Success := RegKeyExists(HKEY_CLASSES_ROOT, 'Microsoft.ACE.OLEDB.12.0');
  Result := not Success;
end;

procedure CurStepChanged(CurStep: TSetupStep);
var
  ResultCode: Integer;
begin
  if CurStep = ssPostInstall then
  begin
    // Optional: Force recursive modify permissions on ProgramData folder
    Exec('cmd.exe', '/C icacls "{commonappdata}\MyClinic" /grant Users:(OI)(CI)(M) /T', '', SW_HIDE, ewWaitUntilTerminated, ResultCode);
  end;
end;