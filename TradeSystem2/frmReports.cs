using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Text;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Forms;
using System.IO;
using WinFormsComboBox = System.Windows.Forms.ComboBox;

namespace TradeSystem2
{
    public partial class frmReports : BaseForm
    {
        #region المتغيرات والثوابت

        private readonly string connectionString =
            @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private CancellationTokenSource _cancellationTokenSource;
        private System.Windows.Forms.Timer _autoRefreshTimer;
        private bool _isLoading = false;
        private DataTable _currentData = null;

        // حدث التحديث التلقائي
        public static event EventHandler DataChanged;

        private enum ReportKey
        {
            SalesSummary = 1,
            SalesInvoicesDetails = 2,
            SalesUnpaidAging = 3,
            TopSalesItems = 4,
            CashFlowDaily = 5,
            TransactionsDetailed = 6,
            CustomerStatement = 7,
            SupplierStatement = 8,
            ContractorStatement = 9,
            BalancesAll = 10,
            ExpensesReport = 11,
            ExpensesBySupplierTotal = 12,
            PurchaseSummary = 13,
            ProfitSimple = 14,
            TodaySales = 15,
            MonthlyComparison = 16
        }

        #endregion

        #region البناء والتهيئة

        public frmReports()
        {
            InitializeComponent();
            InitializeForm();
            DataChanged += OnDataChanged;
        }

        private void InitializeForm()
        {
            try
            {
                SetupEventHandlers();
                SetupDefaultValues();
                ConfigureControls();
                LoadComboBoxData();
                SetStatusMessage("🟢 جاهز", StatusType.Ready);
                UpdateReportFilters();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تهيئة الفورم", ex);
            }
        }

        private void OnDataChanged(object sender, EventArgs e)
        {
            if (InvokeRequired) { BeginInvoke(new Action(() => OnDataChanged(sender, e))); return; }
            if (!_isLoading && chkAutoRefresh.Checked) RunSelectedReport();
        }

        #endregion

        #region ربط الأحداث والإعدادات

        private void SetupEventHandlers()
        {
            this.Load += frmReports_Load;
            this.FormClosing += frmReports_FormClosing;

            btnRun.Click += (s, e) => RunSelectedReport();
            btnRefreshNow.Click += (s, e) => RunSelectedReport();
            btnExportCsv.Click += (s, e) => ExportToCsv();
            btnExportExcel.Click += (s, e) => ExportToExcel();
            btnPrint.Click += (s, e) => PrintReport();

            cmbReport.SelectedIndexChanged += (s, e) => UpdateReportFilters();

            dtFrom.ValueChanged += (s, e) => TriggerAutoRefresh();
            dtTo.ValueChanged += (s, e) => TriggerAutoRefresh();
            dtAsOf.ValueChanged += (s, e) => TriggerAutoRefresh();
            numTop.ValueChanged += (s, e) => TriggerAutoRefresh();

            cmbCustomer.SelectedIndexChanged += (s, e) => TriggerAutoRefresh();
            cmbSupplier.SelectedIndexChanged += (s, e) => TriggerAutoRefresh();
            cmbTransactionType.SelectedIndexChanged += (s, e) => TriggerAutoRefresh();
            cmbPaymentMethod.SelectedIndexChanged += (s, e) => TriggerAutoRefresh();

            if (cmbContractor != null)
                cmbContractor.SelectedIndexChanged += (s, e) => TriggerAutoRefresh();

            chkAutoRefresh.CheckedChanged += (s, e) => ConfigureAutoRefresh();
            numAutoSeconds.ValueChanged += (s, e) => ConfigureAutoRefresh();
        }

        private void SetupDefaultValues()
        {
            dtFrom.Value = DateTime.Today.AddDays(-30);
            dtTo.Value = DateTime.Today;
            dtAsOf.Value = DateTime.Today;
            numTop.Value = 10;
            numAutoSeconds.Value = 60;
            chkAutoRefresh.Checked = false; // إيقاف التلقائي افتراضياً

            SetupReportsList();
            SetupFilterLists();
        }

        private void SetupReportsList()
        {
            cmbReport.Items.Clear();
            cmbReport.DisplayMember = "Title";
            cmbReport.ValueMember = "Key";

            void Add(ReportKey k, string t) =>
                cmbReport.Items.Add(new ReportItem { Key = k, Title = t });

            Add(ReportKey.CustomerStatement, "👤 كشف حساب عميل");
            Add(ReportKey.SupplierStatement, "🏭 كشف حساب مورد");
            Add(ReportKey.ContractorStatement, "👷 كشف حساب مقاول");
            Add(ReportKey.BalancesAll, "💰 أرصدة جميع الأطراف");
            Add(ReportKey.TodaySales, "📅 مبيعات اليوم");
            Add(ReportKey.SalesSummary, "📊 ملخص المبيعات");
            Add(ReportKey.SalesInvoicesDetails, "📋 تفاصيل فواتير المبيعات");
            Add(ReportKey.SalesUnpaidAging, "⏰ أعمار الديون والمستحقات");
            Add(ReportKey.MonthlyComparison, "📈 مقارنة شهرية");
            Add(ReportKey.PurchaseSummary, "📦 ملخص المشتريات");
            Add(ReportKey.ProfitSimple, "💹 الأرباح والخسائر");
            Add(ReportKey.CashFlowDaily, "💵 حركة الخزينة اليومية");
            Add(ReportKey.TransactionsDetailed, "📝 سجل الحركات التفصيلي");
            Add(ReportKey.TopSalesItems, "🏆 الأصناف الأكثر مبيعاً");
            Add(ReportKey.ExpensesReport, "💸 تقرير المصروفات");
            Add(ReportKey.ExpensesBySupplierTotal, "📊 إجمالي المصروفات");

            if (cmbReport.Items.Count > 0)
                cmbReport.SelectedIndex = 0;
        }

