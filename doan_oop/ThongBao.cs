using System;
using System.Runtime.Serialization;

namespace doan_oop
{
    [Serializable]
    public class ThongBao : ISerializable
    {
        private string noiDung;
        private DateTime ngayTao;

        public string NoiDung { get { return noiDung; } set { noiDung = value; } }
        public DateTime NgayTao { get { return ngayTao; } set { ngayTao = value; } }

        public ThongBao(string noiDung)
        {
            this.noiDung = noiDung ?? "";
            this.ngayTao = DateTime.Now;
        }
        protected ThongBao(SerializationInfo info, StreamingContext context)
        {
            noiDung = info.GetString("NoiDung");
            ngayTao = info.GetDateTime("NgayTao");
        }

        public void GetObjectData(SerializationInfo info, StreamingContext context)
        {
            info.AddValue("NoiDung", noiDung);
            info.AddValue("NgayTao", ngayTao);
        }

        public override string ToString()
        {
            return $"{ngayTao:dd/MM/yyyy HH:mm} - {noiDung}";
        }
    }
}
