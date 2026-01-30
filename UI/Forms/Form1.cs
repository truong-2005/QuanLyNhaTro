using System;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class Form1 : Form
    {
        public Form1()
        {
            InitializeComponent();
        }

        private void btnRooms_Click(object sender, EventArgs e) => new FrmRooms().ShowDialog(this);
        private void btnTenants_Click(object sender, EventArgs e) => new FrmTenants().ShowDialog(this);
        private void btnServices_Click(object sender, EventArgs e) => new FrmServices().ShowDialog(this);
        private void btnContracts_Click(object sender, EventArgs e) => new FrmContracts().ShowDialog(this);
        private void btnMeterReadings_Click(object sender, EventArgs e) => new FrmMeterReadings().ShowDialog(this);
        private void btnInvoices_Click(object sender, EventArgs e) => new FrmInvoices().ShowDialog(this);
        private void btnPayments_Click(object sender, EventArgs e) => new FrmPayments().ShowDialog(this);
        private void btnMaintenance_Click(object sender, EventArgs e) => new FrmMaintenance().ShowDialog(this);
        private void btnExpenses_Click(object sender, EventArgs e) => new FrmExpenses().ShowDialog(this);

        private void btnLogout_Click(object sender, EventArgs e)
        {
            Hide();
            new FrmLogin().ShowDialog();
            Close();
        }
    }
}
