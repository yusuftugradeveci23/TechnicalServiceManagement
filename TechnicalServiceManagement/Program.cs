using DevExpress.LookAndFeel;
using DevExpress.XtraEditors;
using TechnicalServiceManagement.UI;

namespace TechnicalServiceManagement
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            // Beyazlığı kaldırıp renkli kartları ve butonları ışıklı öne çıkaran modern koyu tema:
            WindowsFormsSettings.DefaultLookAndFeel.SetSkinStyle(SkinStyle.WXI, "Darkness");

            Application.Run(new MainForm());
        }
    }
}