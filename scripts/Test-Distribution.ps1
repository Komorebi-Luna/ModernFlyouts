param([Parameter(Mandatory)][string]$Path)
$ErrorActionPreference='Stop'
Add-Type -AssemblyName System.IO.Compression.FileSystem
$machines=@{x64=0x8664;x86=0x014C;arm64=0xAA64;arm=0x01C4}
foreach ($arch in 'x64','x86','arm64','arm32'){
    $file=@(Get-ChildItem -LiteralPath $Path -Filter "*-$arch.msix")
    if ($file.Count -ne 1) {throw "Expected one $arch package"}
    $zip=[IO.Compression.ZipFile]::OpenRead($file[0].FullName)
    try{
        $reader=[IO.StreamReader]::new($zip.GetEntry('AppxManifest.xml').Open())
        try{[xml]$xml=$reader.ReadToEnd()}finally{$reader.Dispose()}
        $target=if($arch -eq 'arm32'){'arm'}else{$arch}
        $desktop=if($arch -eq 'arm32'){'x86'}else{$arch}
        $app=$xml.Package.Applications.Application
        if ($xml.Package.Identity.ProcessorArchitecture -ne $target -or $app.EntryPoint -ne 'ModernFlyouts.Manager.App' -or
            $app.Executable -ne 'ModernFlyouts.Manager.exe' -or $xml.Package.Dependencies.TargetDeviceFamily.MinVersion -ne '10.0.17134.0' -or
            $app.Extensions.Extension.FullTrustProcess.ParameterGroup.Parameters -notcontains '/settings') {throw "$arch manifest"}
        if ($zip.Entries | Where-Object Name -Match '\.(key|pfx|pem|p12)$') {throw 'Unexpected key material'}
        foreach ($item in 'AppxSignature.p7x','resources.pri','ModernFlyouts.dll','zh-CN/ModernFlyouts.resources.dll'){
            if (!$zip.GetEntry($item)) {throw "$arch missing $item"}
        }
        foreach ($item in 'ModernFlyouts.Manager.exe','ModernFlyouts.exe','coreclr.dll','wpfgfx_cor3.dll'){
            $stream=[IO.BinaryReader]::new($zip.GetEntry($item).Open())
            try{$data=$stream.ReadBytes(4096)}finally{$stream.Dispose()}
            $machine=[BitConverter]::ToUInt16($data,[BitConverter]::ToInt32($data,60)+4)
            $expected=if ($item -eq 'ModernFlyouts.Manager.exe'){$target}else{$desktop}
            if($machine -ne $machines[$expected]){throw "$arch $item $machine"}
        }
        "$arch | $($xml.Package.Identity.Version) | UWP $target | WPF $desktop | OK"
    }finally{$zip.Dispose()}
    & "$Path\Install.ps1" -CheckOnly -Architecture $arch
}