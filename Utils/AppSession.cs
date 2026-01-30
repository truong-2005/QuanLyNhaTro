using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Utils
{
    public static class AppSession
    {
        public static UserDto? CurrentUser { get; private set; }
        public static bool IsLoggedIn => CurrentUser != null;

        public static void SetUser(UserDto u) => CurrentUser = u;
        public static void Logout() => CurrentUser = null;
    }
}
