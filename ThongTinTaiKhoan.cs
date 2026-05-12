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
    public partial class ThongTinTaiKhoan : Form
    {
        private ChucNangQuanTri _parentForm;
        public ThongTinTaiKhoan(ChucNangQuanTri parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }

        private void btnSuaThongTin_Click(object sender, EventArgs e)
        {
            SuaThongTinTaiKhoan suaTaiKhoanForm = new SuaThongTinTaiKhoan();

       
            suaTaiKhoanForm.txtTenDN.Text = this.txtTenDN.Text;
            suaTaiKhoanForm.txtMatKhau.Text = this.txtMatKhau.Text;

            if (rdoNV.Checked)
            {
                suaTaiKhoanForm.rdoNV.Checked = true;
                suaTaiKhoanForm.txtMaNV.Text = this.txtMaNV.Text;
            }
            else if (rdoQLy.Checked)
            {
                suaTaiKhoanForm.rdoQLy.Checked = true;
                suaTaiKhoanForm.txtMaNQL.Text = this.txtMaNQL.Text;
            }
            else if (rdoQTri.Checked)
            {
                suaTaiKhoanForm.rdoQTri.Checked = true;
                suaTaiKhoanForm.txtMaNQT.Text = this.txtMaNQT.Text;
            }

       
            suaTaiKhoanForm.txtMaNV.Enabled = true;
            suaTaiKhoanForm.txtMaNQL.Enabled = true;
            suaTaiKhoanForm.txtMaNQT.Enabled = true;

 
            bool isFormExists = false;
            foreach (Control control in _parentForm.panel1.Controls)
            {
                if (control is SuaThongTinTaiKhoan && control.Name == suaTaiKhoanForm.Name)
                {
                    isFormExists = true;
                    break;
                }
            }

 
            if (!isFormExists)
            {
                suaTaiKhoanForm.TopLevel = false;
                suaTaiKhoanForm.FormBorderStyle = FormBorderStyle.None;
                suaTaiKhoanForm.Dock = DockStyle.Fill;
                _parentForm.panel1.Controls.Add(suaTaiKhoanForm); 
            }

            suaTaiKhoanForm.BringToFront(); 
            suaTaiKhoanForm.Show(); 
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text;

            if (string.IsNullOrEmpty(tenDN))
            {
                MessageBox.Show("Vui lòng chọn tài khoản cần xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DialogResult result = MessageBox.Show(
                "Bạn có chắc chắn muốn xóa tài khoản này không?",
                "Xác nhận xóa",
                MessageBoxButtons.OKCancel,
                MessageBoxIcon.Question
            );

            if (result == DialogResult.OK)
            {
         
                string query = "DELETE FROM tblTaiKhoan WHERE TenDN = @TenDN";

                KetNoi ketNoi = new KetNoi();
                using (SqlConnection conn = ketNoi.GetConnection())
                {
                    try
                    {
                        conn.Open();
                        SqlCommand cmd = new SqlCommand(query, conn);
                        cmd.Parameters.AddWithValue("@TenDN", tenDN);

                        int rowsAffected = cmd.ExecuteNonQuery();
                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Xóa tài khoản thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                         
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy tài khoản để xóa!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                        }
                    }
                    catch (Exception ex)
                    {
                        MessageBox.Show("Lỗi khi xóa tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {
     
            }
        }
    }
}
