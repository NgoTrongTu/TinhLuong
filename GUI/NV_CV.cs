using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TinhLuong.GUI
{
    public partial class NV_CV : Form
    {
        BLL.Employee employeeBLL = new BLL.Employee();
        public NV_CV()
        {
            InitializeComponent();
        }
        private void NV_CV_Load(object sender, EventArgs e)
        {
            dgvNhanVien.DataSource =
                employeeBLL.GetAll();

        }
    }
}
