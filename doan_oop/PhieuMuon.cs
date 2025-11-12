using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class PhieuMuon : ISerializable
    {
        private string maPhieu;
        private string maSach;
        private string maDocGia;
        private DateTime ngayMuon;
        private DateTime ngayHenTra;
        private DateTime ngayTra;
        private decimal tienPhat;
        private int rating;
        private bool daNopPhat;
        // PhieuMuon có mối quan hệ kết hợp với DocGia - Association
        public string MaPhieu { get { return maPhieu; } set { maPhieu = value; } }
        public string MaSach { get { return maSach; } set { maSach = value; } }
        public string MaDocGia { get { return maDocGia; } set { maDocGia = value; } }
        public DateTime NgayMuon { get { return ngayMuon; } set { ngayMuon = value; } }
        public DateTime NgayHenTra { get { return ngayHenTra; } set { ngayHenTra = value; } }
        public DateTime NgayTra { get { return ngayTra; } set { ngayTra = value; } }
        public decimal TienPhat { get { return tienPhat; } set { tienPhat = value; } }
        public int Rating { get { return rating; } set { rating = value; } }
        public bool DaNopPhat { get { return daNopPhat; } set { daNopPhat = value; } }

        public PhieuMuon(string maPhieu, string maSach, string maDocGia, DateTime ngayMuon, DateTime ngayHenTra)
        {
            this.maPhieu = maPhieu;
            this.maSach = maSach;
            this.maDocGia = maDocGia;
            this.ngayMuon = ngayMuon;
            this.ngayHenTra = ngayHenTra;
            this.ngayTra = DateTime.MinValue;
            this.tienPhat = 0;
            this.rating = 0;
            this.daNopPhat = false;
        }

        protected PhieuMuon(SerializationInfo info, StreamingContext context)
        {
            maPhieu = info.GetString("MaPhieu");
            maSach = info.GetString("MaSach");
            maDocGia = info.GetString("MaDocGia");
            ngayMuon = info.GetDateTime("NgayMuon");
            ngayHenTra = info.GetDateTime("NgayHenTra");
            ngayTra = info.GetDateTime("NgayTra");
            tienPhat = info.GetDecimal("TienPhat");
            rating = info.GetInt32("Rating");
            daNopPhat = info.GetBoolean("DaNopPhat");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("MaPhieu", maPhieu);
            info.AddValue("MaSach", maSach);
            info.AddValue("MaDocGia", maDocGia);
            info.AddValue("NgayMuon", ngayMuon);
            info.AddValue("NgayHenTra", ngayHenTra);
            info.AddValue("NgayTra", ngayTra);
            info.AddValue("TienPhat", tienPhat);
            info.AddValue("Rating", rating);
            info.AddValue("DaNopPhat", daNopPhat);
        }

        public bool DaTra() { return ngayTra != DateTime.MinValue; }
        public bool QuaHan()
        {
            DateTime ngaySoSanh = DaTra() ? NgayTra.Date : DateTime.Now.Date;
            return ngaySoSanh > NgayHenTra.Date;
        }

        public int SoNgayQuaHan()
        {
            if (!QuaHan()) return 0;
            DateTime ngaySoSanh = DaTra() ? NgayTra.Date : DateTime.Now.Date;
            return (ngaySoSanh - NgayHenTra.Date).Days;
        }

        public decimal TinhPhat()
        {
            if (DaNopPhat) return tienPhat;

            int soNgayTre = SoNgayQuaHan();
            return soNgayTre * 5000m;
        }

        public void TraSach()
        {
            if (!DaTra())
            {
                ngayTra = DateTime.Now.Date;
                tienPhat = TinhPhat();
            }
        }
    }
}