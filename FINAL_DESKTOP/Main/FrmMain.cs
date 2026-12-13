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

        private void InitializeComponent()
        {
            SuspendLayout();
            AutoScaleMode = AutoScaleMode.Font;
            ClientSize = new Size(1280, 720);
            Name = nameof(FrmMain);
            StartPosition = FormStartPosition.CenterScreen;
            Text = "Quản lý trung tâm Anh ngữ";
            ResumeLayout(false);
        }
    }
}
