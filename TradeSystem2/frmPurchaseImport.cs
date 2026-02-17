using OfficeOpenXml; // EPPlus 7
using System;
using System.Collections.Generic;
using System.Data;
using System.Data.SqlClient;
using System.Globalization;
using System.IO;
using System.Linq;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmPurchaseImport : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private DataTable _headers;
        private DataTable _items;
        private DataTable _errors;

        // temp header store (first row per BatchKey)
        private class HeaderTemp
        {
            public string BatchKey;
            public DateTime InvoiceDate;
            public int SupplierPartyID;
            public string CarNumber;

            public int? LaborContractorPartyID;
            public decimal LaborCostPerKg;

            public int? SortingContractorPartyID;
            public decimal SortingCost;

            public int? SupervisorContractorPartyID;
            public decimal SupervisorCost;
        }

        private readonly Dictionary<string, HeaderTemp> _tempHeaders =
            new Dictionary<string, HeaderTemp>(StringComparer.OrdinalIgnoreCase);

        public frmPurchaseImport()
        {
            InitializeComponent();
            SetupGrids();

            // EPPlus 7: صحيح
            ExcelPackage.LicenseContext = LicenseContext.NonCommercial;

            SetStatus("جاهز للاستيراد");
        }

        private void SetupGrids()
        {
            dgvHeaders.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvErrors.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvHeaders.ReadOnly = true;
            dgvItems.ReadOnly = true;
            dgvErrors.ReadOnly = true;

            dgvHeaders.AllowUserToAddRows = false;
            dgvItems.AllowUserToAddRows = false;
            dgvErrors.AllowUserToAddRows = false;
        }

        private void btnChooseFile_Click(object sender, EventArgs e)
        {
            using (OpenFileDialog ofd = new OpenFileDialog())
            {
                ofd.Filter = "Excel Files (*.xlsx)|*.xlsx";
                ofd.Title = "اختر ملف Excel";

                if (ofd.ShowDialog() == DialogResult.OK)
                {
                    txtFilePath.Text = ofd.FileName;

                    _headers = null;
                    _items = null;
                    _errors = null;
                    _tempHeaders.Clear();

                    dgvHeaders.DataSource = null;
                    dgvItems.DataSource = null;
                    dgvErrors.DataSource = null;

                    progressBar.Value = 0;
                    SetStatus("تم اختيار الملف. اضغط (تحقق + Preview)");
                }
            }
        }

        private void btnValidate_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureFileSelected();

                progressBar.Value = 0;
                SetStatus("قراءة Excel...");

                ReadExcel_SingleSheet_ToTables(txtFilePath.Text);

                progressBar.Value = 40;
                SetStatus("تحقق من البيانات...");

                _errors = ValidateTables(_headers, _items);

                progressBar.Value = 70;
                SetStatus("عرض Preview...");

                dgvHeaders.DataSource = _headers;
                dgvItems.DataSource = _items;
                dgvErrors.DataSource = _errors;

                progressBar.Value = 100;

                if (_errors.Rows.Count == 0)
                    SetStatus($"✅ جاهز للاستيراد: فواتير={_headers.Rows.Count}, أصناف={_items.Rows.Count}");
                else
                    SetStatus($"⚠ يوجد أخطاء: {_errors.Rows.Count} — راجع جدول الأخطاء أسفل");
            }
            catch (Exception ex)
            {
                ShowError("خطأ في التحقق/القراءة: " + ex.Message);
            }
        }

        private void btnImport_Click(object sender, EventArgs e)
        {
            try
            {
                EnsureFileSelected();

                if (_headers == null || _items == null)
                    throw new Exception("نفّذ (تحقق + Preview) أولاً.");

                if (_errors != null && _errors.Rows.Count > 0)
                    throw new Exception("لا يمكن الاستيراد لأن هناك أخطاء. أصلحها أولاً ثم أعد المحاولة.");

                progressBar.Value = 0;
                SetStatus("بدء الاستيراد إلى قاعدة البيانات...");

                ImportToDatabase(_headers, _items);

                progressBar.Value = 100;
                SetStatus("✅ تم الاستيراد بنجاح");

                MessageBox.Show("تم الاستيراد بنجاح ✅", "استيراد المشتريات",
                    MessageBoxButtons.OK, MessageBoxIcon.Information,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الاستيراد: " + ex.Message);
            }
        }

        private void EnsureFileSelected()
        {
            if (string.IsNullOrWhiteSpace(txtFilePath.Text) || !File.Exists(txtFilePath.Text))
                throw new Exception("اختر ملف Excel صحيح أولاً.");
        }

        // =========================================================
        // ✅ Excel Reading (Single Sheet: PurchaseInvoices)
        // =========================================================
        private void ReadExcel_SingleSheet_ToTables(string filePath)
        {
            _headers = CreateHeadersDataTable();
            _items = CreateItemsDataTable();
            _tempHeaders.Clear();

            var parties = LoadPartiesCache();

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var ws = package.Workbook.Worksheets["PurchaseInvoices"];
                if (ws == null)
                    throw new Exception("Sheet 'PurchaseInvoices' غير موجود. (تأكد من الاسم)");

                int lastRow = ws.Dimension?.End.Row ?? 0;
                int lastCol = ws.Dimension?.End.Column ?? 0;

                if (lastRow < 2)
                    throw new Exception("الشيت لا يحتوي بيانات.");

                // Map columns by header names (row 1)
                var colMap = BuildColumnMap(ws, lastCol);

                // Required columns
                string[] required =
                {
                    "BatchKey","InvoiceDate","SupplierName","ItemCode","Weight","Price"
                };

                var missing = required.Where(r => !colMap.ContainsKey(r)).ToList();
                if (missing.Count > 0)
                    throw new Exception("أعمدة ناقصة في الشيت: " + string.Join(", ", missing));

                for (int r = 2; r <= lastRow; r++)
                {
                    string batchKey = GetText(ws.Cells[r, colMap["BatchKey"]].Value);
                    if (string.IsNullOrWhiteSpace(batchKey)) continue;
                    batchKey = batchKey.Trim();

                    DateTime invoiceDate = GetDate(ws.Cells[r, colMap["InvoiceDate"]].Value);

                    string supplierName = GetText(ws.Cells[r, colMap["SupplierName"]].Value);

                    string carNumber = colMap.ContainsKey("CarNumber")
                        ? GetText(ws.Cells[r, colMap["CarNumber"]].Value)
                        : "";

                    int itemCode = GetInt(ws.Cells[r, colMap["ItemCode"]].Value);

                    string itemName = colMap.ContainsKey("ItemName")
                        ? GetText(ws.Cells[r, colMap["ItemName"]].Value)
                        : "";

                    decimal weight = GetDecimal(ws.Cells[r, colMap["Weight"]].Value);
                    decimal price = GetDecimal(ws.Cells[r, colMap["Price"]].Value);

                    decimal disc = colMap.ContainsKey("DiscountPercent")
                        ? GetDecimal(ws.Cells[r, colMap["DiscountPercent"]].Value)
                        : 0m;

                    string laborName = colMap.ContainsKey("LaborContractorName")
                        ? GetText(ws.Cells[r, colMap["LaborContractorName"]].Value)
                        : "";

                    decimal laborCostPerKg = colMap.ContainsKey("LaborCostPerKg")
                        ? GetDecimal(ws.Cells[r, colMap["LaborCostPerKg"]].Value)
                        : 0m;

                    string sortingName = colMap.ContainsKey("SortingContractorName")
                        ? GetText(ws.Cells[r, colMap["SortingContractorName"]].Value)
                        : "";

                    decimal sortingCost = colMap.ContainsKey("SortingCost")
                        ? GetDecimal(ws.Cells[r, colMap["SortingCost"]].Value)
                        : 0m;

                    string supervisorName = colMap.ContainsKey("SupervisorName")
                        ? GetText(ws.Cells[r, colMap["SupervisorName"]].Value)
                        : "";

                    decimal supervisorCost = colMap.ContainsKey("SupervisorCost")
                        ? GetDecimal(ws.Cells[r, colMap["SupervisorCost"]].Value)
                        : 0m;

                    // Add item row
                    int rowNo = _items.Rows.Count + 1;
                    decimal totalAfter = CalcTotalAfterDiscount(weight, price, disc);

                    _items.Rows.Add(batchKey, rowNo, itemCode, itemName, weight, price, disc, totalAfter);

                    // Add header temp (first occurrence only)
                    if (!_tempHeaders.ContainsKey(batchKey))
                    {
                        var h = new HeaderTemp
                        {
                            BatchKey = batchKey,
                            InvoiceDate = invoiceDate,
                            SupplierPartyID = ResolveParty(parties, supplierName, "Supplier", $"BatchKey={batchKey}"),
                            CarNumber = carNumber,

                            LaborContractorPartyID = ResolvePartyNullable(parties, laborName, "Contractor", $"BatchKey={batchKey}"),
                            LaborCostPerKg = laborCostPerKg,

                            SortingContractorPartyID = ResolvePartyNullable(parties, sortingName, "Contractor", $"BatchKey={batchKey}"),
                            SortingCost = sortingCost,

                            SupervisorContractorPartyID = ResolvePartyNullable(parties, supervisorName, "Contractor", $"BatchKey={batchKey}"),
                            SupervisorCost = supervisorCost
                        };

                        _tempHeaders.Add(batchKey, h);
                    }
                }
            }

            // Build headers table from temp
            foreach (var h in _tempHeaders.Values.OrderBy(x => x.BatchKey))
            {
                _headers.Rows.Add(
                    h.BatchKey,
                    h.InvoiceDate,
                    h.SupplierPartyID,
                    NullIfEmpty(h.CarNumber),

                    (object)h.LaborContractorPartyID ?? DBNull.Value,
                    h.LaborCostPerKg,

                    (object)h.SortingContractorPartyID ?? DBNull.Value,
                    h.SortingCost,

                    (object)h.SupervisorContractorPartyID ?? DBNull.Value,
                    h.SupervisorCost
                );
            }

            if (_headers.Rows.Count == 0)
                throw new Exception("لم يتم تكوين Headers. تأكد من وجود BatchKey.");
        }

        private Dictionary<string, int> BuildColumnMap(ExcelWorksheet ws, int lastCol)
        {
            var map = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);
            for (int c = 1; c <= lastCol; c++)
            {
                string name = GetText(ws.Cells[1, c].Value);
                if (string.IsNullOrWhiteSpace(name)) continue;
                if (!map.ContainsKey(name.Trim()))
                    map.Add(name.Trim(), c);
            }
            return map;
        }

        private Dictionary<string, (int id, string type)> LoadPartiesCache()
        {
            var dict = new Dictionary<string, (int id, string type)>(StringComparer.OrdinalIgnoreCase);

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("SELECT PartyID, PartyName, PartyType FROM dbo.Parties", con))
            {
                con.Open();
                using (var rd = cmd.ExecuteReader())
                {
                    while (rd.Read())
                    {
                        int id = rd.GetInt32(0);
                        string name = rd.IsDBNull(1) ? "" : rd.GetString(1).Trim();
                        string type = rd.IsDBNull(2) ? "" : rd.GetString(2).Trim();

                        if (string.IsNullOrWhiteSpace(name)) continue;
                        if (!dict.ContainsKey(name))
                            dict.Add(name, (id, type));
                    }
                }
            }

            return dict;
        }

        private int ResolveParty(Dictionary<string, (int id, string type)> parties, string name, string expectedType, string ctx)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0)
                throw new Exception($"{expectedType} Name فارغ ({ctx})");

            if (!parties.TryGetValue(name, out var p))
                throw new Exception($"الاسم غير موجود في Parties: {name} ({ctx})");

            if (!string.Equals(p.type, expectedType, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"PartyType للـ {name} ليس {expectedType} ({ctx})");

            return p.id;
        }

        private int? ResolvePartyNullable(Dictionary<string, (int id, string type)> parties, string name, string expectedType, string ctx)
        {
            name = (name ?? "").Trim();
            if (name.Length == 0) return null;

            if (!parties.TryGetValue(name, out var p))
                throw new Exception($"الاسم غير موجود في Parties: {name} ({ctx})");

            if (!string.Equals(p.type, expectedType, StringComparison.OrdinalIgnoreCase))
                throw new Exception($"PartyType للـ {name} ليس {expectedType} ({ctx})");

            return p.id;
        }

        private decimal CalcTotalAfterDiscount(decimal weight, decimal price, decimal discPercent)
        {
            decimal total = weight * price;
            decimal disc = total * (discPercent / 100m);
            return total - disc;
        }

        // =========================================================
        // ✅ Validation
        // =========================================================
        private DataTable ValidateTables(DataTable headers, DataTable items)
        {
            DataTable err = new DataTable();
            err.Columns.Add("BatchKey", typeof(string));
            err.Columns.Add("RowNo", typeof(int));
            err.Columns.Add("ErrorMessage", typeof(string));

            if (headers.Rows.Count == 0)
                err.Rows.Add("", 0, "لا توجد أي فواتير (Header).");

            if (items.Rows.Count == 0)
                err.Rows.Add("", 0, "لا توجد أصناف (Items).");

            // BatchKey unique في headers
            var dup = headers.AsEnumerable()
                .GroupBy(x => x.Field<string>("BatchKey"))
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            foreach (var k in dup)
                err.Rows.Add(k, 0, "BatchKey مكرر في Headers.");

            // لكل Header لازم Item واحد على الأقل
            foreach (DataRow h in headers.Rows)
            {
                string k = Convert.ToString(h["BatchKey"]);
                bool hasAny = items.AsEnumerable().Any(x =>
                    string.Equals(x.Field<string>("BatchKey"), k, StringComparison.OrdinalIgnoreCase));
                if (!hasAny)
                    err.Rows.Add(k, 0, "هذه الفاتورة لا تحتوي Items.");
            }

            // تحقق أساسي من items
            foreach (DataRow row in items.Rows)
            {
                string k = Convert.ToString(row["BatchKey"]);
                int rowNo = Convert.ToInt32(row["RowNo"]);

                if (Convert.ToInt32(row["ItemCode"]) <= 0)
                    err.Rows.Add(k, rowNo, "ItemCode غير صحيح.");

                if (Convert.ToDecimal(row["Weight"]) <= 0)
                    err.Rows.Add(k, rowNo, "Weight يجب أن يكون > 0.");

                if (Convert.ToDecimal(row["Price"]) <= 0)
                    err.Rows.Add(k, rowNo, "Price يجب أن يكون > 0.");
            }

            return err;
        }

        // =========================================================
        // ✅ DB Import
        // =========================================================
        private void ImportToDatabase(DataTable headers, DataTable items)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("dbo.ImportPurchaseInvoicesBatch", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;

                var pH = cmd.Parameters.AddWithValue("@Headers", headers);
                pH.SqlDbType = SqlDbType.Structured;
                pH.TypeName = "dbo.PurchaseInvoiceHeaderTVP";

                var pI = cmd.Parameters.AddWithValue("@Items", items);
                pI.SqlDbType = SqlDbType.Structured;
                pI.TypeName = "dbo.PurchaseItemTVP";

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =========================================================
        // ✅ TVP Schemas (must match SQL types)
        // =========================================================
        private DataTable CreateHeadersDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BatchKey", typeof(string));
            dt.Columns.Add("InvoiceDate", typeof(DateTime));
            dt.Columns.Add("SupplierPartyID", typeof(int));
            dt.Columns.Add("CarNumber", typeof(string));

            dt.Columns.Add("LaborContractorPartyID", typeof(int));
            dt.Columns.Add("LaborCostPerKg", typeof(decimal));

            dt.Columns.Add("SortingContractorPartyID", typeof(int));
            dt.Columns.Add("SortingCost", typeof(decimal));

            dt.Columns.Add("SupervisorContractorPartyID", typeof(int));
            dt.Columns.Add("SupervisorCost", typeof(decimal));

            return dt;
        }

        private DataTable CreateItemsDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BatchKey", typeof(string));
            dt.Columns.Add("RowNo", typeof(int));

            dt.Columns.Add("ItemCode", typeof(int));
            dt.Columns.Add("ItemName", typeof(string));

            dt.Columns.Add("Weight", typeof(decimal));
            dt.Columns.Add("Price", typeof(decimal));
            dt.Columns.Add("DiscountPercent", typeof(decimal));
            dt.Columns.Add("TotalAfterDiscount", typeof(decimal));

            return dt;
        }

        // =========================================================
        // Helpers
        // =========================================================
        private void SetStatus(string s) => lblStatus.Text = s;

        private void ShowError(string message)
        {
            MessageBox.Show(message, "استيراد المشتريات", MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            SetStatus("❌ " + message);
        }

        private static object NullIfEmpty(string s) => string.IsNullOrWhiteSpace(s) ? DBNull.Value : (object)s;

        private static string GetText(object v) => v == null ? "" : Convert.ToString(v)?.Trim() ?? "";

        private static int GetInt(object v)
        {
            if (v == null) return 0;
            var s = Convert.ToString(v)?.Trim() ?? "";
            int.TryParse(s, out int x);
            return x;
        }

        private static decimal GetDecimal(object v)
        {
            if (v == null) return 0m;
            var s = Convert.ToString(v)?.Trim() ?? "0";

            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal x)) return x;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out x)) return x;

            return 0m;
        }

        private static DateTime GetDate(object v)
        {
            if (v == null) return DateTime.Today;

            if (v is DateTime dt) return dt.Date;

            string s = Convert.ToString(v)?.Trim() ?? "";
            if (DateTime.TryParse(s, CultureInfo.CurrentCulture, DateTimeStyles.None, out DateTime d1)) return d1.Date;
            if (DateTime.TryParse(s, CultureInfo.InvariantCulture, DateTimeStyles.None, out DateTime d2)) return d2.Date;

            return DateTime.Today;
        }
    }
}