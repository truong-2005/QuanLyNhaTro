namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmMeterReadingEdit
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.ComboBox cboService;
        private System.Windows.Forms.DateTimePicker dtMonth;
        private System.Windows.Forms.NumericUpDown numOld;
        private System.Windows.Forms.NumericUpDown numNew;
        private System.Windows.Forms.DateTimePicker dtReading;
        private System.Windows.Forms.TextBox txtNote;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnCancel;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.cboService = new System.Windows.Forms.ComboBox();
            this.dtMonth = new System.Windows.Forms.DateTimePicker();
            this.numOld = new System.Windows.Forms.NumericUpDown();
            this.numNew = new System.Windows.Forms.NumericUpDown();
            this.dtReading = new System.Windows.Forms.DateTimePicker();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();
            ((System.ComponentModel.ISupportInitialize)(this.numOld)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNew)).BeginInit();
            this.SuspendLayout();

            // FrmMeterReadingEdit
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(720, 420);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Chỉ số điện/nước";

            int l = 20, x = 230, top = 20, row = 42, w = 450;

            // Label + cboRoom
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Phòng (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.Location = new System.Drawing.Point(x, top);
            this.cboRoom.Size = new System.Drawing.Size(w, 23);
            top += row;

            // Label + cboService
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Dịch vụ Meter (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.cboService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboService.Location = new System.Drawing.Point(x, top);
            this.cboService.Size = new System.Drawing.Size(w, 23);
            top += row;

            // Label + dtMonth
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Tháng ghi (MM/yyyy) (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.dtMonth.Location = new System.Drawing.Point(x, top);
            this.dtMonth.Size = new System.Drawing.Size(160, 23);
            this.dtMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtMonth.CustomFormat = "MM/yyyy";
            top += row;

            // Label + numOld
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Chỉ số cũ", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.numOld.Location = new System.Drawing.Point(x, top);
            this.numOld.Size = new System.Drawing.Size(160, 23);
            this.numOld.Maximum = 100000000;
            top += row;

            // Label + numNew
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Chỉ số mới (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.numNew.Location = new System.Drawing.Point(x, top);
            this.numNew.Size = new System.Drawing.Size(160, 23);
            this.numNew.Maximum = 100000000;
            top += row;

            // Label + dtReading
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ngày ghi", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.dtReading.Location = new System.Drawing.Point(x, top);
            this.dtReading.Size = new System.Drawing.Size(160, 23);
            this.dtReading.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            top += row;

            // Label + txtNote
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ghi chú", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.txtNote.Location = new System.Drawing.Point(x, top);
            this.txtNote.Size = new System.Drawing.Size(w, 110);
            this.txtNote.Multiline = true;
            this.txtNote.MaxLength = 200;
            top += 130;

            // btnSave
            this.btnSave.Location = new System.Drawing.Point(x, top);
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            // btnCancel
            this.btnCancel.Location = new System.Drawing.Point(x + 140, top);
            this.btnCancel.Size = new System.Drawing.Size(120, 38);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.cboRoom, this.cboService, this.dtMonth, this.numOld, this.numNew, this.dtReading,
                this.txtNote, this.btnSave, this.btnCancel
            });

            ((System.ComponentModel.ISupportInitialize)(this.numOld)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numNew)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
