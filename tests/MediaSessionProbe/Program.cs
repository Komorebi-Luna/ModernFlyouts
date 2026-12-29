using System;
using System.IO;
using System.Threading.Tasks;
using Windows.Media;
using Windows.Media.Control;
using Windows.Media.Playback;
using Windows.Storage;
using Windows.Storage.Streams;

// Publish a temporary SMTC session without opening a file or playing audio.
using var player = new MediaPlayer();
player.CommandManager.IsEnabled = false;
var controls = player.SystemMediaTransportControls;
controls.IsPlayEnabled = controls.IsPauseEnabled = true;
controls.IsNextEnabled = controls.IsPreviousEnabled = true;
controls.IsEnabled = true;
var display = controls.DisplayUpdater;
display.Type = MediaPlaybackType.Music;
display.MusicProperties.Title = args.Length > 1 ? args[1] : "Night Train";
display.MusicProperties.Artist = "ModernFlyouts Test";
var artwork = Path.GetFullPath("ModernFlyouts/Assets/Images/ModernFlyouts_256.png");
if (File.Exists(artwork))
    display.Thumbnail = RandomAccessStreamReference.CreateFromFile(await StorageFile.GetFileFromPathAsync(artwork));
display.Update();
controls.ButtonPressed += (_, args) =>
{
    Console.WriteLine(args.Button);
    if (args.Button == SystemMediaTransportControlsButton.Pause)
        controls.PlaybackStatus = MediaPlaybackStatus.Paused;
    if (args.Button == SystemMediaTransportControlsButton.Play)
        controls.PlaybackStatus = MediaPlaybackStatus.Playing;
};
controls.PlaybackStatus = MediaPlaybackStatus.Playing;
await Task.Delay(1000);
var manager = await GlobalSystemMediaTransportControlsSessionManager.RequestAsync();
Console.WriteLine($"Sessions: {manager.GetSessions().Count}");
var duration = args.Length > 0 ? int.Parse(args[0]) : 90;
string lastTitle = null;
for (var i = 0; i < duration; i++)
{
    var current = manager.GetCurrentSession();
    if (current != null)
    {
        try
        {
            var info = await current.TryGetMediaPropertiesAsync();
            if (info?.Artist == "ModernFlyouts Test" && info.Title != lastTitle)
            {
                lastTitle = info.Title;
                Console.WriteLine($"Current test session: {lastTitle}");
            }
        }
        catch (System.Runtime.InteropServices.COMException) { }
    }
    await Task.Delay(1000);
}
controls.IsEnabled = false;
