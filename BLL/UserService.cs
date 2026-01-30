namespace PhanMemQuanLyNhaTro.BLL.Services
{
    public class UserService
    {
        private readonly AuthService _auth = new AuthService();

        // roleId mặc định = 2 (User) - đổi theo bảng Roles của bạn
        public bool Register(string username, string password, string confirm, string? fullName, out string msg, int roleId = 2)
            => _auth.Register(username, password, confirm, fullName, roleId, out msg);

        public bool Login(string username, string password, out string msg)
            => _auth.Login(username, password, out msg);
    }
}
