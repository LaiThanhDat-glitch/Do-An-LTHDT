using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class ThuThu : NguoiDung, ISerializable // Inheritance (Kế thừa): ThuThu kế thừa từ NguoiDung
    {
        private string maNhanVien;
        private string phongBan;

        public string MaNhanVien { get { return maNhanVien; } set { maNhanVien = value; } }
        public string PhongBan { get { return phongBan; } set { phongBan = value; } }

        public ThuThu(string tenDangNhap, string matKhau, string hoTen, string maNhanVien, string phongBan)
            : base(tenDangNhap, matKhau, hoTen)
        {
            this.maNhanVien = maNhanVien;
            this.phongBan = phongBan;
        }

        protected ThuThu(SerializationInfo info, StreamingContext context) : base(info, context)
        {
            maNhanVien = info.GetString("MaNhanVien");
            phongBan = info.GetString("PhongBan");
        }

        public override void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            base.GetObjectData(info, context);
            info.AddValue("MaNhanVien", maNhanVien);
            info.AddValue("PhongBan", phongBan);
        }

        public override string LayVaiTro() { return "THUTHU"; }
    }
}