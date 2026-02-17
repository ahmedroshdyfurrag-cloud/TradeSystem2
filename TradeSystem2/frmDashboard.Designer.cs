namespace TradeSystem2
{
    partial class frmDashboard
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
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.panelTop = new System.Windows.Forms.Panel();
            this.btnDashRefresh = new System.Windows.Forms.Button();
            this.dtDashTo = new System.Windows.Forms.DateTimePicker();
            this.dtDashFrom = new System.Windows.Forms.DateTimePicker();
            this.panelStats = new System.Windows.Forms.FlowLayoutPanel();
            this.cardSales = new System.Windows.Forms.Panel();
            this.lblSales = new System.Windows.Forms.Label();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.cardPaid = new System.Windows.Forms.Panel();
            this.lblPaid = new System.Windows.Forms.Label();
            this.lblPaidTitle = new System.Windows.Forms.Label();
            this.cardRemaining = new System.Windows.Forms.Panel();
            this.lblRemaining = new System.Windows.Forms.Label();
            this.lblRemainingTitle = new System.Windows.Forms.Label();
            this.cardInvoices = new System.Windows.Forms.Panel();
            this.lblInvoiceCount = new System.Windows.Forms.Label();
            this.lblInvoiceTitle = new System.Windows.Forms.Label();
            this.splitContainer1 = new System.Windows.Forms.SplitContainer();
            this.chartSalesDailyDaily = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.dgvItemsTopTop = new System.Windows.Forms.DataGridView();
            this.dgvCustomersTopTop = new System.Windows.Forms.DataGridView();
            this.panelTop.SuspendLayout();
            this.panelStats.SuspendLayout();
            this.cardSales.SuspendLayout();
            this.cardPaid.SuspendLayout();
            this.cardRemaining.SuspendLayout();
            this.cardInvoices.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).BeginInit();
            this.splitContainer1.Panel1.SuspendLayout();
            this.splitContainer1.Panel2.SuspendLayout();
            this.splitContainer1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesDailyDaily)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsTopTop)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersTopTop)).BeginInit();
            this.SuspendLayout();
            // 
            // panelTop
            // 
            this.panelTop.BackColor = System.Drawing.Color.Teal;
            this.panelTop.Controls.Add(this.btnDashRefresh);
            this.panelTop.Controls.Add(this.dtDashTo);
            this.panelTop.Controls.Add(this.dtDashFrom);
            this.panelTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelTop.Location = new System.Drawing.Point(0, 0);
            this.panelTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelTop.Name = "panelTop";
            this.panelTop.Size = new System.Drawing.Size(1350, 71);
            this.panelTop.TabIndex = 0;
            // 
            // btnDashRefresh
            // 
            this.btnDashRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnDashRefresh.FlatAppearance.BorderSize = 0;
            this.btnDashRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDashRefresh.ForeColor = System.Drawing.Color.White;
            this.btnDashRefresh.Location = new System.Drawing.Point(349, 18);
            this.btnDashRefresh.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.btnDashRefresh.Name = "btnDashRefresh";
            this.btnDashRefresh.Size = new System.Drawing.Size(135, 38);
            this.btnDashRefresh.TabIndex = 2;
            this.btnDashRefresh.Text = "تحديث";
            this.btnDashRefresh.UseVisualStyleBackColor = false;
            this.btnDashRefresh.Click += new System.EventHandler(this.btnDashRefresh_Click);
            // 
            // dtDashTo
            // 
            this.dtDashTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDashTo.Location = new System.Drawing.Point(180, 21);
            this.dtDashTo.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtDashTo.Name = "dtDashTo";
            this.dtDashTo.Size = new System.Drawing.Size(134, 27);
            this.dtDashTo.TabIndex = 1;
            // 
            // dtDashFrom
            // 
            this.dtDashFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtDashFrom.Location = new System.Drawing.Point(22, 21);
            this.dtDashFrom.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dtDashFrom.Name = "dtDashFrom";
            this.dtDashFrom.Size = new System.Drawing.Size(134, 27);
            this.dtDashFrom.TabIndex = 0;
            // 
            // panelStats
            // 
            this.panelStats.BackColor = System.Drawing.Color.LightSlateGray;
            this.panelStats.Controls.Add(this.cardSales);
            this.panelStats.Controls.Add(this.cardPaid);
            this.panelStats.Controls.Add(this.cardRemaining);
            this.panelStats.Controls.Add(this.cardInvoices);
            this.panelStats.Dock = System.Windows.Forms.DockStyle.Top;
            this.panelStats.Location = new System.Drawing.Point(0, 71);
            this.panelStats.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.panelStats.Name = "panelStats";
            this.panelStats.Padding = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.panelStats.Size = new System.Drawing.Size(1350, 131);
            this.panelStats.TabIndex = 1;
            // 
            // cardSales
            // 
            this.cardSales.BackColor = System.Drawing.Color.White;
            this.cardSales.Controls.Add(this.lblSales);
            this.cardSales.Controls.Add(this.lblSalesTitle);
            this.cardSales.Location = new System.Drawing.Point(22, 24);
            this.cardSales.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.cardSales.Name = "cardSales";
            this.cardSales.Size = new System.Drawing.Size(281, 95);
            this.cardSales.TabIndex = 0;
            // 
            // lblSales
            // 
            this.lblSales.AutoSize = true;
            this.lblSales.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblSales.Location = new System.Drawing.Point(11, 42);
            this.lblSales.Name = "lblSales";
            this.lblSales.Size = new System.Drawing.Size(87, 39);
            this.lblSales.TabIndex = 0;
            this.lblSales.Text = "0.00";
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.AutoSize = true;
            this.lblSalesTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblSalesTitle.Location = new System.Drawing.Point(11, 10);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(167, 24);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "إجمالي المبيعات";
            // 
            // cardPaid
            // 
            this.cardPaid.BackColor = System.Drawing.Color.White;
            this.cardPaid.Controls.Add(this.lblPaid);
            this.cardPaid.Controls.Add(this.lblPaidTitle);
            this.cardPaid.Location = new System.Drawing.Point(325, 24);
            this.cardPaid.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.cardPaid.Name = "cardPaid";
            this.cardPaid.Size = new System.Drawing.Size(281, 95);
            this.cardPaid.TabIndex = 1;
            // 
            // lblPaid
            // 
            this.lblPaid.AutoSize = true;
            this.lblPaid.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblPaid.Location = new System.Drawing.Point(11, 42);
            this.lblPaid.Name = "lblPaid";
            this.lblPaid.Size = new System.Drawing.Size(87, 39);
            this.lblPaid.TabIndex = 0;
            this.lblPaid.Text = "0.00";
            // 
            // lblPaidTitle
            // 
            this.lblPaidTitle.AutoSize = true;
            this.lblPaidTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaidTitle.Location = new System.Drawing.Point(11, 10);
            this.lblPaidTitle.Name = "lblPaidTitle";
            this.lblPaidTitle.Size = new System.Drawing.Size(84, 24);
            this.lblPaidTitle.TabIndex = 1;
            this.lblPaidTitle.Text = "المدفوع";
            // 
            // cardRemaining
            // 
            this.cardRemaining.BackColor = System.Drawing.Color.White;
            this.cardRemaining.Controls.Add(this.lblRemaining);
            this.cardRemaining.Controls.Add(this.lblRemainingTitle);
            this.cardRemaining.Location = new System.Drawing.Point(628, 24);
            this.cardRemaining.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.cardRemaining.Name = "cardRemaining";
            this.cardRemaining.Size = new System.Drawing.Size(281, 95);
            this.cardRemaining.TabIndex = 2;
            // 
            // lblRemaining
            // 
            this.lblRemaining.AutoSize = true;
            this.lblRemaining.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblRemaining.Location = new System.Drawing.Point(11, 42);
            this.lblRemaining.Name = "lblRemaining";
            this.lblRemaining.Size = new System.Drawing.Size(87, 39);
            this.lblRemaining.TabIndex = 0;
            this.lblRemaining.Text = "0.00";
            // 
            // lblRemainingTitle
            // 
            this.lblRemainingTitle.AutoSize = true;
            this.lblRemainingTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblRemainingTitle.Location = new System.Drawing.Point(11, 10);
            this.lblRemainingTitle.Name = "lblRemainingTitle";
            this.lblRemainingTitle.Size = new System.Drawing.Size(72, 24);
            this.lblRemainingTitle.TabIndex = 1;
            this.lblRemainingTitle.Text = "الباقي";
            // 
            // cardInvoices
            // 
            this.cardInvoices.BackColor = System.Drawing.Color.White;
            this.cardInvoices.Controls.Add(this.lblInvoiceCount);
            this.cardInvoices.Controls.Add(this.lblInvoiceTitle);
            this.cardInvoices.Location = new System.Drawing.Point(931, 24);
            this.cardInvoices.Margin = new System.Windows.Forms.Padding(11, 12, 11, 12);
            this.cardInvoices.Name = "cardInvoices";
            this.cardInvoices.Size = new System.Drawing.Size(281, 95);
            this.cardInvoices.TabIndex = 3;
            // 
            // lblInvoiceCount
            // 
            this.lblInvoiceCount.AutoSize = true;
            this.lblInvoiceCount.Font = new System.Drawing.Font("Tahoma", 16F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceCount.Location = new System.Drawing.Point(11, 42);
            this.lblInvoiceCount.Name = "lblInvoiceCount";
            this.lblInvoiceCount.Size = new System.Drawing.Size(37, 39);
            this.lblInvoiceCount.TabIndex = 0;
            this.lblInvoiceCount.Text = "0";
            // 
            // lblInvoiceTitle
            // 
            this.lblInvoiceTitle.AutoSize = true;
            this.lblInvoiceTitle.Font = new System.Drawing.Font("Tahoma", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoiceTitle.Location = new System.Drawing.Point(11, 10);
            this.lblInvoiceTitle.Name = "lblInvoiceTitle";
            this.lblInvoiceTitle.Size = new System.Drawing.Size(119, 24);
            this.lblInvoiceTitle.TabIndex = 1;
            this.lblInvoiceTitle.Text = "عدد الفواتير";
            // 
            // splitContainer1
            // 
            this.splitContainer1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer1.Location = new System.Drawing.Point(0, 202);
            this.splitContainer1.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.splitContainer1.Name = "splitContainer1";
            // 
            // splitContainer1.Panel1
            // 
            this.splitContainer1.Panel1.Controls.Add(this.chartSalesDailyDaily);
            // 
            // splitContainer1.Panel2
            // 
            this.splitContainer1.Panel2.Controls.Add(this.dgvItemsTopTop);
            this.splitContainer1.Panel2.Controls.Add(this.dgvCustomersTopTop);
            this.splitContainer1.Size = new System.Drawing.Size(1350, 570);
            this.splitContainer1.SplitterDistance = 1089;
            this.splitContainer1.TabIndex = 2;
            // 
            // chartSalesDailyDaily
            // 
            chartArea1.Name = "ChartArea1";
            this.chartSalesDailyDaily.ChartAreas.Add(chartArea1);
            this.chartSalesDailyDaily.Dock = System.Windows.Forms.DockStyle.Fill;
            this.chartSalesDailyDaily.Location = new System.Drawing.Point(0, 0);
            this.chartSalesDailyDaily.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.chartSalesDailyDaily.Name = "chartSalesDailyDaily";
            this.chartSalesDailyDaily.Size = new System.Drawing.Size(1089, 570);
            this.chartSalesDailyDaily.TabIndex = 0;
            // 
            // dgvItemsTopTop
            // 
            this.dgvItemsTopTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItemsTopTop.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItemsTopTop.ColumnHeadersHeight = 34;
            this.dgvItemsTopTop.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvItemsTopTop.EnableHeadersVisualStyles = false;
            this.dgvItemsTopTop.Location = new System.Drawing.Point(0, 273);
            this.dgvItemsTopTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvItemsTopTop.Name = "dgvItemsTopTop";
            this.dgvItemsTopTop.ReadOnly = true;
            this.dgvItemsTopTop.RowHeadersWidth = 62;
            this.dgvItemsTopTop.Size = new System.Drawing.Size(257, 297);
            this.dgvItemsTopTop.TabIndex = 0;
            // 
            // dgvCustomersTopTop
            // 
            this.dgvCustomersTopTop.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Tahoma", 8F);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvCustomersTopTop.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvCustomersTopTop.ColumnHeadersHeight = 34;
            this.dgvCustomersTopTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.dgvCustomersTopTop.EnableHeadersVisualStyles = false;
            this.dgvCustomersTopTop.Location = new System.Drawing.Point(0, 0);
            this.dgvCustomersTopTop.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.dgvCustomersTopTop.Name = "dgvCustomersTopTop";
            this.dgvCustomersTopTop.ReadOnly = true;
            this.dgvCustomersTopTop.RowHeadersWidth = 62;
            this.dgvCustomersTopTop.Size = new System.Drawing.Size(257, 273);
            this.dgvCustomersTopTop.TabIndex = 1;
            // 
            // frmDashboard
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 19F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1350, 772);
            this.Controls.Add(this.splitContainer1);
            this.Controls.Add(this.panelStats);
            this.Controls.Add(this.panelTop);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.Margin = new System.Windows.Forms.Padding(3, 4, 3, 4);
            this.Name = "frmDashboard";
            this.Text = "Dashboard";
            this.panelTop.ResumeLayout(false);
            this.panelStats.ResumeLayout(false);
            this.cardSales.ResumeLayout(false);
            this.cardSales.PerformLayout();
            this.cardPaid.ResumeLayout(false);
            this.cardPaid.PerformLayout();
            this.cardRemaining.ResumeLayout(false);
            this.cardRemaining.PerformLayout();
            this.cardInvoices.ResumeLayout(false);
            this.cardInvoices.PerformLayout();
            this.splitContainer1.Panel1.ResumeLayout(false);
            this.splitContainer1.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer1)).EndInit();
            this.splitContainer1.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.chartSalesDailyDaily)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItemsTopTop)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvCustomersTopTop)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel panelTop;
        private System.Windows.Forms.Button btnDashRefresh;
        private System.Windows.Forms.DateTimePicker dtDashFrom;
        private System.Windows.Forms.DateTimePicker dtDashTo;

        private System.Windows.Forms.FlowLayoutPanel panelStats;

        private System.Windows.Forms.Panel cardSales;
        private System.Windows.Forms.Label lblSales;
        private System.Windows.Forms.Label lblSalesTitle;

        private System.Windows.Forms.Panel cardPaid;
        private System.Windows.Forms.Label lblPaid;
        private System.Windows.Forms.Label lblPaidTitle;

        private System.Windows.Forms.Panel cardRemaining;
        private System.Windows.Forms.Label lblRemaining;
        private System.Windows.Forms.Label lblRemainingTitle;

        private System.Windows.Forms.Panel cardInvoices;
        private System.Windows.Forms.Label lblInvoiceCount;
        private System.Windows.Forms.Label lblInvoiceTitle;

        private System.Windows.Forms.SplitContainer splitContainer1;
        private System.Windows.Forms.DataVisualization.Charting.Chart chartSalesDailyDaily;
        private System.Windows.Forms.DataGridView dgvCustomersTopTop;
        private System.Windows.Forms.DataGridView dgvItemsTopTop;
    }
}