using TinhLuong.GUI;

namespace TinhLuong
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
            this.WindowState = FormWindowState.Maximized;
            this.StartPosition = FormStartPosition.CenterScreen;

        }

        private void OpenForm(Form f)
        {
            pMenu.Controls.Clear();
            f.TopLevel = false;
            f.FormBorderStyle = FormBorderStyle.None;
            f.Dock = DockStyle.Fill;
            pMenu.Controls.Add(f);
            f.Show();
        }


        private void chứcVụToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new NV_CV());
        }

        private void diemDanhToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new DD_TC());
        }

        private void thưởngPhạtToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new Bounus());
        }

        private void lươngToolStripMenuItem_Click(object sender, EventArgs e)
        {
            OpenForm(new Luong());
        }
    }
}
