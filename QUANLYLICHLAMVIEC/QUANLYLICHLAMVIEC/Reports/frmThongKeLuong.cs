using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;

namespace QUANLYLICHLAMVIEC.Reports
{
    public partial class frmThongKeLuong : Form
    {
        private QLLichDbContext context = new QLLichDbContext();
        private QLLLVDataSet.dtLuongDataTable dtLich = new QLLLVDataSet.dtLuongDataTable();
        private ReportViewer rvLuong;
        public frmThongKeLuong()
        {
            InitializeComponent();

            rvLuong = new ReportViewer();
            rvLuong.Dock = DockStyle.Fill;
            this.Controls.Add(rvLuong);
            rvLuong.SendToBack();
        }

        private void frmThongKeLuong_Load(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy dữ liệu từ Database (Include thêm NhanVien và CaLam để lấy tên và giờ)
                var data = context.LichLamViec
                    .Include(l => l.NhanVien)
                    .Include(l => l.CaLam)
                    .Select(r => new
                    {
                        MaNV = r.NhanVien.ID,
                        r.NhanVien.HoVaTen,
                        r.CaLam.GioBatDau,
                        r.CaLam.GioKetThuc,
                        LuongMoiGio = 25000 // Chỉnh lại mức lương theo ý bà nha
                    }).ToList();

                // 2. Tạo DataTable khớp hoàn toàn với file .rdlc của bà (hình image_cba9c7.png)
                DataTable dtLuong = new DataTable();
                dtLuong.Columns.Add("MaNV", typeof(string));
                dtLuong.Columns.Add("HoVaTen", typeof(string));
                dtLuong.Columns.Add("TongGioLam", typeof(double));
                dtLuong.Columns.Add("TongLuong", typeof(double));

                // 3. Gom nhóm theo Mã nhân viên để tính tổng
                var summary = data.GroupBy(x => x.MaNV).Select(g => new
                {
                    Ma = g.Key.ToString(),
                    Ten = g.First().HoVaTen,
                    // Tính tổng số giờ: (Giờ kết thúc - Giờ bắt đầu)
                    TongGio = g.Sum(x => (x.GioKetThuc - x.GioBatDau).TotalHours),
                    // Tính tổng tiền: Tổng giờ * Lương mỗi giờ
                    ThanhTien = g.Sum(x => (x.GioKetThuc - x.GioBatDau).TotalHours * x.LuongMoiGio)
                });

                foreach (var item in summary)
                {
                    dtLuong.Rows.Add(item.Ma, item.Ten, Math.Round(item.TongGio, 2), item.ThanhTien);
                }

                // 4. Đổ dữ liệu vào Report
                // Lưu ý: "DataSetLuong" phải đặt đúng tên Dataset trong file .rdlc
                ReportDataSource rds = new ReportDataSource("dtLuong", dtLuong);
                rvLuong.LocalReport.DataSources.Clear();
                rvLuong.LocalReport.DataSources.Add(rds);

                // 5. Cài đặt đường dẫn file thiết kế
                string reportPath = Path.Combine(AppContext.BaseDirectory, "Reports", "ThongKeLuong.rdlc");

                // Kiểm tra file có tồn tại không để tránh crash
                if (!File.Exists(reportPath))
                {
                    MessageBox.Show("Như ơi, bà chưa copy file ThongKeLuong.rdlc vào thư mục bin/Reports rồi!");
                    return;
                }

                rvLuong.LocalReport.ReportPath = reportPath;
                rvLuong.LocalReport.Refresh();
                rvLuong.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tính lương: " + ex.Message);
            }
        }

        private void pnlFilter_Paint(object sender, PaintEventArgs e)
        {

        }

        private void btnLoc_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy giá trị từ giao diện
                int thang = (int)numThang.Value;
                int nam = (int)numNam.Value;

                // 2. Truy vấn dữ liệu có lọc theo Tháng và Năm
                var data = context.LichLamViec
                    .Include(l => l.NhanVien)
                    .Include(l => l.CaLam)
                    .Where(r => r.NgayLam.Month == thang && r.NgayLam.Year == nam) // Dòng này quan trọng nhất
                    .Select(r => new
                    {
                        Ma = r.NhanVien.ID,
                        Ten = r.NhanVien.HoVaTen,
                        r.CaLam.GioBatDau,
                        r.CaLam.GioKetThuc,
                        LuongMoiGio = 25000
                    }).ToList();

                // 3. Đổ dữ liệu vào DataTable (tương tự code cũ)
                DataTable dtLuong = new DataTable();
                dtLuong.Columns.Add("MaNV", typeof(string));
                dtLuong.Columns.Add("HoVaTen", typeof(string));
                dtLuong.Columns.Add("TongGioLam", typeof(double));
                dtLuong.Columns.Add("TongLuong", typeof(double));

                var summary = data.GroupBy(x => x.Ma).Select(g => new
                {
                    Ma = g.Key.ToString(),
                    Ten = g.First().Ten,
                    TongGio = g.Sum(x => (x.GioKetThuc - x.GioBatDau).TotalHours),
                    ThanhTien = g.Sum(x => (x.GioKetThuc - x.GioBatDau).TotalHours * x.LuongMoiGio)
                });

                foreach (var item in summary)
                {
                    dtLuong.Rows.Add(item.Ma, item.Ten, Math.Round(item.TongGio, 2), item.ThanhTien);
                }

                // 4. Cập nhật lại Report
                ReportDataSource rds = new ReportDataSource("dtLuong", dtLuong);
                rvLuong.LocalReport.DataSources.Clear();
                rvLuong.LocalReport.DataSources.Add(rds);

                // Làm mới báo cáo
                rvLuong.LocalReport.Refresh();
                rvLuong.RefreshReport();

                if (data.Count == 0)
                {
                    MessageBox.Show($"Tháng {thang}/{nam} không có dữ liệu để thống kê!");
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi khi lọc dữ liệu: " + ex.Message);
            }
        }
    }
}
