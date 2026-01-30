using System;
using System.Windows.Forms;
using PhanMemQuanLyNhaTro.BLL.Services;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmRegister : Form
    {
        private readonly UserService _userSvc = new UserService();

        public FrmRegister()
        {
            InitializeComponent();
            StartPosition = FormStartPosition.CenterParent;
        }

        private void btnCreate_Click(object sender, EventArgs e)
        {
            var username = txtUsername.Text?.Trim() ?? "";
            var fullName = txtFullName.Text?.Trim();
            var password = txtPassword.Text ?? "";
            var confirm = txtConfirm.Text ?? "";

            var ok = _userSvc.Register(username, password, confirm, fullName, out var msg, roleId: 2);
            MessageBox.Show(msg);

            if (ok) Close();
        }

        private void btnCancel_Click(object sender, EventArgs e)
        {
            Close();
        }
    }
}
