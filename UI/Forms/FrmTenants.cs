using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmTenants : Form
    {
        private readonly TenantService _svc = new TenantService();

        public FrmTenants()
        {
            InitializeComponent();
        }

        private void FrmTenants_Load(object sender, EventArgs e)
        {
            Reload();
        }

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Reload();
        }

        private void btnReload_Click(object sender, EventArgs e) => Reload();

        private void btnAdd_Click(object sender, EventArgs e) => AddTenant();

        private void btnEdit_Click(object sender, EventArgs e) => EditTenant();

        private void btnDelete_Click(object sender, EventArgs e) => DeleteTenant();

        private void dgvTenants_DoubleClick(object sender, EventArgs e) => EditTenant();

        private void Reload()
        {
            try
            {
                var list = _svc.GetAll(txtSearch.Text);
                dgvTenants.DataSource = null;
                dgvTenants.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải khách thuê:\n" + ex.Message);
            }
        }

        private TenantDto? GetSelected()
            => dgvTenants.CurrentRow?.DataBoundItem as TenantDto;

        private void AddTenant()
        {
            using var f = new FrmTenantEdit(null);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Add(f.Data);
            MessageBox.Show(msg, "Tenants", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void EditTenant()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var clone = new TenantDto
            {
                TenantId = cur.TenantId,
                FullName = cur.FullName,
                Gender = cur.Gender,
                DOB = cur.DOB,
                IdNumber = cur.IdNumber,
                Phone = cur.Phone,
                Email = cur.Email,
                Hometown = cur.Hometown,
                Note = cur.Note,
                CreatedAt = cur.CreatedAt
            };

            using var f = new FrmTenantEdit(clone);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Update(f.Data);
            MessageBox.Show(msg, "Tenants", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void DeleteTenant()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show($"Xóa khách thuê: {cur.FullName} ?",
                "Xóa", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            var (ok, msg) = _svc.Delete(cur.TenantId);
            MessageBox.Show(msg, "Tenants", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }
    }
}
