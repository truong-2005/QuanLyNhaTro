using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public class FrmServiceEdit : Form
    {
        public ServiceDto Data { get; private set; }

        TextBox txtName = new TextBox();
        ComboBox cboType = new ComboBox();
        TextBox txtUnit = new TextBox();
        NumericUpDown numPrice = new NumericUpDown();
        Button btnSave = new Button();
        Button btnCancel = new Button();

        public FrmServiceEdit(ServiceDto? s = null)
        {
            Data = s ?? new ServiceDto();
            BuildUi();
            BindToUi();
        }

        private void BuildUi()
        {
            Text = Data.ServiceId == 0 ? "Thêm dịch vụ" : "Sửa dịch vụ";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(520, 300);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int lLbl = 20, lTxt = 170, top = 20, row = 45, w = 310;

            Controls.Add(new Label { Text = "Tên dịch vụ (*)", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtName.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Loại (*)", AutoSize = true, Location = new Point(lLbl, top + 7) });
            cboType.SetBounds(lTxt, top, 180, 28);
            cboType.DropDownStyle = ComboBoxStyle.DropDownList;
            cboType.Items.AddRange(new object[] { "Meter", "Fixed", "PerPerson" });
            top += row;

            Controls.Add(new Label { Text = "Đơn vị (*)", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtUnit.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Giá mặc định", AutoSize = true, Location = new Point(lLbl, top + 7) });
            numPrice.SetBounds(lTxt, top, 180, 28);
            numPrice.Minimum = 0;
            numPrice.Maximum = 1_000_000_000;
            numPrice.DecimalPlaces = 2;
            numPrice.ThousandsSeparator = true;
            top += row;

            btnSave.Text = "Lưu";
            btnSave.SetBounds(lTxt, top, 120, 45);
            btnSave.Click += (_, __) => SaveAndClose();

            btnCancel.Text = "Hủy";
            btnCancel.SetBounds(lTxt + 140, top, 120, 45);
            btnCancel.Click += (_, __) => DialogResult = DialogResult.Cancel;

            AcceptButton = btnSave;

            Controls.AddRange(new Control[] { txtName, cboType, txtUnit, numPrice, btnSave, btnCancel });
        }

        private void BindToUi()
        {
            txtName.Text = Data.ServiceName ?? "";
            cboType.SelectedItem = Data.ServiceType;
            if (cboType.SelectedIndex < 0) cboType.SelectedItem = "Fixed";
            txtUnit.Text = Data.Unit ?? "";
            numPrice.Value = Data.DefaultPrice;
        }

        private void SaveAndClose()
        {
            var name = (txtName.Text ?? "").Trim();
            if (name.Length == 0) { MessageBox.Show("Tên dịch vụ không được rỗng."); return; }

            var unit = (txtUnit.Text ?? "").Trim();
            if (unit.Length == 0) { MessageBox.Show("Đơn vị không được rỗng."); return; }

            Data.ServiceName = name;
            Data.ServiceType = Convert.ToString(cboType.SelectedItem) ?? "Fixed";
            Data.Unit = unit;
            Data.DefaultPrice = numPrice.Value;

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
