using Microsoft.Extensions.Configuration;
using PhanMemQuanLyNhaTro.UI.Forms;
using PhanMemQuanLyNhaTro.UI.Utils;

internal static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();

        // Load appsettings.json (optional)
        var config = new ConfigurationBuilder()
            .SetBasePath(AppContext.BaseDirectory)
            .AddJsonFile("appsettings.json", optional: true, reloadOnChange: true)
            .Build();

        Db.Init(config);

        // 1) Show Login
        using (var login = new FrmLogin())
        {
            // Nếu bạn login OK thì set login.DialogResult = OK
            if (login.ShowDialog() != DialogResult.OK)
                return; // không login thì thoát app
        }

        // 2) Vào Trang chủ (Form chính)
        Application.Run(new FrmHome());
    }

}
