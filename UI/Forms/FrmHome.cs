using System;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmHome : Form
    {
        public FrmHome()
        {
            InitializeComponent();
        }

        private void OpenDialog<T>() where T : Form, new()
        {
            using var f = new T();
            f.StartPosition = FormStartPosition.CenterParent;
            f.ShowDialog(this); // đóng form con -> quay về FrmHome
        }

        private void btnRooms_Click(object sender, EventArgs e) => OpenDialog<FrmRooms>();
        private void btnTenants_Click(object sender, EventArgs e) => OpenDialog<FrmTenants>();
        private void btnServices_Click(object sender, EventArgs e) => OpenDialog<FrmServices>();
        private void btnContracts_Click(object sender, EventArgs e) => OpenDialog<FrmContracts>();
        private void btnMeterReadings_Click(object sender, EventArgs e) => OpenDialog<FrmMeterReadings>();
        private void btnInvoices_Click(object sender, EventArgs e) => OpenDialog<FrmInvoices>();
        private void btnPayments_Click(object sender, EventArgs e) => OpenDialog<FrmPayments>();
        private void btnMaintenance_Click(object sender, EventArgs e) => OpenDialog<FrmMaintenance>();
        private void btnExpenses_Click(object sender, EventArgs e) => OpenDialog<FrmExpenses>();

        private void btnLogout_Click(object sender, EventArgs e)
        {
            // nếu bạn có AppSession thì clear ở đây
            // AppSession.CurrentUser = null;

            this.Hide();
            using var login = new FrmLogin();

            // FrmLogin đăng nhập OK thì set DialogResult = OK (mình đã hướng dẫn ở chat trước)
            if (login.ShowDialog(this) == DialogResult.OK)
            {
                this.Show();
            }
            else
            {
                this.Close(); // không login nữa -> thoát app
            }
        }
    }
}
