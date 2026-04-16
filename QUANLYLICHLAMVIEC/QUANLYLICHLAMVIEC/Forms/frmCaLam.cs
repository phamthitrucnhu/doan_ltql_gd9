using ClosedXML.Excel;
using DocumentFormat.OpenXml.Spreadsheet;
using QUANLYLICHLAMVIEC.Data;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using static QUANLYLICHLAMVIEC.Data.QUANLYLICHLAMVIECConnection;

namespace QUANLYLICHLAMVIEC.Forms
{
    public partial class frmCaLam : Form
    {
        QLLichDbContext context = new QLLichDbContext();// Khởi tạo biến ngữ cảnh CSDL 
        bool xuLyThem = false; // Kiểm tra có nhấn vào nút Thêm hay không? 
        int id; // Lấy mã khách hàng (dùng cho Sửa và Xóa)
        public frmCaLam()
        {
            InitializeComponent();
        }
        void BatTatChucNang(bool gt)
        {
            btnLuu.Enabled = gt;
            btnHuyBo.Enabled = gt;

            txtTenCa.Enabled = gt;
            dtpGioBatDau.Enabled = gt;
            dtpGioKetThuc.Enabled = gt;
            


            btnThem.Enabled = !gt;
            btnSua.Enabled = !gt;
            btnXoa.Enabled = !gt;
            btnThoat.Enabled = !gt;
        }
        private void LoadNhanVien()
        {
            dataGridView.DataSource = context.NhanVien.ToList();
        }

        private void label7_Click(object sender, EventArgs e)
        {

        }

        private void frmCaLam_Load(object sender, EventArgs e)
        {

            BatTatChucNang(false);
            dataGridView.AutoGenerateColumns = false;

            var list = context.CaLam.ToList();

            BindingSource bs = new BindingSource();
            bs.DataSource = list;

            txtTenCa.DataBindings.Clear();
            txtTenCa.DataBindings.Add("Text", bs, "TenCa", false, DataSourceUpdateMode.Never);

            dtpGioBatDau.DataBindings.Clear();


            dtpGioKetThuc.DataBindings.Clear();
            
            dataGridView.DataSource = bs;

            dataGridView.AllowUserToAddRows = false;
            dataGridView.ReadOnly = true;
        }
        private void dataGridView_SelectionChanged(object sender, EventArgs e)
        {
            if (dataGridView.CurrentRow != null)
            {
                txtTenCa.Text = dataGridView.CurrentRow.Cells["TenCa"].Value.ToString();

                TimeSpan bd = (TimeSpan)dataGridView.CurrentRow.Cells["GioBatDau"].Value;
                TimeSpan kt = (TimeSpan)dataGridView.CurrentRow.Cells["GioKetThuc"].Value;
                
                dtpGioBatDau.Value = DateTime.Today.Add(bd);
                dtpGioKetThuc.Value = DateTime.Today.Add(kt);
               
            }
        }

        private void btnThem_Click(object sender, EventArgs e)
        {
            xuLyThem = true;
            BatTatChucNang(true);

            txtTenCa.Clear();
            dtpGioBatDau.Value = DateTime.Now;
            dtpGioKetThuc.Value = DateTime.Now;
           
        }

        private void btnSua_Click(object sender, EventArgs e)
        {

            if (dataGridView.CurrentRow == null)
            {
                MessageBox.Show("Chọn ca làm!");
                return;
            }

            xuLyThem = false;
            BatTatChucNang(true);

            id = Convert.ToInt32(dataGridView.CurrentRow.Cells["IDCaLam"].Value);
        }

        private void btnLuu_Click(object sender, EventArgs e)
        {

            if (string.IsNullOrWhiteSpace(txtTenCa.Text))
            {
                MessageBox.Show("Nhập tên ca!");
                return;
            }

            if (dtpGioKetThuc.Value <= dtpGioBatDau.Value)
            {
                MessageBox.Show("Giờ kết thúc phải lớn hơn giờ bắt đầu!");
                return;
            }

            if (xuLyThem)
            {
                CaLam ca = new CaLam();
                ca.TenCa = txtTenCa.Text;
                ca.GioBatDau = dtpGioBatDau.Value.TimeOfDay;
                ca.GioKetThuc = dtpGioKetThuc.Value.TimeOfDay;
                
                context.CaLam.Add(ca);
            }
            else
            {
                CaLam ca = context.CaLam.Find(id);
                if (ca != null)
                {
                    ca.TenCa = txtTenCa.Text;
                    ca.GioBatDau = dtpGioBatDau.Value.TimeOfDay;
                    ca.GioKetThuc = dtpGioKetThuc.Value.TimeOfDay;
                    

                    context.CaLam.Update(ca);
                }
            }

            context.SaveChanges();
            frmCaLam_Load(sender, e);
        }

        private void btnHuyBo_Click(object sender, EventArgs e)
        {
            frmCaLam_Load(sender, e);
        }

        private void btnXoa_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("Xóa ca làm?", "Xóa", MessageBoxButtons.YesNo) == DialogResult.Yes)
            {
                id = Convert.ToInt32(dataGridView.CurrentRow.Cells["IDCaLam"].Value);

                var ca = context.CaLam.Find(id);
                if (ca != null)
                {
                    context.CaLam.Remove(ca);
                    context.SaveChanges();
                }

                frmCaLam_Load(sender, e);
            }
        }

        private void btnThoat_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void dataGridView_CellContentClick(object sender, DataGridViewCellEventArgs e)
        {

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
                                CaLam ca = new CaLam();
                                ca.TenCa = r["TenCa"].ToString();
                                

                                // Chuyển đổi chuỗi từ Excel sang TimeSpan
                                if (TimeSpan.TryParse(r["GioBatDau"].ToString(), out TimeSpan bd))
                                    ca.GioBatDau = bd;

                                if (TimeSpan.TryParse(r["GioKetThuc"].ToString(), out TimeSpan kt))
                                    ca.GioKetThuc = kt;

                                context.CaLam.Add(ca);
                                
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
            saveFileDialog.FileName = "CaLam_" + DateTime.Now.ToString("dd_MM_yyyy") + ".xlsx";

            if (saveFileDialog.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    DataTable table = new DataTable();
                    // Tạo các cột cần xuất
                    table.Columns.AddRange(new DataColumn[]
                    {
                new DataColumn("ID", typeof(int)),
                new DataColumn("TenCa", typeof(string)),
                
                new DataColumn("GioBatDau", typeof(string)), // Để string cho dễ đọc trong Excel
                new DataColumn("GioKetThuc", typeof(string))
                    });

                    var listCaLam = context.CaLam.ToList();
                    

                    using (XLWorkbook wb = new XLWorkbook())
                    {
                        var sheet = wb.Worksheets.Add(table, "CaLam");
                        sheet.Columns().AdjustToContents();
                        wb.SaveAs(saveFileDialog.FileName);

                        MessageBox.Show("Đã xuất dữ liệu ca làm ra Excel thành công.", "Thành công", MessageBoxButtons.OK, MessageBoxIcon.Information);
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
