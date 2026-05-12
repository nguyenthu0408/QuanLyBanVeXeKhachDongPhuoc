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
    public partial class ChucNangNhanVien : Form
    {
        private string tenDN;
        public ChucNangNhanVien(string tenDN)
        {
            InitializeComponent();
            this.tenDN = tenDN;
        }
        public Panel Panel1
        {
            get { return panel1; }
        }

        private void ToolStripMenuItemDoiMatKhau_Click(object sender, EventArgs e)
        {
            previousRedItem = null;
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.ForeColor == SystemColors.Desktop)
                {
                    previousRedItem = menuItem;
                    break;
                }
            }
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem)
                {
                    item.ForeColor = SystemColors.ControlText;
                }
            }
            ToolStripMenuItemDoiMatKhau.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("DoiMatKhau"))
            {
                DoiMatKhau formDoiMatKhau = new DoiMatKhau();
                formDoiMatKhau.TopLevel = false; 
                formDoiMatKhau.FormBorderStyle = FormBorderStyle.None; 
                formDoiMatKhau.Dock = DockStyle.Fill;
                panel1.Controls.Add(formDoiMatKhau);
                formDoiMatKhau.Show();
            }
            else
            {
                panel1.Controls["DoiMatKhau"].BringToFront();
            }
        }

        private void ToolStripMenuItemBanVe_Click(object sender, EventArgs e)
        {
            previousRedItem = null;
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.ForeColor == SystemColors.Desktop)
                {
                    previousRedItem = menuItem;
                    break;
                }
            }

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem)
                {
                    item.ForeColor = SystemColors.ControlText;
                }
            }
            ToolStripMenuItemBanVe.ForeColor = SystemColors.Desktop;

            if (!panel1.Controls.ContainsKey("TraCuuChuyenXeNV"))
            {
                Ve1 formVe1 = new Ve1();
                Ve2 formVe2 = new Ve2();
                Ve3 formVe3 = new Ve3();
                TraCuuChuyenXeNV formTraCuuChuyenXe = new TraCuuChuyenXeNV(formVe1, formVe2, formVe3, this);
                formTraCuuChuyenXe.TopLevel = false;
                formTraCuuChuyenXe.FormBorderStyle = FormBorderStyle.None;
                formTraCuuChuyenXe.Dock = DockStyle.Fill;
                panel1.Controls.Add(formTraCuuChuyenXe);
                formTraCuuChuyenXe.Show();
            }
            else
            {
                panel1.Controls["TraCuuChuyenXeNV"].BringToFront();
            }
        }
        private ToolStripMenuItem previousRedItem = null;
        private void ToolStripMenuItemDangXuat_Click(object sender, EventArgs e)
        {
            previousRedItem = null;
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.ForeColor == SystemColors.Desktop)
                {
                    previousRedItem = menuItem;
                    break;
                }
            }
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem)
                {
                    item.ForeColor = SystemColors.ControlText;
                }
            }

            ToolStripMenuItemDangXuat.ForeColor = SystemColors.Desktop;

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn đăng xuất không?",
                "Xác nhận đăng xuất",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.Yes)
            {
                Application.Exit();
            }
            else
            {
                ToolStripMenuItemDangXuat.ForeColor = SystemColors.ControlText;

                if (previousRedItem != null)
                {
                    previousRedItem.ForeColor = SystemColors.Desktop;
                }
            }
    }

        private void ToolStripMenuItemTaoBC_Click(object sender, EventArgs e)
        {
            previousRedItem = null;
            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem menuItem && menuItem.ForeColor == SystemColors.Desktop)
                {
                    previousRedItem = menuItem;
                    break;
                }
            }

            foreach (ToolStripItem item in menuStrip1.Items)
            {
                if (item is ToolStripMenuItem)
                {
                    item.ForeColor = SystemColors.ControlText;
                }
            }

            ToolStripMenuItemTaoBC.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("TaoBaoCao"))
            {
                TaoBaoCao formTaoBC = new TaoBaoCao();
                formTaoBC.TopLevel = false;
                formTaoBC.FormBorderStyle = FormBorderStyle.None;
                formTaoBC.Dock = DockStyle.Fill; 
                panel1.Controls.Add(formTaoBC);
                formTaoBC.Show();
            }
            else
            {
                panel1.Controls["TaoBaoCao"].BringToFront();
            }
    }
    }
}
