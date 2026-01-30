using System;
using System.Windows.Forms;
using PhanMemQuanLyNhaTro.BLL.Services;
using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmRooms : Form
    {
        private readonly RoomService _svc = new RoomService();

        public FrmRooms()
        {
            InitializeComponent();

            if (cboStatus.SelectedIndex < 0) cboStatus.SelectedItem = "All";
        }

        private void FrmRooms_Load(object sender, EventArgs e) => Reload();

        private void txtSearch_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter) Reload();
        }

        private void btnReload_Click(object sender, EventArgs e) => Reload();
        private void btnAdd_Click(object sender, EventArgs e) => AddRoom();
        private void btnEdit_Click(object sender, EventArgs e) => EditRoom();
        private void btnDelete_Click(object sender, EventArgs e) => DeleteRoom();
        private void dgvRooms_DoubleClick(object sender, EventArgs e) => EditRoom();

        private void Reload()
        {
            try
            {
                int bid = (int)nudBuildingId.Value;
                int? buildingId = bid <= 0 ? null : bid;

                string kw = txtSearch.Text ?? "";
                string st = Convert.ToString(cboStatus.SelectedItem) ?? "All";

                var list = _svc.GetAll(kw, st, buildingId);

                dgvRooms.DataSource = null;
                dgvRooms.DataSource = list;
            }
            catch (Exception ex)
            {
                MessageBox.Show("Lỗi tải phòng:\n" + ex.Message);
            }
        }

        private RoomDto? GetSelected()
            => dgvRooms.CurrentRow?.DataBoundItem as RoomDto;

        private void AddRoom()
        {
            using var f = new FrmRoomEdit(null);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Add(f.Data);
            MessageBox.Show(msg, "Rooms", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void EditRoom()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var clone = new RoomDto
            {
                RoomId = cur.RoomId,
                BuildingId = cur.BuildingId,
                RoomCode = cur.RoomCode,
                Floor = cur.Floor,
                Capacity = cur.Capacity,
                BaseRent = cur.BaseRent,
                Status = cur.Status,
                Note = cur.Note,
                CreatedAt = cur.CreatedAt
            };

            using var f = new FrmRoomEdit(clone);
            if (f.ShowDialog(this) != DialogResult.OK) return;

            var (ok, msg) = _svc.Update(f.Data);
            MessageBox.Show(msg, "Rooms", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }

        private void DeleteRoom()
        {
            var cur = GetSelected();
            if (cur == null) return;

            var yes = MessageBox.Show(
                $"Xóa phòng '{cur.RoomCode}' (Building {cur.BuildingId})?",
                "Xóa phòng",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Question);

            if (yes != DialogResult.Yes) return;

            var (ok, msg) = _svc.Delete(cur.RoomId);
            MessageBox.Show(msg, "Rooms", MessageBoxButtons.OK,
                ok ? MessageBoxIcon.Information : MessageBoxIcon.Warning);

            if (ok) Reload();
        }
    }
}
