using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class BaoCao : ISerializable
    {
        private ThuVien tv; // Dependency _ phụ thuộc vào ThuVien để truy xuất dữ liệu thống kê
        public ThuVien TV { get { return tv; } set { tv = value; } }

        public BaoCao(ThuVien thuVien)
        {
            tv = thuVien;
        }

        protected BaoCao(SerializationInfo info, StreamingContext context)
        {
            tv = (ThuVien)info.GetValue("TV", typeof(ThuVien));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("TV", tv);
        }
        public int TongSoSach()
        {
            if (tv == null || tv.Saches == null) return 0;
            int tong = 0;
            for (int i = 0; i < tv.Saches.Count; i++)
            {
                Sach s = tv.Saches[i];
                if (s != null) tong += s.SoLuong;
            }
            return tong;
        }
        public int TongSoDocGia()
        {
            if (tv == null || tv.NguoiDungs == null) return 0;
            int dem = 0;
            for (int i = 0; i < tv.NguoiDungs.Count; i++)
            {
                NguoiDung nd = tv.NguoiDungs[i];
                if (nd != null && nd is DocGia) dem++;
            }
            return dem;
        }
        public int TongSoPhieuMuon()
        {
            if (tv == null || tv.PhieuMuons == null) return 0;
            return tv.PhieuMuons.Count;
        }
        public double TinhDiemTrungBinhSach(string maSach)
        {
            if (tv == null || tv.PhieuMuons == null) return 0.0;

            int tong = 0;
            int dem = 0;

            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null && pm.MaSach == maSach && pm.Rating > 0)
                {
                    tong += pm.Rating;
                    dem++;
                }
            }
            if (dem == 0) return 0.0;
            return (double)tong / dem;
        }
        public int TongSoSachCoSan()
        {
            if (tv == null || tv.Saches == null) return 0;
            int tong = 0;
            for (int i = 0; i < tv.Saches.Count; i++)
            {
                Sach s = tv.Saches[i];
                if (s != null) tong += s.SoLuongCoSan;
            }
            return tong;
        }
        public int TongSoPhieuQuaHan()
        {
            if (tv == null || tv.PhieuMuons == null) return 0;
            int dem = 0;
            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null && !pm.DaTra() && pm.QuaHan()) dem++;
            }
            return dem;
        }
        public int TongSachDangMuon()
        {
            if (tv == null || tv.PhieuMuons == null) return 0;
            int dem = 0;
            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null && !pm.DaTra()) dem++;
            }
            return dem;
        }
        public decimal TongTienPhatDaNop()
        {
            if (tv == null || tv.PhieuMuons == null) return 0;
            decimal tong = 0;
            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null && pm.DaNopPhat) tong += pm.TienPhat;
            }
            return tong;
        }
        public List<Sach> Top5SachDuocDanhGiaCaoNhat()
        {
            List<Sach> ds = new List<Sach>();
            List<double> diem = new List<double>();

            if (tv == null || tv.Saches == null) return ds;

            for (int i = 0; i < tv.Saches.Count; i++)
            {
                Sach s = tv.Saches[i];
                if (s != null)
                {
                    double d = TinhDiemTrungBinhSach(s.MaSach);
                    if (d > 0)
                    {
                        ds.Add(s);
                        diem.Add(d);
                    }
                }
            }
            for (int i = 0; i < ds.Count - 1; i++)
            {
                for (int j = i + 1; j < ds.Count; j++)
                {
                    if (diem[i] < diem[j])
                    {
                        Sach temp = ds[i];
                        ds[i] = ds[j];
                        ds[j] = temp;

                        double tempD = diem[i];
                        diem[i] = diem[j];
                        diem[j] = tempD;
                    }
                }
            }

            while (ds.Count > 5)
                ds.RemoveAt(ds.Count - 1);

            return ds;
        }
        public List<DateTime> DanhSachNgayMuon()
        {
            List<DateTime> list = new List<DateTime>();
            if (tv == null || tv.PhieuMuons == null) return list;

            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null)
                {
                    DateTime d = pm.NgayMuon.Date;
                    if (!list.Contains(d)) list.Add(d);
                }
            }

            list.Sort();
            return list;
        }
        public int SoLuotMuonTheoNgay(DateTime ngay)
        {
            int dem = 0;
            if (tv == null || tv.PhieuMuons == null) return dem;

            for (int i = 0; i < tv.PhieuMuons.Count; i++)
            {
                PhieuMuon pm = tv.PhieuMuons[i];
                if (pm != null && pm.NgayMuon.Date == ngay) dem++;
            }

            return dem;
        }
    }
}
