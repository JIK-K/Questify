# Questify 배포 빌드 스크립트
#   1) Release 게시 (.NET 런타임 포함, 64비트)
#   2) Inno Setup으로 설치 파일 생성 -> dist\Questify-Setup-<버전>.exe
#
# 사용법 (Questify 폴더에서):
#   powershell -ExecutionPolicy Bypass -File build\build-installer.ps1
# 버전 올리기: Questify\Questify.csproj 의 <Version> 값만 바꾸면 됩니다.

$ErrorActionPreference = 'Stop'
$root = Resolve-Path (Join-Path $PSScriptRoot '..')
$project = Join-Path $root 'Questify\Questify.csproj'
$publishDir = Join-Path $root 'publish\win-x64'
$iss = Join-Path $root 'installer\Questify.iss'

# 버전 읽기
[xml]$csproj = Get-Content $project -Encoding UTF8
$version = ($csproj.Project.PropertyGroup | Where-Object { $_.Version } | Select-Object -First 1).Version
if (-not $version) { throw 'csproj에서 <Version>을 찾지 못했습니다.' }
Write-Host "== Questify $version 빌드 ==" -ForegroundColor Cyan

# Inno Setup 컴파일러 찾기
$iscc = @(
    "${env:ProgramFiles(x86)}\Inno Setup 6\ISCC.exe",
    "$env:ProgramFiles\Inno Setup 6\ISCC.exe",
    "$env:LOCALAPPDATA\Programs\Inno Setup 6\ISCC.exe"
) | Where-Object { Test-Path $_ } | Select-Object -First 1
if (-not $iscc) { throw 'Inno Setup 6이 없습니다. https://jrsoftware.org/isdl.php 에서 설치하세요.' }

# 1) 게시
if (Test-Path $publishDir) { Remove-Item -Recurse -Force $publishDir }
dotnet publish $project -c Release -r win-x64 --self-contained true -o $publishDir
if ($LASTEXITCODE -ne 0) { throw 'dotnet publish 실패' }

# 2) 설치 파일
& $iscc "/DAppVersion=$version" "/DPublishDir=$publishDir" $iss
if ($LASTEXITCODE -ne 0) { throw 'Inno Setup 컴파일 실패' }

$setup = Join-Path $root "dist\Questify-Setup-$version.exe"
Write-Host ''
Write-Host "완료: $setup" -ForegroundColor Green
