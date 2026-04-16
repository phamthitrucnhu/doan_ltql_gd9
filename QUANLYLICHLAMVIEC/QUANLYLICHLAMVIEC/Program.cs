using QUANLYLICHLAMVIEC.Forms;
using QUANLYLICHLAMVIEC.Reports;

namespace QUANLYLICHLAMVIEC
{
    internal static class Program
    {
        /// <summary>
        ///  The main entry point for the application.
        /// </summary>
        [STAThread]
        static void Main()
        {    
            // To customize application configuration such as set high DPI settings or default font,
            // see https://aka.ms/applicationconfiguration.
            ApplicationConfiguration.Initialize();
            Application.Run(new frmMain());
            Application.Run(new frmThongKeLuong());


            Application.Run(new frmThongKeLich());


            Application.Run(new frmCaLam());
            Application.Run(new frmNhanVien());
            Application.Run(new frmMain());
            Application.Run(new frmDangNhap());
           
            Application.Run(new frmCaLam());
            Application.Run(new frmLichLamViec());
          
        }
        
    }
}