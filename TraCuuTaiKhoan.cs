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
    public partial class TraCuuTaiKhoan : Form
    {
        private ChucNangQuanTri _parentForm;
        public TraCuuTaiKhoan(ChucNangQuanTri parentForm)
        {
            InitializeComponent();
            _parentForm = parentForm;
    }

        private void btnTim_Click(object sender, EventArgs e)
        {
            string tenDN = txtTenDN.Text;
            string maNV = txtMaNV.Text;
            string maNQL = txtMaNQL.Text;
            string maNQT = txtMaNQT.Text;

          
            if (string.IsNullOrEmpty(tenDN))
            {
                MessageBox.Show("Tên đăng nhập không được để trống!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

      
            string query = "SELECT * FROM tblTaiKhoan WHERE TenDN = @TenDN";

       
            if (!string.IsNullOrEmpty(maNV))
            {
                query += " AND MaNV = @MaNV";
            }
            else if (!string.IsNullOrEmpty(maNQL))
            {
                query += " AND MaNQL = @MaNQL";
            }
            else if (!string.IsNullOrEmpty(maNQT))
            {
                query += " AND MaNQT = @MaNQT";
            }
            else if (!(string.IsNullOrEmpty(maNV) && string.IsNullOrEmpty(maNQL) && string.IsNullOrEmpty(maNQT)))
            {
                MessageBox.Show("Chỉ được nhập một trong các mã: MaNV, MaNQL, MaNQT.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

  
            KetNoi ketNoi = new KetNoi();
            using (SqlConnection conn = ketNoi.GetConnection())
            {
                try
                {
                    
                    conn.Open();

                 
                    using (SqlCommand cmd = new SqlCommand(query, conn))
                    {
                     
                        cmd.Parameters.AddWithValue("@TenDN", tenDN);

                        if (!string.IsNullOrEmpty(maNV))
                            cmd.Parameters.AddWithValue("@MaNV", maNV);
                        else if (!string.IsNullOrEmpty(maNQL))
                            cmd.Parameters.AddWithValue("@MaNQL", maNQL);
                        else if (!string.IsNullOrEmpty(maNQT))
                            cmd.Parameters.AddWithValue("@MaNQT", maNQT);

                     
                        SqlDataAdapter dataAdapter = new SqlDataAdapter(cmd);
                        DataTable dataTable = new DataTable();
                        dataAdapter.Fill(dataTable);

                    
                        dgvDSTK.DataSource = dataTable;
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi khi tìm kiếm tài khoản: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                }
            }
        }

        private void dgvDSTK_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0) 
            {
                DataGridViewRow row = dgvDSTK.Rows[e.RowIndex];

                string tenDN = row.Cells["TenDN"].Value?.ToString();
                string matKhau = row.Cells["MatKhau"].Value?.ToString();
                string maNV = row.Cells["MaNV"].Value?.ToString();
                string maNQL = row.Cells["MaNQL"].Value?.ToString();
                string maNQT = row.Cells["MaNQT"].Value?.ToString();

               
                ThongTinTaiKhoan thongTinTaiKhoanForm = new ThongTinTaiKhoan(_parentForm);

         
                thongTinTaiKhoanForm.txtTenDN.Text = tenDN;
                thongTinTaiKhoanForm.txtMatKhau.Text = matKhau;

   
                if (!string.IsNullOrEmpty(maNV))
                {
                    thongTinTaiKhoanForm.rdoNV.Checked = true;
                    thongTinTaiKhoanForm.txtMaNV.Text = maNV;
                    thongTinTaiKhoanForm.txtMaNV.Enabled = true;
                    thongTinTaiKhoanForm.txtMaNQL.Enabled = false;
                    thongTinTaiKhoanForm.txtMaNQT.Enabled = false;
                }
                else if (!string.IsNullOrEmpty(maNQL))
                {
                    thongTinTaiKhoanForm.rdoQLy.Checked = true;
                    thongTinTaiKhoanForm.txtMaNQL.Text = maNQL;
                    thongTinTaiKhoanForm.txtMaNQL.Enabled = true;
                    thongTinTaiKhoanForm.txtMaNV.Enabled = false;
                    thongTinTaiKhoanForm.txtMaNQT.Enabled = false;
                }
                else if (!string.IsNullOrEmpty(maNQT))
                {
                    thongTinTaiKhoanForm.rdoQTri.Checked = true;
                    thongTinTaiKhoanForm.txtMaNQT.Text = maNQT;
                    thongTinTaiKhoanForm.txtMaNQT.Enabled = true;
                    thongTinTaiKhoanForm.txtMaNV.Enabled = false;
                    thongTinTaiKhoanForm.txtMaNQL.Enabled = false;
                }
                bool isFormExists = false;
                foreach (Control control in _parentForm.panel1.Controls)
                {
                    if (control is ThongTinTaiKhoan && control.Name == thongTinTaiKhoanForm.Name)
                    {
                        isFormExists = true;
                        break;
                    }
                }

               
                if (!isFormExists)
                {
                    thongTinTaiKhoanForm.TopLevel = false;
                    thongTinTaiKhoanForm.FormBorderStyle = FormBorderStyle.None;
                    thongTinTaiKhoanForm.Dock = DockStyle.Fill;
                    _parentForm.panel1.Controls.Add(thongTinTaiKhoanForm); 
                }

                thongTinTaiKhoanForm.BringToFront(); 
                thongTinTaiKhoanForm.Show(); 
            }
        }
        }
    }
