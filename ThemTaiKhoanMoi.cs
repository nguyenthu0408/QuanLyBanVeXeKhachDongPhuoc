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
    public partial class ThemTaiKhoanMoi : Form
    {
        public ThemTaiKhoanMoi()
        {
            InitializeComponent();
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text; 
            string matKhau = txtMatKhau.Text; 


            string maNV = string.IsNullOrEmpty(txtMaNV.Text) ? null : txtMaNV.Text;
            string maNQL = string.IsNullOrEmpty(txtMaNQL.Text) ? null : txtMaNQL.Text;
            string maNQT = string.IsNullOrEmpty(txtMaNQT.Text) ? null : txtMaNQT.Text;


            if (string.IsNullOrEmpty(tenDN) || string.IsNullOrEmpty(matKhau))
            {
                MessageBox.Show("Tên đăng nhập và mật khẩu không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

    
            string query = "INSERT INTO tblTaiKhoan (TenDN, MatKhau, MaNV, MaNQL, MaNQT) VALUES (@TenDN, @MatKhau, @MaNV, @MaNQL, @MaNQT)";

            KetNoi ketNoi = new KetNoi();
            using (SqlConnection conn = ketNoi.GetConnection())
            {
                try
                {
   
                    conn.Open();


                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@TenDN", tenDN);
                        cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                        cmd.Parameters.AddWithValue("@MaNV", (object)maNV ?? DBNull.Value); 
                        cmd.Parameters.AddWithValue("@MaNQL", (object)maNQL ?? DBNull.Value); 
                        cmd.Parameters.AddWithValue("@MaNQT", (object)maNQT ?? DBNull.Value);

        
                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Tạo tài khoản mới thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Lỗi khi tạo tài khoản!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {
    
                    MessageBox.Show("Lỗi tạo tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void rdoNV_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNV.Checked)
            {
                txtMaNV.Enabled = true;
                txtMaNQL.Enabled = false;
                txtMaNQT.Enabled = false;
                txtMaNQL.Clear();
                txtMaNQT.Clear();
            }
        }

        private void rdoQLy_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoQLy.Checked)
            {
                txtMaNQL.Enabled = true;
                txtMaNV.Enabled = false;
                txtMaNQT.Enabled = false;
                txtMaNV.Clear();
                txtMaNQT.Clear();
            }
        }

        private void rdoQTri_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoQTri.Checked)
            {
                txtMaNQT.Enabled = true;
                txtMaNV.Enabled = false;
                txtMaNQL.Enabled = false;
                txtMaNV.Clear();
                txtMaNQL.Clear();
            }
        }
    }
}
