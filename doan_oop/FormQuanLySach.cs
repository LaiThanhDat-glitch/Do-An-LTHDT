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
    public partial class FormQuanLySach : Form
    {
        ThuVien thuVien;
        public FormQuanLySach(ThuVien tv)
        {
            this.thuVien = tv;
            InitializeComponent();
            HienThi();
        }

        private void HienThi()
        {
            lstSach.Items.Clear();

            // Tạo danh sách sách và sắp xếp theo mã
            List<Sach> danhSachSach = new List<Sach>();
            for (int i = 0; i < thuVien.Saches.Count; i++)
            {
                danhSachSach.Add(thuVien.Saches[i]);
            }

            // Sắp xếp sách theo mã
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
                lstSach.Items.Add(s.MaSach + " | " + s.TieuDe + " | " + s.TacGia + " | TL:" + s.TheLoai + " | Còn:" + s.SoLuongCoSan + "/" + s.SoLuong);
            }
            lstSach.Items.Add("+ Thêm sách mới");
        }

        private string TimMaSachTrong()
        {
            // Tìm mã sách bị thiếu trong khoảng từ 1 đến 30
            for (int i = 1; i <= 30; i++)
            {
                string maCanTim = "S" + i.ToString("D3");
                bool tonTai = false;

                for (int j = 0; j < thuVien.Saches.Count; j++)
                {
                    if (thuVien.Saches[j].MaSach == maCanTim)
                    {
                        tonTai = true;
                        break;
                    }
                }

                if (!tonTai)
                {
                    return maCanTim; // Trả về mã đầu tiên bị thiếu
                }
            }

            // Nếu không tìm thấy mã nào thiếu, tạo mã mới theo số lượng
            return "S" + (thuVien.Saches.Count + 1).ToString("D3");
        }

        private void LstSach_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstSach.SelectedIndex < 0) return;

            if (lstSach.SelectedIndex == thuVien.Saches.Count)
            {
                txtMa.Text = TimMaSachTrong();
                txtTieuDe.Text = "";
                txtTacGia.Text = "";
                txtTheLoai.Text = "";
                txtNam.Text = "";
                txtNhaXB.Text = "";
                txtSoLuong.Text = "";
                txtMoTa.Text = "";
                return;
            }

            string line = lstSach.SelectedItem.ToString();
            string ma = line.Split(new char[] { ' ' })[0];
            Sach s = thuVien.TimSachTheoMa(ma);
            if (s != null)
            {
                txtMa.Text = s.MaSach;
                txtTieuDe.Text = s.TieuDe;
                txtTacGia.Text = s.TacGia;
                txtTheLoai.Text = s.TheLoai;
                txtNam.Text = s.NamXB.ToString();
                txtNhaXB.Text = s.NhaXB;
                txtSoLuong.Text = s.SoLuongCoSan.ToString();
                txtMoTa.Text = s.MoTa;
            }
        }

        private void BtnThem_Click(object sender, EventArgs e)
        {
            if (txtMa.Text.Trim() == "")
            {
                MessageBox.Show("Mã sách không được rỗng");
                return;
            }

            Sach kiemTra = thuVien.TimSachTheoMa(txtMa.Text.Trim());
            if (kiemTra != null)
            {
                MessageBox.Show("Mã sách đã tồn tại, vui lòng chọn mã khác!");
                return;
            }

            string ma = txtMa.Text.Trim();
            string tieuDe = txtTieuDe.Text.Trim();
            string tacGia = txtTacGia.Text.Trim();
            string theLoai = txtTheLoai.Text.Trim();
            string nhaXB = txtNhaXB.Text.Trim();
            string moTa = txtMoTa.Text.Trim();

            int namXB = 0;
            int soLuong = 0;
            int.TryParse(txtNam.Text.Trim(), out namXB);
            int.TryParse(txtSoLuong.Text.Trim(), out soLuong);
            if (soLuong < 0) soLuong = 0;
            if (string.IsNullOrWhiteSpace(tieuDe) || string.IsNullOrWhiteSpace(tacGia))
            {
                MessageBox.Show("Điền đầy đủ thông tin bắt buộc.");
                return;
            }
            Sach moi = new Sach(ma, tieuDe, tacGia, theLoai, namXB, nhaXB, soLuong, moTa);
            thuVien.Saches.Add(moi);

            MessageBox.Show("Đã thêm sách mới: " + tieuDe);
            HienThi();
            ThuVien.LuuFile("thuvien.dat", thuVien);
        }

        private void BtnSua_Click(object sender, EventArgs e)
        {
            if (txtMa.Text.Trim() == "")
            {
                MessageBox.Show("Chọn sách để sử");
                return;
            }

            Sach s = thuVien.TimSachTheoMa(txtMa.Text.Trim());
            if (s == null)
            {
                MessageBox.Show("Không tìm thấy");
                return;
            }

            s.TieuDe = txtTieuDe.Text.Trim();
            s.TacGia = txtTacGia.Text.Trim();
            s.TheLoai = txtTheLoai.Text.Trim();

            int nam = 0;
            int soMoi = 0;
            int.TryParse(txtNam.Text.Trim(), out nam);
            int.TryParse(txtSoLuong.Text.Trim(), out soMoi);

            s.NamXB = nam;
            s.NhaXB = txtNhaXB.Text.Trim();

            if (soMoi >= 0)
            {
                int daMuon = s.SoLuong - s.SoLuongCoSan;
                s.SoLuong += soMoi;
                s.SoLuongCoSan = s.SoLuong - daMuon;

                MessageBox.Show($"Đã thêm {soMoi} cuốn sách. Tổng: {s.SoLuong} cuốn");
            }
            else
            {
                int giam = Math.Abs(soMoi);
                if (giam > s.SoLuongCoSan)
                {
                    MessageBox.Show($"Không thể giảm {giam} cuốn vì chỉ còn {s.SoLuongCoSan} cuốn có sẵn!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                s.SoLuong -= giam;
                s.SoLuongCoSan -= giam;
                if (s.SoLuong < 0) s.SoLuong = 0;
                if (s.SoLuongCoSan < 0) s.SoLuongCoSan = 0;

                MessageBox.Show($"Đã giảm {giam} cuốn sách. Còn lại: {s.SoLuong} cuốn");
            }

            s.MoTa = txtMoTa.Text.Trim();

            HienThi();
            ThuVien.LuuFile("thuvien.dat", thuVien);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (txtMa.Text.Trim() == "")
            {
                MessageBox.Show("Chọn sách để xóa");
                return;
            }

            string maSach = txtMa.Text.Trim();
            bool ok = thuVien.XoaSachVaDuLieuLienQuan(maSach);

            if (ok)
            {
                MessageBox.Show("Đã xóa sách: " + maSach);
                txtMa.Text = "";
                txtTieuDe.Text = "";
                txtTacGia.Text = "";
                txtTheLoai.Text = "";
                txtNam.Text = "";
                txtNhaXB.Text = "";
                txtSoLuong.Text = "";
                txtMoTa.Text = "";

                HienThi();
                ThuVien.LuuFile("thuvien.dat", thuVien);
            }
            else
            {
                MessageBox.Show("Không thể xóa sách. Sách có thể đang được mượn.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            ThuVien.LuuFile("thuvien.dat", thuVien);
            MessageBox.Show("Đã lưu dữ liệu.");
        }
    }
}