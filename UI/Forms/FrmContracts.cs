using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmContracts : Form
    {
        private readonly ContractService _svc = new ContractService();

        public FrmContracts()
        {
            InitializeComponent();
            cboStatus.SelectedItem = "All";
        }

        private void FrmContracts_Load(object sender, EventArgs e) => Reload();

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Reload();
        }

        private void btnReload_Click(object sender, EventArgs e) => Reload();

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new FrmContractEdit(null);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Add(f.Data);
            MessageBox.Show(msg, "Contracts", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void btnEdit_Click(object sender, EventArgs e) => EditSelected();
        private void dgvContracts_DoubleClick(object sender, EventArgs e) => EditSelected();

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show($"Xóa hợp đồng '{cur.ContractCode}'?\n(Lưu ý: sẽ xóa cả ContractMembers)",
                "Xóa hợp đồng", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            var (ok, msg) = _svc.Delete(cur.ContractId);
            MessageBox.Show(msg, "Contracts", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void Reload()
        {
            var kw = txtSearch.Text;
            var st = Convert.ToString(cboStatus.SelectedItem) ?? "All";
            var list = _svc.List(kw, st);

            dgvContracts.DataSource = null;
            dgvContracts.DataSource = list;
        }

        private ContractViewDto? GetSelected()
            => dgvContracts.CurrentRow?.DataBoundItem as ContractViewDto;

        private void EditSelected()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var clone = new ContractDto
            {
                ContractId = cur.ContractId,
                RoomId = cur.RoomId,
                MainTenantId = cur.MainTenantId,
                ContractCode = cur.ContractCode,
                StartDate = cur.StartDate,
                EndDate = cur.EndDate,
                Deposit = cur.Deposit,
                RentPrice = cur.RentPrice,
                PayDay = cur.PayDay,
                Status = cur.Status,
                Note = cur.Note
            };

            using var f = new FrmContractEdit(clone);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Update(f.Data);
            MessageBox.Show(msg, "Contracts", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }
    }
}
