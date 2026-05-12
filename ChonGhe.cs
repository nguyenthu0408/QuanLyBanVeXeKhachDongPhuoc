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
    public partial class ChonGhe : Form
    {
        private string maChuyen;
        private DateTime gioKhoiHanh;
        private DateTime ngayKhoiHanh;
        KetNoi ketnoi;
        private List<string> gheDaChon = new List<string>();
        private ChucNangNhanVien _parentForm;
        private Ve1 formVe1;
        private Ve2 formVe2;
        private Ve3 formVe3;
        public ChonGhe(string maChuyen, DateTime gioKhoiHanh, DateTime ngayKhoiHanh, Ve1 formVe1, Ve2 formVe2, Ve3 formVe3, ChucNangNhanVien parentForm)
        {
            InitializeComponent();
            this.maChuyen = maChuyen;
            this.gioKhoiHanh = gioKhoiHanh;
            this.ngayKhoiHanh = ngayKhoiHanh;
            this.formVe1 = formVe1;
            this.formVe2 = formVe2;
            this.formVe3 = formVe3;
            ketnoi = new KetNoi();
            _parentForm = parentForm;
        }

        private void ChonGhe_Load(object sender, EventArgs e)
        {
            LoadSeatData();
            AttachClickEventToLabels();
        }
        private void AttachClickEventToLabels()
        {
            foreach (Control control in GetAllControls(this))
            {
                if (control is Label label && label.Name.StartsWith("G"))
                {
                    label.Click += G1_Click;
                }
            }
        }
        private void LoadSeatData()
        {
            using (SqlConnection connection = ketnoi.GetConnection())
            {
                string query = "SELECT SoGhe, TinhTrang FROM tblGheTrong WHERE MaChuyen = @MaChuyen";
                SqlDataAdapter dataAdapter = new SqlDataAdapter(query, connection);
                dataAdapter.SelectCommand.Parameters.AddWithValue("@MaChuyen", maChuyen);

                DataTable dt = new DataTable();
                dataAdapter.Fill(dt);
                List<string> gheDaBan = new List<string>();
                foreach (DataRow row in dt.Rows)
                {
                    string soGhe = row["SoGhe"].ToString().Trim();
                    string tinhTrang = row["TinhTrang"].ToString().Trim();
                    if (tinhTrang == "Ghế đã bán")
                    {
                        gheDaBan.Add(soGhe);
                    }
                }
                foreach (Control control in GetAllControls(this))
                {
                    if (control is Label label && label.Name.StartsWith("G"))
                    {
                        string labelGhe = label.Text.Trim(); 

                        if (gheDaBan.Contains(labelGhe))
                        {
                            label.BackColor = Color.WhiteSmoke; 
                            label.Enabled = false;
                        }
                        else
                        {
                            label.BackColor = Color.White;
                            label.Enabled = true;
                        }
                    }
                }
            }
        }
        private IEnumerable<Control> GetAllControls(Control container)
        {
            foreach (Control control in container.Controls)
            {
                yield return control;

                foreach (Control child in GetAllControls(control))
                {
                    yield return child;
                }
            }
        }

        private void G1_Click(object sender, EventArgs e)
        {
            Label clickedLabel = sender as Label;
            if (clickedLabel != null)
            {
                string soGhe = clickedLabel.Text.Trim();
                if (!gheDaChon.Contains(soGhe))
                {
                    clickedLabel.BackColor = Color.Yellow;
                    gheDaChon.Add(soGhe); 
                }
                else
                {
                    clickedLabel.BackColor = Color.White; 
                    gheDaChon.Remove(soGhe); 
                }

                txtGheDaChon.Text = string.Join(", ", gheDaChon); 
            }
        }

        private void G2_Click(object sender, EventArgs e)
        {

        }

        private void G3_Click(object sender, EventArgs e)
        {

        }

        private void btnChon_Click(object sender, EventArgs e)
        {
            int soGheDaChon = gheDaChon.Count;
            decimal giaVe = GetTicketPrice(maChuyen);

            if (giaVe > 0 && soGheDaChon > 0)
            {
                decimal tongTien = soGheDaChon * giaVe;

                TinhTien formTinhTien = new TinhTien(_parentForm, gheDaChon, maChuyen, ngayKhoiHanh, gioKhoiHanh, formVe1, formVe2, formVe3);
                formTinhTien.TongTien = tongTien; 

                bool isFormExists = _parentForm.Panel1.Controls.OfType<TinhTien>().Any();

                if (!isFormExists)
                {
                    formTinhTien.TopLevel = false;
                    formTinhTien.FormBorderStyle = FormBorderStyle.None;
                    formTinhTien.Dock = DockStyle.Fill;
                    _parentForm.Panel1.Controls.Add(formTinhTien);
                }

                formTinhTien.BringToFront();
                formTinhTien.Show();
            }
            else
            {
                MessageBox.Show("Vui lòng chọn ít nhất một ghế và đảm bảo giá vé hợp lệ.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            }
        }

        private decimal GetTicketPrice(string maChuyen)
        {
            decimal giaVe = 0;
            string maLoai = GetTripCategory(maChuyen);

            if (!string.IsNullOrEmpty(maLoai))
            {
                using (SqlConnection connection = ketnoi.GetConnection())
                {
                    string query = "SELECT GiaVe FROM tblLoaiXe WHERE MaLoai = @MaLoai";
                    SqlCommand command = new SqlCommand(query, connection);
                    command.Parameters.AddWithValue("@MaLoai", maLoai);

                    connection.Open();
                    object result = command.ExecuteScalar();
                    if (result != DBNull.Value)
                    {
                        giaVe = Convert.ToDecimal(result);
                    }
                }
            }

            return giaVe;
        }

        private string GetTripCategory(string maChuyen)
        {
            string maLoai = string.Empty;

            using (SqlConnection connection = ketnoi.GetConnection())
            {
                string query = "SELECT MaLoai FROM tblChuyenXe WHERE MaChuyen = @MaChuyen";
                SqlCommand command = new SqlCommand(query, connection);
                command.Parameters.AddWithValue("@MaChuyen", maChuyen);

                connection.Open();
                maLoai = command.ExecuteScalar() as string;
            }

            return maLoai;
        }

        private void pictureBox1_Click(object sender, EventArgs e)
        {
            this.Hide();
            bool isFormExists = false;
            foreach (Control control in _parentForm.Panel1.Controls)
            {
                if (control is TraCuuChuyenXeNV)
                {
                    isFormExists = true;
                    break;
                }
            }
            if (!isFormExists)
            {
                TraCuuChuyenXeNV formTraCuuChuyenXe = new TraCuuChuyenXeNV(formVe1, formVe2, formVe3, _parentForm);
                formTraCuuChuyenXe.TopLevel = false;  
                formTraCuuChuyenXe.FormBorderStyle = FormBorderStyle.None; 
                formTraCuuChuyenXe.Dock = DockStyle.Fill; 
                _parentForm.Panel1.Controls.Add(formTraCuuChuyenXe);
                formTraCuuChuyenXe.Show();
            }
            else
            {
                foreach (Control control in _parentForm.Panel1.Controls)
                {
                    if (control is TraCuuChuyenXeNV)
                    {
                        control.BringToFront();
                        break;
                    }
                }
            }
        }
    }
}