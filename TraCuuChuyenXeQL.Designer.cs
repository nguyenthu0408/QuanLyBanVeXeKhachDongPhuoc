namespace HeThongBanVeXeKhachDongPhuoc
{
    partial class TraCuuChuyenXeQL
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
            this.dgvDSChuyenXe = new System.Windows.Forms.DataGridView();
            this.btnTim = new System.Windows.Forms.Button();
            this.dateTimePicker1 = new System.Windows.Forms.DateTimePicker();
            this.label3 = new System.Windows.Forms.Label();
            this.cboNoiDen = new System.Windows.Forms.ComboBox();
            this.label2 = new System.Windows.Forms.Label();
            this.cboNoiDi = new System.Windows.Forms.ComboBox();
            this.label1 = new System.Windows.Forms.Label();
            this.label4 = new System.Windows.Forms.Label();
            this.txtMaChuyen = new System.Windows.Forms.TextBox();
            this.txtMaNQL = new System.Windows.Forms.TextBox();
            this.label5 = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSChuyenXe)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvDSChuyenXe
            // 
            this.dgvDSChuyenXe.BackgroundColor = System.Drawing.Color.MistyRose;
            this.dgvDSChuyenXe.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvDSChuyenXe.Location = new System.Drawing.Point(2, 107);
            this.dgvDSChuyenXe.Name = "dgvDSChuyenXe";
            this.dgvDSChuyenXe.Size = new System.Drawing.Size(463, 270);
            this.dgvDSChuyenXe.TabIndex = 16;
            this.dgvDSChuyenXe.CellContentClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSChuyenXe_CellContentClick);
            this.dgvDSChuyenXe.CellContentDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSChuyenXe_CellContentDoubleClick);
            this.dgvDSChuyenXe.CellDoubleClick += new System.Windows.Forms.DataGridViewCellEventHandler(this.dgvDSChuyenXe_CellDoubleClick);
            // 
            // btnTim
            // 
            this.btnTim.AutoSize = true;
            this.btnTim.BackColor = System.Drawing.Color.LightPink;
            this.btnTim.BackgroundImageLayout = System.Windows.Forms.ImageLayout.None;
            this.btnTim.Font = new System.Drawing.Font("Times New Roman", 11.25F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTim.Location = new System.Drawing.Point(364, 70);
            this.btnTim.Name = "btnTim";
            this.btnTim.Size = new System.Drawing.Size(50, 31);
            this.btnTim.TabIndex = 15;
            this.btnTim.Text = "Tìm";
            this.btnTim.UseVisualStyleBackColor = false;
            this.btnTim.Click += new System.EventHandler(this.btnTim_Click);
            // 
            // dateTimePicker1
            // 
            this.dateTimePicker1.CalendarFont = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.CustomFormat = "yyyy-MM-dd";
            this.dateTimePicker1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dateTimePicker1.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dateTimePicker1.Location = new System.Drawing.Point(125, 39);
            this.dateTimePicker1.Name = "dateTimePicker1";
            this.dateTimePicker1.Size = new System.Drawing.Size(100, 22);
            this.dateTimePicker1.TabIndex = 14;
            // 
            // label3
            // 
            this.label3.AutoSize = true;
            this.label3.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label3.Location = new System.Drawing.Point(69, 42);
            this.label3.Name = "label3";
            this.label3.Size = new System.Drawing.Size(52, 15);
            this.label3.TabIndex = 13;
            this.label3.Text = "Ngày đi:";
            // 
            // cboNoiDen
            // 
            this.cboNoiDen.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNoiDen.FormattingEnabled = true;
            this.cboNoiDen.Location = new System.Drawing.Point(295, 38);
            this.cboNoiDen.Name = "cboNoiDen";
            this.cboNoiDen.Size = new System.Drawing.Size(119, 23);
            this.cboNoiDen.TabIndex = 12;
            this.cboNoiDen.SelectedIndexChanged += new System.EventHandler(this.cboNoiDen_SelectedIndexChanged);
            // 
            // label2
            // 
            this.label2.AutoSize = true;
            this.label2.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label2.Location = new System.Drawing.Point(238, 42);
            this.label2.Name = "label2";
            this.label2.Size = new System.Drawing.Size(53, 15);
            this.label2.TabIndex = 11;
            this.label2.Text = "Nơi đến:";
            this.label2.Click += new System.EventHandler(this.label2_Click);
            // 
            // cboNoiDi
            // 
            this.cboNoiDi.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cboNoiDi.FormattingEnabled = true;
            this.cboNoiDi.Location = new System.Drawing.Point(295, 9);
            this.cboNoiDi.Name = "cboNoiDi";
            this.cboNoiDi.Size = new System.Drawing.Size(119, 23);
            this.cboNoiDi.TabIndex = 10;
            this.cboNoiDi.SelectedIndexChanged += new System.EventHandler(this.cboNoiDi_SelectedIndexChanged);
            // 
            // label1
            // 
            this.label1.AutoSize = true;
            this.label1.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label1.Location = new System.Drawing.Point(247, 14);
            this.label1.Name = "label1";
            this.label1.Size = new System.Drawing.Size(44, 15);
            this.label1.TabIndex = 9;
            this.label1.Text = "Nơi đi:";
            this.label1.Click += new System.EventHandler(this.label1_Click);
            // 
            // label4
            // 
            this.label4.AutoSize = true;
            this.label4.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label4.Location = new System.Drawing.Point(51, 14);
            this.label4.Name = "label4";
            this.label4.Size = new System.Drawing.Size(70, 15);
            this.label4.TabIndex = 17;
            this.label4.Text = "Mã chuyến:";
            // 
            // txtMaChuyen
            // 
            this.txtMaChuyen.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaChuyen.Location = new System.Drawing.Point(125, 11);
            this.txtMaChuyen.Name = "txtMaChuyen";
            this.txtMaChuyen.Size = new System.Drawing.Size(100, 22);
            this.txtMaChuyen.TabIndex = 18;
            // 
            // txtMaNQL
            // 
            this.txtMaNQL.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.txtMaNQL.Location = new System.Drawing.Point(125, 67);
            this.txtMaNQL.Name = "txtMaNQL";
            this.txtMaNQL.Size = new System.Drawing.Size(100, 22);
            this.txtMaNQL.TabIndex = 20;
            // 
            // label5
            // 
            this.label5.AutoSize = true;
            this.label5.Font = new System.Drawing.Font("Times New Roman", 9.75F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.label5.Location = new System.Drawing.Point(51, 70);
            this.label5.Name = "label5";
            this.label5.Size = new System.Drawing.Size(65, 15);
            this.label5.TabIndex = 19;
            this.label5.Text = "Người tạo:";
            // 
            // TraCuuChuyenXeQL
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.MistyRose;
            this.ClientSize = new System.Drawing.Size(468, 380);
            this.Controls.Add(this.txtMaNQL);
            this.Controls.Add(this.label5);
            this.Controls.Add(this.txtMaChuyen);
            this.Controls.Add(this.label4);
            this.Controls.Add(this.dgvDSChuyenXe);
            this.Controls.Add(this.btnTim);
            this.Controls.Add(this.dateTimePicker1);
            this.Controls.Add(this.label3);
            this.Controls.Add(this.cboNoiDen);
            this.Controls.Add(this.label2);
            this.Controls.Add(this.cboNoiDi);
            this.Controls.Add(this.label1);
            this.Cursor = System.Windows.Forms.Cursors.Default;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Fixed3D;
            this.Name = "TraCuuChuyenXeQL";
            this.Text = "TraCuuChuyenXe";
            this.Load += new System.EventHandler(this.TraCuuChuyenXeQL_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvDSChuyenXe)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvDSChuyenXe;
        private System.Windows.Forms.Button btnTim;
        private System.Windows.Forms.DateTimePicker dateTimePicker1;
        private System.Windows.Forms.Label label3;
        private System.Windows.Forms.ComboBox cboNoiDen;
        private System.Windows.Forms.Label label2;
        private System.Windows.Forms.ComboBox cboNoiDi;
        private System.Windows.Forms.Label label1;
        private System.Windows.Forms.Label label4;
        private System.Windows.Forms.TextBox txtMaChuyen;
        private System.Windows.Forms.TextBox txtMaNQL;
        private System.Windows.Forms.Label label5;
    }
}