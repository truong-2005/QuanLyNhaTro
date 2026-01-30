using PhanMemQuanLyNhaTro.BLL.Services;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmLogin : Form
    {
        private readonly UserService _userSvc = new UserService();

        public FrmLogin()
        {
            InitializeComponent();
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            var u = txtUsername.Text.Trim();
            var p = txtPassword.Text;

            if (_userSvc.Login(u, p, out var msg))
            {
                this.DialogResult = DialogResult.OK;
                this.Close();
                return;
            }

            MessageBox.Show(msg, "Đăng nhập", MessageBoxButtons.OK, MessageBoxIcon.Warning);
        }

        private void btnRegister_Click(object sender, EventArgs e)
        {
            using var f = new FrmRegister();
            f.ShowDialog(this);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            this.DialogResult = DialogResult.Cancel;
            this.Close();
        }
    }
}
