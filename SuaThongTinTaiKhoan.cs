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
    public partial class SuaThongTinTaiKhoan : Form
    {
        public SuaThongTinTaiKhoan()
        {
            InitializeComponent();
        }

        private void rdoNV_CheckedChanged(object sender, EventArgs e)
        {
            txtMaNV.Enabled = true;
            txtMaNQL.Enabled = false;
            txtMaNQT.Enabled = false;
            txtMaNQL.Text = "";
            txtMaNQT.Text = "";
        }

        private void rdoQLy_CheckedChanged(object sender, EventArgs e)
        {
            txtMaNV.Enabled = false;
            txtMaNQL.Enabled = true;
            txtMaNQT.Enabled = false;
            txtMaNV.Text = "";
            txtMaNQT.Text = "";
        }

        private void rdoQTri_CheckedChanged(object sender, EventArgs e)
        {
            txtMaNV.Enabled = false;
            txtMaNQL.Enabled = false;
            txtMaNQT.Enabled = true;
            txtMaNV.Text = "";
            txtMaNQL.Text = "";
        }

        private void btnSuaThongTin_Click(object sender, EventArgs e)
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


            if (rdoNV.Checked)
            {
                maNQL = null;
                maNQT = null;
            }
            else if (rdoQLy.Checked)
            {
                maNV = null;
                maNQT = null;
            }
            else if (rdoQTri.Checked)
            {
                maNV = null;
                maNQL = null;
            }


            string query = @"UPDATE tblTaiKhoan 
                     SET MatKhau = @MatKhau, 
                         MaNV = @MaNV, 
                         MaNQL = @MaNQL, 
                         MaNQT = @MaNQT 
                     WHERE TenDN = @TenDN";

            KetNoi ketNoi = new KetNoi();
            using (SqlConnection conn = ketNoi.GetConnection())
            {
                try
                {
                    conn.Open();
                    SqlCommand cmd = new SqlCommand(query, conn);
                    cmd.Parameters.AddWithValue("@TenDN", tenDN);
                    cmd.Parameters.AddWithValue("@MatKhau", matKhau);
                    cmd.Parameters.AddWithValue("@MaNV", (object)maNV ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaNQL", (object)maNQL ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@MaNQT", (object)maNQT ?? DBNull.Value);

                    int rowsAffected = cmd.ExecuteNonQuery();
                    if (rowsAffected > 0)
                    {
                        MessageBox.Show("Cập nhật tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                    else
                    {
                        MessageBox.Show("Không tìm thấy tài khoản để cập nhật!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
