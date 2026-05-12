namespace HeThongBanVeXeKhachDongPhuoc
{
    partial class ChucNangNhanVien
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.ToolStripMenuItemDoiMatKhau = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemBanVe = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemTaoBC = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.panel1 = new System.Windows.Forms.Panel();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(192)))), ((int)(((byte)(255)))));
            this.menuStrip1.Dock = System.Windows.Forms.DockStyle.Left;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemDoiMatKhau,
            this.ToolStripMenuItemBanVe,
            this.ToolStripMenuItemTaoBC,
            this.ToolStripMenuItemDangXuat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(139, 423);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ToolStripMenuItemDoiMatKhau
            // 
            this.ToolStripMenuItemDoiMatKhau.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripMenuItemDoiMatKhau.Name = "ToolStripMenuItemDoiMatKhau";
            this.ToolStripMenuItemDoiMatKhau.Size = new System.Drawing.Size(126, 26);
            this.ToolStripMenuItemDoiMatKhau.Text = "Đổi mật khẩu";
            this.ToolStripMenuItemDoiMatKhau.Click += new System.EventHandler(this.ToolStripMenuItemDoiMatKhau_Click);
            // 
            // ToolStripMenuItemBanVe
            // 
            this.ToolStripMenuItemBanVe.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripMenuItemBanVe.Name = "ToolStripMenuItemBanVe";
            this.ToolStripMenuItemBanVe.Size = new System.Drawing.Size(126, 26);
            this.ToolStripMenuItemBanVe.Text = "Bán vé";
            this.ToolStripMenuItemBanVe.Click += new System.EventHandler(this.ToolStripMenuItemBanVe_Click);
            // 
            // ToolStripMenuItemTaoBC
            // 
            this.ToolStripMenuItemTaoBC.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripMenuItemTaoBC.Name = "ToolStripMenuItemTaoBC";
            this.ToolStripMenuItemTaoBC.Size = new System.Drawing.Size(126, 26);
            this.ToolStripMenuItemTaoBC.Text = "Tạo báo cáo";
            this.ToolStripMenuItemTaoBC.Click += new System.EventHandler(this.ToolStripMenuItemTaoBC_Click);
            // 
            // ToolStripMenuItemDangXuat
            // 
            this.ToolStripMenuItemDangXuat.Font = new System.Drawing.Font("Times New Roman", 14.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripMenuItemDangXuat.Name = "ToolStripMenuItemDangXuat";
            this.ToolStripMenuItemDangXuat.Size = new System.Drawing.Size(126, 26);
            this.ToolStripMenuItemDangXuat.Text = "Đăng xuất";
            this.ToolStripMenuItemDangXuat.Click += new System.EventHandler(this.ToolStripMenuItemDangXuat_Click);
            // 
            // panel1
            // 
            this.panel1.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.panel1.Location = new System.Drawing.Point(142, 0);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(524, 419);
            this.panel1.TabIndex = 1;
            // 
            // ChucNangNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(666, 423);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "ChucNangNhanVien";
            this.Text = "ChucNangNhanVien";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemDoiMatKhau;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemBanVe;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemTaoBC;
        private System.Windows.Forms.Panel panel1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemDangXuat;
    }
}