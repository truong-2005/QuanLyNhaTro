using System;
using System.Windows.Forms;
using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmMeterReadingEdit : Form
    {
        private readonly LookupService _lookup = new LookupService();

        public MeterReadingDto Data { get; private set; }

        // ✅ để WinForms Designer không lỗi
        public FrmMeterReadingEdit() : this(null) { }

        // ✅ dùng khi Add/Edit
        public FrmMeterReadingEdit(MeterReadingDto? m)
        {
            Data = m ?? new MeterReadingDto
            {
                BillingMonth = new DateTime(DateTime.Today.Year, DateTime.Today.Month, 1),
                ReadingDate = DateTime.Today,
                OldIndex = 0,
                NewIndex = 0
            };

            InitializeComponent();   // nằm ở Designer.cs
            LoadLookups();
            BindToUi();
        }

        private void LoadLookups()
        {
            cboRoom.DataSource = _lookup.Rooms();
            cboRoom.DisplayMember = "Text";
            cboRoom.ValueMember = "Id";

            cboService.DataSource = _lookup.MeterServices();
            cboService.DisplayMember = "Text";
            cboService.ValueMember = "Id";
        }

        private void BindToUi()
        {
            Text = Data.MeterReadingId == 0 ? "Thêm chỉ số" : "Sửa chỉ số";

            if (Data.RoomId > 0) cboRoom.SelectedValue = Data.RoomId;
            if (Data.ServiceId > 0) cboService.SelectedValue = Data.ServiceId;

            dtMonth.Value = new DateTime(Data.BillingMonth.Year, Data.BillingMonth.Month, 1);
            numOld.Value = Data.OldIndex;
            numNew.Value = Data.NewIndex;
            dtReading.Value = Data.ReadingDate == default ? DateTime.Today : Data.ReadingDate;

            txtNote.Text = Data.Note ?? "";
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            Data.RoomId = Convert.ToInt32(cboRoom.SelectedValue ?? 0);
            Data.ServiceId = Convert.ToInt32(cboService.SelectedValue ?? 0);

            // BillingMonth luôn là ngày 1 của tháng
            Data.BillingMonth = new DateTime(dtMonth.Value.Year, dtMonth.Value.Month, 1);

            Data.OldIndex = (int)numOld.Value;
            Data.NewIndex = (int)numNew.Value;
            Data.ReadingDate = dtReading.Value.Date;

            Data.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            if (Data.RoomId <= 0) { MessageBox.Show("Chọn phòng."); return; }
            if (Data.ServiceId <= 0) { MessageBox.Show("Chọn dịch vụ Meter."); return; }
            if (Data.NewIndex < Data.OldIndex) { MessageBox.Show("Chỉ số mới phải >= chỉ số cũ."); return; }

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
