using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmServices : Form
    {
        private readonly ServiceService _svc = new ServiceService();

        public FrmServices()
        {
            InitializeComponent();
            chkOnlyActive.Checked = true;
        }

        private void FrmServices_Load(object sender, EventArgs e)
        {
            Reload();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Reload();
        }

        private void btnReload_Click(object sender, EventArgs e) => Reload();

        private void btnAdd_Click(object sender, EventArgs e) => AddService();

        private void btnEdit_Click(object sender, EventArgs e) => EditService();

        private void btnDelete_Click(object sender, EventArgs e) => DisableService();

        private void btnRestore_Click(object sender, EventArgs e) => RestoreService();

        private void dgvServices_DoubleClick(object sender, EventArgs e) => EditService();

        private void Reload()
        {
            try
            {
                var list = _svc.GetAll(txtSearch.Text, chkOnlyActive.Checked);
                dgvServices.DataSource = null;
                dgvServices.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải dịch vụ:\n" + ex.Message);
            }
        }

        private ServiceDto? GetSelected()
            => dgvServices.CurrentRow?.DataBoundItem as ServiceDto;

        private void AddService()
        {
            using var f = new FrmServiceEdit(null);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Add(f.Data);
            MessageBox.Show(msg, "Services", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void EditService()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var clone = new ServiceDto
            {
                ServiceId = cur.ServiceId,
                ServiceName = cur.ServiceName,
                ServiceType = cur.ServiceType,
                Unit = cur.Unit,
                DefaultPrice = cur.DefaultPrice,
                IsActive = cur.IsActive
            };

            using var f = new FrmServiceEdit(clone);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Update(f.Data);
            MessageBox.Show(msg, "Services", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void DisableService()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show($"Ngưng dịch vụ '{cur.ServiceName}'? (IsActive=0)",
                "Xóa (ngưng)", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            var (ok, msg) = _svc.Delete(cur.ServiceId);
            MessageBox.Show(msg, "Services", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void RestoreService()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show($"Kích hoạt lại dịch vụ '{cur.ServiceName}'? (IsActive=1)",
                "Khôi phục", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            

            
        }
    }
}
