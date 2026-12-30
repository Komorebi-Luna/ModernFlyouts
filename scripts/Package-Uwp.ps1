# Run on Windows with the x64 C++ toolchain, Windows SDK and .NET 9 SDK.
[CmdletBinding()]
param(
    [Parameter(Mandatory)][string]$Thumbprint,
    [ValidateSet('x64','x86','arm64','arm')][string]$Architecture='x64',
    [string]$DesktopPath,
    [string]$LauncherPath,
    [string]$OutputPath,
    [string]$SdkBin
)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$bin = $SdkBin
if (!$bin) {
$tools = Get-ChildItem "${env:ProgramFiles(x86)}\Windows Kits\10\bin" -Directory |
    Where-Object { $_.Name -like '10.0.*' -and (Test-Path "$($_.FullName)\x64\makeappx.exe") } |
    Sort-Object { [version]$_.Name } -Descending | Select-Object -First 1
if (!$tools) { throw 'Install the Windows 10 or 11 SDK.' }
$bin = Join-Path $tools.FullName 'x64'
}
# ARM32 is a native UWP entry point on legacy Windows on Arm desktops.
# .NET WPF has no win-arm runtime. The companion uses Windows x86 emulation.
$desktopArch = if ($Architecture -eq 'arm') {'x86'} else {$Architecture}
if (!$LauncherPath) { $LauncherPath = "$root/artifacts/manager/ModernFlyouts.Manager.exe" }
$work = Join-Path $root "artifacts/package-$([guid]::NewGuid().ToString('N'))"
$layout = Join-Path $work 'layout'
$out = Join-Path $root 'artifacts/msix'
New-Item -ItemType Directory -Path $layout,$out -Force | Out-Null
$manifest = Join-Path $layout 'AppxManifest.xml'
[xml]$app = Get-Content -LiteralPath "$root/ModernFlyouts.Package/Package.appxmanifest" -Raw
$app.Package.Identity.SetAttribute('ProcessorArchitecture', $Architecture)
$app.Save($manifest)
Copy-Item "$root/ModernFlyouts.Package/Images" -Destination $layout -Recurse
Copy-Item "$root/ModernFlyouts.Package/Strings" -Destination $layout -Recurse
& "$bin/makepri.exe" createconfig /cf "$work/pri.xml" /dq en-US /o
if ($LASTEXITCODE) { throw 'Could not create the resource index configuration.' }
& "$bin/makepri.exe" new /pr $layout /cf "$work/pri.xml" /mn $manifest /of "$layout/resources.pri" /o
if ($LASTEXITCODE) { throw 'Resource indexing failed.' }

if ($DesktopPath) {
    Copy-Item "$DesktopPath/*" -Destination $layout -Recurse
} else {
    dotnet publish "$root/ModernFlyouts/ModernFlyouts.csproj" -c Release -r win-$desktopArch --self-contained true `
        "-p:Platform=$desktopArch" "-p:RuntimeIdentifiers=win-$desktopArch" -p:DebugType=None -p:PublishSingleFile=false -p:PublishReadyToRun=false -o $layout
    if ($LASTEXITCODE) { throw 'Desktop publish failed.' }
}
Copy-Item -LiteralPath $LauncherPath -Destination $layout
$machines = @{x86=0x014c; x64=0x8664; arm=0x01c4; arm64=0xaa64}
foreach ($item in 'ModernFlyouts.Manager.exe','ModernFlyouts.exe','coreclr.dll') {
    $bytes = [IO.File]::ReadAllBytes("$layout/$item")
    $machine = [BitConverter]::ToUInt16($bytes, [BitConverter]::ToInt32($bytes,60)+4)
    $expected = if ($item -eq 'ModernFlyouts.Manager.exe') {$Architecture} else {$desktopArch}
    if ($machine -ne $machines[$expected]) { throw "Wrong architecture for $item (expected $expected)" }
}
foreach ($file in 'LICENSE', 'NOTICE.md', 'Privacy.md', 'DISCLAIMER.md', 'docs/release_notes.md') {
    Copy-Item -LiteralPath (Join-Path $root $file) -Destination $layout
}
$package = if ($OutputPath) {$OutputPath} else {Join-Path $out 'ModernFlyouts.msix'}
& "$bin/makeappx.exe" pack /d $layout /p $package /o
if ($LASTEXITCODE) { throw 'Package validation failed.' }
& "$bin/signtool.exe" sign /fd SHA256 /sha1 $Thumbprint /s My $package
if ($LASTEXITCODE) { throw 'Signing failed.' }
