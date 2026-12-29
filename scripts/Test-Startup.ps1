# Run on a clean runner with no existing application instance.
param([Parameter(Mandatory)][string]$Executable)
$ErrorActionPreference = 'Stop'
if (Get-Process ModernFlyouts -ErrorAction SilentlyContinue) {
    throw 'An instance is already running. Skipping startup test.'
}
$exe = (Resolve-Path -LiteralPath $Executable).Path
Write-Output ([Environment]::OSVersion.VersionString)
$app = Start-Process -FilePath $exe -ArgumentList '/settings' -PassThru -WindowStyle Hidden
try {
    for ($i = 0; $i -lt 60; $i++) {
        Start-Sleep -Milliseconds 500
        $app.Refresh()
        if ($app.HasExited) { throw "Exited during initialization ($($app.ExitCode))" }
        if ($app.MainWindowHandle -ne 0) { break }
    }
    if (!$app.MainWindowHandle) { throw 'No settings window was created.' }
    foreach ($arg in '/win11', '/modern', '/none', '/system', '/win10') {
        $client = Start-Process -FilePath $exe -ArgumentList $arg -PassThru -WindowStyle Hidden
        if (!$client.WaitForExit(10000) -or $client.ExitCode -ne 0) { throw "Failed to send $arg" }
        Start-Sleep -Milliseconds 450
        if ($app.HasExited) { throw "Unexpected exit after $arg" }
    }
    Write-Output "Opened settings and dispatched all five modes."
}
finally {
    if (!$app.HasExited) {
        Start-Process -FilePath $exe -ArgumentList '/exit-safe' -WindowStyle Hidden -Wait
        if (!$app.WaitForExit(8000)) { throw 'Exit command timed out.' }
    }
    if ($app.ExitCode -ne 0) {
        Get-Content "$env:LOCALAPPDATA/Komorebi-Luna/ModernFlyouts/last-error.log" -ErrorAction SilentlyContinue
        throw "Unexpected exit code $($app.ExitCode)"
    }
}
