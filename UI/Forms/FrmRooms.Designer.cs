namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmRooms
    {
        private System.ComponentModel.IContainer components = null;

        private System.Windows.Forms.DataGridView dgvRooms;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.NumericUpDown nudBuildingId;
        private System.Windows.Forms.Label lblBuildingId;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;

        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBuildingId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colFloor;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCapacity;
        private System.Windows.Forms.DataGridViewTextBoxColumn colBaseRent;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;
        private System.Windows.Forms.DataGridViewTextBoxColumn colNote;
        private System.Windows.Forms.DataGridViewTextBoxColumn colCreatedAt;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.dgvRooms = new System.Windows.Forms.DataGridView();
            this.colRoomId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBuildingId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoomCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colFloor = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCapacity = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colBaseRent = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colNote = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colCreatedAt = new System.Windows.Forms.DataGridViewTextBoxColumn();

            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.nudBuildingId = new System.Windows.Forms.NumericUpDown();
            this.lblBuildingId = new System.Windows.Forms.Label();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();

            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBuildingId)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(980, 540);
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Quản lý Phòng";
            this.Load += new System.EventHandler(this.FrmRooms_Load);

            this.lblBuildingId.AutoSize = true;
            this.lblBuildingId.Location = new System.Drawing.Point(15, 18);
            this.lblBuildingId.Name = "lblBuildingId";
            this.lblBuildingId.Size = new System.Drawing.Size(61, 15);
            this.lblBuildingId.TabIndex = 0;
            this.lblBuildingId.Text = "BuildingId";

            this.nudBuildingId.Location = new System.Drawing.Point(85, 14);
            this.nudBuildingId.Maximum = new decimal(new int[] { 1000000, 0, 0, 0 });
            this.nudBuildingId.Name = "nudBuildingId";
            this.nudBuildingId.Size = new System.Drawing.Size(90, 23);
            this.nudBuildingId.TabIndex = 1;

            this.txtSearch.Location = new System.Drawing.Point(190, 14);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm RoomCode...";
            this.txtSearch.Size = new System.Drawing.Size(180, 23);
            this.txtSearch.TabIndex = 2;
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.FormattingEnabled = true;
            this.cboStatus.Items.AddRange(new object[] { "All", "Empty", "Occupied", "Maintenance" });
            this.cboStatus.Location = new System.Drawing.Point(380, 14);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(150, 23);
            this.cboStatus.TabIndex = 3;

            this.btnReload.Location = new System.Drawing.Point(540, 11);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(90, 34);
            this.btnReload.TabIndex = 4;
            this.btnReload.Text = "Tải lại";
            this.btnReload.UseVisualStyleBackColor = true;
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            this.btnAdd.Location = new System.Drawing.Point(640, 11);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 34);
            this.btnAdd.TabIndex = 5;
            this.btnAdd.Text = "Thêm";
            this.btnAdd.UseVisualStyleBackColor = true;
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.Location = new System.Drawing.Point(735, 11);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 34);
            this.btnEdit.TabIndex = 6;
            this.btnEdit.Text = "Sửa";
            this.btnEdit.UseVisualStyleBackColor = true;
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Location = new System.Drawing.Point(830, 11);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 34);
            this.btnDelete.TabIndex = 7;
            this.btnDelete.Text = "Xóa";
            this.btnDelete.UseVisualStyleBackColor = true;
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.dgvRooms.AllowUserToAddRows = false;
            this.dgvRooms.AllowUserToDeleteRows = false;
            this.dgvRooms.AutoGenerateColumns = false;
            this.dgvRooms.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvRooms.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colRoomId, this.colBuildingId, this.colRoomCode, this.colFloor, this.colCapacity,
                this.colBaseRent, this.colStatus, this.colNote, this.colCreatedAt
            });
            this.dgvRooms.Location = new System.Drawing.Point(15, 60);
            this.dgvRooms.MultiSelect = false;
            this.dgvRooms.Name = "dgvRooms";
            this.dgvRooms.ReadOnly = true;
            this.dgvRooms.RowTemplate.Height = 25;
            this.dgvRooms.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvRooms.Size = new System.Drawing.Size(950, 460);
            this.dgvRooms.TabIndex = 8;
            this.dgvRooms.DoubleClick += new System.EventHandler(this.dgvRooms_DoubleClick);

            this.colRoomId.DataPropertyName = "RoomId";
            this.colRoomId.HeaderText = "RoomId";
            this.colRoomId.Name = "colRoomId";
            this.colRoomId.ReadOnly = true;
            this.colRoomId.Width = 70;

            this.colBuildingId.DataPropertyName = "BuildingId";
            this.colBuildingId.HeaderText = "BuildingId";
            this.colBuildingId.Name = "colBuildingId";
            this.colBuildingId.ReadOnly = true;
            this.colBuildingId.Width = 80;

            this.colRoomCode.DataPropertyName = "RoomCode";
            this.colRoomCode.HeaderText = "RoomCode";
            this.colRoomCode.Name = "colRoomCode";
            this.colRoomCode.ReadOnly = true;
            this.colRoomCode.Width = 110;

            this.colFloor.DataPropertyName = "Floor";
            this.colFloor.HeaderText = "Floor";
            this.colFloor.Name = "colFloor";
            this.colFloor.ReadOnly = true;
            this.colFloor.Width = 70;

            this.colCapacity.DataPropertyName = "Capacity";
            this.colCapacity.HeaderText = "Capacity";
            this.colCapacity.Name = "colCapacity";
            this.colCapacity.ReadOnly = true;
            this.colCapacity.Width = 85;

            this.colBaseRent.DataPropertyName = "BaseRent";
            this.colBaseRent.HeaderText = "BaseRent";
            this.colBaseRent.Name = "colBaseRent";
            this.colBaseRent.ReadOnly = true;
            this.colBaseRent.Width = 120;

            this.colStatus.DataPropertyName = "Status";
            this.colStatus.HeaderText = "Status";
            this.colStatus.Name = "colStatus";
            this.colStatus.ReadOnly = true;
            this.colStatus.Width = 110;

            this.colNote.DataPropertyName = "Note";
            this.colNote.HeaderText = "Note";
            this.colNote.Name = "colNote";
            this.colNote.ReadOnly = true;
            this.colNote.AutoSizeMode = System.Windows.Forms.DataGridViewAutoSizeColumnMode.Fill;

            this.colCreatedAt.DataPropertyName = "CreatedAt";
            this.colCreatedAt.HeaderText = "CreatedAt";
            this.colCreatedAt.Name = "colCreatedAt";
            this.colCreatedAt.ReadOnly = true;
            this.colCreatedAt.Width = 160;

            this.Controls.Add(this.lblBuildingId);
            this.Controls.Add(this.nudBuildingId);
            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvRooms);

            ((System.ComponentModel.ISupportInitialize)(this.dgvRooms)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.nudBuildingId)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
