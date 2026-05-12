using CrystalDecisions.CrystalReports.Engine;
using CrystalDecisions.ReportAppServer;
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
    public partial class TaoBaoCao : Form
    {
        public TaoBaoCao()
        {
            InitializeComponent();
            LoadChiNhanh();
        }
        public class ChiNhanh
        {
            public string MACN { get; set; }
            public string TENCN { get; set; }

            public override string ToString()
            {
                return TENCN;
            }
        }
        private void LoadChiNhanh()
        {
            KetNoi ketNoi = new KetNoi();
            string query = "SELECT MaCN, TenCN FROM tblChiNhanh";
            using (SqlDataReader reader = ketNoi.ExecuteReader(query, null))
            {
                while (reader.Read())
                {
                    var chiNhanh = new ChiNhanh
                    {
                        MACN = reader["MACN"].ToString(),
                        TENCN = reader["TENCN"].ToString()
                    };
                    cboChiNhanh.Items.Add(chiNhanh);
                }
            }
        }

        private void TaoBaoCao_Load(object sender, EventArgs e)
        {

        }

        private void label4_Click(object sender, EventArgs e)
        {

        }

        private void cboChiNhanh_SelectedIndexChanged(object sender, EventArgs e)
        {

        }

        private void chkNgay_CheckedChanged(object sender, EventArgs e)
        {
            txtNgay.Enabled = chkNgay.Checked;
            txtThang.Enabled = chkNgay.Checked;
            txtNam.Enabled = chkNgay.Checked;

            if (!chkNgay.Checked)
            {
                txtNgay.Clear();
                txtThang.Clear();
                txtNam.Clear();
            }
        }

        private void chkThang_CheckedChanged(object sender, EventArgs e)
        {
            txtThang.Enabled = chkThang.Checked;
            txtNam.Enabled = chkThang.Checked;
            txtNgay.Enabled = false;
            if (!chkThang.Checked)
            {
                txtThang.Clear();
                txtNam.Clear();
            }
        }

        private void chkNam_CheckedChanged(object sender, EventArgs e)
        {
            txtNam.Enabled = chkNam.Checked;
            txtThang.Enabled = false;
            txtNgay.Enabled = false;
            chkThang.Checked = false;
            chkNgay.Checked = false;
        }

        private void btnTao_Click(object sender, EventArgs e)
        {
            try
            {
   
                ReportClass report = null;
                DateTime reportDate = DateTime.MinValue;


                if (chkNgay.Checked)
                {
                    if (string.IsNullOrEmpty(txtNgay.Text) || string.IsNullOrEmpty(txtThang.Text) || string.IsNullOrEmpty(txtNam.Text))
                    {
                        MessageBox.Show("Vui lòng nhập đầy đủ ngày, tháng và năm.");
                        return;
                    }

                    string fullDate = $"{txtNam.Text}-{txtThang.Text.PadLeft(2, '0')}-{txtNgay.Text.PadLeft(2, '0')}";
                    reportDate = DateTime.ParseExact(fullDate, "yyyy-MM-dd", null);
                }

                if (chkNam.Checked && string.IsNullOrEmpty(txtNam.Text))
                {
                    MessageBox.Show("Vui lòng nhập năm.");
                    return;
                }

                if (chkThang.Checked && (string.IsNullOrEmpty(txtThang.Text) || string.IsNullOrEmpty(txtNam.Text)))
                {
                    MessageBox.Show("Vui lòng nhập tháng và năm.");
                    return;
                }

  
                var selectedCN = (ChiNhanh)cboChiNhanh.SelectedItem;
                var maCN = selectedCN.MACN;


                int totalTickets = GetTotalTickets(maCN);
                decimal totalRevenue = GetTotalRevenue(maCN);


                if (chkNgay.Checked)
                {
                    report = new BaoCaoTheoNgay();
                    report.SetParameterValue("@Ngay", reportDate);
                }
                else if (chkThang.Checked)
                {
                    report = new BaoCaoTheoThang();
                    report.SetParameterValue("@Thang", int.Parse(txtThang.Text));
                    report.SetParameterValue("@Nam", int.Parse(txtNam.Text));
                }
                else if (chkNam.Checked)
                {
                    report = new BaoCaoTheoNam();
                    report.SetParameterValue("@Nam", int.Parse(txtNam.Text));
                }
                else
                {
                    MessageBox.Show("Vui lòng chọn ít nhất một tùy chọn (Ngày, Tháng hoặc Năm).");
                    return;
                }

 
                report.SetParameterValue("@MaCN", maCN);
                report.SetParameterValue("@SLVe", totalTickets);
                report.SetParameterValue("@DoanhThu", totalRevenue);


                crystalReportViewer1.ReportSource = report;
                crystalReportViewer1.Refresh();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Đã xảy ra lỗi: " + ex.Message);
            }
        }

        private decimal GetTotalRevenue(string maCN)
        {
            decimal totalRevenue = 0;
            KetNoi ketNoi = new KetNoi();
            string query = @"
        SELECT SUM(loaixe.GiaVe) 
        FROM tblVe ve
        JOIN tblNhanVien nv ON ve.MaNV = nv.MaNV 
        JOIN tblChuyenXe cx ON ve.MaChuyen = cx.MaChuyen 
        JOIN tblLoaiXe loaixe ON cx.MaLoai = loaixe.MaLoai
        WHERE nv.MaCN = @MaCN";


            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@MaCN", maCN),
        new SqlParameter("@Nam", int.Parse(txtNam.Text)) 
    };


            if (chkNgay.Checked)
            {
                query += " AND DAY(ve.NgayTao) = @Ngay AND MONTH(ve.NgayTao) = @Thang AND YEAR(VE.NgayTao) = @Nam";
                parameters.Add(new SqlParameter("@Ngay", int.Parse(txtNgay.Text)));
                parameters.Add(new SqlParameter("@Thang", int.Parse(txtThang.Text)));
            }
            else if (chkThang.Checked)
            {
                query += " AND MONTH(ve.NgayTao) = @Thang AND YEAR(ve.NgayTao) = @Nam";
                parameters.Add(new SqlParameter("@Thang", int.Parse(txtThang.Text)));
            }

            var result = ketNoi.ExecuteScalar(query, parameters.ToArray());
            totalRevenue = result != DBNull.Value ? Convert.ToDecimal(result) : 0;

            return totalRevenue;
        }

        private int GetTotalTickets(string maCN)
        {
            int totalTickets = 0;
            KetNoi ketNoi = new KetNoi();
            string query = @"
        SELECT COUNT(*) 
        FROM tblVe ve
        JOIN tblNhanVien nv ON ve.MaNV = nv.MaNV
        WHERE nv.MaCN = @MaCN";


            var parameters = new List<SqlParameter>
    {
        new SqlParameter("@MaCN", maCN),
        new SqlParameter("@Nam", int.Parse(txtNam.Text)) 
    };


            if (chkNgay.Checked)
            {
                query += " AND DAY(ve.NgayTao) = @Ngay AND MONTH(ve.NgayTao) = @Thang AND YEAR(ve.NgayTao) = @Nam";
                parameters.Add(new SqlParameter("@Ngay", int.Parse(txtNgay.Text)));
                parameters.Add(new SqlParameter("@Thang", int.Parse(txtThang.Text)));
            }
            else if (chkThang.Checked)
            {
                query += " AND MONTH(ve.NgayTao) = @Thang AND YEAR(ve.NgayTao) = @Nam";
                parameters.Add(new SqlParameter("@Thang", int.Parse(txtThang.Text)));
            }

            var result = ketNoi.ExecuteScalar(query, parameters.ToArray());
            totalTickets = result != DBNull.Value ? Convert.ToInt32(result) : 0;

            return totalTickets;
        }
    }
}