namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmRoomEdit
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.NumericUpDown nudBuildingId;
        private System.Windows.Forms.TextBox txtRoomCode;
        private System.Windows.Forms.NumericUpDown nudFloor;
        private System.Windows.Forms.NumericUpDown nudCapacity;
        private System.Windows.Forms.NumericUpDown nudBaseRent;
        private System.Windows.Forms.ComboBox cboStatus;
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
            this.nudBuildingId = new System.Windows.Forms.NumericUpDown();
            this.txtRoomCode = new System.Windows.Forms.TextBox();
            this.nudFloor = new System.Windows.Forms.NumericUpDown();
            this.nudCapacity = new System.Windows.Forms.NumericUpDown();
            this.nudBaseRent = new System.Windows.Forms.NumericUpDown();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.txtNote = new System.Windows.Forms.TextBox();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnCancel = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.nudBuildingId)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFloor)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseRent)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(760, 470);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedDialog;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Phòng";

            int l = 20, x = 240, top = 20, row = 42, w = 480;

            // BuildingId
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "BuildingId (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.nudBuildingId.Location = new System.Drawing.Point(x, top);
            this.nudBuildingId.Size = new System.Drawing.Size(180, 23);
            this.nudBuildingId.Maximum = 1000000;
            this.nudBuildingId.Minimum = 1;
            top += row;

            // RoomCode
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "RoomCode (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.txtRoomCode.Location = new System.Drawing.Point(x, top);
            this.txtRoomCode.Size = new System.Drawing.Size(260, 23);
            this.txtRoomCode.MaxLength = 20;
            top += row;

            // Floor
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Tầng (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.nudFloor.Location = new System.Drawing.Point(x, top);
            this.nudFloor.Size = new System.Drawing.Size(180, 23);
            this.nudFloor.Maximum = 200;
            this.nudFloor.Minimum = 1;
            top += row;

            // Capacity
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Sức chứa (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.nudCapacity.Location = new System.Drawing.Point(x, top);
            this.nudCapacity.Size = new System.Drawing.Size(180, 23);
            this.nudCapacity.Maximum = 1000;
            this.nudCapacity.Minimum = 1;
            top += row;

            // BaseRent
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Giá thuê cơ bản", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.nudBaseRent.Location = new System.Drawing.Point(x, top);
            this.nudBaseRent.Size = new System.Drawing.Size(180, 23);
            this.nudBaseRent.Maximum = 1000000000;
            this.nudBaseRent.DecimalPlaces = 2;
            this.nudBaseRent.ThousandsSeparator = true;
            top += row;

            // Status
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Trạng thái (*)", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Location = new System.Drawing.Point(x, top);
            this.cboStatus.Size = new System.Drawing.Size(180, 23);
            this.cboStatus.Items.AddRange(new object[] { "Empty", "Occupied", "Maintenance" });
            top += row;

            // Note
            this.Controls.Add(new System.Windows.Forms.Label() { Text = "Ghi chú", AutoSize = true, Location = new System.Drawing.Point(l, top + 6) });
            this.txtNote.Location = new System.Drawing.Point(x, top);
            this.txtNote.Size = new System.Drawing.Size(w, 130);
            this.txtNote.Multiline = true;
            this.txtNote.MaxLength = 200;
            top += 150;

            // Buttons
            this.btnSave.Location = new System.Drawing.Point(x, top);
            this.btnSave.Size = new System.Drawing.Size(120, 38);
            this.btnSave.Text = "Lưu";
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);

            this.btnCancel.Location = new System.Drawing.Point(x + 140, top);
            this.btnCancel.Size = new System.Drawing.Size(120, 38);
            this.btnCancel.Text = "Hủy";
            this.btnCancel.DialogResult = System.Windows.Forms.DialogResult.Cancel;

            this.AcceptButton = this.btnSave;
            this.CancelButton = this.btnCancel;

            this.Controls.AddRange(new System.Windows.Forms.Control[] {
                this.nudBuildingId, this.txtRoomCode, this.nudFloor, this.nudCapacity,
                this.nudBaseRent, this.cboStatus, this.txtNote, this.btnSave, this.btnCancel
            });

            ((System.ComponentModel.ISupportInitialize)(this.nudBuildingId)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudFloor)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudCapacity)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBaseRent)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
