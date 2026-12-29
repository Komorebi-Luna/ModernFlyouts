# Run on Windows with the x64 C++ toolchain, Windows SDK and .NET 9 SDK.
[CmdletBinding()]
param([Parameter(Mandatory)][string]$Thumbprint)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$tools = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Directory |
    Where-Object { $_.Name -like '10.0.*' -and (Test-Path "$($_.FullName)\x64\makeappx.exe") } |
    Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
if (!$tools) { throw 'Install the Windows 10 or 11 SDK.' }
$bin = Join-Path $tools.FullName 'x64'
$work = Join-Path $root "artifacts/package-$([guid]::NewGuid().ToString('N'))"
$layout = Join-Path $work 'layout'
$out = Join-Path $root 'artifacts/msix'
New-Item -ItemType Directory -Path $layout,$out -Force | Out-Null
$manifest = Join-Path $layout 'AppxManifest.xml'
[xml]$app = Get-Content -LiteralPath "$root/ModernFlyouts.Package/Package.appxmanifest" -Raw
$app.Package.Identity.SetAttribute('ProcessorArchitecture', 'x64')
$app.Save($manifest)
Copy-Item "$root/ModernFlyouts.Package/Images" -Destination $layout -Recurse
Copy-Item "$root/ModernFlyouts.Package/Strings" -Destination $layout -Recurse
& "$bin/makepri.exe" createconfig /cf "$work/pri.xml" /dq en-US /o
if ($LASTEXITCODE) { throw 'Could not create the resource index configuration.' }
& "$bin/makepri.exe" new /pr $layout /cf "$work/pri.xml" /mn $manifest /of "$layout/resources.pri" /o
if ($LASTEXITCODE) { throw 'Resource indexing failed.' }

dotnet publish "$root/ModernFlyouts/ModernFlyouts.csproj" -c Release -r win-x64 --self-contained true `
    -p:Platform=x64 -p:RuntimeIdentifiers=win-x64 -p:DebugType=None -p:PublishSingleFile=false -o $layout
if ($LASTEXITCODE) { throw 'Desktop publish failed.' }
Copy-Item "$root/artifacts/manager/ModernFlyouts.Manager.exe" -Destination $layout
foreach ($file in 'LICENSE', 'NOTICE.md', 'Privacy.md', 'DISCLAIMER.md', 'docs/release_notes.md') {
    Copy-Item -LiteralPath (Join-Path $root $file) -Destination $layout
}
$package = Join-Path $out 'ModernFlyouts.msix'
& "$bin/makeappx.exe" pack /d $layout /p $package /o
if ($LASTEXITCODE) { throw 'Package validation failed.' }
& "$bin/signtool.exe" sign /fd SHA256 /sha1 $Thumbprint /s My $package
if ($LASTEXITCODE) { throw 'Signing failed.' }
