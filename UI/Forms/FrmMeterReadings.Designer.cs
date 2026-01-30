namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmMeterReadings
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.ComboBox cboRoom;
        private System.Windows.Forms.ComboBox cboService;
        private System.Windows.Forms.DateTimePicker dtMonth;
        private System.Windows.Forms.CheckBox chkAllMonths;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgv;

        private System.Windows.Forms.DataGridViewTextBoxColumn colId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoom;
        private System.Windows.Forms.DataGridViewTextBoxColumn colService;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMonth;
        private System.Windows.Forms.DataGridViewTextBoxColumn colOld;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNew;
        private System.Windows.Forms.DataGridViewTextBoxColumn colUsage;
        private System.Windows.Forms.DataGridViewTextBoxColumn colDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.cboRoom = new System.Windows.Forms.ComboBox();
            this.cboService = new System.Windows.Forms.ComboBox();
            this.dtMonth = new System.Windows.Forms.DateTimePicker();
            this.chkAllMonths = new System.Windows.Forms.CheckBox();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgv = new System.Windows.Forms.DataGridView();

            this.colId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoom = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colService = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMonth = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colOld = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNew = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colUsage = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).BeginInit();
            this.SuspendLayout();

            // Form
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 560);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Chỉ số điện/nước";
            this.Load += new System.EventHandler(this.FrmMeterReadings_Load);

            // cboRoom
            this.cboRoom.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboRoom.Location = new System.Drawing.Point(15, 15);
            this.cboRoom.Name = "cboRoom";
            this.cboRoom.Size = new System.Drawing.Size(260, 23);

            // cboService
            this.cboService.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboService.Location = new System.Drawing.Point(285, 15);
            this.cboService.Name = "cboService";
            this.cboService.Size = new System.Drawing.Size(220, 23);

            // dtMonth
            this.dtMonth.Location = new System.Drawing.Point(515, 15);
            this.dtMonth.Name = "dtMonth";
            this.dtMonth.Size = new System.Drawing.Size(140, 23);
            this.dtMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtMonth.CustomFormat = "MM/yyyy";

            // chkAllMonths
            this.chkAllMonths.AutoSize = true;
            this.chkAllMonths.Location = new System.Drawing.Point(665, 17);
            this.chkAllMonths.Name = "chkAllMonths";
            this.chkAllMonths.Size = new System.Drawing.Size(90, 19);
            this.chkAllMonths.Text = "Tất cả tháng";

            // btnReload
            this.btnReload.Location = new System.Drawing.Point(760, 10);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(80, 34);
            this.btnReload.Text = "Tải lại";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            // btnAdd
            this.btnAdd.Location = new System.Drawing.Point(845, 10);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(60, 34);
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            // btnEdit
            this.btnEdit.Location = new System.Drawing.Point(910, 10);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(55, 34);
            this.btnEdit.Text = "Sửa";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            // btnDelete
            this.btnDelete.Location = new System.Drawing.Point(15, 48);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(80, 30);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            // dgv
            this.dgv.AllowUserToAddRows = false;
            this.dgv.AllowUserToDeleteRows = false;
            this.dgv.AutoGenerateColumns = false;
            this.dgv.Location = new System.Drawing.Point(15, 85);
            this.dgv.MultiSelect = false;
            this.dgv.Name = "dgv";
            this.dgv.ReadOnly = true;
            this.dgv.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgv.Size = new System.Drawing.Size(950, 455);
            this.dgv.DoubleClick += new System.EventHandler(this.dgv_DoubleClick);

            this.dgv.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colId, this.colRoom, this.colService, this.colMonth,
                this.colOld, this.colNew, this.colUsage, this.colDate, this.colNote
            });

            this.colId.DataPropertyName = "MeterReadingId";
            this.colId.HeaderText = "Id";
            this.colId.Width = 60;

            this.colRoom.DataPropertyName = "RoomCode";
            this.colRoom.HeaderText = "Phòng";
            this.colRoom.Width = 90;

            this.colService.DataPropertyName = "ServiceName";
            this.colService.HeaderText = "Dịch vụ";
            this.colService.Width = 120;

            this.colMonth.DataPropertyName = "BillingMonth";
            this.colMonth.HeaderText = "Tháng";
            this.colMonth.Width = 90;

            this.colOld.DataPropertyName = "OldIndex";
            this.colOld.HeaderText = "Cũ";
            this.colOld.Width = 70;

            this.colNew.DataPropertyName = "NewIndex";
            this.colNew.HeaderText = "Mới";
            this.colNew.Width = 70;

            this.colUsage.DataPropertyName = "Usage";
            this.colUsage.HeaderText = "Tiêu thụ";
            this.colUsage.Width = 80;

            this.colDate.DataPropertyName = "ReadingDate";
            this.colDate.HeaderText = "Ngày ghi";
            this.colDate.Width = 95;

            this.colNote.DataPropertyName = "Note";
            this.colNote.HeaderText = "Ghi chú";
            this.colNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            // add controls
            this.Controls.Add(this.cboRoom);
            this.Controls.Add(this.cboService);
            this.Controls.Add(this.dtMonth);
            this.Controls.Add(this.chkAllMonths);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgv);

            ((System.ComponentModel.ISupportInitialize)(this.dgv)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
