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
    public partial class TaoVe : Form
    {
        private string gheList;
        private DateTime ngayKhoiHanh;
        private DateTime gioKhoiHanh;
        KetNoi kn = new KetNoi();
        public string MaChuyen { get; set; }
        private string maChuyen;


        public TaoVe(string maChuyen)
        {
            InitializeComponent();
            this.maChuyen = maChuyen; 
        }
        
    private void panel2_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel1_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnInVe_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Tạo vé thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }
private void pictureBox1_Click(object sender, EventArgs e)
        {

        }

        private void panel2_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel3_Paint_1(object sender, PaintEventArgs e)
        {

        }

        private void panel4_Paint_1(object sender, PaintEventArgs e)
        {

        }
    }
}
