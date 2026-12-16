using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.DangNhap;

namespace FINAL_DESKTOP
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmDangNhap());
        }
    }
}
