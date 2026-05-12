using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace HeThongBanVeXeKhachDongPhuoc
{
    public partial class TinhTien : Form
    {
        private decimal tongTien;
        private int soGheDaChon;
        private List<string> gheDaChon;
        private string maChuyen;
        private DateTime ngayKhoiHanh;
        private DateTime gioKhoiHanh;
        private Ve1 formVe1;
        private Ve2 formVe2;
        private Ve3 formVe3;
        private ChucNangNhanVien _parentForm;
        public decimal TongTien {
            get { return tongTien; }
            set { tongTien = value; }
        }
        public TinhTien(ChucNangNhanVien parentForm, List<string> gheDaChon, string maChuyen, DateTime ngayKhoiHanh, DateTime gioKhoiHanh, Ve1 formVe1, Ve2 formVe2, Ve3 formVe3)
        {
            InitializeComponent();
            _parentForm = parentForm;
            this.gheDaChon = gheDaChon;
            this.maChuyen = maChuyen;
            this.ngayKhoiHanh = ngayKhoiHanh;
            this.gioKhoiHanh = gioKhoiHanh;
            this.formVe1 = formVe1;
            this.formVe2 = formVe2;
            this.formVe3 = formVe3;
        }

        private void TinhTien_Load(object sender, EventArgs e)
        {
            txtTongTien.Text = TongTien.ToString("C");
        }

        private void rdoNganHang_CheckedChanged(object sender, EventArgs e)
        {
            if (rdoNganHang.Checked)
            {
                txtTienDua.BackColor = Color.WhiteSmoke; 
                txtTienDua.Enabled = false;

                txtThoiLai.BackColor = Color.WhiteSmoke; 
                txtThoiLai.Enabled = false; 
            }
            else
            {
                txtTienDua.BackColor = Color.White; 
                txtTienDua.Enabled = true;

                txtThoiLai.BackColor = Color.White; 
                txtThoiLai.Enabled = true; 
            }
        }

        private void rdoMoMo_CheckedChanged(object sender, EventArgs e)
        {

            if (rdoMoMo.Checked)
            {
                txtTienDua.BackColor = Color.WhiteSmoke; 
                txtTienDua.Enabled = false; 

                txtThoiLai.BackColor = Color.WhiteSmoke; 
                txtThoiLai.Enabled = false; 
            }
            else
            {
                txtTienDua.BackColor = Color.White; 
                txtTienDua.Enabled = true; 

                txtThoiLai.BackColor = Color.White; 
                txtThoiLai.Enabled = true; 
            }
        }

        private void txtTienDua_TextChanged(object sender, EventArgs e)
        {
            decimal tienDua = 0m;
            decimal totalTien = tongTien;

            if (decimal.TryParse(txtTongTien.Text, out totalTien))
            {
                if (decimal.TryParse(txtTienDua.Text.Replace(",", "").Replace(".", ""), out tienDua))
                {
                    if (tienDua >= totalTien)
                    {
                        decimal thoiLai = tienDua - totalTien;
                        txtThoiLai.Text = thoiLai.ToString("N2");
                    }
                    else
                    {
                        txtThoiLai.Text = "Số tiền không đủ!";
                    }
                }
                else
                {
                    txtThoiLai.Text = ""; 
                }
            }
        }

        private void btnXacNhan_Click(object sender, EventArgs e)
        {
            TaoVe formTaoVe = new TaoVe(maChuyen);  
            bool isFormExists = _parentForm.Panel1.Controls.OfType<TaoVe>().Any();

            if (!isFormExists)
            {
                formTaoVe.TopLevel = false;
                formTaoVe.FormBorderStyle = FormBorderStyle.None;
                formTaoVe.Dock = DockStyle.Fill;
                _parentForm.Panel1.Controls.Add(formTaoVe);
            }
            formTaoVe.BringToFront();
            formTaoVe.Show();
        }
        private void pictureBox1_Click(object sender, EventArgs e)
        {
          
        }
    }
}