        private void SetupFilterLists()
        {
            cmbPaymentMethod.Items.Clear();
            cmbPaymentMethod.Items.AddRange(new object[] {
                "الكل", "Cash", "Bank", "Transfer", "Cheque", "Discount"
            });
            cmbPaymentMethod.SelectedIndex = 0;

            cmbTransactionType.Items.Clear();
            cmbTransactionType.Items.AddRange(new object[] {
                "الكل", "تحصيل من عميل", "خصم عميل", "دفعة مقدمة من عميل",
                "سداد مورد", "دفعة مقدمة لمورد", "سداد مقاول", "تحصيلات أخرى"
            });
            cmbTransactionType.SelectedIndex = 0;
        }

        #endregion

        #region تحميل القوائم

        private void LoadComboBoxData()
        {
            LoadParties("Customer", cmbCustomer, "CustomerName", "-- جميع العملاء --");
            LoadParties("Supplier", cmbSupplier, "SupplierName", "-- جميع الموردين --");
            if (cmbContractor != null)
                LoadContractors();
        }

        private void LoadParties(string partyTypeEn, WinFormsComboBox combo,
                                  string displayField, string defaultText)
        {
            // يجمع من Parties + جدول العملاء/الموردين لضمان الاسم الصحيح
            string query = partyTypeEn == "Customer"
                ? @"SELECT P.PartyID,
                           ISNULL(C.CustomerName, P.PartyName) AS CustomerName
                    FROM dbo.Parties P
                    LEFT JOIN dbo.Customers C ON C.PartyID = P.PartyID
                    WHERE P.PartyType IN ('Customer', N'عميل')
                    ORDER BY CustomerName"
                : @"SELECT P.PartyID,
                           ISNULL(S.SupplierName, P.PartyName) AS SupplierName
                    FROM dbo.Parties P
                    LEFT JOIN dbo.Suppliers S ON S.PartyID = P.PartyID
                    WHERE P.PartyType IN ('Supplier', N'مورد')
                    ORDER BY SupplierName";

            FillComboBox(combo, query, displayField, "PartyID", defaultText);
        }

        private void LoadContractors()
        {
            string query = @"SELECT PartyID, PartyName
                             FROM dbo.Parties
                             WHERE PartyType IN ('Contractor', N'مقاول')
                             ORDER BY PartyName";
            FillComboBox(cmbContractor, query, "PartyName", "PartyID", "-- جميع المقاولين --");
        }

        private void FillComboBox(WinFormsComboBox combo, string query,
                                   string displayMember, string valueMember,
                                   string defaultText = null)
        {
            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var da = new SqlDataAdapter(query, conn))
                {
                    var dt = new DataTable();
                    da.Fill(dt);

                    if (!string.IsNullOrEmpty(defaultText))
                    {
                        var row = dt.NewRow();
                        row[displayMember] = defaultText;
                        row[valueMember] = DBNull.Value;
                        dt.Rows.InsertAt(row, 0);
                    }

                    combo.DisplayMember = displayMember;
                    combo.ValueMember = valueMember;
                    combo.DataSource = dt;

                    if (dt.Rows.Count > 0) combo.SelectedIndex = 0;
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل القائمة", ex);
            }
        }

        #endregion

        #region تحديث الفلاتر

        private void UpdateReportFilters()
        {
            if (cmbReport.SelectedItem == null) return;
            var sel = cmbReport.SelectedItem as ReportItem;
            if (sel == null) return;

            HideAllFilters();
            grpPeriod.Visible = true;

            switch (sel.Key)
            {
                case ReportKey.CustomerStatement:
                    pnlFilterCustomer.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.SupplierStatement:
                    pnlFilterSupplier.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.ContractorStatement:
                    pnlFilterContractor.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.SalesInvoicesDetails:
                    pnlFilterCustomer.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.ExpensesReport:
                    pnlFilterSupplier.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.SalesUnpaidAging:
                    pnlFilterAging.Visible = true;
                    grpPeriod.Visible = false;
                    break;

                case ReportKey.TopSalesItems:
                    pnlFilterTop.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.TransactionsDetailed:
                    pnlFilterTransactions.Visible = true;
                    grpPeriod.Visible = true;
                    break;

                case ReportKey.TodaySales:
                    pnlFilterAging.Visible = true; // يستخدم dtAsOf كـ "تاريخ اليوم"
                    grpPeriod.Visible = false;
                    lblAsOf.Text = "التاريخ:";
                    break;

                case ReportKey.MonthlyComparison:
                    grpPeriod.Visible = false;
                    // يستخدم dtFrom لاستخراج السنة
                    break;

                case ReportKey.BalancesAll:
                case ReportKey.ProfitSimple:
                case ReportKey.SalesSummary:
                case ReportKey.PurchaseSummary:
                case ReportKey.CashFlowDaily:
                    grpPeriod.Visible = true;
                    break;
            }

            lblReportTitle.Text = sel.Title;

            if (!_isLoading)
                RunSelectedReport();
        }

        private void HideAllFilters()
        {
            pnlFilterCustomer.Visible = false;
            pnlFilterSupplier.Visible = false;
            pnlFilterAging.Visible = false;
            pnlFilterTop.Visible = false;
            pnlFilterTransactions.Visible = false;
            pnlFilterContractor.Visible = false;
            grpPeriod.Visible = false;
            lblAsOf.Text = "حتى تاريخ:"; // reset
        }

