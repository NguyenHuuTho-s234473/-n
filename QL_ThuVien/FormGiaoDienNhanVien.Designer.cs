namespace QL_ThuVien
{
    partial class FormGiaoDienNhanVien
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
            this.components = new System.ComponentModel.Container();
            this.pnlMenu = new System.Windows.Forms.Panel();
            this.btnLapPhieuNhap = new System.Windows.Forms.Button();
            this.btnLapPhieuPhat = new System.Windows.Forms.Button();
            this.btnDangXuat = new System.Windows.Forms.Button();
            this.btnDuyetMuonSach = new System.Windows.Forms.Button();
            this.btnQuanLyDG = new System.Windows.Forms.Button();
            this.btnQuanLySach = new System.Windows.Forms.Button();
            this.lblName = new System.Windows.Forms.Label();
            this.txtTimKiem = new System.Windows.Forms.TextBox();
            this.btnTimKiem = new System.Windows.Forms.Button();
            this.btnBoLoc = new System.Windows.Forms.Button();
            this.cmsMenuBoLoc = new System.Windows.Forms.ContextMenuStrip(this.components);
            this.tsmDocGia = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmSach = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmLoaiSach = new System.Windows.Forms.ToolStripMenuItem();
            this.tsmKeSach = new System.Windows.Forms.ToolStripMenuItem();
            this.dgvTimKiem = new System.Windows.Forms.DataGridView();
            this.pnlMenu.SuspendLayout();
            this.cmsMenuBoLoc.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlMenu
            // 
            this.pnlMenu.BackColor = System.Drawing.Color.Blue;
            this.pnlMenu.Controls.Add(this.btnLapPhieuNhap);
            this.pnlMenu.Controls.Add(this.btnLapPhieuPhat);
            this.pnlMenu.Controls.Add(this.btnDangXuat);
            this.pnlMenu.Controls.Add(this.btnDuyetMuonSach);
            this.pnlMenu.Controls.Add(this.btnQuanLyDG);
            this.pnlMenu.Controls.Add(this.btnQuanLySach);
            this.pnlMenu.Font = new System.Drawing.Font("Times New Roman", 10.8F, ((System.Drawing.FontStyle)((System.Drawing.FontStyle.Bold | System.Drawing.FontStyle.Italic))), System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.pnlMenu.Location = new System.Drawing.Point(0, 0);
            this.pnlMenu.Name = "pnlMenu";
            this.pnlMenu.Size = new System.Drawing.Size(195, 691);
            this.pnlMenu.TabIndex = 0;
            // 
            // btnLapPhieuNhap
            // 
            this.btnLapPhieuNhap.ForeColor = System.Drawing.Color.Red;
            this.btnLapPhieuNhap.Location = new System.Drawing.Point(12, 456);
            this.btnLapPhieuNhap.Name = "btnLapPhieuNhap";
            this.btnLapPhieuNhap.Size = new System.Drawing.Size(169, 53);
            this.btnLapPhieuNhap.TabIndex = 13;
            this.btnLapPhieuNhap.Text = "Lập Phiếu Nhập Sách";
            this.btnLapPhieuNhap.UseVisualStyleBackColor = true;
            // 
            // btnLapPhieuPhat
            // 
            this.btnLapPhieuPhat.ForeColor = System.Drawing.Color.Red;
            this.btnLapPhieuPhat.Location = new System.Drawing.Point(12, 367);
            this.btnLapPhieuPhat.Name = "btnLapPhieuPhat";
            this.btnLapPhieuPhat.Size = new System.Drawing.Size(169, 59);
            this.btnLapPhieuPhat.TabIndex = 12;
            this.btnLapPhieuPhat.Text = "Lập Phiếu Phạt";
            this.btnLapPhieuPhat.UseVisualStyleBackColor = true;
            this.btnLapPhieuPhat.Click += new System.EventHandler(this.btnLapPhieuPhat_Click);
            // 
            // btnDangXuat
            // 
            this.btnDangXuat.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(198)))), ((int)(((byte)(218)))));
            this.btnDangXuat.Location = new System.Drawing.Point(32, 569);
            this.btnDangXuat.Name = "btnDangXuat";
            this.btnDangXuat.Size = new System.Drawing.Size(118, 47);
            this.btnDangXuat.TabIndex = 14;
            this.btnDangXuat.Text = "Đăng xuất";
            this.btnDangXuat.UseVisualStyleBackColor = false;
            this.btnDangXuat.Click += new System.EventHandler(this.btnDangXuat_Click);
            // 
            // btnDuyetMuonSach
            // 
            this.btnDuyetMuonSach.ForeColor = System.Drawing.Color.Red;
            this.btnDuyetMuonSach.Location = new System.Drawing.Point(12, 284);
            this.btnDuyetMuonSach.Name = "btnDuyetMuonSach";
            this.btnDuyetMuonSach.Size = new System.Drawing.Size(169, 55);
            this.btnDuyetMuonSach.TabIndex = 11;
            this.btnDuyetMuonSach.Text = "Duyệt Phiếu Mượn";
            this.btnDuyetMuonSach.UseVisualStyleBackColor = true;
            // 
            // btnQuanLyDG
            // 
            this.btnQuanLyDG.ForeColor = System.Drawing.Color.Red;
            this.btnQuanLyDG.Location = new System.Drawing.Point(12, 206);
            this.btnQuanLyDG.Name = "btnQuanLyDG";
            this.btnQuanLyDG.Size = new System.Drawing.Size(169, 51);
            this.btnQuanLyDG.TabIndex = 10;
            this.btnQuanLyDG.Text = "Quản lý Độc giả";
            this.btnQuanLyDG.UseVisualStyleBackColor = true;
            // 
            // btnQuanLySach
            // 
            this.btnQuanLySach.ForeColor = System.Drawing.Color.Red;
            this.btnQuanLySach.Location = new System.Drawing.Point(12, 129);
            this.btnQuanLySach.Name = "btnQuanLySach";
            this.btnQuanLySach.Size = new System.Drawing.Size(169, 53);
            this.btnQuanLySach.TabIndex = 9;
            this.btnQuanLySach.Text = "Quản lý Sách";
            this.btnQuanLySach.UseVisualStyleBackColor = true;
            // 
            // lblName
            // 
            this.lblName.AutoSize = true;
            this.lblName.BackColor = System.Drawing.Color.White;
            this.lblName.Font = new System.Drawing.Font("Segoe UI Variable Small Semibol", 22.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblName.ForeColor = System.Drawing.Color.MidnightBlue;
            this.lblName.ImeMode = System.Windows.Forms.ImeMode.NoControl;
            this.lblName.Location = new System.Drawing.Point(376, 25);
            this.lblName.Name = "lblName";
            this.lblName.Size = new System.Drawing.Size(311, 49);
            this.lblName.TabIndex = 9;
            this.lblName.Text = "THƯ VIỆN AURA ";
            // 
            // txtTimKiem
            // 
            this.txtTimKiem.AutoCompleteMode = System.Windows.Forms.AutoCompleteMode.SuggestAppend;
            this.txtTimKiem.AutoCompleteSource = System.Windows.Forms.AutoCompleteSource.CustomSource;
            this.txtTimKiem.Location = new System.Drawing.Point(224, 89);
            this.txtTimKiem.Name = "txtTimKiem";
            this.txtTimKiem.Size = new System.Drawing.Size(548, 22);
            this.txtTimKiem.TabIndex = 10;
            this.txtTimKiem.Text = "🔎Tìm kiếm....";
            this.txtTimKiem.TextChanged += new System.EventHandler(this.txtTimKiem_TextChanged);
            // 
            // btnTimKiem
            // 
            this.btnTimKiem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(198)))), ((int)(((byte)(218)))));
            this.btnTimKiem.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnTimKiem.Location = new System.Drawing.Point(794, 77);
            this.btnTimKiem.Name = "btnTimKiem";
            this.btnTimKiem.Size = new System.Drawing.Size(100, 34);
            this.btnTimKiem.TabIndex = 11;
            this.btnTimKiem.Text = "Tìm Kiếm";
            this.btnTimKiem.UseVisualStyleBackColor = false;
            this.btnTimKiem.Click += new System.EventHandler(this.btnTimKiem_Click);
            // 
            // btnBoLoc
            // 
            this.btnBoLoc.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(38)))), ((int)(((byte)(198)))), ((int)(((byte)(218)))));
            this.btnBoLoc.Font = new System.Drawing.Font("Times New Roman", 10.2F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnBoLoc.Location = new System.Drawing.Point(794, 117);
            this.btnBoLoc.Name = "btnBoLoc";
            this.btnBoLoc.Size = new System.Drawing.Size(100, 35);
            this.btnBoLoc.TabIndex = 12;
            this.btnBoLoc.Text = "Bộ lọc";
            this.btnBoLoc.UseVisualStyleBackColor = false;
            this.btnBoLoc.Click += new System.EventHandler(this.btnBoLoc_Click);
            // 
            // cmsMenuBoLoc
            // 
            this.cmsMenuBoLoc.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.cmsMenuBoLoc.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.tsmDocGia,
            this.tsmSach,
            this.tsmLoaiSach,
            this.tsmKeSach});
            this.cmsMenuBoLoc.Name = "cmsMenuBoLoc";
            this.cmsMenuBoLoc.Size = new System.Drawing.Size(140, 100);
            // 
            // tsmDocGia
            // 
            this.tsmDocGia.Name = "tsmDocGia";
            this.tsmDocGia.Size = new System.Drawing.Size(139, 24);
            this.tsmDocGia.Text = "Độc giả";
            this.tsmDocGia.Click += new System.EventHandler(this.tsmDocGia_Click);
            // 
            // tsmSach
            // 
            this.tsmSach.Name = "tsmSach";
            this.tsmSach.Size = new System.Drawing.Size(139, 24);
            this.tsmSach.Text = "Sách";
            this.tsmSach.Click += new System.EventHandler(this.tsmSach_Click);
            // 
            // tsmLoaiSach
            // 
            this.tsmLoaiSach.Name = "tsmLoaiSach";
            this.tsmLoaiSach.Size = new System.Drawing.Size(139, 24);
            this.tsmLoaiSach.Text = "Loại sách";
            this.tsmLoaiSach.Click += new System.EventHandler(this.tsmLoaiSach_Click);
            // 
            // tsmKeSach
            // 
            this.tsmKeSach.Name = "tsmKeSach";
            this.tsmKeSach.Size = new System.Drawing.Size(139, 24);
            this.tsmKeSach.Text = "Kệ sách";
            this.tsmKeSach.Click += new System.EventHandler(this.tsmKeSach_Click);
            // 
            // dgvTimKiem
            // 
            this.dgvTimKiem.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTimKiem.Location = new System.Drawing.Point(211, 166);
            this.dgvTimKiem.Name = "dgvTimKiem";
            this.dgvTimKiem.RowHeadersWidth = 51;
            this.dgvTimKiem.RowTemplate.Height = 24;
            this.dgvTimKiem.Size = new System.Drawing.Size(719, 396);
            this.dgvTimKiem.TabIndex = 15;
            // 
            // FormGiaoDienNhanVien
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 16F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.SystemColors.ActiveCaption;
            this.ClientSize = new System.Drawing.Size(931, 686);
            this.Controls.Add(this.dgvTimKiem);
            this.Controls.Add(this.btnBoLoc);
            this.Controls.Add(this.btnTimKiem);
            this.Controls.Add(this.txtTimKiem);
            this.Controls.Add(this.lblName);
            this.Controls.Add(this.pnlMenu);
            this.Name = "FormGiaoDienNhanVien";
            this.Text = "FormGiaoDienNhanVien";
            this.pnlMenu.ResumeLayout(false);
            this.cmsMenuBoLoc.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvTimKiem)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlMenu;
        private System.Windows.Forms.Button btnQuanLySach;
        private System.Windows.Forms.Label lblName;
        private System.Windows.Forms.Button btnLapPhieuNhap;
        private System.Windows.Forms.Button btnLapPhieuPhat;
        private System.Windows.Forms.Button btnDuyetMuonSach;
        private System.Windows.Forms.Button btnQuanLyDG;
        private System.Windows.Forms.TextBox txtTimKiem;
        private System.Windows.Forms.Button btnTimKiem;
        private System.Windows.Forms.Button btnBoLoc;
        private System.Windows.Forms.ContextMenuStrip cmsMenuBoLoc;
        private System.Windows.Forms.ToolStripMenuItem tsmDocGia;
        private System.Windows.Forms.ToolStripMenuItem tsmSach;
        private System.Windows.Forms.ToolStripMenuItem tsmLoaiSach;
        private System.Windows.Forms.ToolStripMenuItem tsmKeSach;
        private System.Windows.Forms.Button btnDangXuat;
        private System.Windows.Forms.DataGridView dgvTimKiem;
    }
}