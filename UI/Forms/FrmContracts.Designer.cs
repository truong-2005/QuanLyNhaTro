namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmContracts
    {
        private System.ComponentModel.IContainer components = null;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.ComboBox cboStatus;
        private System.Windows.Forms.Button btnReload;
        private System.Windows.Forms.Button btnAdd;
        private System.Windows.Forms.Button btnEdit;
        private System.Windows.Forms.Button btnDelete;
        private System.Windows.Forms.DataGridView dgvContracts;

        private System.Windows.Forms.DataGridViewTextBoxColumn colContractId;
        private System.Windows.Forms.DataGridViewTextBoxColumn colContractCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRoomCode;
        private System.Windows.Forms.DataGridViewTextBoxColumn colMainTenantName;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStartDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colEndDate;
        private System.Windows.Forms.DataGridViewTextBoxColumn colRentPrice;
        private System.Windows.Forms.DataGridViewTextBoxColumn colStatus;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.cboStatus = new System.Windows.Forms.ComboBox();
            this.btnReload = new System.Windows.Forms.Button();
            this.btnAdd = new System.Windows.Forms.Button();
            this.btnEdit = new System.Windows.Forms.Button();
            this.btnDelete = new System.Windows.Forms.Button();
            this.dgvContracts = new System.Windows.Forms.DataGridView();

            this.colContractId = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colContractCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRoomCode = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colMainTenantName = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStartDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colEndDate = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colRentPrice = new System.Windows.Forms.DataGridViewTextBoxColumn();
            this.colStatus = new System.Windows.Forms.DataGridViewTextBoxColumn();

            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).BeginInit();
            this.SuspendLayout();

            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.ClientSize = new System.Drawing.Size(820, 560);
            this.MinimumSize = new System.Drawing.Size(820, 560);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.Sizable;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Hợp đồng";
            this.Load += new System.EventHandler(this.FrmContracts_Load);

            this.txtSearch.Location = new System.Drawing.Point(15, 15);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.PlaceholderText = "Tìm: mã HĐ / phòng / tên người đại diện...";
            this.txtSearch.Size = new System.Drawing.Size(320, 23);
            this.txtSearch.KeyDown += new System.Windows.Forms.KeyEventHandler(this.txtSearch_KeyDown);

            this.cboStatus.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cboStatus.Items.AddRange(new object[] { "All", "Active", "Ended", "Cancelled" });
            this.cboStatus.Location = new System.Drawing.Point(345, 15);
            this.cboStatus.Name = "cboStatus";
            this.cboStatus.Size = new System.Drawing.Size(140, 23);

            this.btnReload.Location = new System.Drawing.Point(495, 12);
            this.btnReload.Name = "btnReload";
            this.btnReload.Size = new System.Drawing.Size(90, 34);
            this.btnReload.Text = "Tải lại";
            this.btnReload.Click += new System.EventHandler(this.btnReload_Click);

            this.btnAdd.Location = new System.Drawing.Point(590, 12);
            this.btnAdd.Name = "btnAdd";
            this.btnAdd.Size = new System.Drawing.Size(90, 34);
            this.btnAdd.Text = "Thêm";
            this.btnAdd.Click += new System.EventHandler(this.btnAdd_Click);

            this.btnEdit.Location = new System.Drawing.Point(685, 12);
            this.btnEdit.Name = "btnEdit";
            this.btnEdit.Size = new System.Drawing.Size(90, 34);
            this.btnEdit.Text = "Sửa";
            this.btnEdit.Click += new System.EventHandler(this.btnEdit_Click);

            this.btnDelete.Location = new System.Drawing.Point(780, 12);
            this.btnDelete.Name = "btnDelete";
            this.btnDelete.Size = new System.Drawing.Size(90, 34);
            this.btnDelete.Text = "Xóa";
            this.btnDelete.Click += new System.EventHandler(this.btnDelete_Click);

            this.dgvContracts.AllowUserToAddRows = false;
            this.dgvContracts.AllowUserToDeleteRows = false;
            this.dgvContracts.AutoGenerateColumns = false;
            this.dgvContracts.Location = new System.Drawing.Point(15, 60);
            this.dgvContracts.MultiSelect = false;
            this.dgvContracts.Name = "dgvContracts";
            this.dgvContracts.ReadOnly = true;
            this.dgvContracts.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvContracts.Size = new System.Drawing.Size(950, 480);
            this.dgvContracts.DoubleClick += new System.EventHandler(this.dgvContracts_DoubleClick);

            this.dgvContracts.Columns.AddRange(new System.Windows.Forms.DataGridViewColumn[] {
                this.colContractId, this.colContractCode, this.colRoomCode, this.colMainTenantName,
                this.colStartDate, this.colEndDate, this.colRentPrice, this.colStatus
            });

            this.colContractId.DataPropertyName = "ContractId";
            this.colContractId.HeaderText = "Id";
            this.colContractId.Width = 60;

            this.colContractCode.DataPropertyName = "ContractCode";
            this.colContractCode.HeaderText = "Mã HĐ";
            this.colContractCode.Width = 130;

            this.colRoomCode.DataPropertyName = "RoomCode";
            this.colRoomCode.HeaderText = "Phòng";
            this.colRoomCode.Width = 90;

            this.colMainTenantName.DataPropertyName = "MainTenantName";
            this.colMainTenantName.HeaderText = "Người đại diện";
            this.colMainTenantName.Width = 200;

            this.colStartDate.DataPropertyName = "StartDate";
            this.colStartDate.HeaderText = "Bắt đầu";
            this.colStartDate.Width = 95;

            this.colEndDate.DataPropertyName = "EndDate";
            this.colEndDate.HeaderText = "Kết thúc";
            this.colEndDate.Width = 95;

            this.colRentPrice.DataPropertyName = "RentPrice";
            this.colRentPrice.HeaderText = "Giá thuê";
            this.colRentPrice.Width = 110;

            this.colStatus.DataPropertyName = "Status";
            this.colStatus.HeaderText = "Trạng thái";
            this.colStatus.Width = 90;

            this.Controls.Add(this.txtSearch);
            this.Controls.Add(this.cboStatus);
            this.Controls.Add(this.btnReload);
            this.Controls.Add(this.btnAdd);
            this.Controls.Add(this.btnEdit);
            this.Controls.Add(this.btnDelete);
            this.Controls.Add(this.dgvContracts);

            ((System.ComponentModel.ISupportInitialize)(this.dgvContracts)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }
    }
}
