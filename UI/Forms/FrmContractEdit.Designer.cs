namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmContractEdit
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.ComboBox cboMainTenant;
        private System.Windows.Forms.TextBox txtCode;
        private System.Windows.Forms.DateTimePicker dtStart;
        private System.Windows.Forms.DateTimePicker dtEnd;
        private System.Windows.Forms.NumericUpDown numDeposit;
        private System.Windows.Forms.NumericUpDown numRent;
        private System.Windows.Forms.NumericUpDown numPayDay;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.cboMainTenant = new System.Windows.Forms.ComboBox();
            this.txtCode = new System.Windows.Forms.TextBox();
            this.dtStart = new System.Windows.Forms.DateTimePicker();
            this.dtEnd = new System.Windows.Forms.DateTimePicker();
            this.numDeposit = new System.Windows.Forms.NumericUpDown();
            this.numRent = new System.Windows.Forms.NumericUpDown();
            this.numPayDay = new System.Windows.Forms.NumericUpDown();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.numDeposit)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPayDay)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(640, 420);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Hợp đồng";

            int l = 20, x = 200, top = 20, row = 38, w = 400;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Phòng (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.cboRoom.Location = new System.Drawing.Point(x, top); this.cboRoom.Size = new System.Drawing.Size(w, 23);
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Người đại diện (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.cboMainTenant.Location = new System.Drawing.Point(x, top); this.cboMainTenant.Size = new System.Drawing.Size(w, 23);
            this.cboMainTenant.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Mã hợp đồng (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.txtCode.Location = new System.Drawing.Point(x, top); this.txtCode.Size = new System.Drawing.Size(w, 23);
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ngày bắt đầu (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.dtStart.Location = new System.Drawing.Point(x, top); this.dtStart.Size = new System.Drawing.Size(200, 23);
            this.dtStart.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ngày kết thúc", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.dtEnd.Location = new System.Drawing.Point(x, top); this.dtEnd.Size = new System.Drawing.Size(200, 23);
            this.dtEnd.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtEnd.ShowCheckBox = true;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Tiền cọc", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.numDeposit.Location = new System.Drawing.Point(x, top); this.numDeposit.Size = new System.Drawing.Size(200, 23);
            this.numDeposit.Maximum = 1000000000; this.numDeposit.DecimalPlaces = 2; this.numDeposit.ThousandsSeparator = true;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Giá thuê chốt (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.numRent.Location = new System.Drawing.Point(x, top); this.numRent.Size = new System.Drawing.Size(200, 23);
            this.numRent.Maximum = 1000000000; this.numRent.DecimalPlaces = 2; this.numRent.ThousandsSeparator = true;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ngày đóng tiền (1..31)", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.numPayDay.Location = new System.Drawing.Point(x, top); this.numPayDay.Size = new System.Drawing.Size(100, 23);
            this.numPayDay.Minimum = 1; this.numPayDay.Maximum = 31; this.numPayDay.Value = 5;
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Trạng thái", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.cboStatus.Location = new System.Drawing.Point(x, top); this.cboStatus.Size = new System.Drawing.Size(200, 23);
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[] { "Active", "Ended", "Cancelled" });
            top += row;

            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ghi chú", AutoSize = true, Location = new System.Drawing.Point(l, top + 7) });
            this.txtNote.Location = new System.Drawing.Point(x, top); this.txtNote.Size = new System.Drawing.Size(w, 70);
            this.txtNote.Multiline = true; this.txtNote.MaxLength = 200;
            top += 90;

            this.btnSave.Location = new System.Drawing.Point(x, top);
            this.btnSave.Size = new System.Drawing.Size(120, 40);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Location = new System.Drawing.Point(x + 140, top);
            this.btnCancel.Size = new System.Drawing.Size(120, 40);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.cboRoom, this.cboMainTenant, this.txtCode, this.dtStart, this.dtEnd,
                this.numDeposit, this.numRent, this.numPayDay, this.cboStatus, this.txtNote,
                this.btnSave, this.btnCancel
            });

            ((System.ComponentModel.ISupportInitialize)(this.numDeposit)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numRent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPayDay)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
