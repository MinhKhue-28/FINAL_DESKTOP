using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Modules.DangNhap;

namespace FINAL_DESKTOP
{
    // Điểm bắt đầu của app: mở màn Đăng nhập trước, đăng nhập đúng thì mới vào form chính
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
