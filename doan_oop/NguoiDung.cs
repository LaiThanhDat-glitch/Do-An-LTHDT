using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public abstract class NguoiDung : ISerializable
    {
        private string tenDangNhap;
        private string matKhau;
        private string hoTen;

        public string TenDangNhap { get { return tenDangNhap; } set { tenDangNhap = value; } }
        public string MatKhau { get { return matKhau; } set { matKhau = value; } }
        public string HoTen { get { return hoTen; } set { hoTen = value; } }

        public NguoiDung(string tenDangNhap, string matKhau, string hoTen)
        {
            this.tenDangNhap = tenDangNhap;
            this.matKhau = matKhau;
            this.hoTen = hoTen;
        }

        protected NguoiDung(SerializationInfo info, StreamingContext context)
        {
            tenDangNhap = info.GetString("TenDangNhap");
            matKhau = info.GetString("MatKhau");
            hoTen = info.GetString("HoTen");
        }

        public virtual void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("TenDangNhap", tenDangNhap);
            info.AddValue("MatKhau", matKhau);
            info.AddValue("HoTen", hoTen);
        }

        public abstract string LayVaiTro(); // Polymorphism (Đa hình)
    }
}