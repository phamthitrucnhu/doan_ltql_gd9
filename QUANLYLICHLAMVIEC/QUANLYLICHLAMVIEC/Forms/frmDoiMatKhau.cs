using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Data;
using System.Drawing;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace QUANLYLICHLAMVIEC.Forms
{
    public partial class frmDoiMatKhau : Form
    {
        public frmDoiMatKhau()
        {
            InitializeComponent();
        }

        private void label1_Click(object sender, EventArgs e)
        {

        }

        private void btnDoiMatKhau_Click(object sender, EventArgs e)
        {
            // Chỉ cần 2 dòng này để báo cho frmMain biết là người dùng muốn xác nhận lưu
            this.DialogResult = DialogResult.OK;
            this.Close();

        }

        private void chkHienMatKhau_CheckedChanged(object sender, EventArgs e)
        {
            if (chkHienMatKhau.Checked)
            {
                // Nếu tích vào thì hiện chữ bình thường (char = 0)
                txtMatKhauCu.PasswordChar = '\0';
                txtMatKhauMoi.PasswordChar = '\0';
                txtNhapLaiMatKhauMoi.PasswordChar = '\0';
            }
            else
            {
                // Nếu bỏ tích thì hiện dấu *
                txtMatKhauCu.PasswordChar = '*';
                txtMatKhauMoi.PasswordChar = '*';
                txtNhapLaiMatKhauMoi.PasswordChar = '*';
            }
        }
    }
}
