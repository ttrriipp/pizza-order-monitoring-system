namespace PizzaOrderMonitoringSystem
{
    partial class SalesForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.lblTo = new System.Windows.Forms.Label();
            this.dtpFrom = new System.Windows.Forms.DateTimePicker();
            this.dtpTo = new System.Windows.Forms.DateTimePicker();
            this.btnFilter = new System.Windows.Forms.Button();
            this.dgvSales = new System.Windows.Forms.DataGridView();
            this.panelRevenue = new System.Windows.Forms.Panel();
            this.lblRevenueCaption = new System.Windows.Forms.Label();
            this.lblRevenueValue = new System.Windows.Forms.Label();
            this.panelBestSeller = new System.Windows.Forms.Panel();
            this.lblBestSellerCaption = new System.Windows.Forms.Label();
            this.lblBestSellerValue = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).BeginInit();
            this.panelRevenue.SuspendLayout();
            this.panelBestSeller.SuspendLayout();
            this.SuspendLayout();
            //
            // lblTitle
            //
            this.lblTitle.AutoSize = true;
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 16.2F, System.Drawing.FontStyle.Bold);
            this.lblTitle.Location = new System.Drawing.Point(24, 20);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(216, 38);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "Sales Monitoring";
            //
            // lblFrom
            //
            this.lblFrom.AutoSize = true;
            this.lblFrom.Location = new System.Drawing.Point(27, 77);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(43, 20);
            this.lblFrom.TabIndex = 1;
            this.lblFrom.Text = "From";
            //
            // lblTo
            //
            this.lblTo.AutoSize = true;
            this.lblTo.Location = new System.Drawing.Point(257, 77);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(25, 20);
            this.lblTo.TabIndex = 2;
            this.lblTo.Text = "To";
            //
            // dtpFrom
            //
            this.dtpFrom.Location = new System.Drawing.Point(31, 101);
            this.dtpFrom.Name = "dtpFrom";
            this.dtpFrom.Size = new System.Drawing.Size(200, 27);
            this.dtpFrom.TabIndex = 0;
            //
            // dtpTo
            //
            this.dtpTo.Location = new System.Drawing.Point(261, 101);
            this.dtpTo.Name = "dtpTo";
            this.dtpTo.Size = new System.Drawing.Size(200, 27);
            this.dtpTo.TabIndex = 1;
            //
            // btnFilter
            //
            this.btnFilter.BackColor = System.Drawing.Color.Firebrick;
            this.btnFilter.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnFilter.ForeColor = System.Drawing.Color.White;
            this.btnFilter.Location = new System.Drawing.Point(484, 95);
            this.btnFilter.Name = "btnFilter";
            this.btnFilter.Size = new System.Drawing.Size(112, 38);
            this.btnFilter.TabIndex = 2;
            this.btnFilter.Text = "Apply";
            this.btnFilter.UseVisualStyleBackColor = false;
            this.btnFilter.Click += new System.EventHandler(this.btnFilter_Click);
            //
            // dgvSales
            //
            this.dgvSales.AllowUserToAddRows = false;
            this.dgvSales.AllowUserToDeleteRows = false;
            this.dgvSales.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvSales.BackgroundColor = System.Drawing.Color.White;
            this.dgvSales.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvSales.Location = new System.Drawing.Point(31, 220);
            this.dgvSales.Name = "dgvSales";
            this.dgvSales.ReadOnly = true;
            this.dgvSales.RowHeadersVisible = false;
            this.dgvSales.RowHeadersWidth = 51;
            this.dgvSales.RowTemplate.Height = 24;
            this.dgvSales.Size = new System.Drawing.Size(789, 285);
            this.dgvSales.TabIndex = 6;
            //
            // panelRevenue
            //
            this.panelRevenue.BackColor = System.Drawing.Color.White;
            this.panelRevenue.Controls.Add(this.lblRevenueCaption);
            this.panelRevenue.Controls.Add(this.lblRevenueValue);
            this.panelRevenue.Location = new System.Drawing.Point(31, 151);
            this.panelRevenue.Name = "panelRevenue";
            this.panelRevenue.Size = new System.Drawing.Size(252, 53);
            this.panelRevenue.TabIndex = 7;
            //
            // lblRevenueCaption
            //
            this.lblRevenueCaption.AutoSize = true;
            this.lblRevenueCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblRevenueCaption.Location = new System.Drawing.Point(12, 6);
            this.lblRevenueCaption.Name = "lblRevenueCaption";
            this.lblRevenueCaption.Size = new System.Drawing.Size(93, 20);
            this.lblRevenueCaption.TabIndex = 0;
            this.lblRevenueCaption.Text = "Total revenue";
            //
            // lblRevenueValue
            //
            this.lblRevenueValue.AutoSize = true;
            this.lblRevenueValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblRevenueValue.Location = new System.Drawing.Point(11, 23);
            this.lblRevenueValue.Name = "lblRevenueValue";
            this.lblRevenueValue.Size = new System.Drawing.Size(63, 28);
            this.lblRevenueValue.TabIndex = 1;
            this.lblRevenueValue.Text = "$0.00";
            //
            // panelBestSeller
            //
            this.panelBestSeller.BackColor = System.Drawing.Color.White;
            this.panelBestSeller.Controls.Add(this.lblBestSellerCaption);
            this.panelBestSeller.Controls.Add(this.lblBestSellerValue);
            this.panelBestSeller.Location = new System.Drawing.Point(305, 151);
            this.panelBestSeller.Name = "panelBestSeller";
            this.panelBestSeller.Size = new System.Drawing.Size(515, 53);
            this.panelBestSeller.TabIndex = 8;
            //
            // lblBestSellerCaption
            //
            this.lblBestSellerCaption.AutoSize = true;
            this.lblBestSellerCaption.ForeColor = System.Drawing.Color.DimGray;
            this.lblBestSellerCaption.Location = new System.Drawing.Point(13, 6);
            this.lblBestSellerCaption.Name = "lblBestSellerCaption";
            this.lblBestSellerCaption.Size = new System.Drawing.Size(73, 20);
            this.lblBestSellerCaption.TabIndex = 0;
            this.lblBestSellerCaption.Text = "Best seller";
            //
            // lblBestSellerValue
            //
            this.lblBestSellerValue.AutoSize = true;
            this.lblBestSellerValue.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblBestSellerValue.Location = new System.Drawing.Point(12, 23);
            this.lblBestSellerValue.Name = "lblBestSellerValue";
            this.lblBestSellerValue.Size = new System.Drawing.Size(80, 28);
            this.lblBestSellerValue.TabIndex = 1;
            this.lblBestSellerValue.Text = "No data";
            //
            // SalesForm
            //
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.SeaShell;
            this.ClientSize = new System.Drawing.Size(853, 531);
            this.Controls.Add(this.panelBestSeller);
            this.Controls.Add(this.panelRevenue);
            this.Controls.Add(this.dgvSales);
            this.Controls.Add(this.btnFilter);
            this.Controls.Add(this.dtpTo);
            this.Controls.Add(this.dtpFrom);
            this.Controls.Add(this.lblTo);
            this.Controls.Add(this.lblFrom);
            this.Controls.Add(this.lblTitle);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "SalesForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Sales";
            this.Load += new System.EventHandler(this.SalesForm_Load);
            ((System.ComponentModel.ISupportInitialize)(this.dgvSales)).EndInit();
            this.panelRevenue.ResumeLayout(false);
            this.panelRevenue.PerformLayout();
            this.panelBestSeller.ResumeLayout(false);
            this.panelBestSeller.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;
        private System.Windows.Forms.DateTimePicker dtpFrom;
        private System.Windows.Forms.DateTimePicker dtpTo;
        private System.Windows.Forms.Button btnFilter;
        private System.Windows.Forms.DataGridView dgvSales;
        private System.Windows.Forms.Panel panelRevenue;
        private System.Windows.Forms.Label lblRevenueCaption;
        private System.Windows.Forms.Label lblRevenueValue;
        private System.Windows.Forms.Panel panelBestSeller;
        private System.Windows.Forms.Label lblBestSellerCaption;
        private System.Windows.Forms.Label lblBestSellerValue;
    }
}
