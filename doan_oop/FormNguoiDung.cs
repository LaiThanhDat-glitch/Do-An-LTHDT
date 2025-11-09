using System;
using System.Collections.Generic;
using System.Globalization;
using System.Text;
using System.Windows.Forms;

namespace doan_oop
{
    public partial class FormNguoiDung : Form
    {
        private DocGia docGia;
        private ThuVien thuVien;

        public FormNguoiDung(DocGia dg, ThuVien tv)
        {
            InitializeComponent();
            label3.Text = "Giao diện người đọc - " + dg.HoTen;
            docGia = dg;
            thuVien = tv;
            LoadLichSu();
        }

        private string RemoveDiacritics(string text)
        {
            if (string.IsNullOrEmpty(text))
                return string.Empty;

            string normalized = text.Normalize(NormalizationForm.FormD);
            StringBuilder sb = new StringBuilder();
            foreach (char c in normalized)
            {
                UnicodeCategory unicodeCategory = CharUnicodeInfo.GetUnicodeCategory(c);
                if (unicodeCategory != UnicodeCategory.NonSpacingMark)
                {
                    sb.Append(c);
                }
            }
            return sb.ToString().Normalize(NormalizationForm.FormC);
        }

        private void btnTim_Click(object sender, EventArgs e)
        {
            lstKetQua.Items.Clear();
            string key = RemoveDiacritics(txtTuKhoa.Text.Trim().ToLower());

            if (string.IsNullOrEmpty(key))
            {
                MessageBox.Show("Vui lòng nhập từ khóa tìm kiếm");
                return;
            }

            bool found = false;

            foreach (Sach s in thuVien.Saches)
            {
                string tieuDe = RemoveDiacritics(s.TieuDe.ToLower());
                string tacGia = RemoveDiacritics(s.TacGia.ToLower());
                string theLoai = RemoveDiacritics(s.TheLoai.ToLower());
                string ma = RemoveDiacritics(s.MaSach.ToLower());

                if (tieuDe.Contains(key) || tacGia.Contains(key) || theLoai.Contains(key) || ma.Contains(key))
                {
                    string status = s.SoLuongCoSan > 0 ? "Có thể mượn" : "Đã hết";
                    string info = s.MaSach + " - " + s.TieuDe +
                        " | Tác giả: " + s.TacGia +
                        " | Thể loại: " + s.TheLoai +
                        " | " + status +
                        " | Số lượng còn: " + s.SoLuongCoSan + "/" + s.SoLuong;
                    lstKetQua.Items.Add(info);
                    found = true;
                }
            }

            if (!found)
            {
                lstKetQua.Items.Add("Không tìm thấy sách phù hợp.");
            }
        }

        private void btnDatTruoc_Click(object sender, EventArgs e)
        {
            if (lstKetQua.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn 1 sách để đặt trước trong danh sách kết quả.");
                return;
            }

            string selected = lstKetQua.SelectedItem.ToString();
            string[] parts = selected.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string ma = parts[0];

            Sach s = thuVien.TimSachTheoMa(ma);
            if (s == null)
            {
                MessageBox.Show("Không tìm thấy sách.");
                return;
            }

            foreach (PhieuDatTruoc datTruoc in thuVien.PhieuDatTruocs)
            {
                if (datTruoc.MaDocGia == docGia.MaDocGia &&
                    datTruoc.MaSach == s.MaSach &&
                    datTruoc.TrangThai == "PENDING")
                {
                    MessageBox.Show("Bạn đã đặt trước sách này rồi.");
                    return;
                }
            }

            string id = "D" + (thuVien.PhieuDatTruocs.Count + 1).ToString("D4");
            PhieuDatTruoc pd = new PhieuDatTruoc(id, s.MaSach, s.TieuDe, docGia.MaDocGia, docGia.HoTen);

            if (s.SoLuongCoSan == 0)
            {
                pd.TrangThai = "CHỜ_SÁCH_TRẢ";
                MessageBox.Show("Sách hiện đang hết. Bạn đã được thêm vào danh sách chờ.");
            }
            else
            {
                pd.TrangThai = "PENDING";
                MessageBox.Show("Đặt trước thành công.");
            }

            thuVien.ThemPhieuDatTruoc(pd);
            ThuVien.LuuFile("thuvien.dat", thuVien);
        }

