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
    public partial class FormQuanLyPhieuDat : Form
    {
        ThuVien tv;

        public FormQuanLyPhieuDat(ThuVien thuVien)
        {
            this.tv = thuVien;
            InitializeComponent();
            HienThiPhieuDat();
            this.Icon = null;

        }

        private void HienThiPhieuDat()
        {
            lstPhieuDat.Items.Clear();
            foreach (PhieuDatTruoc pd in tv.PhieuDatTruocs)
            {
                if (pd.TrangThai == "PENDING")
                {
                    lstPhieuDat.Items.Add(pd.MaDat + " | DG: " + pd.TenDocGia + " | S: " + pd.TenSach + " | Ngày đặt: " + pd.NgayDat.ToShortDateString());
                }
            }
            if (lstPhieuDat.Items.Count == 0)
            {
                lstPhieuDat.Items.Add("Không có phiếu đặt trước đang chờ.");
            }
        }

        private void BtnDuyet_Click(object sender, EventArgs e)
        {
            if (lstPhieuDat.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn một phiếu để duyệt.");
                return;
            }

            string maPhieu = lstPhieuDat.SelectedItem.ToString().Split('|')[0].Trim();
            PhieuDatTruoc pd = null;

            foreach (PhieuDatTruoc p in tv.PhieuDatTruocs)
            {
                if (p.MaDat == maPhieu)
                {
                    pd = p;
                    break;
                }
            }

            if (pd != null)
            {
                pd.TrangThai = "ACCEPTED";
                pd.ThongBao = "Yêu cầu đặt trước của bạn đã được duyệt. Sách sẽ được giữ đến "
                              + pd.Han.ToShortDateString() + ". Vui lòng đến thư viện để mượn.";

                DocGia dg = tv.TimDocGiaTheoMa(pd.MaDocGia);
                if (dg != null)
                {
                    dg.ThemThongBao(pd.ThongBao); 
                }

                MessageBox.Show("Đã duyệt phiếu. Thông báo đã được gửi đến độc giả.");
                HienThiPhieuDat();
                ThuVien.LuuFile("thuvien.dat", tv);
            }

        }

        private void BtnTuChoi_Click(object sender, EventArgs e)
        {
            if (lstPhieuDat.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn một phiếu để từ chối.");
                return;
            }

            string maPhieu = lstPhieuDat.SelectedItem.ToString().Split('|')[0].Trim();
            PhieuDatTruoc pd = null;

            foreach (PhieuDatTruoc p in tv.PhieuDatTruocs)
            {
                if (p.MaDat == maPhieu)
                {
                    pd = p;
                    break;
                }
            }

            if (pd != null)
            {
                pd.TrangThai = "REJECTED";
                pd.ThongBao = "Yêu cầu đặt trước của bạn đã bị từ chối.";

                DocGia dg = tv.TimDocGiaTheoMa(pd.MaDocGia);
                if (dg != null)
                {
                    dg.ThemThongBao(pd.ThongBao);
                }

                MessageBox.Show("Đã từ chối phiếu. Thông báo đã được gửi đến độc giả.");
                HienThiPhieuDat();
                ThuVien.LuuFile("thuvien.dat", tv);
            }

        }
    }
}
