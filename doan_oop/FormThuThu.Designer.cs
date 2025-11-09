namespace doan_oop
{
    partial class FormThuThu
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
            System.ComponentModel.ComponentResourceManager resources = new System.ComponentModel.ComponentResourceManager(typeof(FormThuThu));
            this.menuStrip1 = new System.Windows.Forms.MenuStrip();
            this.mSach = new System.Windows.Forms.ToolStripMenuItem();
            this.mDocGia = new System.Windows.Forms.ToolStripMenuItem();
            this.mMuonTra = new System.Windows.Forms.ToolStripMenuItem();
            this.mPhieuDat = new System.Windows.Forms.ToolStripMenuItem();
            this.mQuanLyPhat = new System.Windows.Forms.ToolStripMenuItem();
            this.mThongKe = new System.Windows.Forms.ToolStripMenuItem();
            this.mDangXuat = new System.Windows.Forms.ToolStripMenuItem();
            this.menuStrip1.SuspendLayout();
            this.SuspendLayout();
            // 
            // menuStrip1
            // 
            this.menuStrip1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(40)))));
            this.menuStrip1.ImageScalingSize = new System.Drawing.Size(20, 20);
            this.menuStrip1.Items.AddRange(new System.Windows.Forms.ToolStripItem[] {
            this.mSach,
            this.mDocGia,
            this.mMuonTra,
            this.mPhieuDat,
            this.mQuanLyPhat,
            this.mThongKe,
            this.mDangXuat});
            this.menuStrip1.Location = new System.Drawing.Point(0, 0);
            this.menuStrip1.Name = "menuStrip1";
            this.menuStrip1.Padding = new System.Windows.Forms.Padding(8, 1, 0, 1);
            this.menuStrip1.Size = new System.Drawing.Size(907, 30);
            this.menuStrip1.TabIndex = 0;
            this.menuStrip1.Text = "menuStrip1";
            // 
            // mSach
            // 
            this.mSach.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mSach.ForeColor = System.Drawing.Color.White;
            this.mSach.Name = "mSach";
            this.mSach.Size = new System.Drawing.Size(112, 28);
            this.mSach.Text = "Quản lý Sách";
            this.mSach.Click += new System.EventHandler(this.MSach_Click);
            // 
            // mDocGia
            // 
            this.mDocGia.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mDocGia.ForeColor = System.Drawing.Color.White;
            this.mDocGia.Name = "mDocGia";
            this.mDocGia.Size = new System.Drawing.Size(153, 28);
            this.mDocGia.Text = "Quản lý Người đọc";
            this.mDocGia.Click += new System.EventHandler(this.MDocGia_Click);
            // 
            // mMuonTra
            // 
            this.mMuonTra.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mMuonTra.ForeColor = System.Drawing.Color.White;
            this.mMuonTra.Name = "mMuonTra";
            this.mMuonTra.Size = new System.Drawing.Size(94, 28);
            this.mMuonTra.Text = "Mượn/Trả";
            this.mMuonTra.Click += new System.EventHandler(this.MMuonTra_Click);
            // 
            // mPhieuDat
            // 
            this.mPhieuDat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mPhieuDat.ForeColor = System.Drawing.Color.White;
            this.mPhieuDat.Name = "mPhieuDat";
            this.mPhieuDat.Size = new System.Drawing.Size(147, 28);
            this.mPhieuDat.Text = "Quản lý Đặt trước";
            this.mPhieuDat.Click += new System.EventHandler(this.MPhieuDat_Click);
            // 
            // mQuanLyPhat
            // 
            this.mQuanLyPhat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mQuanLyPhat.ForeColor = System.Drawing.Color.White;
            this.mQuanLyPhat.Name = "mQuanLyPhat";
            this.mQuanLyPhat.Size = new System.Drawing.Size(112, 28);
            this.mQuanLyPhat.Text = "Quản lý Phạt";
            this.mQuanLyPhat.Click += new System.EventHandler(this.MQuanLyPhat_Click);
            // 
            // mThongKe
            // 
            this.mThongKe.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mThongKe.ForeColor = System.Drawing.Color.White;
            this.mThongKe.Name = "mThongKe";
            this.mThongKe.Size = new System.Drawing.Size(88, 28);
            this.mThongKe.Text = "Thống kê";
            this.mThongKe.Click += new System.EventHandler(this.MThongKe_Click);
            // 
            // mDangXuat
            // 
            this.mDangXuat.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.mDangXuat.ForeColor = System.Drawing.Color.White;
            this.mDangXuat.Name = "mDangXuat";
            this.mDangXuat.Size = new System.Drawing.Size(95, 28);
            this.mDangXuat.Text = "Đăng xuất";
            this.mDangXuat.Click += new System.EventHandler(this.MDangXuat_Click);
            // 
            // FormThuThu
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 17F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(907, 435);
            this.Controls.Add(this.menuStrip1);
            this.Font = new System.Drawing.Font("Segoe UI", 7.8F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.ForeColor = System.Drawing.Color.White;
            this.Icon = ((System.Drawing.Icon)(resources.GetObject("$this.Icon")));
            this.IsMdiContainer = true;
            this.MainMenuStrip = this.menuStrip1;
            this.Margin = new System.Windows.Forms.Padding(2, 4, 2, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormThuThu";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Giao diện thủ thư";
            this.menuStrip1.ResumeLayout(false);
            this.menuStrip1.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion
        private System.Windows.Forms.MenuStrip menuStrip1;
        private System.Windows.Forms.ToolStripMenuItem mSach;
        private System.Windows.Forms.ToolStripMenuItem mDocGia;
        private System.Windows.Forms.ToolStripMenuItem mMuonTra;
        private System.Windows.Forms.ToolStripMenuItem mPhieuDat;
        private System.Windows.Forms.ToolStripMenuItem mQuanLyPhat;
        private System.Windows.Forms.ToolStripMenuItem mThongKe;
        private System.Windows.Forms.ToolStripMenuItem mDangXuat;
    }
}