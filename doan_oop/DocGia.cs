using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class DocGia : NguoiDung, ISerializable // Inheritance (Kế thừa): DocGia kế thừa từ NguoiDung
    {
        private string maDocGia;
        private string soDienThoai;
        private string maSinhVien;
        private string truong;
        private DateTime ngayDangKy;
        private List<PhieuMuon> lichSu;
        private List<ThongBao> thongBaos;

        public string MaDocGia { get { return maDocGia; } set { maDocGia = value; } }
        public string SoDienThoai { get { return soDienThoai; } set { soDienThoai = value; } }
        public string MaSinhVien { get { return maSinhVien; } set { maSinhVien = value; } }
        public string Truong { get { return truong; } set { truong = value; } }
        public DateTime NgayDangKy { get { return ngayDangKy; } set { ngayDangKy = value; } }
        public List<PhieuMuon> LichSu { get { return lichSu; } set { lichSu = value; } }
        public List<ThongBao> ThongBaos { get { return thongBaos; } set { thongBaos = value; } }

        public DocGia(string tenDangNhap, string matKhau, string hoTen,
                      string maDocGia, string soDienThoai, string maSinhVien, string truong)
            : base(tenDangNhap, matKhau, hoTen)
        {
            this.maDocGia = maDocGia;
            this.soDienThoai = soDienThoai;
            this.maSinhVien = maSinhVien;
            this.truong = truong;
            this.ngayDangKy = DateTime.Now;
            this.lichSu = new List<PhieuMuon>();
            this.thongBaos = new List<ThongBao>();
        }

        protected DocGia(SerializationInfo info, StreamingContext context) : base(info, context)
        {
            maDocGia = info.GetString("MaDocGia");
            soDienThoai = info.GetString("SoDienThoai");
            maSinhVien = info.GetString("MaSinhVien");
            truong = info.GetString("Truong");
            ngayDangKy = info.GetDateTime("NgayDangKy");
            lichSu = (List<PhieuMuon>)info.GetValue("LichSu", typeof(List<PhieuMuon>));

            thongBaos = new List<ThongBao>();

            try
            {
                object thongBaosValue = info.GetValue("ThongBaos", typeof(object));

                if (thongBaosValue is List<ThongBao>)
                {
                    thongBaos = (List<ThongBao>)thongBaosValue;
                }
                else if (thongBaosValue is List<string>)
                {
                    List<string> oldList = (List<string>)thongBaosValue;
                    for (int i = 0; i < oldList.Count; i++)
                    {
                        thongBaos.Add(new ThongBao(oldList[i]));
                    }
                }
            }
            catch (SerializationException)
            {
                thongBaos = new List<ThongBao>();
            }
            catch (Exception)
            {
                thongBaos = new List<ThongBao>();
            }
        }
        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("MaDocGia", maDocGia);
            info.AddValue("SoDienThoai", soDienThoai);
            info.AddValue("MaSinhVien", maSinhVien);
            info.AddValue("Truong", truong);
            info.AddValue("NgayDangKy", ngayDangKy);
            info.AddValue("LichSu", lichSu);
            info.AddValue("ThongBaos", thongBaos);
        }

        public override string LayVaiTro()
        {
            return "DOCGIA";
        }

        public int SoLuongDangMuon()
        {
            int dem = 0;
            for (int i = 0; i < lichSu.Count; i++)
            {
                PhieuMuon p = lichSu[i];
                if (p.NgayTra == DateTime.MinValue) dem++;
            }
            return dem;
        }

        public bool CoTheMuonThem()
        {
            return SoLuongDangMuon() < 5;
        }

        public void ThemPhieuMuon(PhieuMuon pm)
        {
            lichSu.Add(pm);
        }

        public void ThemThongBao(string noiDung)
        {
            thongBaos.Add(new ThongBao(noiDung));
        }
    }
}
