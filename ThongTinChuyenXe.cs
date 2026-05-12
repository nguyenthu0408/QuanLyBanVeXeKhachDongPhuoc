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
    public partial class ThongTinChuyenXe : Form
    {
        private ChucNangQuanLy _parentForm;
        public ThongTinChuyenXe(ChucNangQuanLy parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }

        private void btnSuaTT_Click(object sender, EventArgs e)
        {
            string maChuyen = txtMaChuyen.Text;
            string loaiXe = txtLoaiXe.Text;
            string noiDi = txtNoiDi.Text;
            string noiDen = txtNoiDen.Text;
            string ngayKH = txtNgayKH.Text;
            string gioKH = txtGioKH.Text;
            string slGhe = txtSLGhe.Text;
            string giaVe = txtGiaVe.Text;

        
            SuaThongTinChuyenXe suaThongTinChuyenXeForm = new SuaThongTinChuyenXe();


            suaThongTinChuyenXeForm.txtMaChuyen.Text = maChuyen;
            suaThongTinChuyenXeForm.cboLoaiXe.SelectedItem = loaiXe; 
            suaThongTinChuyenXeForm.cboNoiDi.SelectedItem = noiDi; 
            suaThongTinChuyenXeForm.cboNoiDen.SelectedItem = noiDen; 

    
            if (DateTime.TryParse(ngayKH, out DateTime ngayKHDate))
            {
                suaThongTinChuyenXeForm.dateTimePicker1.Value = ngayKHDate;
            }
            if (DateTime.TryParse(gioKH, out DateTime gioKHDate))
            {
                suaThongTinChuyenXeForm.dateTimePicker2.Value = gioKHDate; 
            }

            suaThongTinChuyenXeForm.txtSLGhe.Text = slGhe;
            suaThongTinChuyenXeForm.txtGiaVe.Text = giaVe;

         
            bool isFormExists = false;
            foreach (Control control in _parentForm.panel1.Controls)
            {
                if (control is SuaThongTinChuyenXe && control.Name == suaThongTinChuyenXeForm.Name)
                {
                    isFormExists = true;
                    break;
                }
            }

       
            if (!isFormExists)
            {
                suaThongTinChuyenXeForm.TopLevel = false;
                suaThongTinChuyenXeForm.FormBorderStyle = FormBorderStyle.None;
                suaThongTinChuyenXeForm.Dock = DockStyle.Fill;
                _parentForm.panel1.Controls.Add(suaThongTinChuyenXeForm);
            }

            suaThongTinChuyenXeForm.BringToFront(); 
            suaThongTinChuyenXeForm.Show();
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            DialogResult result = MessageBox.Show("Bạn có chắc muốn xóa chuyến xe này không?", "Xác nhận xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (result == DialogResult.Yes)
            {
                string maChuyen = txtMaChuyen.Text; 

    
                string deleteSeatsQuery = "DELETE FROM tblGheTrong WHERE MaChuyen = @MaChuyen";

                KetNoi ketNoi = new KetNoi();
                using (SqlConnection conn = ketNoi.GetConnection())
                {
                    try
                    {
        
                        conn.Open();

                        using (SqlCommand cmdSeats = new SqlCommand(deleteSeatsQuery, conn))
                        {
                            cmdSeats.Parameters.AddWithValue("@MaChuyen", maChuyen);
                            cmdSeats.ExecuteNonQuery(); 
                        }


                        string deleteTripQuery = "DELETE FROM tblChuyenXe WHERE MaChuyen = @MaChuyen";
                        using (SqlCommand cmdTrip = new SqlCommand(deleteTripQuery, conn))
                        {
                            cmdTrip.Parameters.AddWithValue("@MaChuyen", maChuyen);
                            int rowsAffected = cmdTrip.ExecuteNonQuery();

                            if (rowsAffected > 0)
                            {
                                MessageBox.Show("Chuyến xe đã được xóa thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            }
                            else
                            {
                                MessageBox.Show("Không tìm thấy chuyến xe để xóa!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            }
                        }
                    }
                    catch (Exception ex)
                    {

                        MessageBox.Show("Lỗi xóa chuyến xe: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
            else
            {

                MessageBox.Show("Đã hủy xóa chuyến xe!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
            }
        }
    }
    }
