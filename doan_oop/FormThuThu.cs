using System;
using System.Windows.Forms;

namespace doan_oop
{
    public partial class FormThuThu : Form
    {
        ThuThu thuThu;
        ThuVien thuVien;
        QuanLyTaiKhoan qltk;

        public FormThuThu(ThuThu tt, ThuVien tv)
        {
            InitializeComponent();
            this.thuThu = tt;
            this.thuVien = tv;
            this.qltk = new QuanLyTaiKhoan(tv);
        }

        private void OpenChildForm(Type formType)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == formType)
                {
                    f.Activate();
                    f.WindowState = FormWindowState.Maximized;
                    return;
                }
            }

            Form formInstance = null;

            if (formType == typeof(FormThongKe))
            {
                formInstance = new FormThongKe(thuVien);
            }
            else
            {
                formInstance = (Form)Activator.CreateInstance(formType, thuVien);
            }

            formInstance.MdiParent = this;
            formInstance.Show();

            formInstance.WindowState = FormWindowState.Normal;
            formInstance.WindowState = FormWindowState.Maximized;
            formInstance.Refresh();
        }

        private void MSach_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormQuanLySach));
        }

        private void MDocGia_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormQuanLyDocGia));
        }

        private void MMuonTra_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormMuonTra));
        }

        private void MPhieuDat_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormQuanLyPhieuDat));
        }

        private void MQuanLyPhat_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormQuanLyPhat));
        }

        private void MThongKe_Click(object sender, EventArgs e)
        {
            OpenChildForm(typeof(FormThongKe));
        }

        private void MDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }
    }
}