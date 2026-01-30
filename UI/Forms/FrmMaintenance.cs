using System;
using System.Data;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmMaintenance : Form
    {
        private DataTable _dt;

        public FrmMaintenance()
        {
            InitializeComponent();
        }

        private void FrmMaintenance_Load(object sender, EventArgs e)
        {
            _dt = new DataTable();
            _dt.Columns.Add("TicketId", typeof(int));
            _dt.Columns.Add("Title", typeof(string));
            _dt.Columns.Add("RoomId", typeof(int));
            _dt.Columns.Add("Priority", typeof(string));
            _dt.Columns.Add("Status", typeof(string));
            _dt.Columns.Add("CreatedAt", typeof(DateTime));
            _dt.Columns.Add("ClosedAt", typeof(DateTime));
            _dt.Columns.Add("Cost", typeof(decimal));
            _dt.Columns.Add("Description", typeof(string));
            _dt.Columns.Add("Note", typeof(string));

            _dt.Rows.Add(1, "Sửa bóng đèn", 1, "Thấp", "Đã xong", DateTime.Today.AddDays(-3), DateTime.Today.AddDays(-2), 50000m, "Thay bóng đèn", "");
            _dt.Rows.Add(2, "Rò nước", 2, "Cao", "Đang xử lý", DateTime.Today.AddDays(-1), DBNull.Value, 0m, "Ống nước rò", "Liên hệ thợ");

            BindGrid();
        }

        private void BindGrid()
        {
            dgv.DataSource = _dt;
            dgv.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            string kw = (txtSearch.Text ?? "").Trim().Replace("'", "''");
            var dv = _dt.DefaultView;
            dv.RowFilter = string.IsNullOrWhiteSpace(kw) ? "" : $"Title LIKE '%{kw}%' OR Status LIKE '%{kw}%'";
            dgv.DataSource = dv;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dgv.DataSource = _dt;
        }

        private void btnAdd_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Tạo phiếu bảo trì (ADO.NET làm sau).");
        private void btnEdit_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Sửa phiếu bảo trì.");
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("Xóa dòng đang chọn?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            dgv.Rows.RemoveAt(dgv.CurrentRow.Index);
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
