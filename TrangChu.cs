using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeThongBanVeXeKhachDongPhuoc
{
    public partial class TrangChu : Form
    {
        public TrangChu()
        {
            InitializeComponent();
        }

        private void ToolStripMenuItemDangNhap_Click(object sender, EventArgs e)
        {
            this.Hide(); 
            DangNhap dangNhapForm = new DangNhap();
            dangNhapForm.ShowDialog(); 
            this.Show();
        }

        private void ToolStripMenuItemThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
