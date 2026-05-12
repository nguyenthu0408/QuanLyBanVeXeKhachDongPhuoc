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
    public partial class SuaThongTinChuyenXe : Form
    {
        public SuaThongTinChuyenXe()
        {
            InitializeComponent();
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            string maChuyen = txtMaChuyen.Text; 
            DateTime gioKhoiHanh = dateTimePicker2.Value; 
            int slGhe = int.Parse(txtSLGhe.Text); 


            string query = "UPDATE tblChuyenXe SET GioKhoiHanh = @GioKhoiHanh, SLGhe = @SLGhe WHERE MaChuyen = @MaChuyen";


            KetNoi kn = new KetNoi();
            using (SqlConnection conn = kn.GetConnection())
            {
                try
                {

                    conn.Open();


                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {

                        cmd.Parameters.AddWithValue("@GioKhoiHanh", gioKhoiHanh);
                        cmd.Parameters.AddWithValue("@SLGhe", slGhe);
                        cmd.Parameters.AddWithValue("@MaChuyen", maChuyen);


                        int rowsAffected = cmd.ExecuteNonQuery();

                        if (rowsAffected > 0)
                        {
                            MessageBox.Show("Cập nhật thông tin chuyến xe thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        else
                        {
                            MessageBox.Show("Không tìm thấy chuyến xe để cập nhật!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                }
                catch (Exception ex)
                {

                    MessageBox.Show("Lỗi cập nhật: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }
    }
}
