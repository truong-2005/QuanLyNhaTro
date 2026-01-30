using System;
using System.Windows.Forms;
using PhanMemQuanLyNhaTro.UI.Forms;

namespace PhanMemQuanLyNhaTro.UI.Utils
{
    // Điều khiển luồng: Login -> Main -> Logout/Close -> Login
    public sealed class AppController : ApplicationContext
    {
        private Form? _current;

        public AppController()
        {
            ShowLogin();
        }

        private void ShowLogin()
        {
            var login = new FrmLogin();

            login.FormClosed += (_, __) =>
            {
                // Nếu login đóng mà chưa login OK => thoát app
                if (login.DialogResult != DialogResult.OK)
                {
                    ExitThread();
                    return;
                }

                // Login OK => mở Main
                ShowMain();
            };

            SwitchTo(login);
            login.Show(); // KHÔNG dùng ShowDialog ở đây
        }

        private void ShowMain()
        {
            // ✅ Đổi FrmRooms thành form chính của bạn (FrmTenants/FrmServices/...)
            var main = new FrmRooms();

            // Khi user bấm X đóng Main => quay về Login (không tắt app)
            main.FormClosing += (s, e) =>
            {
                // Nếu bạn muốn hỏi xác nhận thì bật MessageBox ở đây (tuỳ)
                e.Cancel = true;
                main.Hide();
                main.Dispose();

                AppSession.Logout();
                ShowLogin();
            };

            // Nếu bạn có nút Logout trong main, gọi AppSession.Logout + ShowLogin bằng event:
            // (khuyến nghị) Tạo event trong main: public event Action? LogoutRequested;
            // rồi bắt ở đây. Nếu chưa có event thì bỏ qua.

            SwitchTo(main);
            main.Show();
        }

        private void SwitchTo(Form next)
        {
            _current = next;
        }
    }
}
