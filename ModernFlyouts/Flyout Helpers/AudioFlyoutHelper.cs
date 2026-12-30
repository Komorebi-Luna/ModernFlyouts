using CommunityToolkit.Mvvm.Input;
using ModernFlyouts.Controls;
using ModernFlyouts.Core.Media.Control;
using ModernFlyouts.Core.Utilities;
using ModernFlyouts.Helpers;
using ModernFlyouts.Utilities;
using NAudio.CoreAudioApi;
using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Data;
using System.Windows.Input;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace ModernFlyouts
{
    public class AudioFlyoutHelper : FlyoutHelperBase
    {
        private AudioDeviceNotificationClient client;
        private MMDeviceEnumerator enumerator;
        private MMDevice device;
        private VolumeControl volumeControl;
        private SessionsPanel sessionsPanel;
        private TextBlock noDeviceMessageBlock;
        private MediaSessionManager sessionManager;
        private bool isVolumeFlyout = true;

        #region Properties

        public bool UseClassicLayout => FlyoutHandler.Instance.DefaultFlyout == DefaultFlyout.Windows10;
        public bool UseCompactLayout => FlyoutHandler.Instance.DefaultFlyout == DefaultFlyout.Windows11
            && !OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22000);

        internal void RefreshLayout()
        {
            OnPropertyChanged(nameof(UseClassicLayout));
            OnPropertyChanged(nameof(UseCompactLayout));
        }

        public MediaSession ActiveSession => sessionManager.CurrentMediaSession
            ?? sessionManager.MediaSessions.FirstOrDefault();

        public double Volume
        {
            get => volumeControl.VolumeSlider.Value;
            set => volumeControl.VolumeSlider.Value = value;
        }

        public string VolumeGlyph => volumeControl.VolumeGlyph.Glyph;

        public bool IsMuted { get; private set; }

        public ICommand ToggleMuteCommand { get; private set; }

        public CompositeCollection AllMediaSessions { get; } = new();

        private bool showGSMTCInVolumeFlyout = true;

        public bool ShowGSMTCInVolumeFlyout
        {
            get => showGSMTCInVolumeFlyout;
            set
            {
                if (SetProperty(ref showGSMTCInVolumeFlyout, value))
                {
                    OnShowGSMTCInVolumeFlyoutChanged();
                }
            }
        }

        private bool showVolumeControlInGSMTCFlyout = true;

        public bool ShowVolumeControlInGSMTCFlyout
        {
            get => showVolumeControlInGSMTCFlyout;
            set
            {
                if (SetProperty(ref showVolumeControlInGSMTCFlyout, value))
                {
                    OnShowVolumeControlInGSMTCFlyoutChanged();
                }
            }
        }

        #endregion

        public AudioFlyoutHelper()
        {
            Initialize();
        }

        public void Initialize()
        {
            AlwaysHandleDefaultFlyout = true;

            ShowGSMTCInVolumeFlyout = AppDataHelper.ShowGSMTCInVolumeFlyout;
            ShowVolumeControlInGSMTCFlyout = AppDataHelper.ShowVolumeControlInGSMTCFlyout;

            #region Volume control sub-module initialization

            volumeControl = new VolumeControl();
            ToggleMuteCommand = new RelayCommand(ToggleMute);
            volumeControl.VolumeButton.Command = ToggleMuteCommand;
            volumeControl.VolumeSlider.ValueChanged += VolumeSlider_ValueChanged;
            volumeControl.VolumeSlider.PreviewMouseWheel += VolumeSlider_PreviewMouseWheel;

            noDeviceMessageBlock = new TextBlock()
            {
                HorizontalAlignment = HorizontalAlignment.Center,
                VerticalAlignment = VerticalAlignment.Center,
                FontSize = 18.0,
                Margin = new Thickness(20),
                Text = Properties.Strings.AudioFlyoutHelper_NoDevices
            };
            noDeviceMessageBlock.SetResourceReference(FrameworkElement.StyleProperty, "BaseTextBlockStyle");

            #endregion

            #region Media Session sub-module initialization

            FlyoutHandler.Initialized += (_, _) =>
            {
                sessionsPanel = new();
                SecondaryContent = sessionsPanel;
            };

            SetupMediaSessionManager();

            #endregion

            PrimaryContent = volumeControl;
            client = new AudioDeviceNotificationClient();

            try
            {
                enumerator = new MMDeviceEnumerator();
                enumerator.RegisterEndpointNotificationCallback(client);
                if (enumerator.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia))
                    UpdateDevice(enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia));
            }
            catch (System.Runtime.InteropServices.COMException)
            {
                // Missing audio endpoints must not prevent settings or media control.
                UpdateDevice(null);
            }

            OnEnabled();
        }

        public override bool CanHandleNativeOnScreenFlyout(FlyoutTriggerData triggerData)
        {
            bool isMediaKey = triggerData.TriggerType == FlyoutTriggerType.Media;
            isVolumeFlyout = triggerData.TriggerType == FlyoutTriggerType.Volume;
            if (!isMediaKey && !isVolumeFlyout)
                return false;

            ValidatePrimaryContentVisible();
            ValidateSecondaryContentVisible();

            if ((isVolumeFlyout && (PrimaryContentVisible || SecondaryContentVisible)) || (isMediaKey && SecondaryContentVisible))
            {
                return true;
            }

            return base.CanHandleNativeOnScreenFlyout(triggerData);
        }

        private void OnShowGSMTCInVolumeFlyoutChanged()
        {
            ValidateSecondaryContentVisible();

            AppDataHelper.ShowGSMTCInVolumeFlyout = showGSMTCInVolumeFlyout;
        }

        private void ValidatePrimaryContentVisible()
        {
            PrimaryContentVisible = device != null && (isVolumeFlyout || showVolumeControlInGSMTCFlyout);
        }

        private void ValidateSecondaryContentVisible()
        {
            SecondaryContentVisible = sessionManager?.ContainsAnySession() == true && (!isVolumeFlyout || showGSMTCInVolumeFlyout);
        }

        private void OnShowVolumeControlInGSMTCFlyoutChanged()
        {
            ValidatePrimaryContentVisible();

            AppDataHelper.ShowVolumeControlInGSMTCFlyout = showVolumeControlInGSMTCFlyout;
        }

        #region Volume

        private void Client_DefaultDeviceChanged(object sender, string e)
        {
            // Device callbacks run on a Core Audio worker. Never wait for WPF here.
            Application.Current?.Dispatcher.InvokeAsync(RefreshDevice);
        }

        private void RefreshDevice()
        {
            try
            {
                UpdateDevice(enumerator?.HasDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia) == true
                    ? enumerator.GetDefaultAudioEndpoint(DataFlow.Render, Role.Multimedia) : null);
            }
            catch (System.Runtime.InteropServices.COMException) { UpdateDevice(null); }
        }

        internal bool TryAdjustEndpoint(Key key)
        {
            if (device == null) return false;
            try
            {
                var endpoint = device.AudioEndpointVolume;
                if (key == Key.VolumeMute)
                    endpoint.Mute = !endpoint.Mute;
                else if (key == Key.VolumeUp || key == Key.VolumeDown)
                {
                    float value = endpoint.MasterVolumeLevelScalar;
                    float target = Math.Clamp(MathF.Round(value * 100) + (key == Key.VolumeUp ? 2 : -2), 0, 100);
                    endpoint.MasterVolumeLevelScalar = target / 100f;
                    // A successful write must never be followed by a second Windows step.
                    try { if (key == Key.VolumeUp && target > 0 && endpoint.Mute) endpoint.Mute = false; }
                    catch (System.Runtime.InteropServices.COMException) { }
                }
                else return false;
                return true;
            }
            catch (Exception ex) when (ex is System.Runtime.InteropServices.COMException
                or ObjectDisposedException or System.Runtime.InteropServices.InvalidComObjectException)
            {
                Application.Current?.Dispatcher.InvokeAsync(RefreshDevice);
                return false;
            }
        }

        private void UpdateDevice(MMDevice mmdevice)
        {
            if (device != null)
            {
                device.AudioEndpointVolume.OnVolumeNotification -= AudioEndpointVolume_OnVolumeNotification;
            }

            var previous = device;
            device = mmdevice;
            if (previous != device) previous?.Dispose();
            if (device != null)
            {
                try
                {
                    UpdateVolume(device.AudioEndpointVolume.MasterVolumeLevelScalar * 100);
                    if (IsEnabled)
                        device.AudioEndpointVolume.OnVolumeNotification += AudioEndpointVolume_OnVolumeNotification;
                }
                catch { }

                Application.Current.Dispatcher.Invoke(() => PrimaryContent = volumeControl);
            }
            else { Application.Current.Dispatcher.Invoke(() => PrimaryContent = noDeviceMessageBlock); }
        }

        private void AudioEndpointVolume_OnVolumeNotification(AudioVolumeNotificationData data)
        {
            // Do not synchronously re-enter the dispatcher during an endpoint write.
            float level = data.MasterVolume * 100;
            bool muted = data.Muted;
            var source = device;
            Application.Current?.Dispatcher.InvokeAsync(() =>
            {
                if (source == device && device != null)
                    UpdateVolume(level, muted);
            });
        }

        private bool _isInCodeValueChange; //Prevents a LOOP between changing volume.

        private void _SliderSetVolume(double value, RoutedEventArgs e)
        {
            if (device == null) return;
            try
            {
                device.AudioEndpointVolume.MasterVolumeLevelScalar = (float)(value / 100);
            }
            catch { } //99.9% is "A device attached to the system is not functioning" (0x8007001F), ignore this

            if (value == 0 && !device.AudioEndpointVolume.Mute)
                device.AudioEndpointVolume.Mute = true;
            else if (value > 0 && device.AudioEndpointVolume.Mute)
                device.AudioEndpointVolume.Mute = false;

            e.Handled = true;
        }

        private void UpdateVolume(double volume, bool? muted = null)
        {
            Application.Current.Dispatcher.Invoke(() =>
            {
                UpdateVolumeGlyph(volume, muted);
                volumeControl.textVal.Text = Math.Round(volume).ToString("00");
                _isInCodeValueChange = true;
                volumeControl.VolumeSlider.Value = volume;
                _isInCodeValueChange = false;
                OnPropertyChanged(nameof(Volume));
                OnPropertyChanged(nameof(IsMuted));
                OnPropertyChanged(nameof(VolumeGlyph));
            });
        }

        private void UpdateVolumeGlyph(double volume, bool? muted)
        {
            IsMuted = muted ?? (device == null || device.AudioEndpointVolume.Mute);
            if (!IsMuted)
            {
                volumeControl.VolumeShadowGlyph.Visibility = Visibility.Visible;
                if (volume >= 66)
                    volumeControl.VolumeGlyph.Glyph = CommonGlyphs.Volume3;
                else if (volume < 1)
                    volumeControl.VolumeGlyph.Glyph = CommonGlyphs.Volume0;
                else if (volume < 33)
                    volumeControl.VolumeGlyph.Glyph = CommonGlyphs.Volume1;
                else if (volume < 66)
                    volumeControl.VolumeGlyph.Glyph = CommonGlyphs.Volume2;

                volumeControl.textVal.ClearValue(TextBlock.ForegroundProperty);
            }
            else
            {
                volumeControl.textVal.SetResourceReference(TextBlock.ForegroundProperty, "SystemControlForegroundBaseMediumBrush");
                volumeControl.VolumeShadowGlyph.Visibility = Visibility.Collapsed;
                volumeControl.VolumeGlyph.Glyph = CommonGlyphs.Mute;
            }
        }

        private void VolumeSlider_ValueChanged(object sender, RoutedPropertyChangedEventArgs<double> e)
        {
            if (!_isInCodeValueChange)
            {
                var value = e.NewValue;
                var oldValue = e.OldValue;

                if (value == oldValue)
                {
                    return;
                }

                if (oldValue != value)
                {
                    _SliderSetVolume(value, e);
                }
            }
        }

        private void ToggleMute()
        {
            if (device != null)
            {
                device.AudioEndpointVolume.Mute = !device.AudioEndpointVolume.Mute;
            }
        }

        private void VolumeSlider_PreviewMouseWheel(object sender, MouseWheelEventArgs e)
        {
            var slider = sender as Slider;
            var change = e.Delta / 120.0;

            var volume = Math.Min(Math.Max(slider.Value + change, 0.0), 100.0);

            if (device != null)
            {
                try
                {
                    device.AudioEndpointVolume.MasterVolumeLevelScalar = (float)(volume / 100.0);
                }
                catch { }

                e.Handled = true;
            }
            _SliderSetVolume(volume, e);
        }

        #endregion

        #region Media Control

        private void SetupMediaSessionManager()
        {
            // GSMTC arrived in 1809, independently of the Windows 11 XAML flyout.
            sessionManager = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 17763)
                && Windows.Foundation.Metadata.ApiInformation.IsTypePresent(
                    "Windows.Media.Control.GlobalSystemMediaTransportControlsSessionManager")
                ? new GSMTCMediaSessionManager()
                : new NowPlayingMediaSessionManager();

            AllMediaSessions.Add(new CollectionContainer { Collection = sessionManager.MediaSessions });
            sessionManager.CurrentMediaSessionChanged += (_, _) => OnPropertyChanged(nameof(ActiveSession));
            sessionManager.MediaSessionsChanged += (_, _) =>
            {
                OnPropertyChanged(nameof(ActiveSession));
                ValidateSecondaryContentVisible();
            };
        }

        #endregion

        #region Media Session Fallback Thumbnails

        public static ImageSource GetDefaultAudioThumbnail() => new BitmapImage(PackUriHelper.GetAbsoluteUri("Assets/Images/DefaultAudioThumbnail.png"));

        public static ImageSource GetDefaultImageThumbnail() => new BitmapImage(PackUriHelper.GetAbsoluteUri("Assets/Images/DefaultImageThumbnail.png"));

        public static ImageSource GetDefaultVideoThumbnail() => new BitmapImage(PackUriHelper.GetAbsoluteUri("Assets/Images/DefaultVideoThumbnail.png"));

        #endregion

        protected override void OnEnabled()
        {
            base.OnEnabled();

            AppDataHelper.AudioModuleEnabled = IsEnabled;

            if (!IsEnabled)
            {
                return;
            }

            client.DefaultDeviceChanged += Client_DefaultDeviceChanged;
            if (enumerator != null) RefreshDevice();

            if (device != null)
            {
                device.AudioEndpointVolume.OnVolumeNotification -= AudioEndpointVolume_OnVolumeNotification;
                device.AudioEndpointVolume.OnVolumeNotification += AudioEndpointVolume_OnVolumeNotification;
                PrimaryContent = volumeControl;
            }
            else { PrimaryContent = noDeviceMessageBlock; }

            ValidatePrimaryContentVisible();

            sessionManager.OnEnabled();
        }

        protected override void OnDisabled()
        {
            base.OnDisabled();

            client.DefaultDeviceChanged -= Client_DefaultDeviceChanged;

            if (device != null)
            {
                device.AudioEndpointVolume.OnVolumeNotification -= AudioEndpointVolume_OnVolumeNotification;
            }

            PrimaryContent = null;
            PrimaryContentVisible = false;

            sessionManager.OnDisabled();

            AppDataHelper.AudioModuleEnabled = IsEnabled;
        }
    }
}
