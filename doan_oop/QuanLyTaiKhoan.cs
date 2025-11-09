using System;
using System.Collections.Generic;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class QuanLyTaiKhoan : ISerializable
    {
        private ThuVien tv;
        public ThuVien TV { get { return tv; } set { tv = value; } }

        public QuanLyTaiKhoan(ThuVien thuVien) { tv = thuVien; }

        protected QuanLyTaiKhoan(SerializationInfo info, StreamingContext context)
        {
            tv = (ThuVien)info.GetValue("TV", typeof(ThuVien));
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("TV", tv);
        }

        public bool DangNhap(string ten, string mk, out NguoiDung nd)
        {
            nd = null;
            for (int i = 0; i < tv.NguoiDungs.Count; i++)
            {
                if (tv.NguoiDungs[i].TenDangNhap == ten && tv.NguoiDungs[i].MatKhau == mk)
                {
                    nd = tv.NguoiDungs[i];
                    return true;
                }
            }
            return false;
        }
    }
}