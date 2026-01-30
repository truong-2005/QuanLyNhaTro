using System;
using System.Data;
using System.Windows.Forms;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class FrmPayments : Form
    {
        private DataTable _dt;

        public FrmPayments()
        {
            InitializeComponent();
        }

        private void FrmPayments_Load(object sender, EventArgs e)
        {
            _dt = new DataTable();
            _dt.Columns.Add("PaymentId", typeof(int));
            _dt.Columns.Add("InvoiceId", typeof(int));
            _dt.Columns.Add("PaidAt", typeof(DateTime));
            _dt.Columns.Add("Amount", typeof(decimal));
            _dt.Columns.Add("Method", typeof(string));
            _dt.Columns.Add("Note", typeof(string));

            _dt.Rows.Add(1, 1, DateTime.Today, 1500000m, "Tiền mặt", "");
            _dt.Rows.Add(2, 2, DateTime.Today, 2800000m, "Chuyển khoản", "Đã đủ");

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
                : $"Method LIKE '%{kw}%' OR Note LIKE '%{kw}%'";
            dgv.DataSource = dv;
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dgv.DataSource = _dt;
        }

        private void btnAdd_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Thêm thanh toán (ADO.NET làm sau).");
        private void btnEdit_Click(object sender, EventArgs e) => MessageBox.Show("Demo: Sửa thanh toán.");
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgv.CurrentRow == null) return;
            if (MessageBox.Show("Xóa dòng đang chọn?", "Confirm", MessageBoxButtons.YesNo) != DialogResult.Yes) return;
            dgv.Rows.RemoveAt(dgv.CurrentRow.Index);
        }

        private void btnClose_Click(object sender, EventArgs e) => Close();
    }
}
