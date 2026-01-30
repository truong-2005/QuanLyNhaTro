using System;
using System.Data;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmInvoices : Form
    {
        private DataTable _dt;

        public FrmInvoices()
        {
            InitializeComponent();
        }

        private void FrmInvoices_Load(object sender, EventArgs e)
        {
            _dt = new DataTable();
            _dt.Columns.Add("InvoiceId", typeof(int));
            _dt.Columns.Add("RoomId", typeof(int));
            _dt.Columns.Add("ContractId", typeof(int));
            _dt.Columns.Add("BillingMonth", typeof(DateTime));
            _dt.Columns.Add("IssueDate", typeof(DateTime));
            _dt.Columns.Add("Total", typeof(decimal));
            _dt.Columns.Add("Status", typeof(string));

            _dt.Rows.Add(1, 1, 1, new DateTime(2026, 1, 1), DateTime.Today, 3200000m, "Chưa thanh toán");
            _dt.Rows.Add(2, 2, 2, new DateTime(2026, 1, 1), DateTime.Today, 2800000m, "Đã thanh toán");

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
            dv.RowFilter = string.IsNullOrWhiteSpace(kw)
                ? ""
                : $"Status LIKE '%{kw}%'";
            dgv.DataSource = dv;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dgv.DataSource = _dt;
        }

        private void btnAdd_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Tạo hóa đơn (ADO.NET làm sau).");
        private void btnEdit_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Sửa hóa đơn.");
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("Xóa dòng đang chọn?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            dgv.Rows.RemoveAt(dgv.CurrentRow.Index);
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
