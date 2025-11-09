using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class Sach : ISerializable
    {
        private string maSach;
        private string tieuDe;
        private string tacGia;
        private string theLoai;
        private string nhaXB;
        private string moTa;
        private int namXB;
        private int soLuong;
        private int soLuongCoSan;

        public string MaSach { get { return maSach; } set { maSach = value; } }
        public string TieuDe { get { return tieuDe; } set { tieuDe = value; } }
        public string TacGia { get { return tacGia; } set { tacGia = value; } }
        public string TheLoai { get { return theLoai; } set { theLoai = value; } }
        public string NhaXB { get { return nhaXB; } set { nhaXB = value; } }
        public string MoTa { get { return moTa; } set { moTa = value; } }
        public int NamXB { get { return namXB; } set { namXB = value; } }
        public int SoLuong { get { return soLuong; } set { soLuong = value; } }
        public int SoLuongCoSan { get { return soLuongCoSan; } set { soLuongCoSan = value; } }

        public Sach(string maSach, string tieuDe, string tacGia, string theLoai, int namXB, string nhaXB, int soLuong, string moTa)
        {
            this.maSach = maSach;
            this.tieuDe = tieuDe;
            this.tacGia = tacGia;
            this.theLoai = theLoai;
            this.namXB = namXB;
            this.nhaXB = nhaXB;
            this.soLuong = soLuong;
            this.soLuongCoSan = soLuong;
            this.moTa = moTa;
        }

        protected Sach(SerializationInfo info, StreamingContext context)
        {
            maSach = info.GetString("MaSach");
            tieuDe = info.GetString("TieuDe");
            tacGia = info.GetString("TacGia");
            theLoai = info.GetString("TheLoai");
            nhaXB = info.GetString("NhaXB");
            moTa = info.GetString("MoTa");
            namXB = info.GetInt32("NamXB");
            soLuong = info.GetInt32("SoLuong");
            soLuongCoSan = info.GetInt32("SoLuongCoSan");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("MaSach", maSach);
            info.AddValue("TieuDe", tieuDe);
            info.AddValue("TacGia", tacGia);
            info.AddValue("TheLoai", theLoai);
            info.AddValue("NhaXB", nhaXB);
            info.AddValue("MoTa", moTa);
            info.AddValue("NamXB", namXB);
            info.AddValue("SoLuong", soLuong);
            info.AddValue("SoLuongCoSan", soLuongCoSan);
        }

        public bool CoTheMuon() { return soLuongCoSan > 0; }
        public bool MuonMot() { if (soLuongCoSan > 0) { soLuongCoSan--; return true; } return false; }
        public void TraMot() { if (soLuongCoSan < soLuong) soLuongCoSan++; }
    }
}