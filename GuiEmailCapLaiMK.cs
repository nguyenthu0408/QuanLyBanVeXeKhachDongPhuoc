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
    public partial class GuiEmailCapLaiMK : Form
    {
        public GuiEmailCapLaiMK()
        {
            InitializeComponent();
        }

        private void btnGui_Click(object sender, EventArgs e)
        {
            string email = txtEmail.Text.Trim();
            string matKhauMoi = txtMatKhauMoi.Text.Trim();

            if (string.IsNullOrEmpty(email) && string.IsNullOrEmpty(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập email và mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrEmpty(email))
            {
                MessageBox.Show("Vui lòng nhập email!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else if (string.IsNullOrEmpty(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
            else
            {

                MessageBox.Show("Đã gửi email thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);


            }
        }
    }
}
