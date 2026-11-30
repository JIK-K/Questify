; Questify 설치 파일 스크립트 (Inno Setup 6)
; 직접 실행하지 말고 build\build-installer.ps1 을 사용하세요. (게시 후 버전을 넘겨줌)

#ifndef AppVersion
  #define AppVersion "1.0.0"
#endif
#ifndef PublishDir
  #define PublishDir "..\publish\win-x64"
#endif

#define AppName "Questify"
#define AppExeName "Questify.exe"

[Setup]
; AppId는 업데이트 설치를 같은 앱으로 인식하는 기준이므로 절대 바꾸지 마세요.
AppId={{6B0C4E1A-5D3F-4F7B-9A2E-3C8D1F0B7E42}
AppName={#AppName}
AppVersion={#AppVersion}
AppVerName={#AppName} {#AppVersion}
AppPublisher=Questify
DefaultDirName={autopf}\{#AppName}
DefaultGroupName={#AppName}
DisableProgramGroupPage=yes
; 관리자 권한 없이 사용자 계정에 설치 (UAC 창 없음). 설치 시 '모든 사용자' 선택도 가능.
PrivilegesRequired=lowest
PrivilegesRequiredOverridesAllowed=dialog
ArchitecturesAllowed=x64compatible
ArchitecturesInstallIn64BitMode=x64compatible
OutputDir=..\dist
OutputBaseFilename=Questify-Setup-{#AppVersion}
SetupIconFile=..\Questify\Assets\Questify.ico
UninstallDisplayIcon={app}\{#AppExeName}
UninstallDisplayName={#AppName}
Compression=lzma2/max
SolidCompression=yes
WizardStyle=modern
; 실행 중인 Questify가 있으면 닫으라고 안내 (App.xaml.cs 의 Mutex 이름과 같아야 함)
AppMutex=Questify.SingleInstance
CloseApplications=yes

[Languages]
Name: "korean"; MessagesFile: "compiler:Languages\Korean.isl"

[Tasks]
Name: "desktopicon"; Description: "{cm:CreateDesktopIcon}"; GroupDescription: "{cm:AdditionalIcons}"
Name: "startup"; Description: "Windows 시작 시 자동 실행"; GroupDescription: "기타:"; Flags: unchecked

[Files]
Source: "{#PublishDir}\*"; DestDir: "{app}"; Flags: ignoreversion recursesubdirs createallsubdirs

[Icons]
Name: "{autoprograms}\{#AppName}"; Filename: "{app}\{#AppExeName}"
Name: "{autodesktop}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: desktopicon
Name: "{userstartup}\{#AppName}"; Filename: "{app}\{#AppExeName}"; Tasks: startup

[Run]
Filename: "{app}\{#AppExeName}"; Description: "{cm:LaunchProgram,{#AppName}}"; Flags: nowait postinstall skipifsilent

[Code]
// 제거할 때 할 일 데이터(%AppData%\Questify)도 지울지 묻는다. 기본은 보존.
procedure CurUninstallStepChanged(CurUninstallStep: TUninstallStep);
var
  DataDir: string;
begin
  if CurUninstallStep = usPostUninstall then
  begin
    DataDir := ExpandConstant('{userappdata}\Questify');
    if DirExists(DataDir) and not UninstallSilent then
      if MsgBox('저장된 할 일 데이터도 삭제할까요?' + #13#10 + '(' + DataDir + ')',
                mbConfirmation, MB_YESNO or MB_DEFBUTTON2) = IDYES then
        DelTree(DataDir, True, True, True);
  end;
end;
