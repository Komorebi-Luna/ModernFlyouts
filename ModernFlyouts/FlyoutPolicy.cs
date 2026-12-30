namespace ModernFlyouts
{
    internal static class FlyoutPolicy
    {
        internal static bool UseSystem(DefaultFlyout style, bool windows11) =>
            style == DefaultFlyout.WindowsDefault || (style == DefaultFlyout.Windows11 && windows11);
    }
}
