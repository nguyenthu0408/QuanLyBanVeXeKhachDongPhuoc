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
    public partial class TraCuuChuyenXeQL : Form
    {
        KetNoi ketNoi = new KetNoi();
        private ChucNangQuanLy _parentForm;
        public TraCuuChuyenXeQL(ChucNangQuanLy parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
        }

        private void TraCuuChuyenXeQL_Load(object sender, EventArgs e)
        {
            if (dgvDSChuyenXe.Columns.Count == 0)
            {
                dgvDSChuyenXe.Columns.Add("MaChuyen", "Mã Chuyến");
                dgvDSChuyenXe.Columns.Add("MaLoai", "Loại");
                dgvDSChuyenXe.Columns.Add("MaNoiDi", "Mã Nơi Đi");
                dgvDSChuyenXe.Columns.Add("MaNoiDen", "Mã Nơi Đến");
                dgvDSChuyenXe.Columns.Add("NgayKhoiHanh", "Ngày Khởi Hành");
                dgvDSChuyenXe.Columns.Add("GioKhoiHanh", "Giờ Khởi Hành");
                dgvDSChuyenXe.Columns.Add("SLGhe", "Số Lượng Ghế");
                dgvDSChuyenXe.Columns.Add("MaNQL", "Mã Người Quản Lý");
            }

            LoadPlaces();
        }
        private void LoadPlaces()
        {
            LoadComboBox("SELECT MaNoiDi, TenNoiDi FROM tblNoiDi", cboNoiDi, "MaNoiDi", "TenNoiDi");
            LoadComboBox("SELECT MaNoiDen, TenNoiDen FROM tblNoiDen", cboNoiDen, "MaNoiDen", "TenNoiDen");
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
        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void label2_Click(object sender, EventArgs e)
        {

        }

        private void cboNoiDen_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void cboNoiDi_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                // Get the values from the user inputs
                string maChuyen = txtMaChuyen.Text.Trim();
                string maNQL = txtMaNQL.Text.Trim();
                string maNoiDi = (cboNoiDi.SelectedItem as ComboBoxItem)?.Value.ToString();
                string maNoiDen = (cboNoiDen.SelectedItem as ComboBoxItem)?.Value.ToString();
                DateTime ngayKhoiHanh = dateTimePicker1.Value.Date;

                // Start building the base query
                StringBuilder queryBuilder = new StringBuilder(@"
        SELECT MaChuyen, MaLoai, MaNoiDi, MaNoiDen, NgayKhoiHanh, GioKhoiHanh, SLGhe, MaNQL 
        FROM tblChuyenXe 
        WHERE 1=1");

         
                List<SqlParameter> parameters = new List<SqlParameter>();

               
                if (!string.IsNullOrEmpty(maChuyen))
                {
                    queryBuilder.Append(" AND MaChuyen = @MaChuyen");
                    parameters.Add(new SqlParameter("@MaChuyen", maChuyen));
                }

         
                if (!string.IsNullOrEmpty(maNQL))
                {
                    queryBuilder.Append(" AND MaNQL = @MaNQL");
                    parameters.Add(new SqlParameter("@MaNQL", maNQL));
                }

              
                if (!string.IsNullOrEmpty(maNoiDi))
                {
                    queryBuilder.Append(" AND MaNoiDi = @MaNoiDi");
                    parameters.Add(new SqlParameter("@MaNoiDi", maNoiDi));
                }

           
                if (!string.IsNullOrEmpty(maNoiDen))
                {
                    queryBuilder.Append(" AND MaNoiDen = @MaNoiDen");
                    parameters.Add(new SqlParameter("@MaNoiDen", maNoiDen));
                }

               
                queryBuilder.Append(" AND NgayKhoiHanh = @NgayKhoiHanh");
                parameters.Add(new SqlParameter("@NgayKhoiHanh", ngayKhoiHanh));

             
                string query = queryBuilder.ToString();

         
                KetNoi ketNoi = new KetNoi();
                SqlDataReader reader = ketNoi.ExecuteReader(query, parameters.ToArray());

               
                dgvDSChuyenXe.Rows.Clear();

               
                while (reader.Read())
                {
                    dgvDSChuyenXe.Rows.Add(
                        reader["MaChuyen"],
                        reader["MaLoai"],
                        reader["MaNoiDi"],
                        reader["MaNoiDen"],
                        reader["NgayKhoiHanh"],
                        reader["GioKhoiHanh"],
                        reader["SLGhe"],
                        reader["MaNQL"]
                    );
                }

            
                reader.Close();

              
                if (dgvDSChuyenXe.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chuyến xe phù hợp.");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
        }

        private void dgvDSChuyenXe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDSChuyenXe_CellContentDoubleClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDSChuyenXe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var maChuyen = dgvDSChuyenXe.Rows[e.RowIndex].Cells["MaChuyen"].Value.ToString();
                var gioKhoiHanh = Convert.ToDateTime(dgvDSChuyenXe.Rows[e.RowIndex].Cells["GioKhoiHanh"].Value);
                var ngayKhoiHanh = Convert.ToDateTime(dgvDSChuyenXe.Rows[e.RowIndex].Cells["NgayKhoiHanh"].Value);
                var maLoai = dgvDSChuyenXe.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString(); 

         
                string query = @"
            SELECT 
                l.TenLoai AS LoaiXe, 
                n.TenNoiDi AS NoiDi, 
                nd.TenNoiDen AS NoiDen, 
                c.SLGhe, 
                l.GiaVe
            FROM tblChuyenXe c
            INNER JOIN tblLoaiXe l ON c.MaLoai = l.MaLoai
            INNER JOIN tblNoiDi n ON c.MaNoiDi = n.MaNoiDi
            INNER JOIN tblNoiDen nd ON c.MaNoiDen = nd.MaNoiDen
            WHERE c.MaChuyen = @MaChuyen";

          
                List<SqlParameter> parameters = new List<SqlParameter>
        {
            new SqlParameter("@MaChuyen", maChuyen)
        };

             
                try
                {
                    using (SqlDataReader reader = ketNoi.ExecuteReader(query, parameters.ToArray()))
                    {
                        if (reader.Read())
                        {
                           
                            ThongTinChuyenXe thongTinChuyenXeForm = new ThongTinChuyenXe(_parentForm);
                            thongTinChuyenXeForm.txtMaChuyen.Text = maChuyen;
                            thongTinChuyenXeForm.txtGioKH.Text = gioKhoiHanh.ToString("HH:mm");
                            thongTinChuyenXeForm.txtNgayKH.Text = ngayKhoiHanh.ToString("dd/MM/yyyy");
                       
                            thongTinChuyenXeForm.txtLoaiXe.Text = reader["LoaiXe"].ToString();
                            thongTinChuyenXeForm.txtNoiDi.Text = reader["NoiDi"].ToString();
                            thongTinChuyenXeForm.txtNoiDen.Text = reader["NoiDen"].ToString();
                            thongTinChuyenXeForm.txtSLGhe.Text = reader["SLGhe"].ToString();
                            thongTinChuyenXeForm.txtGiaVe.Text = reader["GiaVe"].ToString();

                       
                            bool isFormExists = false;
                            foreach (Control control in _parentForm.panel1.Controls)
                            {
                                if (control is ThongTinChuyenXe && control.Name == thongTinChuyenXeForm.Name)
                                {
                                    isFormExists = true;
                                    break;
                                }
                            }

                            
                            if (!isFormExists)
                            {
                                thongTinChuyenXeForm.TopLevel = false;
                                thongTinChuyenXeForm.FormBorderStyle = FormBorderStyle.None;
                                thongTinChuyenXeForm.Dock = DockStyle.Fill;
                                _parentForm.panel1.Controls.Add(thongTinChuyenXeForm); 
                            }

                            thongTinChuyenXeForm.BringToFront(); 
                            thongTinChuyenXeForm.Show(); 
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Error while fetching trip data: " + ex.Message);
                }
            }
        }
        }
}
