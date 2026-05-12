namespace HeThongBanVeXeKhachDongPhuoc
{
    partial class TrangChu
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
            this.ToolStripMenuItemDangNhap = new System.Windows.Forms.ToolStripMenuItem();
            this.ToolStripMenuItemThoat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.HotPink;
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.ToolStripMenuItemDangNhap,
            this.ToolStripMenuItemThoat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Size = new System.Drawing.Size(662, 27);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // ToolStripMenuItemDangNhap
            // 
            this.ToolStripMenuItemDangNhap.BackColor = System.Drawing.Color.HotPink;
            this.ToolStripMenuItemDangNhap.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ToolStripMenuItemDangNhap.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ToolStripMenuItemDangNhap.Name = "ToolStripMenuItemDangNhap";
            this.ToolStripMenuItemDangNhap.Size = new System.Drawing.Size(98, 23);
            this.ToolStripMenuItemDangNhap.Text = "Đăng nhập";
            this.ToolStripMenuItemDangNhap.Click += new System.EventHandler(this.ToolStripMenuItemDangNhap_Click);
            // 
            // ToolStripMenuItemThoat
            // 
            this.ToolStripMenuItemThoat.Font = new System.Drawing.Font("Times New Roman", 12.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(163)));
            this.ToolStripMenuItemThoat.ForeColor = System.Drawing.SystemColors.ControlText;
            this.ToolStripMenuItemThoat.Name = "ToolStripMenuItemThoat";
            this.ToolStripMenuItemThoat.Size = new System.Drawing.Size(63, 23);
            this.ToolStripMenuItemThoat.Text = "Thoát";
            this.ToolStripMenuItemThoat.Click += new System.EventHandler(this.ToolStripMenuItemThoat_Click);
            // 
            // TrangChu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackgroundImage = global::HeThongBanVeXeKhachDongPhuoc.Properties.Resources.DongPhuoc;
            this.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Stretch;
            this.ClientSize = new System.Drawing.Size(662, 419);
            this.Controls.Add(this.menuStrip1);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.MainMenuStrip = this.menuStrip1;
            this.Name = "TrangChu";
            this.Text = "TrangChu";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemDangNhap;
        private System.Windows.Forms.ToolStripMenuItem ToolStripMenuItemThoat;
    }
}

