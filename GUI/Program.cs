using System.Windows.Forms;
using QLCuaHangSuaVinamilk.BUS;

namespace QLCuaHangSuaVinamilk.GUI
{
    internal static class Program
    {
        [STAThread]
        static void Main()
        {
            ApplicationConfiguration.Initialize();

            try
            {
                TaiKhoanBUS.KhoiTaoCoSoDuLieu();
            }
            catch (Exception ex)
            {
                MessageBox.Show(
                    "Không thể kết nối hoặc khởi tạo Cơ sở dữ liệu SQL Server.\n" +
                    "Vui lòng kiểm tra chuỗi kết nối trong file GUI/appsettings.json.\n\nChi tiết: " + ex.Message,
                    "Lỗi kết nối SQL Server",
                    MessageBoxButtons.OK,
                    MessageBoxIcon.Error);
                return;
            }

            while (true)
            {
                using var loginForm = new frmDangNhap();
                if (loginForm.ShowDialog() != DialogResult.OK)
                    break;

                using var mainForm = new frmMain();
                Application.Run(mainForm);

                if (!mainForm.IsLogoutRequested)
                    break;

                SessionManager.Clear();
            }
        }
    }
}
