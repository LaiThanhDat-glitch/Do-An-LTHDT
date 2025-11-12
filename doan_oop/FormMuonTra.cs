using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;

namespace doan_oop
{
    public partial class FormMuonTra : Form
    {
        ThuVien thuVien;

        public FormMuonTra(ThuVien tv)
        {
            this.thuVien = tv;
            InitializeComponent();
            LoadPhieu();
            LoadCombos();
            this.Icon = null;
            dtpHan.MinDate = DateTime.Today;
            dtpHan.Value = DateTime.Today.AddDays(5);
        }

        private void LoadCombos()
        {
            cmbDocGia.Items.Clear();
            List<DocGia> danhSachDocGia = new List<DocGia>();
            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia)
                {
                    danhSachDocGia.Add((DocGia)thuVien.NguoiDungs[i]);
                }
            }
            for (int i = 0; i < danhSachDocGia.Count - 1; i++)
            {
                for (int j = i + 1; j < danhSachDocGia.Count; j++)
                {
                    if (string.Compare(danhSachDocGia[i].MaDocGia, danhSachDocGia[j].MaDocGia) > 0)
                    {
                        DocGia temp = danhSachDocGia[i];
                        danhSachDocGia[i] = danhSachDocGia[j];
                        danhSachDocGia[j] = temp;
                    }
                }
            }
            for (int i = 0; i < danhSachDocGia.Count; i++)
            {
                DocGia dg = danhSachDocGia[i];
                cmbDocGia.Items.Add(dg.MaDocGia + " | " + dg.HoTen + " | TK:" + dg.TenDangNhap);
            }

