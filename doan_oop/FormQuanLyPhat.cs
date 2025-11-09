using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace doan_oop
{
    public partial class FormQuanLyPhat : Form
    {
        ThuVien tv;
        public FormQuanLyPhat(ThuVien tv)
        {
            this.tv = tv;
            InitializeComponent();
            HienThi();
            this.Icon = null;
        }
        private void HienThi()
        {
            lstPhieuQuaHan.Items.Clear();
            foreach (PhieuMuon pm in tv.PhieuMuons)
            {
                if (pm.QuaHan() && !pm.DaNopPhat)
                {
                    pm.TienPhat = pm.TinhPhat();
                    lstPhieuQuaHan.Items.Add(
                        pm.MaPhieu + " | Độc giả: " + pm.MaDocGia +
                        " | Tiền phạt: " + pm.TienPhat.ToString("N0") + " VNĐ"
                    );
                }
            }

            if (lstPhieuQuaHan.Items.Count == 0)
                lstPhieuQuaHan.Items.Add("Không có phiếu phạt cần xác nhận.");
        }

        private void BtnXacNhan_Click(object sender, EventArgs e)
        {
            if (lstPhieuQuaHan.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn một phiếu để xác nhận.");
                return;
            }

            string maPhieu = lstPhieuQuaHan.SelectedItem.ToString().Split('|')[0].Trim();
            PhieuMuon pm = tv.TimPhieuMuonTheoMa(maPhieu);
            if (pm != null)
            {
                pm.TienPhat = pm.TinhPhat();
                pm.DaNopPhat = true;
                for (int i = 0; i < tv.NguoiDungs.Count; i++)
                {
                    NguoiDung nd = tv.NguoiDungs[i];

                    if (nd is DocGia)
                    {
                        DocGia dg = (DocGia)nd;

                        for (int j = 0; j < dg.LichSu.Count; j++)
                        {
                            PhieuMuon p = dg.LichSu[j];
                            if (p.MaPhieu == pm.MaPhieu)
                            {
                                p.TienPhat = pm.TienPhat;
                                p.DaNopPhat = true;
                                break;
                            }
                        }
                    }
                }

                ThuVien.LuuFile("thuvien.dat", tv);
                MessageBox.Show("Đã xác nhận nộp phạt.");
                HienThi();
            }

        }
    }
}
