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
    public partial class ChucNangQuanLy2 : Form
    {
        public ChucNangQuanLy2()
        {
            InitializeComponent();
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
    }
}
