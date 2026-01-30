using System;
using System.Windows.Forms;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmRoomEdit : Form
    {
        public RoomDto Data { get; private set; }

        // ✅ để Designer không lỗi
        public FrmRoomEdit() : this(null) { }

        // ✅ dùng khi Add/Edit
        public FrmRoomEdit(RoomDto? r)
        {
            Data = r ?? new RoomDto
            {
                RoomId = 0,
                BuildingId = 1,
                RoomCode = "",
                Floor = 1,
                Capacity = 2,
                BaseRent = 0,
                Status = "Empty",
                Note = null
            };

            InitializeComponent();
            BindToUi();
        }

        private void BindToUi()
        {
            Text = Data.RoomId == 0 ? "Thêm phòng" : "Sửa phòng";

            nudBuildingId.Value = Data.BuildingId <= 0 ? 1 : Data.BuildingId;

            txtRoomCode.Text = Data.RoomCode ?? "";

            nudFloor.Value = Data.Floor <= 0 ? 1 : Data.Floor;
            nudCapacity.Value = Data.Capacity <= 0 ? 2 : Data.Capacity;

            nudBaseRent.Value = Data.BaseRent < 0 ? 0 : Data.BaseRent;

            var st = (Data.Status ?? "Empty").Trim();
            if (st != "Empty" && st != "Occupied" && st != "Maintenance") st = "Empty";
            cboStatus.SelectedItem = st;

            txtNote.Text = Data.Note ?? "";
        }

        private void btnSave_Click(object? sender, EventArgs e)
        {
            int bid = (int)nudBuildingId.Value;
            string code = (txtRoomCode.Text ?? "").Trim();
            string st = Convert.ToString(cboStatus.SelectedItem) ?? "Empty";

            if (bid <= 0) { MessageBox.Show("BuildingId phải > 0."); return; }
            if (string.IsNullOrWhiteSpace(code)) { MessageBox.Show("Nhập RoomCode."); return; }
            if (code.Length > 20) { MessageBox.Show("RoomCode tối đa 20 ký tự."); return; }

            if (st != "Empty" && st != "Occupied" && st != "Maintenance")
            {
                MessageBox.Show("Trạng thái không hợp lệ."); return;
            }

            Data.BuildingId = bid;
            Data.RoomCode = code;
            Data.Floor = (int)nudFloor.Value;
            Data.Capacity = (int)nudCapacity.Value;
            Data.BaseRent = nudBaseRent.Value;
            Data.Status = st;
            Data.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
