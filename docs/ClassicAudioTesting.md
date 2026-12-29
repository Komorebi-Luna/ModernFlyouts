# Classic audio regression checks

Use an interactive Windows 11 desktop with the .NET 9 SDK. Exit any other copy of ModernFlyouts and close unrelated media sessions. Launch the unpackaged app, wait for the tray icon, then run the following from the repository root.

```powershell
dotnet run --project tests/MediaSessionProbe
```

The probe creates a 90-second Windows media session without playing audio. It reports button events and the selected test session. Optional arguments specify the duration in seconds and the title.

| Check | Expected result |
| --- | --- |
| Press volume down with the probe running | One upper-left panel shows volume, Night Train, ModernFlyouts Test and the project logo. The lower system flyout disappears. |
| Click Pause, Play, Next and Previous | The probe receives each command once and the play icon follows the reported state. |
| Start a second probe in another terminal with `dotnet run --project tests/MediaSessionProbe -- 120 Second` | The displayed title follows the current Windows session. When the first probe expires, the remaining session is usable. |
| Wait for both probes to close and press a volume key | Only the volume panel appears. |
| Turn off the classic layout, exit, reopen and press a volume key | The modern layout stays selected. Turn the switch back on to restore classic mode. |
| Choose Windows Default or exit the app and press a volume key | Windows displays its native volume flyout again. |
| Stop pressing keys and move the pointer away | The flyout closes after its configured timeout. |

Additional release checks include different DPI settings, multiple monitors, Explorer restarts, Bluetooth controls, and the older Windows 10/11 21H2 host. These require separate environments or devices.
