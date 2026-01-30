using PhanMemQuanLyNhaTro.DTO;

namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public class FrmTenantEdit : Form
    {
        public TenantDto Data { get; private set; }

        TextBox txtFullName = new TextBox();
        ComboBox cboGender = new ComboBox();
        DateTimePicker dtDOB = new DateTimePicker();
        TextBox txtIdNumber = new TextBox();
        TextBox txtPhone = new TextBox();
        TextBox txtEmail = new TextBox();
        TextBox txtHometown = new TextBox();
        TextBox txtNote = new TextBox();
        Button btnSave = new Button();
        Button btnCancel = new Button();

        public FrmTenantEdit(TenantDto? t = null)
        {
            Data = t ?? new TenantDto();
            BuildUi();
            BindToUi();
        }

        private void BuildUi()
        {
            Text = Data.TenantId == 0 ? "Thêm khách thuê" : "Sửa khách thuê";
            StartPosition = FormStartPosition.CenterParent;
            ClientSize = new Size(560, 520);
            FormBorderStyle = FormBorderStyle.FixedDialog;
            MaximizeBox = false;

            int lLbl = 20, lTxt = 160, top = 20, row = 40, w = 360;

            Controls.Add(new Label { Text = "Họ tên (*)", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtFullName.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Giới tính", AutoSize = true, Location = new Point(lLbl, top + 7) });
            cboGender.SetBounds(lTxt, top, 180, 28);
            cboGender.DropDownStyle = ComboBoxStyle.DropDownList;
            cboGender.Items.AddRange(new object[] { "", "Nam", "Nữ", "Khác" });
            top += row;

            Controls.Add(new Label { Text = "Ngày sinh", AutoSize = true, Location = new Point(lLbl, top + 7) });
            dtDOB.SetBounds(lTxt, top, 180, 28);
            dtDOB.Format = DateTimePickerFormat.Short;
            dtDOB.ShowCheckBox = true; // để cho phép NULL
            top += row;

            Controls.Add(new Label { Text = "CCCD/IdNumber", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtIdNumber.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "SĐT", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtPhone.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Email", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtEmail.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Quê quán", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtHometown.SetBounds(lTxt, top, w, 28);
            top += row;

            Controls.Add(new Label { Text = "Ghi chú", AutoSize = true, Location = new Point(lLbl, top + 7) });
            txtNote.SetBounds(lTxt, top, w, 90);
            txtNote.Multiline = true;
            txtNote.MaxLength = 200;
            top += 110;

            btnSave.Text = "Lưu";
            btnSave.SetBounds(lTxt, top, 120, 45);
            btnSave.Click += (_, __) => SaveAndClose();

            btnCancel.Text = "Hủy";
            btnCancel.SetBounds(lTxt + 140, top, 120, 45);
            btnCancel.Click += (_, __) => DialogResult = DialogResult.Cancel;

            AcceptButton = btnSave;

            Controls.AddRange(new Control[] { txtFullName, cboGender, dtDOB, txtIdNumber, txtPhone, txtEmail, txtHometown, txtNote, btnSave, btnCancel });
        }

        private void BindToUi()
        {
            txtFullName.Text = Data.FullName ?? "";
            cboGender.SelectedItem = Data.Gender ?? "";
            txtIdNumber.Text = Data.IdNumber ?? "";
            txtPhone.Text = Data.Phone ?? "";
            txtEmail.Text = Data.Email ?? "";
            txtHometown.Text = Data.Hometown ?? "";
            txtNote.Text = Data.Note ?? "";

            if (Data.DOB.HasValue)
            {
                dtDOB.Checked = true;
                dtDOB.Value = Data.DOB.Value;
            }
            else
            {
                dtDOB.Checked = false;
                dtDOB.Value = DateTime.Today;
            }
        }

        private void SaveAndClose()
        {
            var fn = (txtFullName.Text ?? "").Trim();
            if (fn.Length == 0)
            {
                MessageBox.Show("Họ tên không được rỗng.");
                return;
            }

            Data.FullName = fn;
            Data.Gender = Convert.ToString(cboGender.SelectedItem);
            Data.DOB = dtDOB.Checked ? dtDOB.Value.Date : (DateTime?)null;
            Data.IdNumber = string.IsNullOrWhiteSpace(txtIdNumber.Text) ? null : txtIdNumber.Text.Trim();
            Data.Phone = string.IsNullOrWhiteSpace(txtPhone.Text) ? null : txtPhone.Text.Trim();
            Data.Email = string.IsNullOrWhiteSpace(txtEmail.Text) ? null : txtEmail.Text.Trim();
            Data.Hometown = string.IsNullOrWhiteSpace(txtHometown.Text) ? null : txtHometown.Text.Trim();
            Data.Note = string.IsNullOrWhiteSpace(txtNote.Text) ? null : txtNote.Text.Trim();

            DialogResult = DialogResult.OK;
            Close();
        }
    }
}
