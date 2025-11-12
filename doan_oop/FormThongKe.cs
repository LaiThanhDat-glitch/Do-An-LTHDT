using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using System.Windows.Forms.DataVisualization.Charting;
using static System.Windows.Forms.VisualStyles.VisualStyleElement.ProgressBar;

namespace doan_oop
{
    public partial class FormThongKe : Form
    {
        private ThuVien thuVien;

        public FormThongKe(ThuVien tv)
        {
            InitializeComponent();
            this.thuVien = tv;
            this.FormClosing += new FormClosingEventHandler(FormThongKe_FormClosing);
        }

        private void FormThongKe_Load(object sender, EventArgs e)
        {
            HienThi();
        }

        private void btnLamMoi_Click(object sender, EventArgs e)
        {
            HienThi();
        }

        private void FormThongKe_FormClosing(object sender, FormClosingEventArgs e)
        {
            try
            {
                ThuVien.LuuFile("thuvien.dat", thuVien);
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message);
            }
        }

        private void HienThi()
        {
            if (thuVien == null)
            {
                MessageBox.Show("Lỗi: Dữ liệu thư viện không tồn tại");
                return;
            }

            BaoCao bc = new BaoCao(thuVien);

            lblSach.Text = "Tổng số sách (tổng bản): " + bc.TongSoSach();
            lblSachCoSan.Text = "Số sách có sẵn: " + bc.TongSoSachCoSan();
            lblDocGia.Text = "Tổng số độc giả: " + bc.TongSoDocGia();
            lblPhieu.Text = "Tổng số phiếu mượn: " + bc.TongSoPhieuMuon();
            lblQuaHan.Text = "Số phiếu mượn quá hạn: " + bc.TongSoPhieuQuaHan();
            lblDangMuon.Text = "Tổng số sách đang được mượn: " + bc.TongSachDangMuon();
            lblTienPhat.Text = "Tổng tiền phạt đã thu: " + bc.TongTienPhatDaNop().ToString("N0") + " VNĐ";

            // --------------------- Top sách ---------------------
            lstTopSach.Items.Clear();
            lstTopSach.HorizontalScrollbar = true;
            lstTopSach.ScrollAlwaysVisible = false;

            List<Sach> danhSachTop = bc.Top5SachDuocDanhGiaCaoNhat();
            if (danhSachTop == null || danhSachTop.Count == 0)
            {
                lstTopSach.Items.Add("Chưa có đủ dữ liệu đánh giá.");
            }
            else
            {
                int i;
                for (i = 0; i < danhSachTop.Count; i++)
                {
                    Sach s = danhSachTop[i];
                    double diem = bc.TinhDiemTrungBinhSach(s.MaSach);
                    string line = s.TieuDe + " (" + s.TacGia + ") - Đánh giá: " + diem.ToString("F2") + " sao";
                    lstTopSach.Items.Add(line);
                }
            }

            // --------------------- Biểu đồ thống kê ---------------------
            if (chartThongKe != null)
            {
                chartThongKe.Series.Clear();
                chartThongKe.ChartAreas.Clear();
                chartThongKe.Legends.Clear();
                chartThongKe.Titles.Clear();

                ChartArea area = new ChartArea("MainArea");
                chartThongKe.ChartAreas.Add(area);

                List<DateTime> ngayMuon = bc.DanhSachNgayMuon();
                Series series = new Series("Lượt mượn");
                series.ChartType = SeriesChartType.Column;
                series.XValueType = ChartValueType.String;

                int j;
                for (j = 0; j < ngayMuon.Count; j++)
                {
                    DateTime ngay = ngayMuon[j];
                    int soLuot = bc.SoLuotMuonTheoNgay(ngay);
                    series.Points.AddXY(ngay.ToString("dd/MM"), soLuot);
                }

                series.Color = Color.FromArgb(40, 120, 40);
                series.IsValueShownAsLabel = true;
                series["PointWidth"] = "0.7";
                chartThongKe.Series.Add(series);

                area.BackColor = Color.White;
                area.AxisX.MajorGrid.Enabled = false;
                area.AxisY.MajorGrid.LineColor = Color.LightGray;
                area.AxisX.LabelStyle.Font = new Font("Segoe UI", 5F);
                area.AxisY.LabelStyle.Font = new Font("Segoe UI", 5F);
                area.AxisX.LabelStyle.Angle = 0;
                area.AxisX.Interval = 1;
                area.AxisX.Title = "";
                area.AxisY.Title = "Số lượt mượn";

                int width = 375;
                if (ngayMuon.Count * 60 > width)
                {
                    width = ngayMuon.Count * 60;
                }

                chartThongKe.Width = width;
                chartThongKe.Height = 166;

                panelChart.AutoScroll = true;
                panelChart.HorizontalScroll.Enabled = true;
                panelChart.HorizontalScroll.Visible = true;
                panelChart.VerticalScroll.Enabled = false;
            }
        }
    }
}