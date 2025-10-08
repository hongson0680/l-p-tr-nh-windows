namespace LeHongSon_2380601916_TH3_bai2
{
    partial class themsinhvien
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
            this.MSSV = new System.Windows.Forms.Label();
            this.TenSinhVien = new System.Windows.Forms.Label();
            this.Khoa = new System.Windows.Forms.Label();
            this.DiemTrungBinh = new System.Windows.Forms.Label();
            this.MSSVtxt = new System.Windows.Forms.TextBox();
            this.TenSinhVientxt = new System.Windows.Forms.TextBox();
            this.DiemTBtxt = new System.Windows.Forms.TextBox();
            this.Khoatxt = new System.Windows.Forms.ComboBox();
            this.btnThemMoi = new System.Windows.Forms.Button();
            this.btnThoat = new System.Windows.Forms.Button();
            this.SuspendLayout();
            // 
            // MSSV
            // 
            this.MSSV.AutoSize = true;
            this.MSSV.Location = new System.Drawing.Point(177, 101);
            this.MSSV.Name = "MSSV";
            this.MSSV.Size = new System.Drawing.Size(86, 13);
            this.MSSV.TabIndex = 0;
            this.MSSV.Text = "Mã Số Sinh Viên";
            // 
            // TenSinhVien
            // 
            this.TenSinhVien.AutoSize = true;
            this.TenSinhVien.Location = new System.Drawing.Point(177, 147);
            this.TenSinhVien.Name = "TenSinhVien";
            this.TenSinhVien.Size = new System.Drawing.Size(74, 13);
            this.TenSinhVien.TabIndex = 1;
            this.TenSinhVien.Text = "Tên Sinh Viên";
            // 
            // Khoa
            // 
            this.Khoa.AutoSize = true;
            this.Khoa.Location = new System.Drawing.Point(177, 192);
            this.Khoa.Name = "Khoa";
            this.Khoa.Size = new System.Drawing.Size(32, 13);
            this.Khoa.TabIndex = 1;
            this.Khoa.Text = "Khoa";
            // 
            // DiemTrungBinh
            // 
            this.DiemTrungBinh.AutoSize = true;
            this.DiemTrungBinh.Location = new System.Drawing.Point(177, 240);
            this.DiemTrungBinh.Name = "DiemTrungBinh";
            this.DiemTrungBinh.Size = new System.Drawing.Size(86, 13);
            this.DiemTrungBinh.TabIndex = 1;
            this.DiemTrungBinh.Text = "Điểm Trung Bình";
            // 
            // MSSVtxt
            // 
            this.MSSVtxt.Location = new System.Drawing.Point(299, 101);
            this.MSSVtxt.Name = "MSSVtxt";
            this.MSSVtxt.Size = new System.Drawing.Size(100, 20);
            this.MSSVtxt.TabIndex = 2;
            // 
            // TenSinhVientxt
            // 
            this.TenSinhVientxt.Location = new System.Drawing.Point(299, 144);
            this.TenSinhVientxt.Name = "TenSinhVientxt";
            this.TenSinhVientxt.Size = new System.Drawing.Size(100, 20);
            this.TenSinhVientxt.TabIndex = 2;
            // 
            // DiemTBtxt
            // 
            this.DiemTBtxt.Location = new System.Drawing.Point(299, 233);
            this.DiemTBtxt.Name = "DiemTBtxt";
            this.DiemTBtxt.Size = new System.Drawing.Size(100, 20);
            this.DiemTBtxt.TabIndex = 2;
            // 
            // Khoatxt
            // 
            this.Khoatxt.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.Khoatxt.FormattingEnabled = true;
            this.Khoatxt.Items.AddRange(new object[] {
            "Công nghệ thông tin",
            "Quản trị kinh doanh",
            "Ngôn ngữ Anh"});
            this.Khoatxt.Location = new System.Drawing.Point(299, 192);
            this.Khoatxt.Name = "Khoatxt";
            this.Khoatxt.Size = new System.Drawing.Size(121, 21);
            this.Khoatxt.TabIndex = 3;
            // 
            // btnThemMoi
            // 
            this.btnThemMoi.Location = new System.Drawing.Point(405, 305);
            this.btnThemMoi.Name = "btnThemMoi";
            this.btnThemMoi.Size = new System.Drawing.Size(75, 23);
            this.btnThemMoi.TabIndex = 4;
            this.btnThemMoi.Text = "Thêm mới";
            this.btnThemMoi.UseVisualStyleBackColor = true;
            this.btnThemMoi.Click += new System.EventHandler(this.btnThemMoi_Click);
            // 
            // btnThoat
            // 
            this.btnThoat.Location = new System.Drawing.Point(525, 305);
            this.btnThoat.Name = "btnThoat";
            this.btnThoat.Size = new System.Drawing.Size(75, 23);
            this.btnThoat.TabIndex = 4;
            this.btnThoat.Text = "Thoát";
            this.btnThoat.UseVisualStyleBackColor = true;
            this.btnThoat.Click += new System.EventHandler(this.Button1_Click);
            // 
            // themsinhvien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(6F, 13F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 450);
            this.Controls.Add(this.btnThoat);
            this.Controls.Add(this.btnThemMoi);
            this.Controls.Add(this.Khoatxt);
            this.Controls.Add(this.DiemTBtxt);
            this.Controls.Add(this.TenSinhVientxt);
            this.Controls.Add(this.MSSVtxt);
            this.Controls.Add(this.DiemTrungBinh);
            this.Controls.Add(this.Khoa);
            this.Controls.Add(this.TenSinhVien);
            this.Controls.Add(this.MSSV);
            this.Name = "themsinhvien";
            this.Text = "themsinhvien";
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Label MSSV;
        private System.Windows.Forms.Label TenSinhVien;
        private System.Windows.Forms.Label Khoa;
        private System.Windows.Forms.Label DiemTrungBinh;
        private System.Windows.Forms.TextBox MSSVtxt;
        private System.Windows.Forms.TextBox TenSinhVientxt;
        private System.Windows.Forms.TextBox DiemTBtxt;
        private System.Windows.Forms.ComboBox Khoatxt;
        private System.Windows.Forms.Button btnThemMoi;
        private System.Windows.Forms.Button btnThoat;
    }
}