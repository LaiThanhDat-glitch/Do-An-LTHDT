using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class PhieuDatTruoc : ISerializable
    {
        private string maDat;
        private string maSach;
        private string tenSach;
        private string maDocGia;
        private string tenDocGia;
        private string trangThai;
        private string thongBao;
        private DateTime ngayDat;
        private DateTime han;

        public string MaDat { get { return maDat; } set { maDat = value; } }
        public string MaSach { get { return maSach; } set { maSach = value; } }
        public string TenSach { get { return tenSach; } set { tenSach = value; } }
        public string MaDocGia { get { return maDocGia; } set { maDocGia = value; } }
        public string TenDocGia { get { return tenDocGia; } set { tenDocGia = value; } }
        public string TrangThai { get { return trangThai; } set { trangThai = value; } }
        public string ThongBao { get { return thongBao; } set { thongBao = value; } }
        public DateTime NgayDat { get { return ngayDat; } set { ngayDat = value; } }
        public DateTime Han { get { return han; } set { han = value; } }

        public PhieuDatTruoc(string maDat, string maSach, string tenSach, string maDocGia, string tenDocGia)
        {
            this.maDat = maDat;
            this.maSach = maSach;
            this.tenSach = tenSach;
            this.maDocGia = maDocGia;
            this.tenDocGia = tenDocGia;
            this.ngayDat = DateTime.Now;
            this.han = DateTime.Now.AddDays(2);
            this.trangThai = "PENDING";
            this.thongBao = "Yêu cầu đặt trước đang chờ xử lý.";
        }

        protected PhieuDatTruoc(SerializationInfo info, StreamingContext context)
        {
            maDat = info.GetString("MaDat");
            maSach = info.GetString("MaSach");
            tenSach = info.GetString("TenSach");
            maDocGia = info.GetString("MaDocGia");
            tenDocGia = info.GetString("TenDocGia");
            trangThai = info.GetString("TrangThai");
            thongBao = info.GetString("ThongBao");
            ngayDat = info.GetDateTime("NgayDat");
            han = info.GetDateTime("Han");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("MaDat", maDat);
            info.AddValue("MaSach", maSach);
            info.AddValue("TenSach", tenSach);
            info.AddValue("MaDocGia", maDocGia);
            info.AddValue("TenDocGia", tenDocGia);
            info.AddValue("TrangThai", trangThai);
            info.AddValue("ThongBao", thongBao);
            info.AddValue("NgayDat", ngayDat);
            info.AddValue("Han", han);
        }

        public bool HetHan() { return DateTime.Now > han && trangThai == "PENDING"; }
    }
}