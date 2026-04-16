using Microsoft.EntityFrameworkCore;
using Microsoft.Reporting.WinForms;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.ComponentModel.Design;

using System.Data;
using System.Drawing;

using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;

namespace QUANLYLICHLAMVIEC.Reports
{
    public partial class frmThongKeLich : Form
    {
        private QLLichDbContext context = new QLLichDbContext();
        private QLLLVDataSet.dtLichLamViecDataTable dtLich = new QLLLVDataSet.dtLichLamViecDataTable();
        private ReportViewer rv;

        public frmThongKeLich()
        {
            InitializeComponent();
            rv = new ReportViewer();
            rv.Dock = DockStyle.Fill;
            this.Controls.Add(rv);
            rv.SendToBack();
        }


        private void frmThongKeLich_Load(object sender, EventArgs e)
        {
            try
            {
                // 3. Lấy dữ liệu từ Database
                var data = context.LichLamViec.Select(r => new
                {
                    r.NhanVien.HoVaTen,
                    r.ID,
                    r.NgayLam,
                    r.CaLam.TenCa,
                    r.CaLam.GioBatDau,
                    r.CaLam.GioKetThuc
                }).ToList();

                // 4. Đổ dữ liệu vào DataTable (để khớp với file .rdlc bà đã vẽ)
                dtLich.Clear();
                foreach (var item in data)
                {
                    // Tính tổng giờ làm
                    double soGio = (item.GioKetThuc - item.GioBatDau).TotalHours;

                    dtLich.AdddtLichLamViecRow(
                        item.HoVaTen,
                        item.ID,
                        item.NgayLam,
                        item.TenCa,
                        item.GioBatDau.ToString(@"hh\:mm"),
                        item.GioKetThuc.ToString(@"hh\:mm"),
                        soGio
                    );
                }

                // 5. Cấu hình ReportViewer (Quan trọng: Tên "dtLichLamViec" phải y hệt hình image_bda50c.png)
                ReportDataSource rds = new ReportDataSource("dtLichLamViec", (DataTable)dtLich);
                rv.LocalReport.DataSources.Clear();
                rv.LocalReport.DataSources.Add(rds);

                // 6. Thiết lập đường dẫn file .rdlc (Bà đã vẽ ở hình image_bd3565.png)
                // Đoạn này giúp tìm đúng file kể cả khi chạy trên Debug
                string reportPath = Path.Combine(Application.StartupPath, "Reports", "ThongKeLich.rdlc");

                // Nếu chạy trong Visual Studio mà báo không thấy file, dùng dòng dự phòng này:
                if (!File.Exists(reportPath))
                {
                    reportPath = Path.Combine(Directory.GetParent(Application.StartupPath).Parent.Parent.FullName, "Reports", "ThongKeLich.rdlc");
                }

                rv.LocalReport.ReportPath = reportPath;

                // 7. Chốt sổ và hiển thị
                rv.LocalReport.Refresh();
                rv.RefreshReport();
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi rồi Như ơi: " + ex.Message);
            }
        }

        private void btnLocLich_Click(object sender, EventArgs e)
        {
            try
            {
                // 1. Lấy ngày từ DateTimePicker
                DateTime ngayChon = dtpNgayLoc.Value.Date;


                // 2. Truy vấn lịch làm việc
                var data = (from l in context.LichLamViec
                                // Nối bảng Nhân Viên qua Mã Nhân Viên (thường là NhanVienId hoặc MaNV)
                            join nv in context.NhanVien on l.NhanVienID equals nv.ID
                            // Nối bảng Ca Làm qua Mã Ca (thường là CaLamId hoặc MaCa)
                            join ca in context.CaLam on l.CaLamID equals ca.ID
                            where Microsoft.EntityFrameworkCore.EF.Functions.DateDiffDay(l.NgayLam, ngayChon) == 0
                            select new
                            {
                                HoVaTen = nv.HoVaTen,
                                ID = l.ID,
                                NgayLam = l.NgayLam,
                                TenCa = ca.TenCa,
                                GioBatDau = ca.GioBatDau,
                                GioKetThuc = ca.GioKetThuc
                            }).ToList();

                // 3. Xóa dữ liệu cũ trong dtLich và đổ dữ liệu mới vào
                dtLich.Clear(); // Dùng cái dtLich bà khai báo ở dòng 26 á
                foreach (var item in data)
                {
                    double soGio = (item.GioKetThuc - item.GioBatDau).TotalHours;

                    dtLich.AdddtLichLamViecRow(
                        item.ID.ToString(), // Nếu ID là số thì chuyển thành chuỗi để hiển thị cho đẹp
                        item.ID,
                        item.NgayLam,
                        item.TenCa,
                        item.GioBatDau.ToString(@"hh\:mm"),
                        item.GioKetThuc.ToString(@"hh\:mm"),
                        soGio
                    );
                }

                // 4. Cập nhật lại nguồn dữ liệu cho ReportViewer
                // Lưu ý: Tên "dtLichLamViec" phải khớp chính xác với tên Dataset trong file .rdlc
                ReportDataSource rds = new ReportDataSource("dtLichLamViec", (DataTable)dtLich);
                rv.LocalReport.DataSources.Clear();
                rv.LocalReport.DataSources.Add(rds);

                // 5. Làm mới báo cáo
                rv.LocalReport.Refresh();
                rv.RefreshReport();

                if (data.Count == 0)
                    MessageBox.Show($"Ngày {ngayChon:dd/MM/yyyy} chưa có ai làm việc hết  !");
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi lọc lịch: " + ex.Message);
            }
        }
    }

}
