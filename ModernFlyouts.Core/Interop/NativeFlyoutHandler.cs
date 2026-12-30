using System;
using System.Windows.Threading;
using static ModernFlyouts.Core.Interop.NativeMethods;

namespace ModernFlyouts.Core.Interop
{
    public class NativeFlyoutHandler
    {
        private const uint EventObjectDestroy = 0x8001;
        private const uint EventObjectShow = 0x8002;
        private const uint WinEventOutOfContext = 0;

        public static bool UsesXamlFlyout { get; } = OperatingSystem.IsWindowsVersionAtLeast(10, 0, 22621);

        private static readonly string HostClass = UsesXamlFlyout ? "XamlExplorerHostIslandWindow" : "NativeHWNDHost";
        private static readonly string ChildClass = UsesXamlFlyout ? "Windows.UI.Composition.DesktopWindowContentBridge" : "DirectUIHWND";
        private static readonly string ChildTitle = UsesXamlFlyout ? "DesktopWindowXamlSource" : "";

        public static NativeFlyoutHandler Instance { get; set; }
        public IntPtr HWndHost { get; private set; }
        public IntPtr HWndDUI { get; private set; }
        public uint ShellProcessId { get; private set; }
        public event EventHandler NativeFlyoutShown;

        private readonly WinEventDelegate callback;
        private readonly DispatcherTimer shellTimer = new() { Interval = TimeSpan.FromSeconds(3) };
        private IntPtr hook;

        public NativeFlyoutHandler()
        {
            callback = WinEventProc;
        }

        public void Initialize()
        {
            VerifyNativeFlyoutCreated();
            // Explorer may exit before it creates any flyout window.
            shellTimer.Tick += (_, _) => EnsureShellHook();
            shellTimer.Start();
        }

        private void EnsureShellHook()
        {
            GetWindowThreadProcessId(GetShellWindow(), out int pid);
            if (pid == ShellProcessId && hook != IntPtr.Zero)
                return;

            if (hook != IntPtr.Zero)
                UnhookWinEvent(hook);

            HWndHost = HWndDUI = hook = IntPtr.Zero;
            ShellProcessId = (uint)pid;
            if (pid != 0)
            {
                hook = SetWinEventHook(EventObjectDestroy, EventObjectShow, IntPtr.Zero,
                    callback, ShellProcessId, 0, WinEventOutOfContext);
            }
        }

        private void WinEventProc(IntPtr eventHook, uint eventType, IntPtr window, int idObject,
            int idChild, uint eventThread, uint eventTime)
        {
            if (eventHook != hook || window == IntPtr.Zero || idObject != 0 || idChild != 0)
                return;

            if (eventType == EventObjectDestroy)
            {
                if (window == HWndHost || window == HWndDUI)
                    HWndHost = HWndDUI = IntPtr.Zero;
                return;
            }

            // On first use the XAML bridge need not exist until SHOW. Match the
            // actual event window and dispatch once, including on the first show.
            if (eventType != EventObjectShow) return;
            // An island can finish creating its content after its host is shown.
            if (GetWindowClassName(window) == ChildClass)
                window = GetParentWindow(window);
            if (window != IntPtr.Zero && TryMatchHost(window) && IsWindowVisible(window))
                NativeFlyoutShown?.Invoke(this, EventArgs.Empty);
        }

        [System.Runtime.InteropServices.DllImport("user32.dll", EntryPoint = "GetParent")]
        private static extern IntPtr GetParentWindow(IntPtr window);

        [System.Runtime.InteropServices.DllImport("user32.dll")]
        private static extern bool IsWindowVisible(IntPtr window);

        private bool TryMatchHost(IntPtr window)
        {
            if (GetWindowClassName(window) != HostClass)
                return false;

            GetWindowThreadProcessId(window, out int pid);
            if (pid == 0 || pid != ShellProcessId) return false;
            try
            {
                if (!GetWindowBand(window, out uint band) || band != (uint)ZBandID.AboveLockUX)
                    return false;
            }
            catch (EntryPointNotFoundException) { return false; }

            var child = FindWindowEx(window, IntPtr.Zero, ChildClass, ChildTitle);
            if (child == IntPtr.Zero && UsesXamlFlyout)
                child = FindWindowEx(window, IntPtr.Zero, ChildClass, null);
            if (child == IntPtr.Zero)
                return false;

            HWndHost = window;
            HWndDUI = child;
            return true;
        }

        public void VerifyNativeFlyoutCreated()
        {
            EnsureShellHook();
            if (ShellProcessId == 0 || (HWndHost != IntPtr.Zero && TryMatchHost(HWndHost)))
                return;

            HWndHost = HWndDUI = IntPtr.Zero;
            var candidate = IntPtr.Zero;
            while ((candidate = FindWindowEx(IntPtr.Zero, candidate, HostClass, "")) != IntPtr.Zero)
            {
                if (TryMatchHost(candidate))
                    break;
            }
        }

        public void HideNativeFlyout()
        {
            VerifyNativeFlyoutCreated();
            if (HWndHost == IntPtr.Zero || !IsWindowVisible(HWndHost))
                return;

            // Minimizing the XAML bridge can leave Windows' own OSD unusable on exit.
            if (!UsesXamlFlyout)
                ShowWindowAsync(HWndDUI, ShowWindowCommands.Minimize);
            ShowWindowAsync(HWndHost, ShowWindowCommands.Hide);
        }

        public void ShowNativeFlyout()
        {
            if (!UsesXamlFlyout && HWndHost != IntPtr.Zero && TryMatchHost(HWndHost))
                ShowWindowAsync(HWndDUI, ShowWindowCommands.Restore);
        }
    }
}
