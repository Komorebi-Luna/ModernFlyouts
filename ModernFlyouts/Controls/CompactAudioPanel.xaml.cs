using System.Windows.Controls;
using System.Windows.Input;

namespace ModernFlyouts.Controls
{
    public partial class CompactAudioPanel : UserControl
    {
        public CompactAudioPanel()
        {
            InitializeComponent();
        }

        private void VolumeWheel(object sender, MouseWheelEventArgs e)
        {
            if (DataContext is AudioFlyoutHelper audio)
            {
                audio.Volume = System.Math.Clamp(audio.Volume + e.Delta / 120.0, 0, 100);
                e.Handled = true;
            }
        }
    }
}
