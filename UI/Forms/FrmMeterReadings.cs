using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmMeterReadings : Form
    {
        private readonly MeterReadingService _svc = new MeterReadingService();
        private readonly LookupService _lookup = new LookupService();

        public FrmMeterReadings()
        {
            InitializeComponent();
        }

        private void FrmMeterReadings_Load(object sender, EventArgs e)
        {
            LoadLookups();
            Reload();
        }

        private void LoadLookups()
        {
            var rooms = _lookup.Rooms();
            rooms.Insert(0, new LookupItemDto { Id = 0, Text = "Tất cả phòng" });
            cboRoom.DataSource = rooms;
            cboRoom.DisplayMember = "Text";
            cboRoom.ValueMember = "Id";

            var sv = _lookup.MeterServices();
            sv.Insert(0, new LookupItemDto { Id = 0, Text = "Tất cả dịch vụ (Meter)" });
            cboService.DataSource = sv;
            cboService.DisplayMember = "Text";
            cboService.ValueMember = "Id";

            dtMonth.Value = DateTime.Today;
            chkAllMonths.Checked = true;
        }

        private void btnReload_Click(object sender, EventArgs e) => Reload();

        private void Reload()
        {
            int rid = (int)(cboRoom.SelectedValue ?? 0);
            int sid = (int)(cboService.SelectedValue ?? 0);

            int? roomId = rid == 0 ? null : rid;
            int? serviceId = sid == 0 ? null : sid;

            DateTime? month = chkAllMonths.Checked ? null : new DateTime(dtMonth.Value.Year, dtMonth.Value.Month, 1);

            var list = _svc.List(roomId, serviceId, month);
            dgv.DataSource = null;
            dgv.DataSource = list;
        }

        private MeterReadingViewDto? GetSelected()
            => dgv.CurrentRow?.DataBoundItem as MeterReadingViewDto;

        private void btnAdd_Click(object sender, EventArgs e)
        {
            using var f = new FrmMeterReadingEdit(null);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Add(f.Data);
            MessageBox.Show(msg, "MeterReadings", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void btnEdit_Click(object sender, EventArgs e) => EditSelected();
        private void dgv_DoubleClick(object sender, EventArgs e) => EditSelected();

        private void EditSelected()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var clone = new MeterReadingDto
            {
                MeterReadingId = cur.MeterReadingId,
                RoomId = cur.RoomId,
                ServiceId = cur.ServiceId,
                BillingMonth = cur.BillingMonth,
                OldIndex = cur.OldIndex,
                NewIndex = cur.NewIndex,
                ReadingDate = cur.ReadingDate,
                RecordedBy = cur.RecordedBy,
                Note = cur.Note
            };

            using var f = new FrmMeterReadingEdit(clone);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Update(f.Data);
            MessageBox.Show(msg, "MeterReadings", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show($"Xóa chỉ số phòng {cur.RoomCode} - {cur.ServiceName} tháng {cur.BillingMonth:MM/yyyy} ?",
                "Xóa chỉ số", MessageBoxButtons.YesNo, MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            var (ok, msg) = _svc.Delete(cur.MeterReadingId);
            MessageBox.Show(msg, "MeterReadings", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }
    }
}
