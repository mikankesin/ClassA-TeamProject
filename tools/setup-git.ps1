# ============================================================
#  チームメンバー用 Git 初期設定スクリプト
#  クローン後に一度だけ実行してください:
#    powershell -ExecutionPolicy Bypass -File tools\setup-git.ps1
# ============================================================

$ErrorActionPreference = 'Stop'
$repoRoot = Split-Path -Parent $PSScriptRoot
Set-Location $repoRoot

Write-Host "== Git LFS ==" -ForegroundColor Cyan
git lfs version
if ($LASTEXITCODE -ne 0) {
    Write-Host "Git LFS が見つかりません。https://git-lfs.com からインストールしてください。" -ForegroundColor Red
    exit 1
}
git lfs install --local
git lfs pull

Write-Host "== UnityYAMLMerge (Smart Merge) ==" -ForegroundColor Cyan

# ProjectSettings/ProjectVersion.txt から使用中のUnityバージョンを読む
$version = $null
$versionFile = Join-Path $repoRoot 'ProjectSettings\ProjectVersion.txt'
if (Test-Path $versionFile) {
    $line = Select-String -Path $versionFile -Pattern '^m_EditorVersion:\s*(\S+)' | Select-Object -First 1
    if ($line) { $version = $line.Matches[0].Groups[1].Value }
}

$hubEditorRoots = @(
    "$env:ProgramFiles\Unity\Hub\Editor",
    "${env:ProgramFiles(x86)}\Unity\Hub\Editor"
) | Where-Object { $_ -and (Test-Path $_) }

$mergeTool = $null
foreach ($root in $hubEditorRoots) {
    if ($version) {
        $candidate = Join-Path $root "$version\Editor\Data\Tools\UnityYAMLMerge.exe"
        if (Test-Path $candidate) { $mergeTool = $candidate; break }
    }
}
if (-not $mergeTool) {
    # バージョン一致が無ければ、インストール済みのどれかを使う
    $mergeTool = $hubEditorRoots |
        ForEach-Object { Get-ChildItem $_ -Directory } |
        Sort-Object Name -Descending |
        ForEach-Object { Join-Path $_.FullName 'Editor\Data\Tools\UnityYAMLMerge.exe' } |
        Where-Object { Test-Path $_ } |
        Select-Object -First 1
}

if (-not $mergeTool) {
    Write-Host "UnityYAMLMerge.exe が見つかりませんでした。Unity Hub で Unity をインストールしてから再実行してください。" -ForegroundColor Yellow
    exit 1
}

$toolPath = $mergeTool -replace '\\', '/'
git config --local merge.unityyamlmerge.name "Unity SmartMerge (UnityYamlMerge)"
git config --local merge.unityyamlmerge.driver "`"$toolPath`" merge -h -p --force %O %B %A %A"
git config --local merge.unityyamlmerge.recursive binary
git config --local mergetool.unityyamlmerge.cmd "`"$toolPath`" merge -p `"`$BASE`" `"`$REMOTE`" `"`$LOCAL`" `"`$MERGED`""
git config --local mergetool.unityyamlmerge.trustExitCode false

# 改行コード: Windowsでチェックアウト時はCRLF、コミット時はLF
git config --local core.autocrlf true

Write-Host "設定完了: $toolPath" -ForegroundColor Green
