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
    public partial class DangNhap : Form
    {
        KetNoi kn = new KetNoi();
        public DangNhap()
        {
            InitializeComponent();
        }

        private void groupBox1_Enter(object sender, EventArgs e)
        {

        }

        private void btnQuenMK_Click(object sender, EventArgs e)
        {
            QuenMatKhau frmQuenMK = new QuenMatKhau();
            this.Hide(); 

            frmQuenMK.ShowDialog();

            this.Show();
        }

        private void DangNhap_Load(object sender, EventArgs e)
        {

        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            string tenDangNhap = txtTenDN.Text.Trim();
            string matKhau = txtMK.Text.Trim();
            ThemChuyenXe formThemChuyenXe = new ThemChuyenXe(tenDangNhap);

            if (string.IsNullOrEmpty(tenDangNhap) && string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập và mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrEmpty(tenDangNhap))
            {
                MessageBox.Show("Vui lòng nhập tên đăng nhập!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }
            else if (string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Vui lòng nhập mật khẩu!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            string query = "SELECT MaNV, MaNQL, MaNQT FROM tblTaiKhoan WHERE TenDN = @TenDN AND MatKhau = @MatKhau";
            SqlParameter[] parameters = new SqlParameter[] {
        new SqlParameter("@TenDN", tenDangNhap),
        new SqlParameter("@MatKhau", matKhau)
    };

            DataTable dt = kn.ExecuteDataTable(query, parameters);

            if (dt.Rows.Count > 0)
            {
                DataRow row = dt.Rows[0];
                this.Hide(); 

                if (row["MaNV"] != DBNull.Value)
                {
                    ChucNangNhanVien fNhanVien = new ChucNangNhanVien(tenDangNhap); 
                    this.Hide();
                    fNhanVien.ShowDialog();
                    this.Show();
                }
                else if (row["MaNQL"] != DBNull.Value)
                {
                    ChucNangQuanLy fQuanLy = new ChucNangQuanLy(tenDangNhap); 
                    this.Hide();
                    fQuanLy.ShowDialog();
                    this.Show();
                }
                else if (row["MaNQT"] != DBNull.Value)
                {
                    ChucNangQuanTri fQuanTri = new ChucNangQuanTri(tenDangNhap);
                    this.Hide();
                    fQuanTri.ShowDialog();
                    this.Show();
                }
            }
            else
            {
                MessageBox.Show("Tên đăng nhập hoặc mật khẩu không đúng!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }
    }
}