        private void LoadLichSu()
        {
            lstLichSu.Items.Clear();

            if (docGia.LichSu.Count == 0)
            {
                lstLichSu.Items.Add("Chưa có lịch sử mượn sách.");
                return;
            }

            foreach (PhieuMuon pm in docGia.LichSu)
            {
                Sach s = thuVien.TimSachTheoMa(pm.MaSach);
                string tenSach = s != null ? s.TieuDe : "Không xác định";

                string tt;
                if (pm.DaTra())
                    tt = "Đã trả";
                else if (pm.QuaHan())
                    tt = "QUÁ HẠN";
                else
                    tt = "Đang mượn";

                string ngayTra = pm.DaTra() ? pm.NgayTra.ToShortDateString() : "Chưa trả";
                string phat = pm.TienPhat > 0 ? " | Phạt: " + pm.TienPhat.ToString("#,##0") + " VNĐ" : "";

                lstLichSu.Items.Add(pm.MaPhieu + " | " + tenSach +
                    " | Mượn: " + pm.NgayMuon.ToShortDateString() +
                    " | Hẹn trả: " + pm.NgayHenTra.ToShortDateString() +
                    " | Trả: " + ngayTra + " | " + tt + phat);
            }
        }

        private void lstLichSu_DoubleClick(object sender, EventArgs e)
        {
            if (lstLichSu.SelectedIndex < 0) return;

            PhieuMuon pm = docGia.LichSu[lstLichSu.SelectedIndex];
            if (!pm.DaTra())
            {
                MessageBox.Show("Chỉ có thể đánh giá sách đã trả.");
                return;
            }

            string input = Microsoft.VisualBasic.Interaction.InputBox(
                "Nhập số sao đánh giá (1-5):",
                "Đánh giá sách",
                "5"
            );

            int rating;
            if (int.TryParse(input, out rating) && rating >= 1 && rating <= 5)
            {
                pm.Rating = rating;
                ThuVien.LuuFile("thuvien.dat", thuVien);
                MessageBox.Show("Cảm ơn bạn đã đánh giá!");
            }
            else
            {
                MessageBox.Show("Đánh giá không hợp lệ.");
            }
        }

        private void btnDangXuat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void lstKetQua_DoubleClick(object sender, EventArgs e)
        {
            if (lstKetQua.SelectedItem == null) return;

            string selected = lstKetQua.SelectedItem.ToString();
            string[] parts = selected.Split(new char[] { ' ' }, StringSplitOptions.RemoveEmptyEntries);
            string ma = parts[0];

            Sach sach = thuVien.TimSachTheoMa(ma);
            if (sach != null)
            {
                MessageBox.Show(
                    "Tên sách: " + sach.TieuDe + "\n" +
                    "Tác giả: " + sach.TacGia + "\n" +
                    "Năm XB: " + sach.NamXB + "\n" +
                    "Thể loại: " + sach.TheLoai + "\n" +
                    "NXB: " + sach.NhaXB + "\n" +
                    "Mô tả: " + sach.MoTa,
                    "Thông tin sách",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Information
                );
            }
        }

        private void btnThongBao_Click(object sender, EventArgs e)
        {
            List<string> thongBaos = new List<string>();

            foreach (PhieuMuon pm in docGia.LichSu)
            {
                if (pm.QuaHan() && !pm.DaTra())
                {
                    Sach s = thuVien.TimSachTheoMa(pm.MaSach);
                    string tenSach = s != null ? s.TieuDe : "Không xác định";
                    thongBaos.Add("Sách '" + tenSach + "' quá hạn " + pm.SoNgayQuaHan() +
                        " ngày. Tiền phạt: " + pm.TinhPhat().ToString("#,##0") + " VNĐ");
                }
            }

            foreach (ThongBao tb in docGia.ThongBaos)
            {
                thongBaos.Add(tb.NgayTao.ToString("dd/MM/yyyy HH:mm") + " - " + tb.NoiDung);
            }

            if (thongBaos.Count == 0)
            {
                MessageBox.Show("Không có thông báo nào.");
                return;
            }

            string msg = "";
            for (int i = 0; i < thongBaos.Count; i++)
            {
                msg += "- " + thongBaos[i] + "\n";
            }

            MessageBox.Show(msg, "Thông báo");

            docGia.ThongBaos.Clear();
            ThuVien.LuuFile("thuvien.dat", thuVien);
        }

        public static void KiemTraDatTruoc(ThuVien tv, string maSach)
        {
            Sach s = tv.TimSachTheoMa(maSach);
            if (s == null || s.SoLuongCoSan <= 0) return;

            PhieuDatTruoc phieu = null;

            foreach (PhieuDatTruoc p in tv.PhieuDatTruocs)
            {
                if (p.MaSach == maSach && p.TrangThai == "CHỜ_SÁCH_TRẢ")
                {
                    phieu = p;
                    break;
                }
            }

            if (phieu != null)
            {
                phieu.TrangThai = "PENDING";
                DocGia dg = tv.TimDocGiaTheoMa(phieu.MaDocGia);
                if (dg != null)
                {
                    dg.ThongBaos.Add(new ThongBao("Sách '" + s.TieuDe + "' mà bạn đặt trước hiện đã có sẵn!"));
                }
                ThuVien.LuuFile("thuvien.dat", tv);
            }
        }
    }
}
