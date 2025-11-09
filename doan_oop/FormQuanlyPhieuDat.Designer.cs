namespace doan_oop
{
    partial class FormQuanLyPhieuDat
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
            this.lstPhieuDat = new System.Windows.Forms.ListBox();
            this.BtnDuyet = new System.Windows.Forms.Button();
            this.BtnTuChoi = new System.Windows.Forms.Button();
            this.panel1 = new System.Windows.Forms.Panel();
            this.panel1.SuspendLayout();
            this.SuspendLayout();
            // 
            // lstPhieuDat
            // 
            this.lstPhieuDat.FormattingEnabled = true;
            this.lstPhieuDat.ItemHeight = 20;
            this.lstPhieuDat.Location = new System.Drawing.Point(14, 16);
            this.lstPhieuDat.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.lstPhieuDat.Name = "lstPhieuDat";
            this.lstPhieuDat.Size = new System.Drawing.Size(749, 264);
            this.lstPhieuDat.TabIndex = 0;
            // 
            // BtnDuyet
            // 
            this.BtnDuyet.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(40)))));
            this.BtnDuyet.FlatAppearance.BorderSize = 0;
            this.BtnDuyet.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.BtnDuyet.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(200)))), ((int)(((byte)(120)))));
            this.BtnDuyet.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnDuyet.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnDuyet.ForeColor = System.Drawing.Color.White;
            this.BtnDuyet.Location = new System.Drawing.Point(77, 358);
            this.BtnDuyet.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BtnDuyet.Name = "BtnDuyet";
            this.BtnDuyet.Size = new System.Drawing.Size(140, 29);
            this.BtnDuyet.TabIndex = 1;
            this.BtnDuyet.Text = "Duyệt và cấp hạn";
            this.BtnDuyet.UseVisualStyleBackColor = false;
            this.BtnDuyet.Click += new System.EventHandler(this.BtnDuyet_Click);
            // 
            // BtnTuChoi
            // 
            this.BtnTuChoi.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(40)))), ((int)(((byte)(120)))), ((int)(((byte)(40)))));
            this.BtnTuChoi.FlatAppearance.BorderSize = 0;
            this.BtnTuChoi.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(94)))), ((int)(((byte)(32)))));
            this.BtnTuChoi.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(200)))), ((int)(((byte)(120)))));
            this.BtnTuChoi.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.BtnTuChoi.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.BtnTuChoi.ForeColor = System.Drawing.Color.White;
            this.BtnTuChoi.Location = new System.Drawing.Point(247, 358);
            this.BtnTuChoi.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.BtnTuChoi.Name = "BtnTuChoi";
            this.BtnTuChoi.Size = new System.Drawing.Size(75, 29);
            this.BtnTuChoi.TabIndex = 2;
            this.BtnTuChoi.Text = "Từ chối";
            this.BtnTuChoi.UseVisualStyleBackColor = false;
            this.BtnTuChoi.Click += new System.EventHandler(this.BtnTuChoi_Click);
            // 
            // panel1
            // 
            this.panel1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(120)))), ((int)(((byte)(200)))), ((int)(((byte)(120)))));
            this.panel1.Controls.Add(this.lstPhieuDat);
            this.panel1.Location = new System.Drawing.Point(63, 46);
            this.panel1.Name = "panel1";
            this.panel1.Size = new System.Drawing.Size(779, 293);
            this.panel1.TabIndex = 3;
            // 
            // FormQuanLyPhieuDat
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoSize = true;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(224)))), ((int)(((byte)(242)))), ((int)(((byte)(241)))));
            this.ClientSize = new System.Drawing.Size(900, 400);
            this.Controls.Add(this.panel1);
            this.Controls.Add(this.BtnTuChoi);
            this.Controls.Add(this.BtnDuyet);
            this.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "FormQuanLyPhieuDat";
            this.StartPosition = System.Windows.Forms.FormStartPosition.Manual;
            this.Text = "Quản lý phiếu đặt";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.panel1.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.ListBox lstPhieuDat;
        private System.Windows.Forms.Button BtnDuyet;
        private System.Windows.Forms.Button BtnTuChoi;
        private System.Windows.Forms.Panel panel1;
    }
}