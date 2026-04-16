using ClosedXML.Excel;
using QUANLYLICHLAMVIEC.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Security.Cryptography;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;

namespace QUANLYLICHLAMVIEC.Forms
{
    public partial class frmLichLamViec : Form
    {
        QLLichDbContext context = new QLLichDbContext();// Khởi tạo biến ngữ cảnh CSDL 
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không? 
        int id; // Lấy mã khách hàng (dùng cho Sửa và Xóa)
        public frmLichLamViec()
        {
            InitializeComponent();
        }
        void BatTatChucNang(bool gt)
        {
            btnLuu.Enabled = gt;
            btnHuyBo.Enabled = gt;

            cboNhanVien.Enabled = gt;
            cboCaLam.Enabled = gt;
            dtpNgayLam.Enabled = gt;
            txtGhiChu.Enabled = gt;
            cboTrangThai.Enabled = gt;

            btnThem.Enabled = !gt;
            btnSua.Enabled = !gt;
            btnXoa.Enabled = !gt;
            btnThoat.Enabled = !gt;
        }
        private void LoadNhanVien()
        {
            dataGridView.DataSource = context.NhanVien.ToList();
        }

        private void frmLichLamViec_Load(object sender, EventArgs e)
        {

            BatTatChucNang(false);

            // Nhân viên
            cboNhanVien.DataSource = context.NhanVien.ToList();
            cboNhanVien.DisplayMember = "HoVaTen";
            cboNhanVien.ValueMember = "ID";

            // Ca làm
            cboCaLam.DataSource = context.CaLam.ToList();
            cboCaLam.DisplayMember = "TenCa";
            cboCaLam.ValueMember = "ID";

            // Trạng thái
            cboTrangThai.Items.Clear();
            cboTrangThai.Items.Add("Đã duyệt");
            cboTrangThai.Items.Add("Chờ duyệt");
            

            // DataGridView
            var list = context.LichLamViec
                .Select(l => new
                {
                    l.ID,
                    TenNhanVien = l.NhanVien.HoVaTen,
                    TenCa = l.CaLam.TenCa,
                    l.NgayLam,
                    l.TrangThai,
                    l.GhiChu
                }).ToList();

            dataGridView.DataSource = list;
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            dtpNgayLam.Value = DateTime.Now;
            txtGhiChu.Clear();
            cboTrangThai.SelectedIndex = 0;
        }

        private void btnSua_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow == null) return;

