using System;
using System.Data;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmExpenses : Form
    {
        private DataTable _dt;

        public FrmExpenses()
        {
            InitializeComponent();
        }

        private void FrmExpenses_Load(object sender, EventArgs e)
        {
            _dt = new DataTable();
            _dt.Columns.Add("ExpenseId", typeof(int));
            _dt.Columns.Add("ExpenseDate", typeof(DateTime));
            _dt.Columns.Add("Category", typeof(string));
            _dt.Columns.Add("Amount", typeof(decimal));
            _dt.Columns.Add("CreatedBy", typeof(string));
            _dt.Columns.Add("Note", typeof(string));

            _dt.Rows.Add(1, DateTime.Today.AddDays(-7), "Sửa chữa", 50000m, "Admin", "Bóng đèn");
            _dt.Rows.Add(2, DateTime.Today.AddDays(-2), "Vệ sinh", 120000m, "Admin", "Dọn phòng");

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
                : $"Category LIKE '%{kw}%' OR Note LIKE '%{kw}%'";
            dgv.DataSource = dv;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dgv.DataSource = _dt;
        }

        private void btnAdd_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Thêm chi phí (ADO.NET làm sau).");
        private void btnEdit_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Sửa chi phí.");
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("Xóa dòng đang chọn?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            dgv.Rows.RemoveAt(dgv.CurrentRow.Index);
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
