using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeThongBanVeXeKhachDongPhuoc
{
    public partial class DoiMatKhau : Form
    {
        KetNoi kn = new KetNoi();
        public DoiMatKhau()
        {
            InitializeComponent();
        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void DoiMatKhau_Load(object sender, EventArgs e)
        {

        }

        private void btnDoiMK_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDN.Text.Trim();
            string matKhauHT = txtMKHT.Text.Trim(); 
            string matKhauMoi = txtMKMoi.Text.Trim(); 
            string nhapLaiMKMoi = txtNhapLaiMKMoi.Text.Trim();

            if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(matKhauHT))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu hiện tại.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(matKhauMoi))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (string.IsNullOrEmpty(nhapLaiMKMoi))
            {
                MessageBox.Show("Vui lòng nhập lại mật khẩu mới.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            if (matKhauMoi != nhapLaiMKMoi)
            {
                MessageBox.Show("Mật khẩu nhập lại không khớp.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT COUNT(*) FROM tblTaiKhoan WHERE TenDN = @TenDN AND MatKhau = @MatKhauHT";
            SqlParameter[] parameters = new SqlParameter[]
            {
        new SqlParameter("@TenDN", tenDangNhap),
        new SqlParameter("@MatKhauHT", matKhauHT)
            };

            int count = Convert.ToInt32(kn.ExecuteScalar(query, parameters));

            if (count == 0)
            {

                MessageBox.Show("Tên đăng nhập hoặc mật khẩu hiện tại không đúng.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string updateQuery = "UPDATE tblTaiKhoan SET MatKhau = @MatKhauMoi WHERE TenDN = @TenDN";
            SqlParameter[] updateParameters = new SqlParameter[]
            {
        new SqlParameter("@MatKhauMoi", matKhauMoi),
        new SqlParameter("@TenDN", tenDangNhap)
            };

            int rowsAffected = kn.ExecuteNonQuery(updateQuery, updateParameters); 

            if (rowsAffected > 0)
            {
                MessageBox.Show("Mật khẩu đã được thay đổi thành công.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
            else
            {
                MessageBox.Show("Có lỗi xảy ra khi thay đổi mật khẩu.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }
    }
}