            if (MessageBox.Show("Xóa lịch?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["ID"].Value);

                var lich = context.LichLamViec.Find(id);
                if (lich != null)
                {
                    context.LichLamViec.Remove(lich);
                    context.SaveChanges();
                }

                frmLichLamViec_Load(sender, e);
            }
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {
            if (cboNhanVien.SelectedValue == null || cboCaLam.SelectedValue == null)
            {
                MessageBox.Show("Chọn nhân viên và ca!");
                return;
            }

            if (string.IsNullOrWhiteSpace(cboTrangThai.Text))
            {
                MessageBox.Show("Chọn trạng thái!");
                return;
            }

            // ❗ chống trùng lịch
            bool check = context.LichLamViec.Any(l =>
                l.NhanVienID == (int)cboNhanVien.SelectedValue &&
                l.CaLamID == (int)cboCaLam.SelectedValue &&
                l.NgayLam.Date == dtpNgayLam.Value.Date &&
                l.ID != id);

            if (check)
            {
                MessageBox.Show("Trùng lịch!");
                return;
            }

            if (xuLyThem)
            {
                LichLamViec lich = new LichLamViec();
                lich.NhanVienID = (int)cboNhanVien.SelectedValue;
                lich.CaLamID = (int)cboCaLam.SelectedValue;
                lich.NgayLam = dtpNgayLam.Value;
                lich.GhiChu = txtGhiChu.Text;
                lich.TrangThai = cboTrangThai.Text;

                context.LichLamViec.Add(lich);
            }
            else
            {
                var lich = context.LichLamViec.Find(id);
                if (lich != null)
                {
                    lich.NhanVienID = (int)cboNhanVien.SelectedValue;
                    lich.CaLamID = (int)cboCaLam.SelectedValue;
                    lich.NgayLam = dtpNgayLam.Value;
                    lich.GhiChu = txtGhiChu.Text;
                    lich.TrangThai = cboTrangThai.Text;

                    context.LichLamViec.Update(lich);
                }
            }

            context.SaveChanges();
            frmLichLamViec_Load(sender, e);
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmLichLamViec_Load(sender, e);
        }

        private void btnNhap_Click(object sender, EventArgs e)
        {
            OpenFileDialog openFileDialog = new OpenFileDialog();
            openFileDialog.Title = "Nhập dữ liệu nhân viên từ tập tin Excel";
            openFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            openFileDialog.Multiselect = false;

            if (openFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();

                    using (ClosedXML.Excel.XLWorkbook workbook = new ClosedXML.Excel.XLWorkbook(openFileDialog.FileName))
                    {
                        var worksheet = workbook.Worksheet(1);
                        bool firstRow = true;
                        string readRange = "1:1";

                        foreach (var row in worksheet.RowsUsed())
                        {
                            if (firstRow)
                            {
                                // Đọc header
                                readRange = string.Format("{0}:{1}", 1, row.LastCellUsed().Address.ColumnNumber);
                                foreach (var cell in row.Cells(readRange))
                                {
                                    table.Columns.Add(cell.Value.ToString());
                                }
                                firstRow = false;
                            }
                            else
                            {
                                // Đọc nội dung
                                table.Rows.Add();
                                int cellIndex = 0;
                                foreach (var cell in row.Cells(readRange))
                                {
                                    table.Rows[table.Rows.Count - 1][cellIndex] = cell.Value.ToString();
                                    cellIndex++;
                                }
                            }
                        }

                        if (table.Rows.Count > 0)
                        {
                            int count = 0;
                            foreach (DataRow r in table.Rows)
                            {
                                LichLamViec lich = new LichLamViec();
                                if (DateTime.TryParse(r["NgayLam"].ToString(), out DateTime ngay))
                                    lich.NgayLam = ngay;

                                // 2. Gán ID Nhân viên và ID Ca làm (phải là số nguyên)
                                lich.NhanVienID = int.Parse(r["NhanVienID"].ToString());
                                lich.CaLamID = int.Parse(r["CaLamID"].ToString());
                                // Dùng TryParse để tránh lỗi "Input string was not in a correct format"
                               // int.TryParse(r["MaCa"].ToString(), out int caId);
                               // lich.CaLamID = caId;

                                // 3. Ghi chú
                                lich.GhiChu = r.Table.Columns.Contains("GhiChu") ? r["GhiChu"].ToString() : "";

                                context.LichLamViec.Add(lich);
                                count++;
                            }

                            context.SaveChanges();

                            MessageBox.Show("Đã nhập thành công " + count + " nhân viên.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
                            //reloadDataGridView();
                        }
                        else if (firstRow)
                        {
                            MessageBox.Show("Tập tin Excel rỗng.", "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                        }
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show(ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }

        }

        private void btnXuat_Click(object sender, EventArgs e)
        {
            SaveFileDialog saveFileDialog = new SaveFileDialog();
            saveFileDialog.Title = "Xuất dữ liệu ca làm ra Excel";
            saveFileDialog.Filter = "Tập tin Excel|*.xls;*.xlsx";
            saveFileDialog.FileName = "LichLamViec_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";
           

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    // Tạo các cột cần xuất
                    table.Columns.AddRange(new DataColumn[]
                    {
                    new DataColumn("ID", typeof(int)),
                    new DataColumn("NgayLam", typeof(string)),
                    new DataColumn("NhanVienID", typeof(string)),
                    new DataColumn("CaLamID", typeof(string)),
                    new DataColumn("TrangThai", typeof(string)),
                    new DataColumn("GhiChu", typeof(string))
                  
                    });

                    // 2. Lấy dữ liệu từ context (LichLamViec thay vì CaLam)
                   var listLich = context.LichLamViec.ToList();
                    foreach (var l in listLich)
                    {
                        table.Rows.Add(
                            l.ID,
                            l.NhanVien?.HoVaTen,
                            l.CaLam?.TenCa,
                            l.NgayLam.ToString("dd/MM/yyyy"),
                            l.TrangThai,
                            l.GhiChu
                        );
                    }

                    // 3. Xuất file
                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "LichLamViec");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);
                        MessageBox.Show("Xuất dữ liệu thành công!", "Thông báo", MessageBoxButtons.OK, MessageBoxIcon.Information);
                    }
                }
                catch (Exception ex)
                {
                    MessageBox.Show("Lỗi: " + ex.Message, "Lỗi", MessageBoxButtons.OK, MessageBoxIcon.Exclamation);
                }
            }
        }
    

    }


}
