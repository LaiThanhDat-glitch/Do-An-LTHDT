using System;
using System.Collections.Generic;
using System.IO;
using System.Runtime.Serialization;
using System.Runtime.Serialization.Formatters.Binary;
using System.Windows.Forms;

namespace doan_oop
{
    [Serializable]
    public class ThuVien : ISerializable
    {
        // Aggregation _ mối quan hệ “has-a”
        private List<NguoiDung> nguoiDungs;
        private List<Sach> saches;
        private List<PhieuMuon> phieuMuons;
        private List<PhieuDatTruoc> phieuDatTruocs;

        public List<NguoiDung> NguoiDungs { get { return nguoiDungs; } set { nguoiDungs = value; } }
        public List<Sach> Saches { get { return saches; } set { saches = value; } }
        public List<PhieuMuon> PhieuMuons { get { return phieuMuons; } set { phieuMuons = value; } }
        public List<PhieuDatTruoc> PhieuDatTruocs { get { return phieuDatTruocs; } set { phieuDatTruocs = value; } }

        public ThuVien()
        {
            nguoiDungs = new List<NguoiDung>();
            saches = new List<Sach>();
            phieuMuons = new List<PhieuMuon>();
            phieuDatTruocs = new List<PhieuDatTruoc>();
        }

        protected ThuVien(SerializationInfo info, StreamingContext context)
        {
            nguoiDungs = (List<NguoiDung>)info.GetValue("NguoiDungs", typeof(List<NguoiDung>));
            saches = (List<Sach>)info.GetValue("Saches", typeof(List<Sach>));
            phieuMuons = (List<PhieuMuon>)info.GetValue("PhieuMuons", typeof(List<PhieuMuon>));
            phieuDatTruocs = (List<PhieuDatTruoc>)info.GetValue("PhieuDatTruocs", typeof(List<PhieuDatTruoc>));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("NguoiDungs", nguoiDungs);
            info.AddValue("Saches", saches);
            info.AddValue("PhieuMuons", phieuMuons);
            info.AddValue("PhieuDatTruocs", phieuDatTruocs);
        }

        public void ThemNguoiDung(NguoiDung nd)
        {
            nguoiDungs.Add(nd);
        }

