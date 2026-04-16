using DocumentFormat.OpenXml.InkML;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Diagnostics;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.Linq;
using QUANLYLICHLAMVIEC.Reports;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;
using QUANLYLICHLAMVIEC.Reports;

namespace QUANLYLICHLAMVIEC.Forms
{
    public partial class frmMain : Form
    {   // Khai báo DbContext
        QLLichDbContext context = new QLLichDbContext();
        frmNhanVien nhanVien = null;
        frmCaLam caLam = null;
        frmLichLamViec lichLam = null;
        //frmThongKeBaoCao thongKe = null;
        frmDangNhap dangNhap = null;
        frmDoiMatKhau fdoiMK = null;
        frmThongKeLich lich = null;
        frmThongKeLuong luong = null;


        string hoVaTenNhanVien = "";
        public frmMain()
        {
            InitializeComponent();
        }

        private void quảnLýToolStripMenuItem_Click(object sender, EventArgs e)
        {

        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void mnuThongKeLuong_Click(object sender, EventArgs e)
        {
            // Tạo mới form thống kê lương
            frmThongKeLuong f = new frmThongKeLuong();
            // Hiển thị nó lên
            f.ShowDialog();

        }

        private void lblLienKet_Click(object sender, EventArgs e)
        {
            ProcessStartInfo info = new ProcessStartInfo();
            info.FileName = "explorer.exe";
            info.Arguments = "https://fit.agu.edu.vn";
            Process.Start(info);
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            ChuaDangNhap();
            DangNhap();



        }

        private void mnuNhanVien_Click(object sender, EventArgs e)
        {

            if (nhanVien == null || nhanVien.IsDisposed)
            {
                nhanVien = new frmNhanVien();
                nhanVien.MdiParent = this;
                nhanVien.Show();
            }
            else
                nhanVien.Activate();
        }

        private void mnuCaLam_Click(object sender, EventArgs e)
        {

            if (caLam == null || caLam.IsDisposed)
            {
                caLam = new frmCaLam();
                caLam.MdiParent = this;
                caLam.Show();
            }
            else
                caLam.Activate();
        }

        private void mnuLichLam_Click(object sender, EventArgs e)
        {

            if (lichLam == null || lichLam.IsDisposed)
            {
                lichLam = new frmLichLamViec();
                lichLam.MdiParent = this;
                lichLam.Show();
            }
            else
                lichLam.Activate();
        }

        private void mnuThongKeLich_Click(object sender, EventArgs e)
        {
            // Tạo mới form thống kê lịch
            frmThongKeLich f = new frmThongKeLich();
            // Hiển thị nó lên
            f.ShowDialog();
        }

        private void mnuThoat_Click(object sender, EventArgs e)
        {
            Application.Exit();

        }

        private void lblTrangThai_Click(object sender, EventArgs e)
        {
            lblTrangThai.Text = "Xin chào: " + hoVaTenNhanVien;
        }

        private void mnuDangNhap_Click(object sender, EventArgs e)
        {
            DangNhap();
        }
        private void DangNhap()
        {
        LamLai:
            if (dangNhap == null || dangNhap.IsDisposed)
                dangNhap = new frmDangNhap();

            if (dangNhap.ShowDialog() == DialogResult.OK)
            {
                string tenDangNhap = dangNhap.txtTenDangNhap.Text;
                string matKhau = dangNhap.txtMatKhau.Text;

                if (tenDangNhap.Trim() == "")
                {
                    MessageBox.Show("Tên đăng nhập không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtTenDangNhap.Focus();
                    goto LamLai;
                }
                else if (matKhau.Trim() == "")
                {
                    MessageBox.Show("Mật khẩu không được bỏ trống!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    dangNhap.txtMatKhau.Focus();
                    goto LamLai;
                }
                else
                {
                    // Đổi SingleOrDefault thành FirstOrDefault
                    var nv = context.NhanVien.Where(r => r.TenDangNhap == tenDangNhap).FirstOrDefault();

                    if (nv == null)
                    {
                        MessageBox.Show("Tên đăng nhập không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        dangNhap.txtTenDangNhap.Focus();
                        goto LamLai;
                    }
                    else
                    {
                        if (BCrypt.Net.BCrypt.Verify(matKhau, nv.MatKhau))
                        {
                            hoVaTenNhanVien = nv.HoVaTen;

                            if (nv.QuyenHan == true)
                                QuyenQuanLy();
                            else if (nv.QuyenHan == false)
                                QuyenNhanVien();
                            else
                                ChuaDangNhap();
                        }
                        else
                        {
                            MessageBox.Show("Mật khẩu không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                            dangNhap.txtMatKhau.Focus();
                            goto LamLai;
                        }
                    }
                }
            }
        }
        public void ChuaDangNhap()
        {   // Sáng đăng nhập 
            mnuDangNhap.Enabled = true;

            // Mờ tất cả
            mnuDangXuat.Enabled = false;
            mnuDoiMatKhau.Enabled = false;

            mnuNhanVien.Enabled = false;
            mnuLichLam.Enabled = false;
            mnuThongKeLich.Enabled = false;
            mnuThongKeLuong.Enabled = false;

            mnuDoiMatKhau.Enabled = false;
            // Hiển thị thông tin trên thanh trạng thái 
            lblTrangThai.Text = "Chưa đăng nhập";
        }
        public void QuyenQuanLy()
        {  // Mờ đăng nhập
            mnuDangNhap.Enabled = false;
            // Mờ các chức năng quản lý không được phép
            // Sang  đăng xuất và các chức năng quản lý được phép 

            mnuDangXuat.Enabled = true;
            mnuDoiMatKhau.Enabled = true;

            mnuNhanVien.Enabled = true;

            mnuCaLam.Enabled = true;
            mnuLichLam.Enabled = true;
            mnuThongKeLich.Enabled = true;
            mnuThongKeLuong.Enabled = true;

            mnuDoiMatKhau.Enabled = true;

            lblTrangThai.Text = "Quản lý: " + hoVaTenNhanVien;
        }
        public void QuyenNhanVien()
        {
            // Mờ đăng nhập 
            mnuDangNhap.Enabled = false;

            mnuDangXuat.Enabled = true;

            // Nhân viên không được quản lý nhân viên
            mnuNhanVien.Enabled = false;
            mnuCaLam.Enabled = true;
            mnuLichLam.Enabled = true;
            mnuThongKeLich.Enabled = false;
            mnuThongKeLuong.Enabled = false;

            mnuDoiMatKhau.Enabled = true;

            lblTrangThai.Text = "Nhân viên: " + hoVaTenNhanVien;
        }

        private void mnuDangXuat_Click(object sender, EventArgs e)
        {
            foreach (Form f in MdiChildren)
                f.Close();

            ChuaDangNhap();
        }

        private void mnuDoiMatKhau_Click(object sender, EventArgs e)
        {

            // 1. Khởi tạo form đổi mật khẩu (Như cần tạo thêm Form này)
            frmDoiMatKhau fDoiMK = new frmDoiMatKhau();

            // 2. Hiển thị form và kiểm tra nếu người dùng nhấn nút "Lưu" (OK)
            if (fDoiMK.ShowDialog() == DialogResult.OK)
            {
                string mkCu = fDoiMK.txtMatKhauCu.Text.Trim();
                string mkMoi = fDoiMK.txtMatKhauMoi.Text.Trim();
                string xacNhan = fDoiMK.txtNhapLaiMatKhauMoi.Text.Trim();

                // Kiểm tra các ô có bị bỏ trống không
                if (string.IsNullOrEmpty(mkCu) || string.IsNullOrEmpty(mkMoi))
                {
                    MessageBox.Show("Vui lòng nhập đầy đủ thông tin!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Warning);
                    return;
                }

                // 3. Kiểm tra mật khẩu mới và xác nhận có khớp nhau không
                if (mkMoi != xacNhan)
                {
                    MessageBox.Show("Mật khẩu mới và xác nhận mật khẩu không khớp!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    return;
                }

                // 4. Tìm nhân viên đang đăng nhập trong CSDL
                // (Sử dụng biến hoVaTenNhanVien mà Như đã khai báo ở frmMain)
                var nv = context.NhanVien.FirstOrDefault(x => x.HoVaTen == hoVaTenNhanVien);

                if (nv != null)
                {
                    // 5. Kiểm tra mật khẩu cũ có đúng không (Dùng BCrypt.Verify)
                    if (BCrypt.Net.BCrypt.Verify(mkCu, nv.MatKhau))
                    {
                        // 6. Mã hóa mật khẩu mới và cập nhật
                        nv.MatKhau = BCrypt.Net.BCrypt.HashPassword(mkMoi);

                        try
                        {
                            context.SaveChanges();
                            MessageBox.Show("Đổi mật khẩu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                        }
                        catch (Exception ex)
                        {
                            MessageBox.Show("Lỗi khi lưu dữ liệu: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                        }
                    }
                    else
                    {
                        MessageBox.Show("Mật khẩu cũ không chính xác!", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Error);
                    }
                }
            }
        }

        private void mnuHuongDan_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Sử dụng phím tắt Ctrl + F1 hoặc liên hệ quản trị viên để được hỗ trợ!", "Hướng dẫn");
        }

        private void mnuThongTin_Click(object sender, EventArgs e)
        {
            MessageBox.Show("Phần mềm Quản lý lịch làm việc\nPhiên bản 1.0\nAuthor: Phạm Thị Trúc Như", "Thông tin");
        }
    }
}
