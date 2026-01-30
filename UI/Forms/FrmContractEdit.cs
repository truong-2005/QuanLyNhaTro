using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmContractEdit : Form
    {
        private readonly LookupService _lookup = new LookupService();
        public ContractDto Data { get; private set; }

        public FrmContractEdit(ContractDto? c)
        {
            Data = c ?? new ContractDto { StartDate = DateTime.Today, PayDay = 5, Status = "Active" };
            InitializeComponent();
            LoadLookups();
            BindToUi();
        }

        private void LoadLookups()
        {
            var rooms = _lookup.Rooms();
            cboRoom.DataSource = rooms;
            cboRoom.DisplayMember = "Text";
            cboRoom.ValueMember = "Id";

            var tenants = _lookup.Tenants();
            cboMainTenant.DataSource = tenants;
            cboMainTenant.DisplayMember = "Text";
            cboMainTenant.ValueMember = "Id";
        }

        private void BindToUi()
        {
            Text = Data.ContractId == 0 ? "Thêm hợp đồng" : "Sửa hợp đồng";

            if (Data.RoomId > 0) cboRoom.SelectedValue = Data.RoomId;
            if (Data.MainTenantId > 0) cboMainTenant.SelectedValue = Data.MainTenantId;

            txtCode.Text = Data.ContractCode ?? "";
            dtStart.Value = Data.StartDate == default ? DateTime.Today : Data.StartDate;

            if (Data.EndDate.HasValue)
            {
                dtEnd.Checked = true;
                dtEnd.Value = Data.EndDate.Value;
            }
            else
            {
                dtEnd.Checked = false;
                dtEnd.Value = DateTime.Today;
            }

            numDeposit.Value = Data.Deposit;
            numRent.Value = Data.RentPrice;
            numPayDay.Value = Data.PayDay;

            cboStatus.SelectedItem = Data.Status;
            if (cboStatus.SelectedIndex < 0) cboStatus.SelectedItem = "Active";

            txtNote.Text = Data.Note ?? "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Data.RoomId = (int)(cboRoom.SelectedValue ?? 0);
            Data.MainTenantId = (int)(cboMainTenant.SelectedValue ?? 0);

            Data.ContractCode = (txtCode.Text ?? "").Trim();
            Data.StartDate = dtStart.Value.Date;
            Data.EndDate = dtEnd.Checked ? dtEnd.Value.Date : (DateTime?)null;

            Data.Deposit = numDeposit.Value;
            Data.RentPrice = numRent.Value;
            Data.PayDay = (byte)numPayDay.Value;

            Data.Status = Convert.ToString(cboStatus.SelectedItem) ?? "Active";
            Data.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            if (Data.ContractCode.Length == 0)
            {
                MessageBox.Show("Mã hợp đồng không được rỗng."); return;
            }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
