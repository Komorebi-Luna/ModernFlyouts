using System;
using System.Runtime.InteropServices;
using System.Windows.Input;
using static ModernFlyouts.Core.Interop.NativeMethods;

namespace ModernFlyouts.Core.Interop
{
    public class KeyboardHook
    {
        public event KeyDownEventHandler KeyDown;

        // Only volume commands are eligible. Pair a consumed key-down with its
        // key-up, even if the user changes the selected style while holding it.
        public Func<Key, bool> HandleVolumeKey { get; set; }
        private readonly bool[] volumeKeys = new bool[3];

        public delegate void KeyDownEventHandler(Key key, int virtualKey);

        public event KeyUpEventHandler KeyUp;

        public delegate void KeyUpEventHandler(Key key, int virtualKey);

        private const int WH_KEYBOARD_LL = 13;
        private const int HC_ACTION = 0;
        private const int WM_KEYDOWN = 0x100;
        private const int WM_KEYUP = 0x101;
        private const int WM_SYSKEYDOWN = 0x104;
        private const int WM_SYSKEYUP = 0x105;

        private HookProc _procDelegate;
        private IntPtr HHookID = IntPtr.Zero;

        #region Properties

        public Key? CurrentKey { get; private set; }

        #endregion

        public KeyboardHook()
        {
            _procDelegate = new HookProc(KeyboardProc);
            var module = System.Diagnostics.Process.GetCurrentProcess().MainModule;
            IntPtr handle = GetModuleHandle(module.ModuleName);
            // If a policy blocks the hook, keep the shell message path available.
            HHookID = SetWindowsHookEx(WH_KEYBOARD_LL, _procDelegate, handle, 0);
        }

        private IntPtr KeyboardProc(int nCode, IntPtr wParam, IntPtr lParam)
        {
            if (nCode == HC_ACTION)
            {
                if (wParam == (IntPtr)WM_KEYDOWN || wParam == (IntPtr)WM_SYSKEYDOWN)
                {
                    var vkcode = (int)((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode;
                    var key = KeyInterop.KeyFromVirtualKey(vkcode);
                    if (vkcode is >= 0xAD and <= 0xAF)
                    {
                        bool handled = HandleVolumeKey?.Invoke(key) == true;
                        volumeKeys[vkcode - 0xAD] = handled;
                        if (handled) return (IntPtr)1;
                    }
                    CurrentKey = key;
                    KeyDown?.Invoke(key, vkcode);
                }
                if (wParam == (IntPtr)WM_KEYUP || wParam == (IntPtr)WM_SYSKEYUP)
                {
                    var vkcode = (int)((KBDLLHOOKSTRUCT)Marshal.PtrToStructure(lParam, typeof(KBDLLHOOKSTRUCT))).vkCode;
                    var key = KeyInterop.KeyFromVirtualKey(vkcode);
                    if (vkcode is >= 0xAD and <= 0xAF && volumeKeys[vkcode - 0xAD])
                    {
                        volumeKeys[vkcode - 0xAD] = false;
                        return (IntPtr)1;
                    }
                    CurrentKey = null;
                    KeyUp?.Invoke(key, vkcode);
                }
            }

            return CallNextHookEx(IntPtr.Zero, nCode, wParam, lParam);
        }

        ~KeyboardHook()
        {
            if (HHookID != IntPtr.Zero)
            {
                UnhookWindowsHookEx(HHookID);
            }
        }
    }
}
