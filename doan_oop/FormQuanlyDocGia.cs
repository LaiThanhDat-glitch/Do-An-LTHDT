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
    public partial class FormQuanLyDocGia : Form
    {
        ThuVien thuVien;
        public FormQuanLyDocGia(ThuVien tv)
        {
            this.thuVien = tv;
            InitializeComponent();
            HienThi();
        }

        private void HienThi()
        {
            lstDocGia.Items.Clear();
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
                lstDocGia.Items.Add(dg.MaDocGia + " | " + dg.HoTen + " | TK: " + dg.TenDangNhap);
            }
            lstDocGia.Items.Add("+ Thêm độc giả mới");
        }

        private string TimMaDocGiaTrong()
        {
            for (int i = 1; i <= 30; i++)
            {
                string maCanTim = "DG" + i.ToString("D3");
                bool tonTai = false;

                for (int j = 0; j < thuVien.NguoiDungs.Count; j++)
                {
                    if (thuVien.NguoiDungs[j] is DocGia)
                    {
                        DocGia dg = (DocGia)thuVien.NguoiDungs[j];
                        if (dg.MaDocGia == maCanTim)
                        {
                            tonTai = true;
                            break;
                        }
                    }
                }

                if (!tonTai)
                {
                    return maCanTim;
                }
            }
            return "DG" + (DemDocGia() + 1).ToString("D3");
        }

        private string TimTenDangNhapTrong()
        {
            for (int i = 1; i <= 30; i++)
            {
                string tenCanTim = "user" + i;
                bool tonTai = false;

                for (int j = 0; j < thuVien.NguoiDungs.Count; j++)
                {
                    if (thuVien.NguoiDungs[j].TenDangNhap == tenCanTim)
                    {
                        tonTai = true;
                        break;
                    }
                }

                if (!tonTai)
                {
                    return tenCanTim;
                }
            }

            return "user" + (DemDocGia() + 1).ToString();
        }

        private void LstDocGia_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (lstDocGia.SelectedIndex < 0) return;

            if (lstDocGia.SelectedIndex == DemDocGia())
            {
                txtMa.Text = TimMaDocGiaTrong();
                txtUser.Text = TimTenDangNhapTrong();
                txtTen.Text = "";
                txtPass.Text = "123";
                txtSdt.Text = "";
                txtMsv.Text = "";
                txtTruong.Text = "";
                return;
            }

            string line = lstDocGia.SelectedItem.ToString();
            string ma = line.Split(new char[] { ' ' })[0];

            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia)
                {
                    DocGia dg = (DocGia)thuVien.NguoiDungs[i];
                    if (dg.MaDocGia == ma)
                    {
                        txtMa.Text = dg.MaDocGia;
                        txtTen.Text = dg.HoTen;
                        txtUser.Text = dg.TenDangNhap;
                        txtPass.Text = dg.MatKhau;
                        txtSdt.Text = dg.SoDienThoai;
                        txtMsv.Text = dg.MaSinhVien;
                        txtTruong.Text = dg.Truong;
                        return;
                    }
                }
            }
        }

        private int DemDocGia()
        {
            int dem = 0;
            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia) dem++;
            }
            return dem;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia)
                {
                    DocGia dg = (DocGia)thuVien.NguoiDungs[i];
                    if (dg.MaDocGia == txtMa.Text.Trim())
                    {
                        dg.HoTen = txtTen.Text.Trim();
                        dg.TenDangNhap = txtUser.Text.Trim();
                        dg.MatKhau = txtPass.Text.Trim();
                        dg.SoDienThoai = txtSdt.Text.Trim();
                        dg.MaSinhVien = string.IsNullOrWhiteSpace(txtMsv.Text) ? "" : txtMsv.Text.Trim();
                        dg.Truong = string.IsNullOrWhiteSpace(txtTruong.Text) ? "" : txtTruong.Text.Trim();

                        MessageBox.Show("Đã cập nhật thông tin độc giả.");
                        HienThi();
                        ThuVien.LuuFile("thuvien.dat", thuVien);
                        return;
                    }
                }
            }

            MessageBox.Show("Không tìm thấy độc giả để sửa.");
        }

        private void BtnCapTaiKhoan_Click(object sender, EventArgs e)
        {
            if (txtUser.Text.Trim() == "" || txtPass.Text.Trim() == "" || txtTen.Text.Trim() == "")
            {
                MessageBox.Show("Điền đầy đủ thông tin bắt buộc (Họ tên, Tài khoản, Mật khẩu).");
                return;
            }
            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i].TenDangNhap == txtUser.Text.Trim())
                {
                    MessageBox.Show("Tên đăng nhập đã tồn tại.");
                    return;
                }
            }

            string maMoi = txtMa.Text.Trim();
            string maSV = string.IsNullOrWhiteSpace(txtMsv.Text) ? "" : txtMsv.Text.Trim();
            string truong = string.IsNullOrWhiteSpace(txtTruong.Text) ? "" : txtTruong.Text.Trim();

            DocGia dg = new DocGia(
                txtUser.Text.Trim(),
                txtPass.Text.Trim(),
                txtTen.Text.Trim(),
                maMoi,
                txtSdt.Text.Trim(),
                maSV,
                truong
            );

            thuVien.ThemNguoiDung(dg);
            MessageBox.Show("Đã thêm độc giả mới: " + txtTen.Text.Trim());
            HienThi();
            ThuVien.LuuFile("thuvien.dat", thuVien);
        }

        private void BtnXoa_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtMa.Text.Trim()))
            {
                MessageBox.Show("Chọn độc giả để xóa.");
                return;
            }

            string maDocGia = txtMa.Text.Trim();

            DocGia docGiaCanXoa = null;
            string tenDangNhap = "";

            for (int i = 0; i < thuVien.NguoiDungs.Count; i++)
            {
                if (thuVien.NguoiDungs[i] is DocGia)
                {
                    DocGia dg = (DocGia)thuVien.NguoiDungs[i];
                    if (dg.MaDocGia == maDocGia)
                    {
                        docGiaCanXoa = dg;
                        tenDangNhap = dg.TenDangNhap;
                        break;
                    }
                }
            }

            if (docGiaCanXoa == null)
            {
                MessageBox.Show("Không tìm thấy độc giả để xóa.");
                return;
            }

            bool coSachDangMuon = false;
            bool coPhatChuaNop = false;
            decimal tongPhat = 0;
            List<string> dsPhieuDangMuon = new List<string>();

            for (int i = 0; i < thuVien.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = thuVien.PhieuMuons[i];
                if (pm.MaDocGia == maDocGia)
                {
                    if (!pm.DaTra())
                    {
                        coSachDangMuon = true;
                        dsPhieuDangMuon.Add(pm.MaPhieu);
                    }
                    if (pm.TienPhat > 0 && !pm.DaNopPhat)
                    {
                        coPhatChuaNop = true;
                        tongPhat += pm.TienPhat;
                    }
                }
            }

            if (coSachDangMuon)
            {
                string danhSach = string.Join(", ", dsPhieuDangMuon);
                MessageBox.Show($"Không thể xóa độc giả này vì đang mượn sách! \n({danhSach})",
                                "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }
            if (coPhatChuaNop)
            {
                MessageBox.Show($"Không thể xóa độc giả này vì còn tiền phạt chưa nộp: {tongPhat.ToString("N0")} VNĐ!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                return;
            }

            bool ok = thuVien.XoaDocGiaVaDuLieuLienQuan(tenDangNhap);

            if (ok)
            {
                MessageBox.Show("Đã xóa độc giả: " + maDocGia);
                txtMa.Text = "";
                txtTen.Text = "";
                txtUser.Text = "";
                txtPass.Text = "";
                txtSdt.Text = "";
                txtMsv.Text = "";
                txtTruong.Text = "";

                HienThi();
                ThuVien.LuuFile("thuvien.dat", thuVien);
            }
            else
            {
                MessageBox.Show("Không xóa được độc giả.");
            }
        }

        private void BtnLuu_Click(object sender, EventArgs e)
        {
            ThuVien.LuuFile("thuvien.dat", thuVien);
            MessageBox.Show("Đã lưu dữ liệu độc giả.");
        }
    }
}