        #endregion

        #region تشغيل التقرير

        private async void RunSelectedReport()
        {
            if (_isLoading) return;
            var sel = cmbReport.SelectedItem as ReportItem;
            if (sel == null) { ShowWarning("اختر تقريراً"); return; }
            await ExecuteReportAsync(sel.Key);
        }

        private async Task ExecuteReportAsync(ReportKey key)
        {
            _isLoading = true;
            try
            {
                SetControlsEnabled(false);
                ShowProgress(true);
                SetStatusMessage("⏳ جاري تحميل التقرير...", StatusType.Loading);

                _cancellationTokenSource?.Cancel();
                _cancellationTokenSource?.Dispose();
                _cancellationTokenSource = new CancellationTokenSource();

                var p = CollectParameters(key);
                var data = await Task.Run(() => LoadReportData(key, p, _cancellationTokenSource.Token));

                if (_cancellationTokenSource.Token.IsCancellationRequested) return;

                _currentData = data;
                DisplayReportData(data, key);
                UpdateKPIs(data, key);

                int rows = data?.Rows.Count ?? 0;
                SetStatusMessage($"✅ {rows} سجل - آخر تحديث: {DateTime.Now:HH:mm:ss}", StatusType.Success);
            }
            catch (OperationCanceledException)
            {
                SetStatusMessage("⚠️ تم إلغاء العملية", StatusType.Warning);
            }
            catch (Exception ex)
            {
                SetStatusMessage("❌ " + ex.Message, StatusType.Error);
                ShowError("خطأ في التقرير", ex);
            }
            finally
            {
                ShowProgress(false);
                SetControlsEnabled(true);
                _isLoading = false;
            }
        }

        #endregion

        #region جمع المعاملات والتحقق

        private ReportParameters CollectParameters(ReportKey key)
        {
            var p = new ReportParameters
            {
                FromDate = dtFrom.Value.Date,
                ToDate = dtTo.Value.Date,
                AsOfDate = dtAsOf.Value.Date,
                TopCount = (int)numTop.Value,
                CustomerID = GetSelectedID(cmbCustomer),
                SupplierID = GetSelectedID(cmbSupplier),
                ContractorID = (cmbContractor != null) ? GetSelectedID(cmbContractor) : null,
                TransactionType = GetSelectedText(cmbTransactionType),
                PaymentMethod = GetSelectedText(cmbPaymentMethod)
            };

            // التحقق من المتطلبات
            switch (key)
            {
                case ReportKey.CustomerStatement:
                    if (!p.CustomerID.HasValue) throw new Exception("يجب اختيار العميل");
                    break;
                case ReportKey.SupplierStatement:
                    if (!p.SupplierID.HasValue) throw new Exception("يجب اختيار المورد");
                    break;
                case ReportKey.ContractorStatement:
                    if (!p.ContractorID.HasValue) throw new Exception("يجب اختيار المقاول");
                    break;
            }

            return p;
        }

        #endregion

        #region تحميل بيانات التقرير

