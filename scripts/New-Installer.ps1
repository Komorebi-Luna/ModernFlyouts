[CmdletBinding()]
param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference = 'Stop'
$root = Split-Path -Parent $PSScriptRoot
$version = ([xml](Get-Content "$root/Directory.Build.props" -Raw)).Project.PropertyGroup.Version
$manifest = [xml](Get-Content "$root/ModernFlyouts.Package/Package.appxmanifest" -Raw)
$baseName = "ModernFlyouts-$version"
$dir = (Resolve-Path -LiteralPath $Path).Path
$cert = [Security.Cryptography.X509Certificates.X509Certificate2]::new("$dir\$baseName.cer")
if ($cert.Subject -ne $manifest.Package.Identity.Publisher -or $cert.HasPrivateKey) { throw 'Unexpected certificate.' }
$template = [IO.File]::ReadAllText("$PSScriptRoot/Install.ps1.in").Replace('@CERT@',$cert.Thumbprint).Replace('@BASE@',$baseName).Replace('@VERSION@',$manifest.Package.Identity.Version)
foreach ($arch in 'x86','x64','arm32','arm64') {
    $msix = "$dir\$baseName-$arch.msix"
    $sig = Get-AuthenticodeSignature -LiteralPath $msix
    if ($sig.SignerCertificate.Thumbprint -ne $cert.Thumbprint -or $sig.Status -in 'HashMismatch','NotSigned') { throw "$arch signature mismatch" }
    $template = $template.Replace('@'+$arch.ToUpperInvariant()+'@',(Get-FileHash -LiteralPath $msix).Hash)
}
[IO.File]::WriteAllText("$dir\Install.ps1",$template,[Text.UTF8Encoding]::new($true))
Copy-Item -LiteralPath "$PSScriptRoot/Install.cmd" -Destination $dir -Force
