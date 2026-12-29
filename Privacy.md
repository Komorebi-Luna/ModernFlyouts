# Privacy in the Komorebi-Luna fork

The app reads Windows audio levels, media session metadata and key events to display and control the flyout. The fork does not include App Center analytics or crash reporting.

The unpackaged app stores preferences in `%LOCALAPPDATA%\Komorebi-Luna\ModernFlyouts\settings.json`. This includes options such as language, the selected display and the position of the panel. The app does not write song titles or keystrokes to that file. Packaged builds use Windows application settings.