            cmbSach.Items.Clear();
            List<Sach> danhSachSach = new List<Sach>();
            for (int i = 0; i < thuVien.Saches.Count; i++)
            {
                danhSachSach.Add(thuVien.Saches[i]);
            }
            for (int i = 0; i < danhSachSach.Count - 1; i++)
            {
                for (int j = i + 1; j < danhSachSach.Count; j++)
                {
                    if (string.Compare(danhSachSach[i].MaSach, danhSachSach[j].MaSach) > 0)
                    {
                        Sach temp = danhSachSach[i];
                        danhSachSach[i] = danhSachSach[j];
                        danhSachSach[j] = temp;
                    }
                }
            }
            for (int i = 0; i < danhSachSach.Count; i++)
            {
                Sach s = danhSachSach[i];
                cmbSach.Items.Add(s.MaSach + " | " + s.TieuDe + " | Còn:" + s.SoLuongCoSan);
            }
            int maxWidth = cmbSach.DropDownWidth;
            using (Graphics g = cmbSach.CreateGraphics())
            {
                foreach (object item in cmbSach.Items)
                {
                    int newWidth = (int)g.MeasureString(item.ToString(), cmbSach.Font).Width + 2;
                    if (newWidth > maxWidth)
                        maxWidth = newWidth;
                }
            }
            cmbSach.DropDownWidth = maxWidth;

        }


        private void LoadPhieu()
        {
            lstPhieu.Items.Clear();
            int i;
            for (i = 0; i < thuVien.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = thuVien.PhieuMuons[i];
                string tt;
                if (pm.DaTra())
                {
                    tt = "Đã trả";
                }
                else if (pm.QuaHan())
                {
                    tt = "Quá hạn";
                }
                else
                {
                    tt = "Đang mượn";
                }

                string phatInfo = pm.TienPhat > 0 ? " | Phạt: " + pm.TienPhat.ToString("C0") : "";
                string daNop = pm.DaNopPhat ? " (Đã nộp)" : "";
                lstPhieu.Items.Add(pm.MaPhieu + " | " + pm.MaDocGia + " | " + pm.MaSach +
                                   " | Mượn:" + pm.NgayMuon.ToShortDateString() +
                                   " | Trả:" + (pm.DaTra() ? pm.NgayTra.ToShortDateString() : "-") +
                                   " | " + tt + phatInfo + daNop);
            }
            if (lstPhieu.Items.Count > 0)
            {
                lstPhieu.TopIndex = lstPhieu.Items.Count - 1;
                lstPhieu.ClearSelected(); 
            }
        }

        private void BtnMuon_Click(object sender, EventArgs e)
        {
            if (cmbDocGia.SelectedIndex < 0 || cmbSach.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn độc giả và sách.");
                return;
            }

            string dc = cmbDocGia.SelectedItem.ToString();
            string maDG = dc.Split(new char[] { ' ' })[0];
            string sc = cmbSach.SelectedItem.ToString();
            string maS = sc.Split(new char[] { ' ' })[0];

            DocGia dg = null;
            int i;
            for (i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia)
                {
                    DocGia d = (DocGia)thuVien.NguoiDungs[i];
                    if (d.MaDocGia == maDG)
                    {
                        dg = d;
                        break;
                    }
                }
            }

            if (dg == null)
            {
                MessageBox.Show("Không tìm thấy độc giả.");
                return;
            }

            if (!dg.CoTheMuonThem())
            {
                MessageBox.Show("Độc giả đã mượn tối đa 5 cuốn.");
                return;
            }

            Sach s = thuVien.TimSachTheoMa(maS);
            if (s == null)
            {
                MessageBox.Show("Không tìm thấy sách.");
                return;
            }

            if (!s.CoTheMuon())
            {
                MessageBox.Show("Sách hiện không có bản.");
                return;
            }

            DateTime henTra = dtpHan.Value.Date;
            if (henTra < DateTime.Today)
            {
                MessageBox.Show("Ngày hẹn trả không được nhỏ hơn ngày hôm nay.");
                dtpHan.Focus();
                return;
            }

            if (!s.MuonMot())
            {
                MessageBox.Show("Không thể mượn.");
                return;
            }

            string id = "PM" + (thuVien.PhieuMuons.Count + 1).ToString("D4");
            DateTime ngayMuon = DateTime.Now;
            PhieuMuon pm = new PhieuMuon(id, s.MaSach, dg.MaDocGia, ngayMuon, henTra);

            thuVien.ThemPhieuMuon(pm);
            dg.ThemPhieuMuon(pm);

            LoadPhieu();
            LoadCombos();
            ThuVien.LuuFile("thuvien.dat", thuVien);
            MessageBox.Show("Mượn thành công.");
        }

        private void BtnTra_Click(object sender, EventArgs e)
        {
            if (lstPhieu.SelectedIndex < 0)
            {
                MessageBox.Show("Chọn phiếu mượn để trả.");
                return;
            }

            string line = lstPhieu.SelectedItem.ToString();
            string ma = line.Split(new char[] { ' ' })[0];

            PhieuMuon pm = thuVien.TimPhieuMuonTheoMa(ma);
            if (pm == null)
            {
                MessageBox.Show("Không tìm thấy phiếu.");
                return;
            }

            if (pm.DaTra())
            {
                MessageBox.Show("Phiếu đã được trả.");
                return;
            }

            if (pm.QuaHan() && !pm.DaNopPhat)
            {
                MessageBox.Show(
                    "Phiếu mượn này bị quá hạn và chưa được xác nhận đã nộp phạt.\n" +
                    "Không thể thực hiện trả sách cho đến khi xác nhận trong phần 'Quản lý phạt'.",
                    "Chưa xác nhận nộp phạt",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Warning
                );
                return;
            }

            pm.TraSach();
            Sach s = thuVien.TimSachTheoMa(pm.MaSach);
            if (s != null)
            {
                s.TraMot();
                FormNguoiDung.KiemTraDatTruoc(thuVien, s.MaSach);
            }

            LoadPhieu();
            LoadCombos();
            ThuVien.LuuFile("thuvien.dat", thuVien);

            MessageBox.Show("Trả sách thành công. Phạt: " + pm.TienPhat);
        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            string tuKhoa = txtLoc.Text.Trim().ToLower();
            lstPhieu.Items.Clear();

            if (string.IsNullOrEmpty(tuKhoa))
            {
                LoadPhieu();
                return;
            }

            string[] tuKhoaArr = tuKhoa.Split(new char[] { ',', ' ' }, StringSplitOptions.RemoveEmptyEntries);

            List<DateTime> dsNgayLoc = new List<DateTime>();
            foreach (string tk in tuKhoaArr)
            {
                if (DateTime.TryParseExact(tk, "dd/MM/yyyy", null,
                    System.Globalization.DateTimeStyles.None, out DateTime ngay))
                {
                    dsNgayLoc.Add(ngay);
                }
            }

            foreach (PhieuMuon pm in thuVien.PhieuMuons)
            {
                string tenDocGia = "";
                string tenSach = "";
                foreach (NguoiDung nd in thuVien.NguoiDungs)
                {
                    if (nd is DocGia dg && dg.MaDocGia.Equals(pm.MaDocGia, StringComparison.OrdinalIgnoreCase))
                    {
                        tenDocGia = dg.HoTen;
                        break;
                    }
                }
                foreach (Sach s in thuVien.Saches)
                {
                    if (s.MaSach.Equals(pm.MaSach, StringComparison.OrdinalIgnoreCase))
                    {
                        tenSach = s.TieuDe;
                        break;
                    }
                }

                string tinhTrang;
                if (pm.DaTra())
                    tinhTrang = "đã trả";
                else if (pm.QuaHan())
                    tinhTrang = "quá hạn";
                else
                    tinhTrang = "đang mượn";

                string noiDung = (pm.MaPhieu + " " + pm.MaDocGia + " " + tenDocGia + " " +
                                  pm.MaSach + " " + tenSach + " " + tinhTrang +
                                  (pm.TienPhat > 0 ? " phạt" : "") +
                                  (pm.DaNopPhat ? " đã nộp nộp phạt" : "")).ToLower();

                bool hopLe = true;

                foreach (string tk in tuKhoaArr)
                {
                    if (DateTime.TryParseExact(tk, "dd/MM/yyyy", null,
                        System.Globalization.DateTimeStyles.None, out DateTime ngayLoc))
                    {
                        if (pm.NgayMuon.Date < ngayLoc.Date)
                        {
                            hopLe = false;
                            break;
                        }
                    }
                    else if (!noiDung.Contains(tk))
                    {
                        hopLe = false;
                        break;
                    }
                }

                if (hopLe)
                {
                    string hienThi = pm.MaPhieu + " | " + pm.MaDocGia + " | " + pm.MaSach +
                                     " | Mượn:" + pm.NgayMuon.ToString("dd/MM/yyyy") +
                                     " | Trả:" + (pm.DaTra() ? pm.NgayTra.ToString("dd/MM/yyyy") : "-") +
                                     " | " + (pm.DaTra() ? "Đã trả" :
                                             (pm.QuaHan() ? "Quá hạn" : "Đang mượn")) +
                                     (pm.TienPhat > 0 ? " | Phạt: " + pm.TienPhat.ToString("C0") : "") +
                                     (pm.DaNopPhat ? " (Đã nộp)" : "");
                    lstPhieu.Items.Add(hienThi);
                }
            }

            if (lstPhieu.Items.Count == 0)
                lstPhieu.Items.Add("Không tìm thấy kết quả phù hợp.");
        }


        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            txtLoc.Clear();
            LoadPhieu(); 
        }
        private void lstPhieu_DoubleClick(object sender, EventArgs e)
        {
            if (lstPhieu.SelectedIndex < 0)
                return;

            string line = lstPhieu.SelectedItem.ToString();
            if (line.StartsWith("Không tìm thấy")) return;

            string maPhieu = line.Split('|')[0].Trim(); 
            PhieuMuon pm = thuVien.TimPhieuMuonTheoMa(maPhieu);

            if (pm == null)
            {
                MessageBox.Show("Không tìm thấy phiếu mượn này.", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                return;
            }

            DocGia docGia = null;
            foreach (NguoiDung nd in thuVien.NguoiDungs)
            {
                if (nd is DocGia dg && dg.MaDocGia == pm.MaDocGia)
                {
                    docGia = dg;
                    break;
                }
            }

            Sach sach = thuVien.TimSachTheoMa(pm.MaSach);

            string tinhTrang;
            if (pm.DaTra())
                tinhTrang = "Đã trả";
            else if (pm.QuaHan())
                tinhTrang = "Quá hạn";
            else
                tinhTrang = "Đang mượn";

            string chiTiet = $"📘 THÔNG TIN PHIẾU MƯỢN\n" +
                             $"Mã phiếu: {pm.MaPhieu}\n" +
                             $"Tình trạng: {tinhTrang}\n" +
                             $"Ngày mượn: {pm.NgayMuon:dd/MM/yyyy}\n" +
                             $"Hẹn trả: {pm.NgayHenTra:dd/MM/yyyy}\n" +
                             $"Ngày trả: {(pm.DaTra() ? pm.NgayTra.ToString("dd/MM/yyyy") : "-")}\n" +
                             $"Tiền phạt: {(pm.TienPhat > 0 ? pm.TienPhat.ToString("C0") : "0")} {(pm.DaNopPhat ? "(Đã nộp)" : "")}\n\n";

            if (docGia != null)
            {
                chiTiet += $"👤 ĐỘC GIẢ\n" +
                           $"Mã độc giả: {docGia.MaDocGia}\n" +
                           $"Họ tên: {docGia.HoTen}\n" +
                           $"SĐT: {docGia.SoDienThoai}\n" +
                           $"Mã sinh viên: {docGia.MaSinhVien}\n" +
                           $"Trường: {docGia.Truong}\n" +
                           $"Ngày đăng ký: {docGia.NgayDangKy:dd/MM/yyyy}\n\n";
            }

            if (sach != null)
            {
                chiTiet += $"📖 SÁCH\n" +
                           $"Mã sách: {sach.MaSach}\n" +
                           $"Tựa đề: {sach.TieuDe}\n" +
                           $"Tác giả: {sach.TacGia}\n" +
                           $"Thể loại: {sach.TheLoai}\n" +
                           $"Năm XB: {sach.NamXB}\n" +
                           $"Nhà XB: {sach.NhaXB}";
            }

            MessageBox.Show(chiTiet, "Chi tiết phiếu mượn", MessageBoxButtons.OK, MessageBoxIcon.Information);
        }

    }
}
