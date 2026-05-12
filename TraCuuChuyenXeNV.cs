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
    public partial class TraCuuChuyenXeNV : Form
    {
        public static DateTime GioKhoiHanh { get; private set; }
        public static DateTime NgayKhoiHanh { get; private set; }
        public static string MaChuyen { get; private set; }
        public DataGridViewRow SelectedRow { get; private set; }
        private KetNoi ketNoi;
        private ChucNangNhanVien _parentForm;
        private Ve1 formVe1;
        private Ve2 formVe2;
        private Ve3 formVe3;
        public TraCuuChuyenXeNV(Ve1 formVe1, Ve2 formVe2, Ve3 formVe3, ChucNangNhanVien parentForm)
        {
            InitializeComponent();
            ketNoi = new KetNoi();
            LoadPlaces();
            _parentForm = parentForm;
            this.formVe1 = formVe1;
            this.formVe2 = formVe2;
            this.formVe3 = formVe3;
        }
        public string GetMaChuyen()
        {
            using (TraCuuChuyenXeNV formTraCuuChuyen = new TraCuuChuyenXeNV(formVe1, formVe2, formVe3, _parentForm))
            {
                if (formTraCuuChuyen.ShowDialog() == DialogResult.OK)
                {
                    return MaChuyen;
                }
                else
                {
                    return null;
                }
            }
        }
        public DateTime GetGioKhoiHanh()
        {
            using (TraCuuChuyenXeNV formTraCuuChuyen = new TraCuuChuyenXeNV(formVe1, formVe2, formVe3, _parentForm))
            {
                if (formTraCuuChuyen.ShowDialog() == DialogResult.OK)
                {
                    return GioKhoiHanh;
                }
                else
                {
                    return DateTime.Now;
                }
            }
        }
        public DateTime GetNgayKhoiHanh()
        {
            using (TraCuuChuyenXeNV formTraCuuChuyen = new TraCuuChuyenXeNV(formVe1, formVe2, formVe3, _parentForm))
            {
                if (formTraCuuChuyen.ShowDialog() == DialogResult.OK)
                {
                    return NgayKhoiHanh;
                }
                else
                {
                    return DateTime.Now;
                }
            }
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
        private void dateTimePicker1_ValueChanged(object sender, EventArgs e)
        {

        }

        private void TraCuuChuyenXeNV_Load(object sender, EventArgs e)
        {

        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            try
            {
                if (cboNoiDi.SelectedItem == null || cboNoiDen.SelectedItem == null)
                {
                    MessageBox.Show("Vui lòng chọn nơi đi và nơi đến");
                    return;
                }
                string maNoiDi = ((ComboBoxItem)cboNoiDi.SelectedItem).Value;
                string maNoiDen = ((ComboBoxItem)cboNoiDen.SelectedItem).Value;
                DateTime ngayKhoiHanh = dateTimePicker1.Value.Date;
                string query = @"
        SELECT ChuyenXe.MaChuyen, ChuyenXe.NgayKhoiHanh, NoiDi.TenNoiDi, NoiDen.TenNoiDen, ChuyenXe.MaLoai, ChuyenXe.GioKhoiHanh, ChuyenXe.SLGhe  
        FROM tblChuyenXe ChuyenXe
        JOIN tblNoiDi NoiDi ON ChuyenXe.MaNoiDi = NoiDi.MaNoiDi 
        JOIN tblNoiDen NoiDen ON ChuyenXe.MaNoiDen = NoiDen.MaNoiDen 
        WHERE ChuyenXe.MaNoiDi = @maNoiDi 
        AND ChuyenXe.MaNoiDen = @maNoiDen 
        AND CONVERT(date, ChuyenXe.NgayKhoiHanh) = @ngayKhoiHanh";

                SqlParameter[] parameters = {
            new SqlParameter("@maNoiDi", maNoiDi),
            new SqlParameter("@maNoiDen", maNoiDen),
            new SqlParameter("@ngayKhoiHanh", ngayKhoiHanh)
        };

                DataTable dt = ketNoi.ExecuteDataTable(query, parameters);

              
                if (dt.Rows.Count == 0)
                {
                    MessageBox.Show("Không tìm thấy chuyến xe phù hợp");
                    return;
                }

                dgvDSChuyenXe.DataSource = dt;
                dgvDSChuyenXe.Columns["MaChuyen"].HeaderText = "Mã chuyến";
                dgvDSChuyenXe.Columns["TenNoiDi"].HeaderText = "Nơi đi";
                dgvDSChuyenXe.Columns["TenNoiDen"].HeaderText = "Nơi đến";
                dgvDSChuyenXe.Columns["GioKhoiHanh"].HeaderText = "Giờ khởi hành";
                dgvDSChuyenXe.Columns["NgayKhoiHanh"].HeaderText = "Ngày khởi hành";
                dgvDSChuyenXe.Columns["MaLoai"].HeaderText = "Loại xe";
                dgvDSChuyenXe.Columns["SLGhe"].HeaderText = "Số ghế trống";
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi: " + ex.Message);
            }
        }

        private void dgvDSChuyenXe_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

        }

        private void dgvDSChuyenXe_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
            {
                var maChuyen = dgvDSChuyenXe.Rows[e.RowIndex].Cells["MaChuyen"].Value.ToString();
                var gioKhoiHanh = Convert.ToDateTime(dgvDSChuyenXe.Rows[e.RowIndex].Cells["GioKhoiHanh"].Value);
                var ngayKhoiHanh = Convert.ToDateTime(dgvDSChuyenXe.Rows[e.RowIndex].Cells["NgayKhoiHanh"].Value);
                var loaiXe = dgvDSChuyenXe.Rows[e.RowIndex].Cells["MaLoai"].Value.ToString(); 
        
                Form formChonGhe = null;
                if (loaiXe == "TH")
                {
                    formChonGhe = new ChonGhe(maChuyen, gioKhoiHanh, ngayKhoiHanh, formVe1, formVe2, formVe3, _parentForm); 
                }
                else if (loaiXe == "LM")
                {
                    formChonGhe = new ChonGhe1(maChuyen, gioKhoiHanh, ngayKhoiHanh, formVe1, formVe2, formVe3, _parentForm); 
                }

                if (formChonGhe != null)
                {

                    bool isFormExists = false;
                    foreach (Control control in _parentForm.Panel1.Controls)
                    {
                        if (control is Form && control.Name == formChonGhe.Name)
                        {
                            isFormExists = true;
                            break;
                        }
                    }

                    if (!isFormExists)
                    {
                        formChonGhe.TopLevel = false;
                        formChonGhe.FormBorderStyle = FormBorderStyle.None;
                        formChonGhe.Dock = DockStyle.Fill;
                        _parentForm.Panel1.Controls.Add(formChonGhe);
                    }

                    formChonGhe.BringToFront(); 
                    formChonGhe.Show(); 
                }
            }
        }
    }
}
