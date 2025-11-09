using System;
using System.Windows.Forms;

namespace doan_oop
{
    public partial class FormDangNhap : Form
    {
        private ThuVien thuVien;
        private QuanLyTaiKhoan qltk;

        public FormDangNhap(ThuVien tv)
        {
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.None;
            InitializeComponent();
            thuVien = tv;
            qltk = new QuanLyTaiKhoan(tv);
        }

        private void btnDangNhap_Click(object sender, EventArgs e)
        {
            NguoiDung nd;
            bool ok = qltk.DangNhap(txtTen.Text.Trim(), txtMatKhau.Text.Trim(), out nd);

            if (!ok)
            {
                MessageBox.Show("Sai tài khoản hoặc mật khẩu");
                return;
            }

            if (nd is DocGia)
            {
                DocGia dg = (DocGia)nd;
                FormNguoiDung fn = new FormNguoiDung(dg, thuVien);
                fn.FormClosed += new FormClosedEventHandler(FrmClosed_ShowLogin);
                this.Hide();
                fn.Show();
            }
            else if (nd is ThuThu)
            {
                ThuThu tt = (ThuThu)nd;
                FormThuThu ft = new FormThuThu(tt, thuVien);
                ft.FormClosed += new FormClosedEventHandler(FrmClosed_ShowLogin);
                this.Hide();
                ft.Show();
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();
        }

        private void FrmClosed_ShowLogin(object sender, FormClosedEventArgs e)
        {
            this.Show();
        }
    }
}
