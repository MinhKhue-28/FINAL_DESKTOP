using System.Drawing;
using System.Windows.Forms;

namespace FINAL_DESKTOP.Main
{
    public partial class FrmMain : Form
    {
        public FrmMain()
        {
            InitializeComponent();
        }

        public FrmMain(Data.EntityFramework.TaiKhoan tk) : this()
        {
            Text += " - " + tk.HoTen;
        }

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            this.Name = "FrmMain";
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý trung tâm Anh ngữ";
            ResumeLayout(false);
        }
    }
}
