# Run with PowerShell 7 on Windows and the .NET 9 SDK.
[CmdletBinding()]
param()

$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$version = ([xml](Get-Content -Raw (Join-Path $root 'Directory.Build.props'))).Project.PropertyGroup.Version
$name = "ModernFlyouts-$version-win-x64"
$artifacts = Join-Path $root 'artifacts'
$stage = Join-Path $artifacts ([guid]::NewGuid().ToString('N'))
$output = Join-Path $stage $name
$archive = Join-Path $artifacts "$name.zip"

dotnet publish (Join-Path $root 'ModernFlyouts/ModernFlyouts.csproj') -c Release -r win-x64 `
    -p:Platform=x64 -p:RuntimeIdentifiers=win-x64 -p:DebugType=None --self-contained true -o $output
if ($LASTEXITCODE -ne 0) { throw 'Desktop publish failed.' }

foreach ($file in 'LICENSE', 'NOTICE.md', 'DISCLAIMER.md', 'Privacy.md', 'docs/release_notes.md', 'docs/Portable.md') {
    Copy-Item -LiteralPath (Join-Path $root $file) -Destination $output
}
[System.IO.Compression.ZipFile]::CreateFromDirectory($output, (Join-Path $stage "$name.zip"),
    [System.IO.Compression.CompressionLevel]::Optimal, $true)
Move-Item -LiteralPath (Join-Path $stage "$name.zip") -Destination $archive -Force
$hash = (Get-FileHash -LiteralPath $archive -Algorithm SHA256).Hash.ToLowerInvariant()
"$hash  $name.zip" | Set-Content -Encoding ascii -LiteralPath "$archive.sha256"
Write-Output $archive
Write-Output $hash
