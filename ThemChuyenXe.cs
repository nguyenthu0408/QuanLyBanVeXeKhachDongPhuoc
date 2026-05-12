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
    public partial class ThemChuyenXe : Form
    {
        private string _tenDN;
        KetNoi ketNoi = new KetNoi();
        public ThemChuyenXe(string tenDN)
        {
            InitializeComponent();
            _tenDN = tenDN;
        }

        private void ThemChuyenXe_Load(object sender, EventArgs e)
        {
            LoadPlaces();
        }

        private void LoadPlaces()
        {
            LoadComboBox("SELECT MaNoiDi, TenNoiDi FROM tblNoiDi", cboNoiDi, "MaNoiDi", "TenNoiDi");
            LoadComboBox("SELECT MaNoiDen, TenNoiDen FROM tblNoiDen", cboNoiDen, "MaNoiDen", "TenNoiDen");
            LoadComboBox("SELECT MaLoai, TenLoai FROM tblLoaiXe", cboLoaiXe, "MaLoai", "TenLoai");
        }
        private void LoadComboBox(string query, ComboBox comboBox, string valueField, string textField)
        {

            using (var reader = ketNoi.ExecuteReader(query, null))
            {
                while (reader.Read())
                {
                    comboBox.Items.Add(new ComboBoxItem
                    {
                        Value = reader[valueField].ToString(),
                        Text = reader[textField].ToString()
                    });
                }
            }
        }
        public class ComboBoxItem
        {
            public string Value { get; set; }
            public string Text { get; set; }

            public override string ToString()
            {
                return Text;
            }
        }
 
        private string GenerateMaChuyen(string maNoiDi, string maNoiDen)
        {
            string prefix = "";
            string lastNumber = "";

            if (maNoiDi.StartsWith("SG") && maNoiDen.StartsWith("TN"))
            {
                prefix = "SG-TN-25-";
            }
            else if (maNoiDi.StartsWith("TN") && maNoiDen.StartsWith("SG"))
            {
                prefix = "TN-SG-25-";
            }


            KetNoi ketNoi = new KetNoi();
            string query = $"SELECT TOP 1 MaChuyen FROM tblChuyenXe WHERE MaChuyen LIKE '{prefix}%' ORDER BY MaChuyen DESC";
            object result = ketNoi.ExecuteScalar(query, null);

            if (result != DBNull.Value)
            {
                lastNumber = result.ToString().Substring(prefix.Length);
            }
            else
            {
                lastNumber = "000001"; 
            }

            int nextNumber = int.Parse(lastNumber) + 1;
            return prefix + nextNumber.ToString("D6");
        }

   
        private void LoadVehicleDetails(string maLoai)
        {
            KetNoi ketNoi = new KetNoi();
            string query = "SELECT GiaVe, SoLuongGhe FROM tblLoaiXe WHERE MaLoai = @MaLoai";
            SqlParameter[] parameters = {
                new SqlParameter("@MaLoai", maLoai)
            };

            using (SqlDataReader reader = ketNoi.ExecuteReader(query, parameters))
            {
                if (reader.Read())
                {
                    txtGiaVe.Text = reader["GiaVe"].ToString();
                    txtSLGhe.Text = reader["SoLuongGhe"].ToString();
                }
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            try
            {

                string maNoiDi = (cboNoiDi.SelectedItem as dynamic)?.Value.ToString();
                string maNoiDen = (cboNoiDen.SelectedItem as dynamic)?.Value.ToString();
                string maLoai = (cboLoaiXe.SelectedItem as dynamic)?.Value.ToString();

                if (string.IsNullOrEmpty(maNoiDi) || string.IsNullOrEmpty(maNoiDen) || string.IsNullOrEmpty(maLoai))
                {
                    MessageBox.Show("Vui lòng chọn đầy đủ thông tin (Nơi đi, Nơi đến, Loại xe).");
                    return;
                }


                string maChuyen = GenerateMaChuyen(maNoiDi, maNoiDen);
                txtMaChuyen.Text = maChuyen;


                LoadVehicleDetails(maLoai);


                DateTime ngayKhoiHanh = dateTimePicker1.Value.Date;
                DateTime gioKhoiHanh = dateTimePicker2.Value;

  
                string maNQL = GetMaNQLFromTenDN(_tenDN); 

                string insertQuery = @"
        INSERT INTO tblChuyenXe (MaChuyen, MaLoai, MaNoiDi, MaNoiDen, NgayKhoiHanh, GioKhoiHanh, SLGhe, MaNQL)
        VALUES (@MaChuyen, @MaLoai, @MaNoiDi, @MaNoiDen, @NgayKhoiHanh, @GioKhoiHanh, @SLGhe, @MaNQL)";

                SqlParameter[] parameters = {
            new SqlParameter("@MaChuyen", maChuyen),
            new SqlParameter("@MaLoai", maLoai),
            new SqlParameter("@MaNoiDi", maNoiDi),
            new SqlParameter("@MaNoiDen", maNoiDen),
            new SqlParameter("@NgayKhoiHanh", ngayKhoiHanh),
            new SqlParameter("@GioKhoiHanh", gioKhoiHanh),
            new SqlParameter("@SLGhe", txtSLGhe.Text),
            new SqlParameter("@MaNQL", maNQL)
        };

                KetNoi ketNoi = new KetNoi();
                ketNoi.ExecuteNonQuery(insertQuery, parameters);

 
                int numberOfSeats = (maLoai == "TH") ? 29 : 12;
                for (int i = 1; i <= numberOfSeats; i++)
                {
                    string insertSeatQuery = @"
            INSERT INTO tblGheTrong (SoGhe, MaChuyen, TinhTrang)
            VALUES (@SoGhe, @MaChuyen, N'Ghế trống')";

                    SqlParameter[] seatParameters = {
                new SqlParameter("@SoGhe", i),
                new SqlParameter("@MaChuyen", maChuyen)
            };

                    ketNoi.ExecuteNonQuery(insertSeatQuery, seatParameters);
                }

                MessageBox.Show("Chuyến xe đã được thêm thành công và các ghế đã được tạo!");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
    }


            private string GetMaNQLFromTenDN(string tenDN)
        {
            string maNQL = "";
            string query = "SELECT MaNQL FROM tblTaiKhoan WHERE TenDN = @TenDN";
            SqlParameter[] parameters = {
                new SqlParameter("@TenDN", tenDN)
            };

            KetNoi ketNoi = new KetNoi();
            object result = ketNoi.ExecuteScalar(query, parameters);
            if (result != DBNull.Value)
            {
                maNQL = result.ToString();
            }

            return maNQL;
        }
    }
}

