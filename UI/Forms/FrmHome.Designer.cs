namespace PhanMemQuanLyNhaTro.UI.Forms
{
    partial class FrmHome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.pnlRoot = new System.Windows.Forms.Panel();
            this.tbl = new System.Windows.Forms.TableLayoutPanel();
            this.btnRooms = new System.Windows.Forms.Button();
            this.btnTenants = new System.Windows.Forms.Button();
            this.btnServices = new System.Windows.Forms.Button();
            this.btnContracts = new System.Windows.Forms.Button();
            this.btnMeterReadings = new System.Windows.Forms.Button();
            this.btnInvoices = new System.Windows.Forms.Button();
            this.btnPayments = new System.Windows.Forms.Button();
            this.btnMaintenance = new System.Windows.Forms.Button();
            this.btnExpenses = new System.Windows.Forms.Button();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblTitle = new System.Windows.Forms.Label();
            this.pnlRoot.SuspendLayout();
            this.tbl.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlRoot
            // 
            this.pnlRoot.Controls.Add(this.tbl);
            this.pnlRoot.Location = new System.Drawing.Point(24, 90);
            this.pnlRoot.Name = "pnlRoot";
            this.pnlRoot.Padding = new System.Windows.Forms.Padding(14);
            this.pnlRoot.Size = new System.Drawing.Size(840, 420);
            this.pnlRoot.TabIndex = 0;
            // 
            // tbl
            // 
            this.tbl.ColumnCount = 3;
            this.tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tbl.ColumnStyles.Add(new System.Windows.Forms.ColumnStyle(System.Windows.Forms.SizeType.Percent, 33.33333F));
            this.tbl.Controls.Add(this.btnRooms, 0, 0);
            this.tbl.Controls.Add(this.btnTenants, 1, 0);
            this.tbl.Controls.Add(this.btnServices, 2, 0);
            this.tbl.Controls.Add(this.btnContracts, 0, 1);
            this.tbl.Controls.Add(this.btnMeterReadings, 1, 1);
            this.tbl.Controls.Add(this.btnInvoices, 2, 1);
            this.tbl.Controls.Add(this.btnPayments, 0, 2);
            this.tbl.Controls.Add(this.btnMaintenance, 1, 2);
            this.tbl.Controls.Add(this.btnExpenses, 2, 2);
            this.tbl.Controls.Add(this.btnLogout, 0, 3);
            this.tbl.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tbl.Location = new System.Drawing.Point(14, 14);
            this.tbl.Name = "tbl";
            this.tbl.RowCount = 4;
            this.tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tbl.RowStyles.Add(new System.Windows.Forms.RowStyle(System.Windows.Forms.SizeType.Percent, 25F));
            this.tbl.Size = new System.Drawing.Size(812, 392);
            this.tbl.TabIndex = 0;
            // 
            // btnRooms
            // 
            this.btnRooms.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnRooms.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRooms.Location = new System.Drawing.Point(10, 10);
            this.btnRooms.Margin = new System.Windows.Forms.Padding(10);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(250, 78);
            this.btnRooms.TabIndex = 0;
            this.btnRooms.Text = "Phòng";
            this.btnRooms.UseVisualStyleBackColor = true;
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            // 
            // btnTenants
            // 
            this.btnTenants.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnTenants.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnTenants.Location = new System.Drawing.Point(280, 10);
            this.btnTenants.Margin = new System.Windows.Forms.Padding(10);
            this.btnTenants.Name = "btnTenants";
            this.btnTenants.Size = new System.Drawing.Size(250, 78);
            this.btnTenants.TabIndex = 1;
            this.btnTenants.Text = "Khách thuê";
            this.btnTenants.UseVisualStyleBackColor = true;
            this.btnTenants.Click += new System.EventHandler(this.btnTenants_Click);
            // 
            // btnServices
            // 
            this.btnServices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnServices.Location = new System.Drawing.Point(550, 10);
            this.btnServices.Margin = new System.Windows.Forms.Padding(10);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(252, 78);
            this.btnServices.TabIndex = 2;
            this.btnServices.Text = "Dịch vụ";
            this.btnServices.UseVisualStyleBackColor = true;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnContracts
            // 
            this.btnContracts.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnContracts.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnContracts.Location = new System.Drawing.Point(10, 108);
            this.btnContracts.Margin = new System.Windows.Forms.Padding(10);
            this.btnContracts.Name = "btnContracts";
            this.btnContracts.Size = new System.Drawing.Size(250, 78);
            this.btnContracts.TabIndex = 3;
            this.btnContracts.Text = "Hợp đồng";
            this.btnContracts.UseVisualStyleBackColor = true;
            this.btnContracts.Click += new System.EventHandler(this.btnContracts_Click);
            // 
            // btnMeterReadings
            // 
            this.btnMeterReadings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMeterReadings.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMeterReadings.Location = new System.Drawing.Point(280, 108);
            this.btnMeterReadings.Margin = new System.Windows.Forms.Padding(10);
            this.btnMeterReadings.Name = "btnMeterReadings";
            this.btnMeterReadings.Size = new System.Drawing.Size(250, 78);
            this.btnMeterReadings.TabIndex = 4;
            this.btnMeterReadings.Text = "Chỉ số điện/nước";
            this.btnMeterReadings.UseVisualStyleBackColor = true;
            this.btnMeterReadings.Click += new System.EventHandler(this.btnMeterReadings_Click);
            // 
            // btnInvoices
            // 
            this.btnInvoices.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnInvoices.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnInvoices.Location = new System.Drawing.Point(550, 108);
            this.btnInvoices.Margin = new System.Windows.Forms.Padding(10);
            this.btnInvoices.Name = "btnInvoices";
            this.btnInvoices.Size = new System.Drawing.Size(252, 78);
            this.btnInvoices.TabIndex = 5;
            this.btnInvoices.Text = "Hóa đơn";
            this.btnInvoices.UseVisualStyleBackColor = true;
            this.btnInvoices.Click += new System.EventHandler(this.btnInvoices_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnPayments.Location = new System.Drawing.Point(10, 206);
            this.btnPayments.Margin = new System.Windows.Forms.Padding(10);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(250, 78);
            this.btnPayments.TabIndex = 6;
            this.btnPayments.Text = "Thanh toán";
            this.btnPayments.UseVisualStyleBackColor = true;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnMaintenance
            // 
            this.btnMaintenance.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnMaintenance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnMaintenance.Location = new System.Drawing.Point(280, 206);
            this.btnMaintenance.Margin = new System.Windows.Forms.Padding(10);
            this.btnMaintenance.Name = "btnMaintenance";
            this.btnMaintenance.Size = new System.Drawing.Size(250, 78);
            this.btnMaintenance.TabIndex = 7;
            this.btnMaintenance.Text = "Bảo trì";
            this.btnMaintenance.UseVisualStyleBackColor = true;
            this.btnMaintenance.Click += new System.EventHandler(this.btnMaintenance_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnExpenses.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnExpenses.Location = new System.Drawing.Point(550, 206);
            this.btnExpenses.Margin = new System.Windows.Forms.Padding(10);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(252, 78);
            this.btnExpenses.TabIndex = 8;
            this.btnExpenses.Text = "Chi phí";
            this.btnExpenses.UseVisualStyleBackColor = true;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Dock = System.Windows.Forms.DockStyle.Fill;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(10, 304);
            this.btnLogout.Margin = new System.Windows.Forms.Padding(10);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(250, 78);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(22, 28);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(373, 32);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "PHẦN MỀM QUẢN LÝ NHÀ TRỌ";
            // 
            // FrmHome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(890, 540);
            this.Controls.Add(this.lblTitle);
            this.Controls.Add(this.pnlRoot);
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "FrmHome";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang chủ";
            this.pnlRoot.ResumeLayout(false);
            this.tbl.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlRoot;
        private System.Windows.Forms.TableLayoutPanel tbl;
        private System.Windows.Forms.Button btnRooms;
        private System.Windows.Forms.Button btnTenants;
        private System.Windows.Forms.Button btnServices;
        private System.Windows.Forms.Button btnContracts;
        private System.Windows.Forms.Button btnMeterReadings;
        private System.Windows.Forms.Button btnInvoices;
        private System.Windows.Forms.Button btnPayments;
        private System.Windows.Forms.Button btnMaintenance;
        private System.Windows.Forms.Button btnExpenses;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblTitle;
    }
}
