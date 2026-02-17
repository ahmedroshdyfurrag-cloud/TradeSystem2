namespace TradeSystem2
{
    partial class frmReports
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataVisualization.Charting.ChartArea chartArea1 = new System.Windows.Forms.DataVisualization.Charting.ChartArea();
            System.Windows.Forms.DataVisualization.Charting.Legend legend1 = new System.Windows.Forms.DataVisualization.Charting.Legend();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.btnPrint = new System.Windows.Forms.Button();
            this.btnExportExcel = new System.Windows.Forms.Button();
            this.btnExportCsv = new System.Windows.Forms.Button();
            this.btnRefreshNow = new System.Windows.Forms.Button();
            this.btnRun = new System.Windows.Forms.Button();
            this.cmbReport = new System.Windows.Forms.ComboBox();
            this.lblReportTitle = new System.Windows.Forms.Label();
            this.pnlFilters = new System.Windows.Forms.Panel();
            this.pnlFilterContractor = new System.Windows.Forms.Panel();

            // ✅ NEW
            this.cmbContractor = new System.Windows.Forms.ComboBox();
            this.lblContractor = new System.Windows.Forms.Label();

            this.txtContractorType = new System.Windows.Forms.TextBox();
            this.lblContType = new System.Windows.Forms.Label();
            this.txtContractorName = new System.Windows.Forms.TextBox();
            this.lblContName = new System.Windows.Forms.Label();
            this.pnlFilterTransactions = new System.Windows.Forms.Panel();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPayMethod = new System.Windows.Forms.Label();
            this.cmbTransactionType = new System.Windows.Forms.ComboBox();
            this.lblTransType = new System.Windows.Forms.Label();
            this.pnlFilterTop = new System.Windows.Forms.Panel();
            this.numTop = new System.Windows.Forms.NumericUpDown();
            this.lblTop = new System.Windows.Forms.Label();
            this.pnlFilterAging = new System.Windows.Forms.Panel();
            this.dtAsOf = new System.Windows.Forms.DateTimePicker();
            this.lblAsOf = new System.Windows.Forms.Label();
            this.pnlFilterSupplier = new System.Windows.Forms.Panel();
            this.cmbSupplier = new System.Windows.Forms.ComboBox();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.pnlFilterCustomer = new System.Windows.Forms.Panel();
            this.cmbCustomer = new System.Windows.Forms.ComboBox();
            this.lblCustomer = new System.Windows.Forms.Label();
            this.grpAuto = new System.Windows.Forms.GroupBox();
            this.lblAuto = new System.Windows.Forms.Label();
            this.numAutoSeconds = new System.Windows.Forms.NumericUpDown();
            this.chkAutoRefresh = new System.Windows.Forms.CheckBox();
            this.grpPeriod = new System.Windows.Forms.GroupBox();
            this.lblTo = new System.Windows.Forms.Label();
            this.lblFrom = new System.Windows.Forms.Label();
            this.dtTo = new System.Windows.Forms.DateTimePicker();
            this.dtFrom = new System.Windows.Forms.DateTimePicker();
            this.pnlKPI = new System.Windows.Forms.Panel();
            this.pnlKPI4 = new System.Windows.Forms.Panel();
            this.lblKPIValue4 = new System.Windows.Forms.Label();
            this.lblKPITitle4 = new System.Windows.Forms.Label();
            this.pnlKPI3 = new System.Windows.Forms.Panel();
            this.lblKPIValue3 = new System.Windows.Forms.Label();
            this.lblKPITitle3 = new System.Windows.Forms.Label();
            this.pnlKPI2 = new System.Windows.Forms.Panel();
            this.lblKPIValue2 = new System.Windows.Forms.Label();
            this.lblKPITitle2 = new System.Windows.Forms.Label();
            this.pnlKPI1 = new System.Windows.Forms.Panel();
            this.lblKPIValue1 = new System.Windows.Forms.Label();
            this.lblKPITitle1 = new System.Windows.Forms.Label();
            this.splitContainer = new System.Windows.Forms.SplitContainer();
            this.dgvReport = new System.Windows.Forms.DataGridView();
            this.chart = new System.Windows.Forms.DataVisualization.Charting.Chart();
            this.pnlBottom = new System.Windows.Forms.Panel();
            this.lblStatus = new System.Windows.Forms.Label();
            this.pnlTop.SuspendLayout();
            this.pnlFilters.SuspendLayout();
            this.pnlFilterContractor.SuspendLayout();
            this.pnlFilterTransactions.SuspendLayout();
            this.pnlFilterTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTop)).BeginInit();
            this.pnlFilterAging.SuspendLayout();
            this.pnlFilterSupplier.SuspendLayout();
            this.pnlFilterCustomer.SuspendLayout();
            this.grpAuto.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAutoSeconds)).BeginInit();
            this.grpPeriod.SuspendLayout();
            this.pnlKPI.SuspendLayout();
            this.pnlKPI4.SuspendLayout();
            this.pnlKPI3.SuspendLayout();
            this.pnlKPI2.SuspendLayout();
            this.pnlKPI1.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).BeginInit();
            this.splitContainer.Panel1.SuspendLayout();
            this.splitContainer.Panel2.SuspendLayout();
            this.splitContainer.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).BeginInit();
            this.pnlBottom.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.pnlTop.Controls.Add(this.progressBar);
            this.pnlTop.Controls.Add(this.btnPrint);
            this.pnlTop.Controls.Add(this.btnExportExcel);
            this.pnlTop.Controls.Add(this.btnExportCsv);
            this.pnlTop.Controls.Add(this.btnRefreshNow);
            this.pnlTop.Controls.Add(this.btnRun);
            this.pnlTop.Controls.Add(this.cmbReport);
            this.pnlTop.Controls.Add(this.lblReportTitle);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 0);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1400, 80);
            this.pnlTop.TabIndex = 0;
            // 
            // progressBar
            // 
            this.progressBar.Location = new System.Drawing.Point(20, 58);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(850, 10);
            this.progressBar.Style = System.Windows.Forms.ProgressBarStyle.Marquee;
            this.progressBar.TabIndex = 7;
            this.progressBar.Visible = false;
            // 
            // btnPrint
            // 
            this.btnPrint.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.btnPrint.FlatAppearance.BorderSize = 0;
            this.btnPrint.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPrint.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnPrint.ForeColor = System.Drawing.Color.White;
            this.btnPrint.Location = new System.Drawing.Point(770, 15);
            this.btnPrint.Name = "btnPrint";
            this.btnPrint.Size = new System.Drawing.Size(100, 35);
            this.btnPrint.TabIndex = 6;
            this.btnPrint.Text = "🖨️ طباعة";
            this.btnPrint.UseVisualStyleBackColor = false;
            // 
            // btnExportExcel
            // 
            this.btnExportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(25)))), ((int)(((byte)(135)))), ((int)(((byte)(84)))));
            this.btnExportExcel.FlatAppearance.BorderSize = 0;
            this.btnExportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportExcel.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportExcel.ForeColor = System.Drawing.Color.White;
            this.btnExportExcel.Location = new System.Drawing.Point(640, 15);
            this.btnExportExcel.Name = "btnExportExcel";
            this.btnExportExcel.Size = new System.Drawing.Size(120, 35);
            this.btnExportExcel.TabIndex = 5;
            this.btnExportExcel.Text = "📊 Excel";
            this.btnExportExcel.UseVisualStyleBackColor = false;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnExportCsv.FlatAppearance.BorderSize = 0;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnExportCsv.ForeColor = System.Drawing.Color.White;
            this.btnExportCsv.Location = new System.Drawing.Point(525, 15);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(105, 35);
            this.btnExportCsv.TabIndex = 4;
            this.btnExportCsv.Text = "📄 CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            // 
            // btnRefreshNow
            // 
            this.btnRefreshNow.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(23)))), ((int)(((byte)(162)))), ((int)(((byte)(184)))));
            this.btnRefreshNow.FlatAppearance.BorderSize = 0;
            this.btnRefreshNow.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefreshNow.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefreshNow.ForeColor = System.Drawing.Color.White;
            this.btnRefreshNow.Location = new System.Drawing.Point(390, 15);
            this.btnRefreshNow.Name = "btnRefreshNow";
            this.btnRefreshNow.Size = new System.Drawing.Size(125, 35);
            this.btnRefreshNow.TabIndex = 3;
            this.btnRefreshNow.Text = "🔄 تحديث الآن";
            this.btnRefreshNow.UseVisualStyleBackColor = false;
            // 
            // btnRun
            // 
            this.btnRun.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(193)))), ((int)(((byte)(7)))));
            this.btnRun.FlatAppearance.BorderSize = 0;
            this.btnRun.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRun.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnRun.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.btnRun.Location = new System.Drawing.Point(280, 15);
            this.btnRun.Name = "btnRun";
            this.btnRun.Size = new System.Drawing.Size(100, 35);
            this.btnRun.TabIndex = 2;
            this.btnRun.Text = "▶️ تشغيل";
            this.btnRun.UseVisualStyleBackColor = false;
            // 
            // cmbReport
            // 
            this.cmbReport.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbReport.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbReport.FormattingEnabled = true;
            this.cmbReport.Location = new System.Drawing.Point(20, 17);
            this.cmbReport.Name = "cmbReport";
            this.cmbReport.Size = new System.Drawing.Size(250, 31);
            this.cmbReport.TabIndex = 1;
            // 
            // lblReportTitle
            // 
            this.lblReportTitle.Dock = System.Windows.Forms.DockStyle.Right;
            this.lblReportTitle.Font = new System.Drawing.Font("Segoe UI", 16F, System.Drawing.FontStyle.Bold);
            this.lblReportTitle.ForeColor = System.Drawing.Color.White;
            this.lblReportTitle.Location = new System.Drawing.Point(900, 0);
            this.lblReportTitle.Name = "lblReportTitle";
            this.lblReportTitle.Size = new System.Drawing.Size(500, 80);
            this.lblReportTitle.TabIndex = 0;
            this.lblReportTitle.Text = "📊 التقارير والإحصائيات";
            this.lblReportTitle.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlFilters
            // 
            this.pnlFilters.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlFilters.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlFilters.Controls.Add(this.pnlFilterContractor);
            this.pnlFilters.Controls.Add(this.pnlFilterTransactions);
            this.pnlFilters.Controls.Add(this.pnlFilterTop);
            this.pnlFilters.Controls.Add(this.pnlFilterAging);
            this.pnlFilters.Controls.Add(this.pnlFilterSupplier);
            this.pnlFilters.Controls.Add(this.pnlFilterCustomer);
            this.pnlFilters.Controls.Add(this.grpAuto);
            this.pnlFilters.Controls.Add(this.grpPeriod);
            this.pnlFilters.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlFilters.Location = new System.Drawing.Point(0, 80);
            this.pnlFilters.Name = "pnlFilters";
            this.pnlFilters.Padding = new System.Windows.Forms.Padding(10);
            this.pnlFilters.Size = new System.Drawing.Size(1400, 140);
            this.pnlFilters.TabIndex = 1;
            // 
            // pnlFilterContractor
            // 
            this.pnlFilterContractor.Controls.Add(this.cmbContractor);
            this.pnlFilterContractor.Controls.Add(this.lblContractor);
            this.pnlFilterContractor.Controls.Add(this.txtContractorType);
            this.pnlFilterContractor.Controls.Add(this.lblContType);
            this.pnlFilterContractor.Controls.Add(this.txtContractorName);
            this.pnlFilterContractor.Controls.Add(this.lblContName);
            this.pnlFilterContractor.Location = new System.Drawing.Point(15, 80);
            this.pnlFilterContractor.Name = "pnlFilterContractor";
            this.pnlFilterContractor.Size = new System.Drawing.Size(850, 45);
            this.pnlFilterContractor.TabIndex = 7;
            this.pnlFilterContractor.Visible = false;
            //
            // cmbContractor  ✅ NEW
            //
            this.cmbContractor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbContractor.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbContractor.FormattingEnabled = true;
            this.cmbContractor.Location = new System.Drawing.Point(415, 8);
            this.cmbContractor.Name = "cmbContractor";
            this.cmbContractor.Size = new System.Drawing.Size(350, 31);
            this.cmbContractor.TabIndex = 1;
            //
            // lblContractor ✅ NEW
            //
            this.lblContractor.AutoSize = true;
            this.lblContractor.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContractor.Location = new System.Drawing.Point(775, 13);
            this.lblContractor.Name = "lblContractor";
            this.lblContractor.Size = new System.Drawing.Size(73, 20);
            this.lblContractor.TabIndex = 0;
            this.lblContractor.Text = "المقاول:";
            // 
            // txtContractorType
            // 
            this.txtContractorType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContractorType.Location = new System.Drawing.Point(5, 8);
            this.txtContractorType.Name = "txtContractorType";
            this.txtContractorType.Size = new System.Drawing.Size(180, 30);
            this.txtContractorType.TabIndex = 5;
            this.txtContractorType.Visible = false; // اختياري
            // 
            // lblContType
            // 
            this.lblContType.AutoSize = true;
            this.lblContType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContType.Location = new System.Drawing.Point(190, 13);
            this.lblContType.Name = "lblContType";
            this.lblContType.Size = new System.Drawing.Size(79, 20);
            this.lblContType.TabIndex = 4;
            this.lblContType.Text = "نوع المقاول:";
            this.lblContType.Visible = false; // اختياري
            // 
            // txtContractorName
            // 
            this.txtContractorName.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtContractorName.Location = new System.Drawing.Point(280, 8);
            this.txtContractorName.Name = "txtContractorName";
            this.txtContractorName.Size = new System.Drawing.Size(120, 30);
            this.txtContractorName.TabIndex = 3;
            this.txtContractorName.Visible = false; // اختياري
            // 
            // lblContName
            // 
            this.lblContName.AutoSize = true;
            this.lblContName.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblContName.Location = new System.Drawing.Point(405, 13);
            this.lblContName.Name = "lblContName";
            this.lblContName.Size = new System.Drawing.Size(73, 20);
            this.lblContName.TabIndex = 2;
            this.lblContName.Text = "اسم المقاول:";
            this.lblContName.Visible = false; // اختياري
            // 
            // pnlFilterTransactions
            // 
            this.pnlFilterTransactions.Controls.Add(this.cmbPaymentMethod);
            this.pnlFilterTransactions.Controls.Add(this.lblPayMethod);
            this.pnlFilterTransactions.Controls.Add(this.cmbTransactionType);
            this.pnlFilterTransactions.Controls.Add(this.lblTransType);
            this.pnlFilterTransactions.Location = new System.Drawing.Point(15, 80);
            this.pnlFilterTransactions.Name = "pnlFilterTransactions";
            this.pnlFilterTransactions.Size = new System.Drawing.Size(850, 45);
            this.pnlFilterTransactions.TabIndex = 6;
            this.pnlFilterTransactions.Visible = false;
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(5, 8);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(300, 31);
            this.cmbPaymentMethod.TabIndex = 3;
            // 
            // lblPayMethod
            // 
            this.lblPayMethod.AutoSize = true;
            this.lblPayMethod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblPayMethod.Location = new System.Drawing.Point(315, 13);
            this.lblPayMethod.Name = "lblPayMethod";
            this.lblPayMethod.Size = new System.Drawing.Size(82, 20);
            this.lblPayMethod.TabIndex = 2;
            this.lblPayMethod.Text = "طريقة الدفع:";
            // 
            // cmbTransactionType
            // 
            this.cmbTransactionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTransactionType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTransactionType.FormattingEnabled = true;
            this.cmbTransactionType.Location = new System.Drawing.Point(415, 8);
            this.cmbTransactionType.Name = "cmbTransactionType";
            this.cmbTransactionType.Size = new System.Drawing.Size(350, 31);
            this.cmbTransactionType.TabIndex = 1;
            // 
            // lblTransType
            // 
            this.lblTransType.AutoSize = true;
            this.lblTransType.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTransType.Location = new System.Drawing.Point(775, 13);
            this.lblTransType.Name = "lblTransType";
            this.lblTransType.Size = new System.Drawing.Size(68, 20);
            this.lblTransType.TabIndex = 0;
            this.lblTransType.Text = "نوع الحركة:";
            // 
            // pnlFilterTop
            // 
            this.pnlFilterTop.Controls.Add(this.numTop);
            this.pnlFilterTop.Controls.Add(this.lblTop);
            this.pnlFilterTop.Location = new System.Drawing.Point(470, 80);
            this.pnlFilterTop.Name = "pnlFilterTop";
            this.pnlFilterTop.Size = new System.Drawing.Size(395, 45);
            this.pnlFilterTop.TabIndex = 5;
            this.pnlFilterTop.Visible = false;
            // 
            // numTop
            // 
            this.numTop.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numTop.Location = new System.Drawing.Point(5, 8);
            this.numTop.Maximum = new decimal(new int[] { 50, 0, 0, 0 });
            this.numTop.Minimum = new decimal(new int[] { 5, 0, 0, 0 });
            this.numTop.Name = "numTop";
            this.numTop.Size = new System.Drawing.Size(120, 30);
            this.numTop.TabIndex = 1;
            this.numTop.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numTop.Value = new decimal(new int[] { 10, 0, 0, 0 });
            // 
            // lblTop
            // 
            this.lblTop.AutoSize = true;
            this.lblTop.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblTop.Location = new System.Drawing.Point(140, 13);
            this.lblTop.Name = "lblTop";
            this.lblTop.Size = new System.Drawing.Size(250, 20);
            this.lblTop.TabIndex = 0;
            this.lblTop.Text = "عدد الأصناف الأكثر مبيعاً (Top):";
            // 
            // pnlFilterAging
            // 
            this.pnlFilterAging.Controls.Add(this.dtAsOf);
            this.pnlFilterAging.Controls.Add(this.lblAsOf);
            this.pnlFilterAging.Location = new System.Drawing.Point(470, 80);
            this.pnlFilterAging.Name = "pnlFilterAging";
            this.pnlFilterAging.Size = new System.Drawing.Size(395, 45);
            this.pnlFilterAging.TabIndex = 4;
            this.pnlFilterAging.Visible = false;
            // 
            // dtAsOf
            // 
            this.dtAsOf.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtAsOf.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtAsOf.Location = new System.Drawing.Point(5, 8);
            this.dtAsOf.Name = "dtAsOf";
            this.dtAsOf.Size = new System.Drawing.Size(300, 30);
            this.dtAsOf.TabIndex = 1;
            // 
            // lblAsOf
            // 
            this.lblAsOf.AutoSize = true;
            this.lblAsOf.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblAsOf.Location = new System.Drawing.Point(315, 13);
            this.lblAsOf.Name = "lblAsOf";
            this.lblAsOf.Size = new System.Drawing.Size(73, 20);
            this.lblAsOf.TabIndex = 0;
            this.lblAsOf.Text = "حتى تاريخ:";
            // 
            // pnlFilterSupplier
            // 
            this.pnlFilterSupplier.Controls.Add(this.cmbSupplier);
            this.pnlFilterSupplier.Controls.Add(this.lblSupplier);
            this.pnlFilterSupplier.Location = new System.Drawing.Point(470, 80);
            this.pnlFilterSupplier.Name = "pnlFilterSupplier";
            this.pnlFilterSupplier.Size = new System.Drawing.Size(395, 45);
            this.pnlFilterSupplier.TabIndex = 3;
            this.pnlFilterSupplier.Visible = false;
            // 
            // cmbSupplier
            // 
            this.cmbSupplier.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupplier.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbSupplier.FormattingEnabled = true;
            this.cmbSupplier.Location = new System.Drawing.Point(5, 8);
            this.cmbSupplier.Name = "cmbSupplier";
            this.cmbSupplier.Size = new System.Drawing.Size(300, 31);
            this.cmbSupplier.TabIndex = 1;
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblSupplier.Location = new System.Drawing.Point(315, 13);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(53, 20);
            this.lblSupplier.TabIndex = 0;
            this.lblSupplier.Text = "المورد:";
            // 
            // pnlFilterCustomer
            // 
            this.pnlFilterCustomer.Controls.Add(this.cmbCustomer);
            this.pnlFilterCustomer.Controls.Add(this.lblCustomer);
            this.pnlFilterCustomer.Location = new System.Drawing.Point(875, 80);
            this.pnlFilterCustomer.Name = "pnlFilterCustomer";
            this.pnlFilterCustomer.Size = new System.Drawing.Size(395, 45);
            this.pnlFilterCustomer.TabIndex = 2;
            this.pnlFilterCustomer.Visible = false;
            // 
            // cmbCustomer
            // 
            this.cmbCustomer.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbCustomer.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbCustomer.FormattingEnabled = true;
            this.cmbCustomer.Location = new System.Drawing.Point(5, 8);
            this.cmbCustomer.Name = "cmbCustomer";
            this.cmbCustomer.Size = new System.Drawing.Size(300, 31);
            this.cmbCustomer.TabIndex = 1;
            // 
            // lblCustomer
            // 
            this.lblCustomer.AutoSize = true;
            this.lblCustomer.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblCustomer.Location = new System.Drawing.Point(315, 13);
            this.lblCustomer.Name = "lblCustomer";
            this.lblCustomer.Size = new System.Drawing.Size(51, 20);
            this.lblCustomer.TabIndex = 0;
            this.lblCustomer.Text = "العميل:";
            // 
            // grpAuto
            // 
            this.grpAuto.Controls.Add(this.lblAuto);
            this.grpAuto.Controls.Add(this.numAutoSeconds);
            this.grpAuto.Controls.Add(this.chkAutoRefresh);
            this.grpAuto.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpAuto.Location = new System.Drawing.Point(15, 15);
            this.grpAuto.Name = "grpAuto";
            this.grpAuto.Size = new System.Drawing.Size(350, 60);
            this.grpAuto.TabIndex = 1;
            this.grpAuto.TabStop = false;
            this.grpAuto.Text = "⚡ تحديث تلقائي";
            // 
            // lblAuto
            // 
            this.lblAuto.AutoSize = true;
            this.lblAuto.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblAuto.Location = new System.Drawing.Point(15, 30);
            this.lblAuto.Name = "lblAuto";
            this.lblAuto.Size = new System.Drawing.Size(65, 20);
            this.lblAuto.TabIndex = 2;
            this.lblAuto.Text = "كل (ثانية)";
            // 
            // numAutoSeconds
            // 
            this.numAutoSeconds.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.numAutoSeconds.Location = new System.Drawing.Point(90, 25);
            this.numAutoSeconds.Maximum = new decimal(new int[] { 3600, 0, 0, 0 });
            this.numAutoSeconds.Minimum = new decimal(new int[] { 10, 0, 0, 0 });
            this.numAutoSeconds.Name = "numAutoSeconds";
            this.numAutoSeconds.Size = new System.Drawing.Size(80, 30);
            this.numAutoSeconds.TabIndex = 1;
            this.numAutoSeconds.TextAlign = System.Windows.Forms.HorizontalAlignment.Center;
            this.numAutoSeconds.Value = new decimal(new int[] { 60, 0, 0, 0 });
            // 
            // chkAutoRefresh
            // 
            this.chkAutoRefresh.AutoSize = true;
            this.chkAutoRefresh.Checked = true;
            this.chkAutoRefresh.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAutoRefresh.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.chkAutoRefresh.Location = new System.Drawing.Point(190, 27);
            this.chkAutoRefresh.Name = "chkAutoRefresh";
            this.chkAutoRefresh.Size = new System.Drawing.Size(150, 24);
            this.chkAutoRefresh.TabIndex = 0;
            this.chkAutoRefresh.Text = "✅ تفعيل التحديث التلقائي";
            this.chkAutoRefresh.UseVisualStyleBackColor = true;
            // 
            // grpPeriod
            // 
            this.grpPeriod.Anchor = ((System.Windows.Forms.AnchorStyles)((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Right)));
            this.grpPeriod.Controls.Add(this.lblTo);
            this.grpPeriod.Controls.Add(this.lblFrom);
            this.grpPeriod.Controls.Add(this.dtTo);
            this.grpPeriod.Controls.Add(this.dtFrom);
            this.grpPeriod.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.grpPeriod.Location = new System.Drawing.Point(875, 15);
            this.grpPeriod.Name = "grpPeriod";
            this.grpPeriod.Size = new System.Drawing.Size(510, 60);
            this.grpPeriod.TabIndex = 0;
            this.grpPeriod.TabStop = false;
            this.grpPeriod.Text = "📅 فترة التقرير";
            // 
            // lblTo
            // 
            this.lblTo.AutoSize = true;
            this.lblTo.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblTo.Location = new System.Drawing.Point(160, 30);
            this.lblTo.Name = "lblTo";
            this.lblTo.Size = new System.Drawing.Size(28, 20);
            this.lblTo.TabIndex = 3;
            this.lblTo.Text = "إلى:";
            // 
            // lblFrom
            // 
            this.lblFrom.AutoSize = true;
            this.lblFrom.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFrom.Location = new System.Drawing.Point(435, 30);
            this.lblFrom.Name = "lblFrom";
            this.lblFrom.Size = new System.Drawing.Size(25, 20);
            this.lblFrom.TabIndex = 2;
            this.lblFrom.Text = "من:";
            // 
            // dtTo
            // 
            this.dtTo.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtTo.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtTo.Location = new System.Drawing.Point(15, 25);
            this.dtTo.Name = "dtTo";
            this.dtTo.Size = new System.Drawing.Size(135, 30);
            this.dtTo.TabIndex = 1;
            // 
            // dtFrom
            // 
            this.dtFrom.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtFrom.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtFrom.Location = new System.Drawing.Point(290, 25);
            this.dtFrom.Name = "dtFrom";
            this.dtFrom.Size = new System.Drawing.Size(135, 30);
            this.dtFrom.TabIndex = 0;
            // 
            // pnlKPI
            // 
            this.pnlKPI.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(248)))), ((int)(((byte)(249)))), ((int)(((byte)(250)))));
            this.pnlKPI.Controls.Add(this.pnlKPI4);
            this.pnlKPI.Controls.Add(this.pnlKPI3);
            this.pnlKPI.Controls.Add(this.pnlKPI2);
            this.pnlKPI.Controls.Add(this.pnlKPI1);
            this.pnlKPI.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlKPI.Location = new System.Drawing.Point(0, 220);
            this.pnlKPI.Name = "pnlKPI";
            this.pnlKPI.Padding = new System.Windows.Forms.Padding(15, 10, 15, 10);
            this.pnlKPI.Size = new System.Drawing.Size(1400, 100);
            this.pnlKPI.TabIndex = 2;
            // 
            // pnlKPI4
            // 
            this.pnlKPI4.BackColor = System.Drawing.Color.White;
            this.pnlKPI4.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKPI4.Controls.Add(this.lblKPIValue4);
            this.pnlKPI4.Controls.Add(this.lblKPITitle4);
            this.pnlKPI4.Location = new System.Drawing.Point(1050, 15);
            this.pnlKPI4.Name = "pnlKPI4";
            this.pnlKPI4.Size = new System.Drawing.Size(320, 70);
            this.pnlKPI4.TabIndex = 3;
            this.pnlKPI4.Visible = false;
            // 
            // lblKPIValue4
            // 
            this.lblKPIValue4.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKPIValue4.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKPIValue4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblKPIValue4.Location = new System.Drawing.Point(0, 25);
            this.lblKPIValue4.Name = "lblKPIValue4";
            this.lblKPIValue4.Size = new System.Drawing.Size(318, 43);
            this.lblKPIValue4.TabIndex = 1;
            this.lblKPIValue4.Text = "--";
            this.lblKPIValue4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKPITitle4
            // 
            this.lblKPITitle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblKPITitle4.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKPITitle4.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPITitle4.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblKPITitle4.Location = new System.Drawing.Point(0, 0);
            this.lblKPITitle4.Name = "lblKPITitle4";
            this.lblKPITitle4.Size = new System.Drawing.Size(318, 25);
            this.lblKPITitle4.TabIndex = 0;
            this.lblKPITitle4.Text = "المؤشر 4";
            this.lblKPITitle4.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKPI3
            // 
            this.pnlKPI3.BackColor = System.Drawing.Color.White;
            this.pnlKPI3.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKPI3.Controls.Add(this.lblKPIValue3);
            this.pnlKPI3.Controls.Add(this.lblKPITitle3);
            this.pnlKPI3.Location = new System.Drawing.Point(710, 15);
            this.pnlKPI3.Name = "pnlKPI3";
            this.pnlKPI3.Size = new System.Drawing.Size(320, 70);
            this.pnlKPI3.TabIndex = 2;
            this.pnlKPI3.Visible = false;
            // 
            // lblKPIValue3
            // 
            this.lblKPIValue3.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKPIValue3.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKPIValue3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblKPIValue3.Location = new System.Drawing.Point(0, 25);
            this.lblKPIValue3.Name = "lblKPIValue3";
            this.lblKPIValue3.Size = new System.Drawing.Size(318, 43);
            this.lblKPIValue3.TabIndex = 1;
            this.lblKPIValue3.Text = "--";
            this.lblKPIValue3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKPITitle3
            // 
            this.lblKPITitle3.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblKPITitle3.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKPITitle3.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPITitle3.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblKPITitle3.Location = new System.Drawing.Point(0, 0);
            this.lblKPITitle3.Name = "lblKPITitle3";
            this.lblKPITitle3.Size = new System.Drawing.Size(318, 25);
            this.lblKPITitle3.TabIndex = 0;
            this.lblKPITitle3.Text = "المؤشر 3";
            this.lblKPITitle3.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKPI2
            // 
            this.pnlKPI2.BackColor = System.Drawing.Color.White;
            this.pnlKPI2.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKPI2.Controls.Add(this.lblKPIValue2);
            this.pnlKPI2.Controls.Add(this.lblKPITitle2);
            this.pnlKPI2.Location = new System.Drawing.Point(370, 15);
            this.pnlKPI2.Name = "pnlKPI2";
            this.pnlKPI2.Size = new System.Drawing.Size(320, 70);
            this.pnlKPI2.TabIndex = 1;
            this.pnlKPI2.Visible = false;
            // 
            // lblKPIValue2
            // 
            this.lblKPIValue2.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKPIValue2.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKPIValue2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblKPIValue2.Location = new System.Drawing.Point(0, 25);
            this.lblKPIValue2.Name = "lblKPIValue2";
            this.lblKPIValue2.Size = new System.Drawing.Size(318, 43);
            this.lblKPIValue2.TabIndex = 1;
            this.lblKPIValue2.Text = "--";
            this.lblKPIValue2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKPITitle2
            // 
            this.lblKPITitle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblKPITitle2.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKPITitle2.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPITitle2.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblKPITitle2.Location = new System.Drawing.Point(0, 0);
            this.lblKPITitle2.Name = "lblKPITitle2";
            this.lblKPITitle2.Size = new System.Drawing.Size(318, 25);
            this.lblKPITitle2.TabIndex = 0;
            this.lblKPITitle2.Text = "المؤشر 2";
            this.lblKPITitle2.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // pnlKPI1
            // 
            this.pnlKPI1.BackColor = System.Drawing.Color.White;
            this.pnlKPI1.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlKPI1.Controls.Add(this.lblKPIValue1);
            this.pnlKPI1.Controls.Add(this.lblKPITitle1);
            this.pnlKPI1.Location = new System.Drawing.Point(30, 15);
            this.pnlKPI1.Name = "pnlKPI1";
            this.pnlKPI1.Size = new System.Drawing.Size(320, 70);
            this.pnlKPI1.TabIndex = 0;
            this.pnlKPI1.Visible = false;
            // 
            // lblKPIValue1
            // 
            this.lblKPIValue1.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblKPIValue1.Font = new System.Drawing.Font("Segoe UI", 18F, System.Drawing.FontStyle.Bold);
            this.lblKPIValue1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblKPIValue1.Location = new System.Drawing.Point(0, 25);
            this.lblKPIValue1.Name = "lblKPIValue1";
            this.lblKPIValue1.Size = new System.Drawing.Size(318, 43);
            this.lblKPIValue1.TabIndex = 1;
            this.lblKPIValue1.Text = "--";
            this.lblKPIValue1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblKPITitle1
            // 
            this.lblKPITitle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.lblKPITitle1.Dock = System.Windows.Forms.DockStyle.Top;
            this.lblKPITitle1.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.lblKPITitle1.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(108)))), ((int)(((byte)(117)))), ((int)(((byte)(125)))));
            this.lblKPITitle1.Location = new System.Drawing.Point(0, 0);
            this.lblKPITitle1.Name = "lblKPITitle1";
            this.lblKPITitle1.Size = new System.Drawing.Size(318, 25);
            this.lblKPITitle1.TabIndex = 0;
            this.lblKPITitle1.Text = "المؤشر 1";
            this.lblKPITitle1.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // splitContainer
            // 
            this.splitContainer.Dock = System.Windows.Forms.DockStyle.Fill;
            this.splitContainer.Location = new System.Drawing.Point(0, 320);
            this.splitContainer.Name = "splitContainer";
            this.splitContainer.Orientation = System.Windows.Forms.Orientation.Horizontal;
            this.splitContainer.Panel1.Controls.Add(this.dgvReport);
            this.splitContainer.Panel2.Controls.Add(this.chart);
            this.splitContainer.Size = new System.Drawing.Size(1400, 480);
            this.splitContainer.SplitterDistance = 320;
            this.splitContainer.TabIndex = 3;
            // 
            // dgvReport
            // 
            this.dgvReport.AllowUserToAddRows = false;
            this.dgvReport.AllowUserToDeleteRows = false;
            this.dgvReport.BackgroundColor = System.Drawing.Color.White;
            this.dgvReport.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvReport.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvReport.Dock = System.Windows.Forms.DockStyle.Fill;
            this.dgvReport.Location = new System.Drawing.Point(0, 0);
            this.dgvReport.Name = "dgvReport";
            this.dgvReport.ReadOnly = true;
            this.dgvReport.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvReport.RowHeadersWidth = 51;
            this.dgvReport.RowTemplate.Height = 29;
            this.dgvReport.Size = new System.Drawing.Size(1400, 320);
            this.dgvReport.TabIndex = 0;
            // 
            // chart
            // 
            this.chart.BackColor = System.Drawing.Color.White;
            this.chart.BorderlineColor = System.Drawing.Color.LightGray;
            this.chart.BorderlineDashStyle = System.Windows.Forms.DataVisualization.Charting.ChartDashStyle.Solid;
            this.chart.BorderlineWidth = 2;
            chartArea1.Name = "ChartArea1";
            this.chart.ChartAreas.Add(chartArea1);
            this.chart.Dock = System.Windows.Forms.DockStyle.Fill;
            legend1.Name = "Legend1";
            this.chart.Legends.Add(legend1);
            this.chart.Location = new System.Drawing.Point(0, 0);
            this.chart.Name = "chart";
            this.chart.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.chart.Size = new System.Drawing.Size(1400, 156);
            this.chart.TabIndex = 0;
            this.chart.Visible = false;
            // 
            // pnlBottom
            // 
            this.pnlBottom.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.pnlBottom.Controls.Add(this.lblStatus);
            this.pnlBottom.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlBottom.Location = new System.Drawing.Point(0, 800);
            this.pnlBottom.Name = "pnlBottom";
            this.pnlBottom.Size = new System.Drawing.Size(1400, 40);
            this.pnlBottom.TabIndex = 4;
            // 
            // lblStatus
            // 
            this.lblStatus.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblStatus.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblStatus.ForeColor = System.Drawing.Color.White;
            this.lblStatus.Location = new System.Drawing.Point(0, 0);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Padding = new System.Windows.Forms.Padding(15, 0, 15, 0);
            this.lblStatus.Size = new System.Drawing.Size(1400, 40);
            this.lblStatus.TabIndex = 0;
            this.lblStatus.Text = "🟢 جاهز";
            this.lblStatus.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // frmReports
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(8F, 20F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.White;
            this.ClientSize = new System.Drawing.Size(1400, 840);
            this.Controls.Add(this.splitContainer);
            this.Controls.Add(this.pnlKPI);
            this.Controls.Add(this.pnlFilters);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlBottom);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.MinimumSize = new System.Drawing.Size(1200, 700);
            this.Name = "frmReports";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "📊 التقارير والإحصائيات - نظام ثمار";
            this.WindowState = System.Windows.Forms.FormWindowState.Maximized;
            this.pnlTop.ResumeLayout(false);
            this.pnlFilters.ResumeLayout(false);
            this.pnlFilterContractor.ResumeLayout(false);
            this.pnlFilterContractor.PerformLayout();
            this.pnlFilterTransactions.ResumeLayout(false);
            this.pnlFilterTransactions.PerformLayout();
            this.pnlFilterTop.ResumeLayout(false);
            this.pnlFilterTop.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numTop)).EndInit();
            this.pnlFilterAging.ResumeLayout(false);
            this.pnlFilterAging.PerformLayout();
            this.pnlFilterSupplier.ResumeLayout(false);
            this.pnlFilterSupplier.PerformLayout();
            this.pnlFilterCustomer.ResumeLayout(false);
            this.pnlFilterCustomer.PerformLayout();
            this.grpAuto.ResumeLayout(false);
            this.grpAuto.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.numAutoSeconds)).EndInit();
            this.grpPeriod.ResumeLayout(false);
            this.grpPeriod.PerformLayout();
            this.pnlKPI.ResumeLayout(false);
            this.pnlKPI4.ResumeLayout(false);
            this.pnlKPI3.ResumeLayout(false);
            this.pnlKPI2.ResumeLayout(false);
            this.pnlKPI1.ResumeLayout(false);
            this.splitContainer.Panel1.ResumeLayout(false);
            this.splitContainer.Panel2.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.splitContainer)).EndInit();
            this.splitContainer.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvReport)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.chart)).EndInit();
            this.pnlBottom.ResumeLayout(false);
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.Label lblReportTitle;
        private System.Windows.Forms.ComboBox cmbReport;
        private System.Windows.Forms.Button btnRun;
        private System.Windows.Forms.Button btnRefreshNow;
        private System.Windows.Forms.Button btnExportCsv;
        private System.Windows.Forms.Button btnExportExcel;
        private System.Windows.Forms.Button btnPrint;
        private System.Windows.Forms.ProgressBar progressBar;

        private System.Windows.Forms.Panel pnlFilters;
        private System.Windows.Forms.GroupBox grpPeriod;
        private System.Windows.Forms.DateTimePicker dtFrom;
        private System.Windows.Forms.DateTimePicker dtTo;
        private System.Windows.Forms.Label lblFrom;
        private System.Windows.Forms.Label lblTo;

        private System.Windows.Forms.GroupBox grpAuto;
        private System.Windows.Forms.CheckBox chkAutoRefresh;
        private System.Windows.Forms.NumericUpDown numAutoSeconds;
        private System.Windows.Forms.Label lblAuto;

        private System.Windows.Forms.Panel pnlFilterCustomer;
        private System.Windows.Forms.Label lblCustomer;
        private System.Windows.Forms.ComboBox cmbCustomer;

        private System.Windows.Forms.Panel pnlFilterSupplier;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.ComboBox cmbSupplier;

        private System.Windows.Forms.Panel pnlFilterAging;
        private System.Windows.Forms.Label lblAsOf;
        private System.Windows.Forms.DateTimePicker dtAsOf;

        private System.Windows.Forms.Panel pnlFilterTop;
        private System.Windows.Forms.Label lblTop;
        private System.Windows.Forms.NumericUpDown numTop;

        private System.Windows.Forms.Panel pnlFilterTransactions;
        private System.Windows.Forms.Label lblTransType;
        private System.Windows.Forms.ComboBox cmbTransactionType;
        private System.Windows.Forms.Label lblPayMethod;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;

        private System.Windows.Forms.Panel pnlFilterContractor;

        // ✅ NEW
        private System.Windows.Forms.Label lblContractor;
        private System.Windows.Forms.ComboBox cmbContractor;

        // (اختياري - مخفي حالياً)
        private System.Windows.Forms.Label lblContName;
        private System.Windows.Forms.TextBox txtContractorName;
        private System.Windows.Forms.Label lblContType;
        private System.Windows.Forms.TextBox txtContractorType;

        private System.Windows.Forms.Panel pnlKPI;
        private System.Windows.Forms.Panel pnlKPI1;
        private System.Windows.Forms.Label lblKPITitle1;
        private System.Windows.Forms.Label lblKPIValue1;
        private System.Windows.Forms.Panel pnlKPI2;
        private System.Windows.Forms.Label lblKPITitle2;
        private System.Windows.Forms.Label lblKPIValue2;
        private System.Windows.Forms.Panel pnlKPI3;
        private System.Windows.Forms.Label lblKPITitle3;
        private System.Windows.Forms.Label lblKPIValue3;
        private System.Windows.Forms.Panel pnlKPI4;
        private System.Windows.Forms.Label lblKPITitle4;
        private System.Windows.Forms.Label lblKPIValue4;

        private System.Windows.Forms.SplitContainer splitContainer;
        private System.Windows.Forms.DataGridView dgvReport;
        private System.Windows.Forms.DataVisualization.Charting.Chart chart;

        private System.Windows.Forms.Panel pnlBottom;
        private System.Windows.Forms.Label lblStatus;
    }
}