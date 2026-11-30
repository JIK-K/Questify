# Questify

날짜별 할 일을 관리하는 Windows 데스크톱 앱 (WPF · .NET 10 · SQLite)

## 기능
- 날짜 이동: `‹` `›` 버튼, 날짜를 눌러 달력 선택, `오늘` 버튼
- 할 일 추가 / 수정(카드 더블클릭) / 삭제(마우스 올리면 ✕) / 완료 체크
- 필터: 전체 · 남음 · 완료, 진행률 바
- 메뉴(☰): 완료된 할 일 정리, 항상 위에 표시, 데이터 폴더 열기
- 단축키: `Ctrl+N` 추가, `Ctrl+T` 오늘, `Alt+←/→` 날짜 이동, `Ctrl+1/2/3` 필터

데이터는 `%AppData%\Questify\Questify.db` 에 저장됩니다. 앱을 삭제해도 데이터는 남습니다(삭제 시 선택 가능).

## 개발
```powershell
cd Questify
dotnet run
```

DB 스키마를 바꿨다면 마이그레이션을 추가합니다. 앱이 시작할 때 자동 적용됩니다.
```powershell
cd Questify
dotnet ef migrations add <이름> --output-dir Data/Migrations
```

## 배포 (설치 파일 만들기)
필요: [Inno Setup 6](https://jrsoftware.org/isdl.php)

```powershell
powershell -ExecutionPolicy Bypass -File build\build-installer.ps1
```

→ `dist\Questify-Setup-<버전>.exe` 생성. .NET 런타임이 포함되어 있어 받는 PC에 아무것도 설치할 필요가 없습니다.
관리자 권한 없이 설치되며, 새 버전 설치 파일을 실행하면 그대로 업데이트됩니다.

버전은 `Questify/Questify.csproj` 의 `<Version>` 한 곳에서 관리합니다.
