using System;
using System.Windows.Forms;
using FINAL_DESKTOP.Main;

namespace FINAL_DESKTOP
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
            Application.Run(new FrmR02_SiSoVaLapDayLop());
        }
    }
}
