using System;
using System.Diagnostics;
using System.Management;

namespace ModernFlyouts.Core.Utilities
{
    public class AirplaneModeWatcher
    {
        private readonly ManagementEventWatcher watcher;

        private static bool IsUnavailable(Exception ex) => ex is ManagementException
            or UnauthorizedAccessException or System.Runtime.InteropServices.COMException;

        public event EventHandler<AirplaneModeChangedEventArgs> Changed;

        public AirplaneModeWatcher()
        {
            try
            {
                WqlEventQuery query = new(
                     "SELECT * FROM RegistryValueChangeEvent WHERE " +
                     "Hive = 'HKEY_LOCAL_MACHINE'" +
                     @"AND KeyPath = 'SYSTEM\\CurrentControlSet\\Control\\RadioManagement\\SystemRadioState' AND ValueName=''");

                watcher = new ManagementEventWatcher(query);
                watcher.EventArrived += new EventArrivedEventHandler(HandleEvent);
            }
            catch (Exception managementException) when (IsUnavailable(managementException))
            {
                Debug.WriteLine($"{nameof(AirplaneModeWatcher)}: " + managementException.Message);
            }
        }

        public void Start()
        {
            try { watcher?.Start(); }
            catch (Exception ex) when (IsUnavailable(ex)) { Debug.WriteLine(ex); }
        }

        public void Stop()
        {
            try { watcher?.Stop(); }
            catch (Exception ex) when (IsUnavailable(ex)) { Debug.WriteLine(ex); }
        }

        public static bool GetIsAirplaneModeEnabled()
        {
            var regkey = Microsoft.Win32.Registry.LocalMachine.OpenSubKey(@"SYSTEM\CurrentControlSet\Control\RadioManagement\SystemRadioState", false);
            return regkey?.GetValue("", 0) is int state && state == 1;
        }

        private void HandleEvent(object sender, EventArrivedEventArgs e)
        {
            Changed?.Invoke(this, new AirplaneModeChangedEventArgs(GetIsAirplaneModeEnabled()));
        }
    }

    public class AirplaneModeChangedEventArgs : EventArgs
    {
        public AirplaneModeChangedEventArgs(bool isEnabled)
        {
            IsEnabled = isEnabled;
        }

        public bool IsEnabled { get; }
    }
}
