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
    public partial class ChucNangQuanTri : Form
    {
        private string tenDN;
        public ChucNangQuanTri(string tenDN)
        {
            InitializeComponent();
            this.tenDN = tenDN;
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

        private void toolStripMenuItemQuanLyTaiKhoan_Click(object sender, EventArgs e)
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
            toolStripMenuItemQuanLyTaiKhoan.ForeColor = SystemColors.Desktop;
        }

        private void ToolStripMenuItemThemTaiKhoanMoi_Click(object sender, EventArgs e)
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
            ToolStripMenuItemThemTaiKhoanMoi.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("ThemTaiKhoanMoi"))
            {
                ThemTaiKhoanMoi formThemTK = new ThemTaiKhoanMoi();
                formThemTK.TopLevel = false; 
                formThemTK.FormBorderStyle = FormBorderStyle.None; 
                formThemTK.Dock = DockStyle.Fill; 
                panel1.Controls.Add(formThemTK);
                formThemTK.Show();
            }
            else
            {

                panel1.Controls["ThemTaiKhoanMoi"].BringToFront();
            }
        }

        private void ToolStripMenuItemSuaThongTin_Click(object sender, EventArgs e)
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
            ToolStripMenuItemSuaThongTin.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("TraCuuTaiKhoan"))
            {
                TraCuuTaiKhoan formTraCuuTK = new TraCuuTaiKhoan(this);
                formTraCuuTK.TopLevel = false; 
                formTraCuuTK.FormBorderStyle = FormBorderStyle.None;
                formTraCuuTK.Dock = DockStyle.Fill;
                panel1.Controls.Add(formTraCuuTK);
                formTraCuuTK.Show();
            }
            else
            {
                panel1.Controls["TraCuuTaiKhoan"].BringToFront();
            }
        }

        private void ToolStripMenuItemXoaTaiKhoan_Click(object sender, EventArgs e)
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
            ToolStripMenuItemXoaTaiKhoan.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("TraCuuTaiKhoan"))
            {
                TraCuuTaiKhoan formTraCuuTK = new TraCuuTaiKhoan(this);
                formTraCuuTK.TopLevel = false; 
                formTraCuuTK.FormBorderStyle = FormBorderStyle.None; 
                formTraCuuTK.Dock = DockStyle.Fill;
                panel1.Controls.Add(formTraCuuTK);
                formTraCuuTK.Show();
            }
            else
            {

                panel1.Controls["TraCuuTaiKhoan"].BringToFront();
            }
        }

        private void gửiEmailCấpLạiMậtKhẩuToolStripMenuItem_Click(object sender, EventArgs e)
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
            ToolStripMenuItemXoaTaiKhoan.ForeColor = SystemColors.Desktop;
            if (!panel1.Controls.ContainsKey("GuiEmailCapLaiMK"))
            {
                GuiEmailCapLaiMK formGuiEmail = new GuiEmailCapLaiMK();
                formGuiEmail.TopLevel = false; 
                formGuiEmail.FormBorderStyle = FormBorderStyle.None; 
                formGuiEmail.Dock = DockStyle.Fill;
                panel1.Controls.Add(formGuiEmail);
                formGuiEmail.Show();
            }
            else
            {
                panel1.Controls["GuiEmailCapLaiMK"].BringToFront();
            }
        }
    }
}
