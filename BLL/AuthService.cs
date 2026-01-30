using PhanMemQuanLyNhaTro.DAL.Repositories;
using PhanMemQuanLyNhaTro.UI.Utils;

namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class AuthService
    {
        private readonly UserRepository _repo = new UserRepository();

        // roleId: bạn truyền 1 (Admin) hoặc 2 (User) tùy bảng Roles
        public bool Register(string username, string password, string confirm, string? fullName, int roleId, out string msg)
        {
            msg = "";

            username = (username ?? "").Trim();
            if (username.Length == 0) { msg = "Vui lòng nhập tài khoản."; return false; }
            if (string.IsNullOrWhiteSpace(password)) { msg = "Vui lòng nhập mật khẩu."; return false; }
            if (password != confirm) { msg = "Mật khẩu xác nhận không khớp."; return false; }

            if (_repo.ExistsUsername(username))
            {
                msg = "Tài khoản đã tồn tại.";
                return false;
            }

            var salt = PasswordHasher.CreateSalt(16);
            var hash = PasswordHasher.Hash(password, salt);

            _repo.Insert(username, salt, hash, fullName, roleId);

            msg = "Đăng ký thành công!";
            return true;
        }

        public bool Login(string username, string password, out string msg)
        {
            msg = "";

            username = (username ?? "").Trim();
            if (username.Length == 0) { msg = "Vui lòng nhập tài khoản."; return false; }
            if (string.IsNullOrWhiteSpace(password)) { msg = "Vui lòng nhập mật khẩu."; return false; }

            var u = _repo.GetAuthByUsername(username);
            if (u == null)
            {
                msg = "Sai tài khoản hoặc mật khẩu.";
                return false;
            }

            // tuple u là nullable => lấy Value
            var user = u.Value;

            if (!user.IsActive)
            {
                msg = "Tài khoản đang bị khóa.";
                return false;
            }

            if (!PasswordHasher.Verify(password, user.Salt, user.Hash))
            {
                msg = "Sai tài khoản hoặc mật khẩu.";
                return false;
            }

            msg = "Đăng nhập thành công!";
            return true;
        }
    }
}