        public bool XoaNguoiDungTheoTenDangNhap(string ten)
        {
            for (int i = 0; i < nguoiDungs.Count; i++)
            {
                if (nguoiDungs[i].TenDangNhap == ten)
                {
                    nguoiDungs.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public NguoiDung TimNguoiDungTheoTen(string ten)
        {
            foreach (NguoiDung nd in nguoiDungs)
            {
                if (nd.TenDangNhap == ten)
                    return nd;
            }
            return null;
        }

        public void ThemSach(Sach s)
        {
            saches.Add(s);
        }

        public bool XoaSachTheoMa(string ma)
        {
            for (int i = 0; i < saches.Count; i++)
            {
                if (saches[i].MaSach == ma)
                {
                    saches.RemoveAt(i);
                    return true;
                }
            }
            return false;
        }

        public Sach TimSachTheoMa(string ma)
        {
            foreach (Sach s in saches)
            {
                if (s.MaSach == ma)
                    return s;
            }
            return null;
        }

        // Composition _ độc giả bị xóa khỏi hệ thống > toàn bộ các phiếu mượn liên quan đến độc giả đó cũng bị xóa theo,
        public bool XoaSachVaDuLieuLienQuan(string maSach)
        {
            Sach sach = TimSachTheoMa(maSach);
            if (sach == null)
                return false;

            foreach (PhieuMuon pm in PhieuMuons)
            {
                if (pm.MaSach == maSach && !pm.DaTra())
                {
                    return false;
                }
            }

            for (int i = PhieuMuons.Count - 1; i >= 0; i--)
            {
                if (PhieuMuons[i].MaSach == maSach)
                {
                    PhieuMuons.RemoveAt(i);
                }
            }

            for (int i = PhieuDatTruocs.Count - 1; i >= 0; i--)
            {
                if (PhieuDatTruocs[i].MaSach == maSach)
                {
                    PhieuDatTruocs.RemoveAt(i);
                }
            }

            return XoaSachTheoMa(maSach);
        }

        public bool XoaDocGiaVaDuLieuLienQuan(string tenDangNhap)
        {
            NguoiDung nd = TimNguoiDungTheoTen(tenDangNhap);
            if (nd == null || !(nd is DocGia))
                return false;

            DocGia dg = (DocGia)nd;

            foreach (PhieuMuon pm in PhieuMuons)
            {
                if (pm.MaDocGia == dg.MaDocGia && !pm.DaTra())
                {
                    return false;
                }
            }

            foreach (PhieuMuon pm in PhieuMuons)
            {
                if (pm.MaDocGia == dg.MaDocGia && pm.TienPhat > 0 && !pm.DaNopPhat)
                {
                    return false;
                }
            }

            for (int i = PhieuMuons.Count - 1; i >= 0; i--)
            {
                if (PhieuMuons[i].MaDocGia == dg.MaDocGia)
                {
                    PhieuMuons.RemoveAt(i);
                }
            }

            for (int i = PhieuDatTruocs.Count - 1; i >= 0; i--)
            {
                if (PhieuDatTruocs[i].MaDocGia == dg.MaDocGia)
                {
                    PhieuDatTruocs.RemoveAt(i);
                }
            }

            return XoaNguoiDungTheoTenDangNhap(tenDangNhap);
        }

        public void ThemPhieuMuon(PhieuMuon p)
        {
            phieuMuons.Add(p);
        }

        public PhieuMuon TimPhieuMuonTheoMa(string ma)
        {
            foreach (PhieuMuon pm in phieuMuons)
            {
                if (pm.MaPhieu == ma)
                    return pm;
            }
            return null;
        }

        public void ThemPhieuDatTruoc(PhieuDatTruoc p)
        {
            phieuDatTruocs.Add(p);
        }

        public DocGia TimDocGiaTheoMa(string maDocGia)
        {
            foreach (NguoiDung nd in nguoiDungs)
            {
                if (nd is DocGia dg && dg.MaDocGia == maDocGia)
                {
                    return dg;
                }
            }
            return null;
        }

        public List<PhieuMuon> LocPhieuTheoTuKhoa(string tuKhoa)
        {
            List<PhieuMuon> ketQua = new List<PhieuMuon>();

            if (string.IsNullOrWhiteSpace(tuKhoa))
            {
                ketQua.AddRange(phieuMuons);
                return ketQua;
            }

            string key = tuKhoa.ToLower();

            foreach (PhieuMuon pm in phieuMuons)
            {
                string tenDocGia = "";
                string tenSach = "";

                foreach (NguoiDung nd in nguoiDungs)
                {
                    if (nd is DocGia dg && dg.MaDocGia.Equals(pm.MaDocGia, StringComparison.OrdinalIgnoreCase))
                    {
                        tenDocGia = dg.HoTen;
                        break;
                    }
                }

                foreach (Sach s in saches)
                {
                    if (s.MaSach.Equals(pm.MaSach, StringComparison.OrdinalIgnoreCase))
                    {
                        tenSach = s.TieuDe;
                        break;
                    }
                }

                string tinhTrang = pm.DaTra() ? "Đã trả" : "Đang mượn";
                string noiDung = ($"{pm.MaPhieu} {pm.MaSach} {tenSach} {pm.MaDocGia} {tenDocGia} {tinhTrang} {pm.NgayMuon:dd/MM/yyyy}").ToLower();

                if (noiDung.Contains(key))
                {
                    ketQua.Add(pm);
                }
            }

            return ketQua;
        }

        public static void LuuFile(string file, ThuVien tv)
        {
            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Create, FileAccess.Write))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    bf.Serialize(fs, tv);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lưu file: " + ex.Message);
            }
        }

        public static ThuVien DocFile(string file)
        {
            if (!File.Exists(file))
                return new ThuVien();

            try
            {
                using (FileStream fs = new FileStream(file, FileMode.Open, FileAccess.Read))
                {
                    BinaryFormatter bf = new BinaryFormatter();
                    return (ThuVien)bf.Deserialize(fs);
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi đọc file: " + ex.Message);
                return new ThuVien();
            }
        }
    }
}