        private DataTable LoadReportData(ReportKey key, ReportParameters p, CancellationToken ct)
        {
            using (var conn = new SqlConnection(connectionString))
            using (var cmd = conn.CreateCommand())
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 60;
                ConfigureCommand(cmd, key, p);

                ct.ThrowIfCancellationRequested();
                conn.Open();

                using (var da = new SqlDataAdapter(cmd))
                {
                    var ds = new DataSet();
                    da.Fill(ds);

                    // بعض SPs ترجع ResultSet أول (ملخص) وثانٍ (تفصيل)
                    // نأخذ الأكبر أو الأكثر أعمدة
                    if (ds.Tables.Count == 0) return new DataTable();
                    if (ds.Tables.Count == 1) return ds.Tables[0];

                    // لملخص المبيعات والمشتريات: نعرض الجدول الثاني (تفصيل)
                    // بينما الأول يُستخدم للـ KPIs
                    if (key == ReportKey.SalesSummary || key == ReportKey.PurchaseSummary)
                    {
                        // دمج: الجدول الأول للـ KPIs (محفوظ)، الثاني للعرض
                        return ds.Tables[1];
                    }
                    // TodaySales: الجدول الأول للعرض، الثاني للـ KPIs
                    if (key == ReportKey.TodaySales)
                        return ds.Tables[0];

                    return ds.Tables[0];
                }
            }
        }

        private DataTable LoadKPIData(ReportKey key, ReportParameters p)
        {
            // يُستدعى خصيصاً للـ KPIs عند الحاجة
            try
            {
                using (var conn = new SqlConnection(connectionString))
                using (var cmd = conn.CreateCommand())
                {
                    cmd.CommandType = CommandType.StoredProcedure;
                    cmd.CommandTimeout = 30;
                    ConfigureCommand(cmd, key, p);
                    conn.Open();

                    using (var da = new SqlDataAdapter(cmd))
                    {
                        var ds = new DataSet();
                        da.Fill(ds);
                        return ds.Tables.Count > 0 ? ds.Tables[0] : new DataTable();
                    }
                }
            }
            catch { return new DataTable(); }
        }

        private void ConfigureCommand(SqlCommand cmd, ReportKey key, ReportParameters p)
        {
            cmd.Parameters.Clear();

            switch (key)
            {
                case ReportKey.CustomerStatement:
                    cmd.CommandText = "dbo.rpt_CustomerStatement_Enhanced";
                    cmd.Parameters.AddWithValue("@PartyID", p.CustomerID.Value);
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    break;

                case ReportKey.SupplierStatement:
                    cmd.CommandText = "dbo.rpt_SupplierStatement_Enhanced";
                    cmd.Parameters.AddWithValue("@PartyID", p.SupplierID.Value);
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    break;

                case ReportKey.ContractorStatement:
                    cmd.CommandText = "dbo.rpt_ContractorStatement_Enhanced";
                    cmd.Parameters.AddWithValue("@PartyID", p.ContractorID.Value);
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    break;

                case ReportKey.BalancesAll:
                    cmd.CommandText = "dbo.rpt_Balances_All_Enhanced";
                    break;

                case ReportKey.SalesSummary:
                    cmd.CommandText = "dbo.rpt_SalesSummary";
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    break;

                case ReportKey.SalesInvoicesDetails:
                    cmd.CommandText = "dbo.rpt_SalesInvoicesDetails";
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    cmd.Parameters.AddWithValue("@PartyID", (object)p.CustomerID ?? DBNull.Value);
                    break;

                case ReportKey.SalesUnpaidAging:
                    cmd.CommandText = "dbo.rpt_SalesUnpaidAging";
                    cmd.Parameters.AddWithValue("@asOf", p.AsOfDate);
                    break;

                case ReportKey.TopSalesItems:
                    cmd.CommandText = "dbo.rpt_TopSalesItems";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    cmd.Parameters.AddWithValue("@top", p.TopCount);
                    break;

                case ReportKey.CashFlowDaily:
                    cmd.CommandText = "dbo.rpt_CashFlowDaily";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    break;

                case ReportKey.TransactionsDetailed:
                    cmd.CommandText = "dbo.rpt_TransactionsDetailed";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    cmd.Parameters.AddWithValue("@transactionType", (object)p.TransactionType ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@paymentMethod", (object)p.PaymentMethod ?? DBNull.Value);
                    cmd.Parameters.AddWithValue("@partyType", DBNull.Value);
                    cmd.Parameters.AddWithValue("@partyId", DBNull.Value);
                    break;

                case ReportKey.PurchaseSummary:
                    cmd.CommandText = "dbo.rpt_PurchaseSummary";
                    cmd.Parameters.AddWithValue("@FromDate", p.FromDate);
                    cmd.Parameters.AddWithValue("@ToDate", p.ToDate);
                    break;

                case ReportKey.ProfitSimple:
                    cmd.CommandText = "dbo.rpt_ProfitSimple";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    break;

                case ReportKey.ExpensesReport:
                    cmd.CommandText = "dbo.rpt_ExpensesBySupplierTotal";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    break;

                case ReportKey.ExpensesBySupplierTotal:
                    cmd.CommandText = "dbo.rpt_ExpensesBySupplierTotal";
                    cmd.Parameters.AddWithValue("@from", p.FromDate);
                    cmd.Parameters.AddWithValue("@to", p.ToDate);
                    break;

                case ReportKey.TodaySales:
                    cmd.CommandText = "dbo.rpt_TodaySales";
                    cmd.Parameters.AddWithValue("@Date", p.AsOfDate);
                    break;

                case ReportKey.MonthlyComparison:
                    cmd.CommandText = "dbo.rpt_MonthlyComparison";
                    cmd.Parameters.AddWithValue("@Year", p.FromDate.Year);
                    break;

                default:
                    throw new NotSupportedException($"التقرير {key} غير مدعوم");
            }
        }

        #endregion

        #region عرض البيانات وتنسيقها

        private void DisplayReportData(DataTable data, ReportKey key)
        {
            dgvReport.DataSource = data;

            if (data == null || data.Rows.Count == 0)
            {
                SetStatusMessage("ℹ️ لا توجد بيانات في الفترة المحددة", StatusType.Warning);
                return;
            }

            ApplyGridFormatting(key);
        }

        private void ApplyGridFormatting(ReportKey key)
        {
            dgvReport.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.AllCells;
            dgvReport.DefaultCellStyle.SelectionBackColor = Color.FromArgb(45, 80, 22);
            dgvReport.DefaultCellStyle.SelectionForeColor = Color.White;

            // تنسيق جميع أعمدة المال
            string[] moneyColumns = {
                "Total","الإجمالي","الإجمالي قبل الخصم","الخصم","Discount","NetTotal","الصافي",
                "Paid","المدفوع","المحصّل","Remaining","المتبقي","Amount","المبلغ",
                "SalesTotal","إجمالي المبيعات","إجمالي المشتريات","TotalPurchases",
                "PurchasesTotal","ExpensesTotal","NetProfit","هامش الربح التقديري",
                "الوارد","الصادر","الصافي","CashIn","CashOut","Net","GrandTotal",
                "ItemsTotal","قيمة الأصناف","TotalExpenses","إجمالي الخصومات",
                "عليه (مدين)","له (دائن)","الرصيد","إجمالي المحصّل","إجمالي المتبقي",
                "OperationalCosts","إجمالي العمالة","إجمالي الفرز","إجمالي الإشراف","إجمالي النقل",
                "الرصيد التراكمي","مستحق عمالة","مستحق فرز","مستحق إشراف"
            };

            foreach (var col in moneyColumns)
                FormatMoneyColumn(col);

            // تنسيق التواريخ
            string[] dateColumns = { "التاريخ", "InvoiceDate", "TransactionDate", "EntryDate" };
            foreach (var col in dateColumns)
                FormatDateColumn(col);

            // تنسيق خاص لكشف الحساب
            bool isStatement = key == ReportKey.CustomerStatement
                            || key == ReportKey.SupplierStatement
                            || key == ReportKey.ContractorStatement;

            if (isStatement)
                FormatStatementGrid();

            // تنسيق كشف التقادم
            if (key == ReportKey.SalesUnpaidAging)
                FormatAgingGrid();

            // تنسيق الأرصدة
            if (key == ReportKey.BalancesAll)
                FormatBalancesGrid();
        }

        private void FormatStatementGrid()
        {
            dgvReport.RowTemplate.Height = 40;
            dgvReport.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvReport.DefaultCellStyle.Padding = new Padding(5);
            dgvReport.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvReport.ColumnHeadersHeight = 45;
            dgvReport.AlternatingRowsDefaultCellStyle.BackColor = Color.FromArgb(248, 252, 255);
            dgvReport.GridColor = Color.FromArgb(210, 220, 230);
            dgvReport.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            // تلوين الصفوف حسب النوع
            dgvReport.CellFormatting -= StmtGrid_CellFormatting;
            dgvReport.CellFormatting += StmtGrid_CellFormatting;
        }

        private void StmtGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                var row = dgvReport.Rows[e.RowIndex];
                if (row.IsNewRow) return;

                string type = dgvReport.Columns.Contains("نوع العملية")
                    ? row.Cells["نوع العملية"].Value?.ToString() ?? ""
                    : "";

                // الرصيد الافتتاحي والختامي
                if (type.Contains("رصيد"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 253, 230);
                    row.DefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                    return;
                }

                // فواتير: لون أزرق فاتح
                if (type.Contains("فاتورة"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(240, 248, 255);
                    return;
                }

                // تحصيلات/سدادات: لون أخضر فاتح
                if (type.Contains("تحصيل") || type.Contains("سداد") || type.Contains("مدفوع"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(240, 255, 240);
                    return;
                }

                // خصومات/مرتجعات: لون أحمر فاتح
                if (type.Contains("خصم") || type.Contains("مرتجع"))
                {
                    row.DefaultCellStyle.BackColor = Color.FromArgb(255, 245, 245);
                    return;
                }

                // تلوين الرصيد
                if (dgvReport.Columns.Contains("الرصيد"))
                {
                    int ci = dgvReport.Columns["الرصيد"].Index;
                    if (e.ColumnIndex == ci && e.Value != null)
                    {
                        if (decimal.TryParse(e.Value.ToString(), out decimal bal))
                        {
                            e.CellStyle.ForeColor = bal > 0 ? Color.DarkRed
                                                  : bal < 0 ? Color.DarkGreen
                                                  : Color.DarkGray;
                            e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                        }
                    }
                }
            }
            catch { }
        }

        private void FormatAgingGrid()
        {
            dgvReport.CellFormatting -= AgingGrid_CellFormatting;
            dgvReport.CellFormatting += AgingGrid_CellFormatting;
        }

        private void AgingGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                var row = dgvReport.Rows[e.RowIndex];
                if (row.IsNewRow) return;

                string cat = dgvReport.Columns.Contains("فئة التقادم")
                    ? row.Cells["فئة التقادم"].Value?.ToString() ?? "" : "";

                if (cat.Contains("جاري")) row.DefaultCellStyle.BackColor = Color.FromArgb(240, 255, 240);
                else if (cat.Contains("متأخر قليلاً")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 255, 230);
                else if (cat.Contains("متأخر)")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 235, 200);
                else if (cat.Contains("حرج")) row.DefaultCellStyle.BackColor = Color.FromArgb(255, 220, 220);
            }
            catch { }
        }

        private void FormatBalancesGrid()
        {
            dgvReport.CellFormatting -= BalancesGrid_CellFormatting;
            dgvReport.CellFormatting += BalancesGrid_CellFormatting;
        }

        private void BalancesGrid_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                var row = dgvReport.Rows[e.RowIndex];
                if (row.IsNewRow || !dgvReport.Columns.Contains("الرصيد")) return;

                int ci = dgvReport.Columns["الرصيد"].Index;
                if (e.ColumnIndex == ci && e.Value != null &&
                    decimal.TryParse(e.Value.ToString(), out decimal bal))
                {
                    e.CellStyle.ForeColor = bal > 0 ? Color.DarkRed
                                          : bal < 0 ? Color.DarkGreen
                                          : Color.DarkGray;
                    e.CellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
                }
            }
            catch { }
        }

        private void FormatMoneyColumn(string name)
        {
            if (!dgvReport.Columns.Contains(name)) return;
            var col = dgvReport.Columns[name];
            col.DefaultCellStyle.Format = "N2";
            col.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
            col.DefaultCellStyle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        }

        private void FormatDateColumn(string name)
        {
            if (!dgvReport.Columns.Contains(name)) return;
            dgvReport.Columns[name].DefaultCellStyle.Format = "yyyy/MM/dd";
        }

        #endregion

        #region KPIs

        private void UpdateKPIs(DataTable data, ReportKey key)
        {
            ResetKPIs();
            if (data == null || data.Rows.Count == 0) return;

            try
            {
                // للـ KPIs نجلب دائماً السطر الأول (أو الملخص)
                var p = CollectParameters(key);

                switch (key)
                {
                    case ReportKey.CustomerStatement:
                    case ReportKey.SupplierStatement:
                    case ReportKey.ContractorStatement:
                        ShowStatementKPIs(data, key);
                        break;

                    case ReportKey.SalesSummary:
                        ShowSalesSummaryKPIs(p);
                        break;

                    case ReportKey.PurchaseSummary:
                        ShowPurchaseSummaryKPIs(p);
                        break;

                    case ReportKey.ProfitSimple:
                        ShowProfitKPIs(data);
                        break;

                    case ReportKey.CashFlowDaily:
                        ShowCashFlowKPIs(data);
                        break;

                    case ReportKey.SalesUnpaidAging:
                        ShowAgingKPIs(data);
                        break;

                    case ReportKey.TodaySales:
                        ShowTodayKPIs(p);
                        break;

                    case ReportKey.BalancesAll:
                        ShowBalancesKPIs(data);
                        break;
                }
            }
            catch { }
        }

        private void ShowStatementKPIs(DataTable data, ReportKey key)
        {
            // ✅ الأسماء الجديدة الصحيحة
            decimal totalCredit = SumColumn(data, "له (دائن)");    // له = دائن
            decimal totalDebit = SumColumn(data, "عليه (مدين)"); // عليه = مدين

            // آخر قيمة في عمود الرصيد = الرصيد الختامي
            decimal finalBal = 0;
            if (data.Rows.Count > 0)
            {
                var lastRow = data.Rows[data.Rows.Count - 1];
                decimal.TryParse(lastRow["الرصيد"]?.ToString(), out finalBal);
            }

            // العناوين حسب نوع الكشف
            string debitLabel, creditLabel, balLabel;

            if (key == ReportKey.CustomerStatement)
            {
                debitLabel = "إجمالي له (دائن)";    // ما دفعه العميل
                creditLabel = "إجمالي عليه (مدين)";  // فواتير على العميل
                balLabel = "مستحق على العميل";
            }
            else if (key == ReportKey.SupplierStatement)
            {
                debitLabel = "إجمالي عليه (مدين)";  // ما دفعناه للمورد
                creditLabel = "إجمالي له (دائن)";    // فواتير للمورد
                balLabel = "مستحق للمورد";
            }
            else
            {
                debitLabel = "إجمالي عليه (مدين)";
                creditLabel = "إجمالي له (دائن)";
                balLabel = "مستحق للمقاول";
            }

            ShowKPI(creditLabel, totalCredit.ToString("N2"),
                    pnlKPI1, Color.FromArgb(25, 135, 84));

            ShowKPI(debitLabel, totalDebit.ToString("N2"),
                    pnlKPI2, Color.FromArgb(13, 110, 253));

            ShowKPI(balLabel, Math.Abs(finalBal).ToString("N2"),
                    pnlKPI3, finalBal > 0
                        ? Color.FromArgb(220, 53, 69)
                        : Color.FromArgb(25, 135, 84));

            ShowKPI("عدد الحركات",
                    (data.Rows.Count - 1).ToString(), // -1 لاستثناء الرصيد الافتتاحي
                    pnlKPI4,
                    Color.FromArgb(108, 117, 125));
        }

        private void ShowSalesSummaryKPIs(ReportParameters p)
        {
            var kpiData = LoadKPIData(ReportKey.SalesSummary, p);
            if (kpiData.Rows.Count == 0) return;
            var r = kpiData.Rows[0];

            ShowKPI("عدد الفواتير", GetVal(r, "InvoiceCount"), pnlKPI1);
            ShowKPI("قبل الخصم", GetMoney(r, "الإجمالي قبل الخصم"), pnlKPI2, Color.FromArgb(13, 110, 253));
            ShowKPI("صافي المبيعات", GetMoney(r, "SalesTotal"), pnlKPI3, Color.FromArgb(25, 135, 84));
            ShowKPI("المتبقي", GetMoney(r, "إجمالي المتبقي"), pnlKPI4, Color.FromArgb(220, 53, 69));
        }

        private void ShowPurchaseSummaryKPIs(ReportParameters p)
        {
            var kpiData = LoadKPIData(ReportKey.PurchaseSummary, p);
            if (kpiData.Rows.Count == 0) return;
            var r = kpiData.Rows[0];

            ShowKPI("عدد الفواتير", GetVal(r, "PurchaseInvoices"), pnlKPI1);
            ShowKPI("قيمة الأصناف", GetMoney(r, "ItemsTotal"), pnlKPI2, Color.FromArgb(13, 110, 253));
            ShowKPI("تكاليف التشغيل", GetMoney(r, "OperationalCosts"), pnlKPI3, Color.Orange);
            ShowKPI("الإجمالي الكلي", GetMoney(r, "TotalPurchases"), pnlKPI4, Color.FromArgb(220, 53, 69));
        }

        private void ShowProfitKPIs(DataTable data)
        {
            if (data.Rows.Count == 0) return;
            var r = data.Rows[0];
            decimal net = GetDecimal(r, "NetProfit");

            ShowKPI("المبيعات", GetMoney(r, "SalesTotal"), pnlKPI1, Color.FromArgb(25, 135, 84));
            ShowKPI("المشتريات", GetMoney(r, "PurchasesTotal"), pnlKPI2, Color.FromArgb(220, 53, 69));
            ShowKPI("المصروفات", GetMoney(r, "ExpensesTotal"), pnlKPI3, Color.Orange);
            ShowKPI("صافي الربح", net.ToString("N2"), pnlKPI4,
                    net >= 0 ? Color.FromArgb(25, 135, 84) : Color.FromArgb(220, 53, 69));
        }

        private void ShowCashFlowKPIs(DataTable data)
        {
            decimal totalIn = SumColumn(data, "الوارد");
            decimal totalOut = SumColumn(data, "الصادر");
            decimal net = totalIn - totalOut;

            ShowKPI("إجمالي الوارد", totalIn.ToString("N2"), pnlKPI1, Color.FromArgb(25, 135, 84));
            ShowKPI("إجمالي الصادر", totalOut.ToString("N2"), pnlKPI2, Color.FromArgb(220, 53, 69));
            ShowKPI("الصافي", net.ToString("N2"), pnlKPI3,
                    net >= 0 ? Color.FromArgb(25, 135, 84) : Color.FromArgb(220, 53, 69));
        }

        private void ShowAgingKPIs(DataTable data)
        {
            decimal totalOutstanding = SumColumn(data, "المتبقي");
            int criticalCount = 0;

            foreach (DataRow r in data.Rows)
            {
                if (r["فئة التقادم"]?.ToString()?.Contains("حرج") == true)
                    criticalCount++;
            }

            ShowKPI("عدد الفواتير المعلقة", data.Rows.Count.ToString(), pnlKPI1);
            ShowKPI("إجمالي المستحقات", totalOutstanding.ToString("N2"), pnlKPI2, Color.FromArgb(220, 53, 69));
            ShowKPI("فواتير حرجة (>90 يوم)", criticalCount.ToString(), pnlKPI3, Color.DarkRed);
        }

        private void ShowTodayKPIs(ReportParameters p)
        {
            if (_currentData == null || _currentData.Rows.Count == 0) return;
            decimal totalSales = SumColumn(_currentData, "الصافي");
            ShowKPI("عدد فواتير اليوم", _currentData.Rows.Count.ToString(), pnlKPI1);
            ShowKPI("مبيعات اليوم", totalSales.ToString("N2"), pnlKPI2, Color.FromArgb(25, 135, 84));
            ShowKPI("محصّل اليوم", SumColumn(_currentData, "المدفوع").ToString("N2"), pnlKPI3, Color.FromArgb(13, 110, 253));
            ShowKPI("متبقي اليوم", SumColumn(_currentData, "المتبقي").ToString("N2"), pnlKPI4, Color.FromArgb(220, 53, 69));
        }

        private void ShowBalancesKPIs(DataTable data)
        {
            decimal custBal = 0, suppBal = 0, contrBal = 0;
            foreach (DataRow r in data.Rows)
            {
                decimal bal = GetDecimal(r, "الرصيد");
                string tp = r["النوع"]?.ToString() ?? "";
                if (tp == "عميل") custBal += bal;
                if (tp == "مورد") suppBal += bal;
                if (tp == "مقاول") contrBal += bal;
            }

            ShowKPI("مستحق من العملاء", Math.Abs(custBal).ToString("N2"), pnlKPI1, Color.FromArgb(13, 110, 253));
            ShowKPI("مستحق للموردين", Math.Abs(suppBal).ToString("N2"), pnlKPI2, Color.FromArgb(220, 53, 69));
            ShowKPI("مستحق للمقاولين", Math.Abs(contrBal).ToString("N2"), pnlKPI3, Color.Orange);
        }

        private void ShowKPI(string title, string value, Panel panel, Color? color = null)
        {
            panel.Visible = true;
            foreach (Control c in panel.Controls)
            {
                if (c.Name.Contains("Title")) c.Text = title;
                else if (c.Name.Contains("Value"))
                {
                    c.Text = value;
                    c.ForeColor = color ?? Color.FromArgb(45, 80, 22);
                }
            }
        }

        private void ResetKPIs()
        {
            pnlKPI1.Visible = pnlKPI2.Visible = pnlKPI3.Visible = pnlKPI4.Visible = false;
        }

        // helpers
        private string GetVal(DataRow r, string col)
            => r.Table.Columns.Contains(col) ? r[col]?.ToString() ?? "--" : "--";

        private string GetMoney(DataRow r, string col)
            => GetDecimal(r, col).ToString("N2");

        private decimal GetDecimal(DataRow r, string col)
        {
            if (!r.Table.Columns.Contains(col)) return 0;
            var v = r[col];
            if (v == null || v == DBNull.Value) return 0;
            return decimal.TryParse(v.ToString(), out var d) ? d : 0;
        }

        private decimal SumColumn(DataTable dt, string col)
        {
            if (dt == null || !dt.Columns.Contains(col)) return 0;
            decimal s = 0;
            foreach (DataRow r in dt.Rows) s += GetDecimal(r, col);
            return s;
        }

        #endregion

        #region تصدير وطباعة

        private void ExportToCsv()
        {
            if (_currentData == null || _currentData.Rows.Count == 0)
            { ShowWarning("لا توجد بيانات للتصدير"); return; }

            using (var sfd = new SaveFileDialog())
            {
                sfd.Filter = "CSV|*.csv";
                sfd.FileName = $"Report_{(cmbReport.SelectedItem as ReportItem)?.Title.Replace(" ", "_")}_{DateTime.Now:yyyyMMdd}.csv";

                if (sfd.ShowDialog() != DialogResult.OK) return;

                var sb = new StringBuilder("\uFEFF"); // BOM للعربية
                sb.AppendLine(string.Join(",", GetHeaderArray(_currentData)));

                foreach (DataRow row in _currentData.Rows)
                {
                    sb.AppendLine(string.Join(",",
                        Array.ConvertAll(row.ItemArray, v => EscapeCsv(v?.ToString() ?? ""))));
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                ShowSuccess($"✅ تم التصدير:\n{sfd.FileName}");
            }
        }

        private void ExportToExcel()
        {
            // يُصدَّر كـ CSV مع امتداد xlsx مؤقتاً
            ExportToCsv();
        }

        private string[] GetHeaderArray(DataTable dt)
        {
            var arr = new string[dt.Columns.Count];
            for (int i = 0; i < dt.Columns.Count; i++)
                arr[i] = EscapeCsv(dt.Columns[i].ColumnName);
            return arr;
        }

        private string EscapeCsv(string t)
        {
            if (string.IsNullOrEmpty(t)) return "";
            t = t.Replace("\"", "\"\"");
            if (t.Contains(",") || t.Contains("\n") || t.Contains("\""))
                t = $"\"{t}\"";
            return t;
        }

        private void PrintReport()
        {
            try
            {
                if (_currentData == null || _currentData.Rows.Count == 0)
                { ShowWarning("لا توجد بيانات للطباعة"); return; }

                // طباعة مبسطة عبر تصدير HTML مؤقت
                ShowInfo("وظيفة الطباعة قيد التطوير.\nاستخدم تصدير CSV للاستعراض في Excel وطباعته منه.");
            }
            catch (Exception ex) { ShowError("خطأ في الطباعة", ex); }
        }

        #endregion

        #region Auto Refresh & UI

        private void ConfigureAutoRefresh()
        {
            _autoRefreshTimer?.Stop();
            _autoRefreshTimer?.Dispose();
            _autoRefreshTimer = null;

            if (!chkAutoRefresh.Checked)
            { SetStatusMessage("⏸️ التحديث التلقائي متوقف", StatusType.Ready); return; }

            int sec = Math.Max(10, (int)numAutoSeconds.Value);
            _autoRefreshTimer = new System.Windows.Forms.Timer { Interval = sec * 1000 };
            _autoRefreshTimer.Tick += (s, e) => { if (!_isLoading) RunSelectedReport(); };
            _autoRefreshTimer.Start();
            SetStatusMessage($"🔄 تحديث كل {sec} ثانية", StatusType.Ready);
        }

        private void TriggerAutoRefresh()
        {
            if (!chkAutoRefresh.Checked || _isLoading) return;
            RunSelectedReport();
        }

        private void ConfigureControls()
        {
            dgvReport.ReadOnly = true;
            dgvReport.AllowUserToAddRows = false;
            dgvReport.AllowUserToDeleteRows = false;
            dgvReport.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvReport.MultiSelect = true;
            dgvReport.BackgroundColor = Color.White;
            dgvReport.BorderStyle = BorderStyle.None;

            var headerStyle = dgvReport.ColumnHeadersDefaultCellStyle;
            headerStyle.BackColor = Color.FromArgb(30, 60, 30);
            headerStyle.ForeColor = Color.White;
            headerStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);

            dgvReport.ColumnHeadersHeight = 42;
            dgvReport.EnableHeadersVisualStyles = false;
            dgvReport.RowTemplate.Height = 36;
        }

        private void SetControlsEnabled(bool en)
        {
            btnRun.Enabled = en;
            btnRefreshNow.Enabled = en;
            btnExportCsv.Enabled = en;
            btnExportExcel.Enabled = en;
            btnPrint.Enabled = en;
            cmbReport.Enabled = en;
        }

        private void ShowProgress(bool show)
        {
            progressBar.Visible = show;
            progressBar.Style = show ? ProgressBarStyle.Marquee : ProgressBarStyle.Blocks;
        }

        private enum StatusType { Ready, Loading, Success, Warning, Error }

        private void SetStatusMessage(string msg, StatusType t)
        {
            lblStatus.Text = msg;
            lblStatus.ForeColor =
                t == StatusType.Ready ? Color.LightGray :
                t == StatusType.Loading ? Color.Yellow :
                t == StatusType.Success ? Color.LightGreen :
                t == StatusType.Warning ? Color.Orange : Color.Red;
        }

        private int? GetSelectedID(WinFormsComboBox c)
        {
            if (c == null || c.SelectedValue == null || c.SelectedValue == DBNull.Value) return null;
            return int.TryParse(c.SelectedValue.ToString(), out int id) ? id : (int?)null;
        }

        private string GetSelectedText(WinFormsComboBox c)
        {
            if (c == null || c.SelectedItem == null) return null;
            var t = c.SelectedItem.ToString();
            return string.IsNullOrWhiteSpace(t) || t == "الكل" || t.StartsWith("--") ? null : t;
        }

        private void ShowError(string ttl, Exception ex) =>
            MessageBox.Show($"{ttl}:\n\n{ex.Message}", "خطأ",
                MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);

        private void ShowWarning(string msg) =>
            MessageBox.Show(msg, "تنبيه",
                MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);

        private void ShowInfo(string msg) =>
            MessageBox.Show(msg, "معلومة",
                MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);

        private void ShowSuccess(string msg) =>
            MessageBox.Show(msg, "نجح",
                MessageBoxButtons.OK, MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);

        private void frmReports_Load(object sender, EventArgs e) { ConfigureAutoRefresh(); }

        private void frmReports_FormClosing(object sender, FormClosingEventArgs e)
        {
            DataChanged -= OnDataChanged;
            _cancellationTokenSource?.Cancel();
            _cancellationTokenSource?.Dispose();
            _autoRefreshTimer?.Stop();
            _autoRefreshTimer?.Dispose();
        }

        public static void NotifyDataChanged() => DataChanged?.Invoke(null, EventArgs.Empty);

        #endregion

        #region Helper Classes

        private class ReportItem
        {
            public ReportKey Key { get; set; }
            public string Title { get; set; }
            public override string ToString() => Title;
        }

        private class ReportParameters
        {
            public DateTime FromDate { get; set; }
            public DateTime ToDate { get; set; }
            public DateTime AsOfDate { get; set; }
            public int TopCount { get; set; }
            public int? CustomerID { get; set; }
            public int? SupplierID { get; set; }
            public int? ContractorID { get; set; }
            public string TransactionType { get; set; }
            public string PaymentMethod { get; set; }
        }

        #endregion
    }
}