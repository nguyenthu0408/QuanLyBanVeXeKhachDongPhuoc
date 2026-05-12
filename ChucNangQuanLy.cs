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
    public partial class ChucNangQuanLy : Form
    {
        private string _tenDN;
        public ChucNangQuanLy(string tenDN)
        {
            InitializeComponent();
            _tenDN = tenDN;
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

        private void toolStripMenuItemQuanLyChuyenXe_Click(object sender, EventArgs e)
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
            toolStripMenuItemQuanLyChuyenXe.ForeColor = SystemColors.Desktop;
        }

        private void ToolStripMenuItemThemChuyenXeMoi_Click(object sender, EventArgs e)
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
            ToolStripMenuItemThemChuyenXeMoi.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("ThemChuyenXe"))
            {
                ThemChuyenXe formThemChuyenXe = new ThemChuyenXe(_tenDN);
                formThemChuyenXe.TopLevel = false; 
                formThemChuyenXe.FormBorderStyle = FormBorderStyle.None;
                formThemChuyenXe.Dock = DockStyle.Fill; 
                panel1.Controls.Add(formThemChuyenXe);
                formThemChuyenXe.Show();
            }
            else
            {
                panel1.Controls["ThemChuyenXe"].BringToFront();
            }
        }

        private void ToolStripMenuItemChinhSuaThongTin_Click(object sender, EventArgs e)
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
            ToolStripMenuItemChinhSuaThongTin.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("TraCuuChuyenXeQL"))
            {
                TraCuuChuyenXeQL formTraCuuChuyenXe = new TraCuuChuyenXeQL(this);
                formTraCuuChuyenXe.TopLevel = false; 
                formTraCuuChuyenXe.FormBorderStyle = FormBorderStyle.None; 
                formTraCuuChuyenXe.Dock = DockStyle.Fill; 
                panel1.Controls.Add(formTraCuuChuyenXe);
                formTraCuuChuyenXe.Show();
            }
            else
            {
                panel1.Controls["TraCuuChuyenXeQL"].BringToFront();
            }
        }

        private void ToolStripMenuItemXoaChuyenXe_Click(object sender, EventArgs e)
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
            ToolStripMenuItemXoaChuyenXe.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("TraCuuChuyenXeQL"))
            {
                TraCuuChuyenXeQL formTraCuuChuyenXe = new TraCuuChuyenXeQL(this);
                formTraCuuChuyenXe.TopLevel = false; 
                formTraCuuChuyenXe.FormBorderStyle = FormBorderStyle.None; 
                formTraCuuChuyenXe.Dock = DockStyle.Fill; 
                panel1.Controls.Add(formTraCuuChuyenXe);
                formTraCuuChuyenXe.Show();
            }
            else
            {
                panel1.Controls["TraCuuChuyenXeQL"].BringToFront();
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
