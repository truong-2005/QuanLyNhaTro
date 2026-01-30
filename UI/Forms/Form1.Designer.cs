namespace PhanMemQuanLyNhaTro.UI.Forms
{
    public partial class Form1
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.flow = new System.Windows.Forms.FlowLayoutPanel();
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
            this.flow.SuspendLayout();
            this.SuspendLayout();
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(18, 16);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(333, 30);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "PHẦN MỀM QUẢN LÝ NHÀ TRỌ";
            // 
            // flow
            // 
            this.flow.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.flow.Controls.Add(this.btnRooms);
            this.flow.Controls.Add(this.btnTenants);
            this.flow.Controls.Add(this.btnServices);
            this.flow.Controls.Add(this.btnContracts);
            this.flow.Controls.Add(this.btnMeterReadings);
            this.flow.Controls.Add(this.btnInvoices);
            this.flow.Controls.Add(this.btnPayments);
            this.flow.Controls.Add(this.btnMaintenance);
            this.flow.Controls.Add(this.btnExpenses);
            this.flow.Controls.Add(this.btnLogout);
            this.flow.Location = new System.Drawing.Point(23, 62);
            this.flow.Name = "flow";
            this.flow.Padding = new System.Windows.Forms.Padding(6);
            this.flow.Size = new System.Drawing.Size(754, 376);
            this.flow.TabIndex = 1;
            // 
            // btnRooms
            // 
            this.btnRooms.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnRooms.Location = new System.Drawing.Point(9, 9);
            this.btnRooms.Name = "btnRooms";
            this.btnRooms.Size = new System.Drawing.Size(230, 58);
            this.btnRooms.TabIndex = 0;
            this.btnRooms.Text = "Phòng";
            this.btnRooms.UseVisualStyleBackColor = true;
            this.btnRooms.Click += new System.EventHandler(this.btnRooms_Click);
            // 
            // btnTenants
            // 
            this.btnTenants.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnTenants.Location = new System.Drawing.Point(245, 9);
            this.btnTenants.Name = "btnTenants";
            this.btnTenants.Size = new System.Drawing.Size(230, 58);
            this.btnTenants.TabIndex = 1;
            this.btnTenants.Text = "Khách thuê";
            this.btnTenants.UseVisualStyleBackColor = true;
            this.btnTenants.Click += new System.EventHandler(this.btnTenants_Click);
            // 
            // btnServices
            // 
            this.btnServices.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnServices.Location = new System.Drawing.Point(481, 9);
            this.btnServices.Name = "btnServices";
            this.btnServices.Size = new System.Drawing.Size(230, 58);
            this.btnServices.TabIndex = 2;
            this.btnServices.Text = "Dịch vụ";
            this.btnServices.UseVisualStyleBackColor = true;
            this.btnServices.Click += new System.EventHandler(this.btnServices_Click);
            // 
            // btnContracts
            // 
            this.btnContracts.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnContracts.Location = new System.Drawing.Point(9, 73);
            this.btnContracts.Name = "btnContracts";
            this.btnContracts.Size = new System.Drawing.Size(230, 58);
            this.btnContracts.TabIndex = 3;
            this.btnContracts.Text = "Hợp đồng";
            this.btnContracts.UseVisualStyleBackColor = true;
            this.btnContracts.Click += new System.EventHandler(this.btnContracts_Click);
            // 
            // btnMeterReadings
            // 
            this.btnMeterReadings.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMeterReadings.Location = new System.Drawing.Point(245, 73);
            this.btnMeterReadings.Name = "btnMeterReadings";
            this.btnMeterReadings.Size = new System.Drawing.Size(230, 58);
            this.btnMeterReadings.TabIndex = 4;
            this.btnMeterReadings.Text = "Chỉ số điện/nước";
            this.btnMeterReadings.UseVisualStyleBackColor = true;
            this.btnMeterReadings.Click += new System.EventHandler(this.btnMeterReadings_Click);
            // 
            // btnInvoices
            // 
            this.btnInvoices.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnInvoices.Location = new System.Drawing.Point(481, 73);
            this.btnInvoices.Name = "btnInvoices";
            this.btnInvoices.Size = new System.Drawing.Size(230, 58);
            this.btnInvoices.TabIndex = 5;
            this.btnInvoices.Text = "Hóa đơn";
            this.btnInvoices.UseVisualStyleBackColor = true;
            this.btnInvoices.Click += new System.EventHandler(this.btnInvoices_Click);
            // 
            // btnPayments
            // 
            this.btnPayments.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPayments.Location = new System.Drawing.Point(9, 137);
            this.btnPayments.Name = "btnPayments";
            this.btnPayments.Size = new System.Drawing.Size(230, 58);
            this.btnPayments.TabIndex = 6;
            this.btnPayments.Text = "Thanh toán";
            this.btnPayments.UseVisualStyleBackColor = true;
            this.btnPayments.Click += new System.EventHandler(this.btnPayments_Click);
            // 
            // btnMaintenance
            // 
            this.btnMaintenance.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnMaintenance.Location = new System.Drawing.Point(245, 137);
            this.btnMaintenance.Name = "btnMaintenance";
            this.btnMaintenance.Size = new System.Drawing.Size(230, 58);
            this.btnMaintenance.TabIndex = 7;
            this.btnMaintenance.Text = "Bảo trì";
            this.btnMaintenance.UseVisualStyleBackColor = true;
            this.btnMaintenance.Click += new System.EventHandler(this.btnMaintenance_Click);
            // 
            // btnExpenses
            // 
            this.btnExpenses.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnExpenses.Location = new System.Drawing.Point(481, 137);
            this.btnExpenses.Name = "btnExpenses";
            this.btnExpenses.Size = new System.Drawing.Size(230, 58);
            this.btnExpenses.TabIndex = 8;
            this.btnExpenses.Text = "Chi phí";
            this.btnExpenses.UseVisualStyleBackColor = true;
            this.btnExpenses.Click += new System.EventHandler(this.btnExpenses_Click);
            // 
            // btnLogout
            // 
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnLogout.Location = new System.Drawing.Point(9, 201);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(230, 58);
            this.btnLogout.TabIndex = 9;
            this.btnLogout.Text = "Đăng xuất";
            this.btnLogout.UseVisualStyleBackColor = true;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // Form1
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(7F, 15F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(800, 460);
            this.Controls.Add(this.flow);
            this.Controls.Add(this.lblTitle);
            this.Name = "Form1";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "Trang chủ";
            this.flow.ResumeLayout(false);
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.FlowLayoutPanel flow;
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
    }
}
