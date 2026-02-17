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
    public partial class frmSalesImport : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private DataTable _headers;
        private DataTable _items;
        private DataTable _errors;

        private class HeaderTemp
        {
            public string BatchKey;
            public DateTime InvoiceDate;
            public int CustomerPartyID;
            public string CarNumber;
            public decimal Paid;
            public decimal DamagedQty; // sum damaged for invoice (optional)
        }

        private readonly Dictionary<string, HeaderTemp> _tempHeaders =
            new Dictionary<string, HeaderTemp>(StringComparer.OrdinalIgnoreCase);

        public frmSalesImport()
        {
            InitializeComponent();
            SetupGrids();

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

                // ✅ منع الاستيراد أكثر من مرة (قبل ما ندخل SQL)
                EnsureNotImportedBefore(_headers);

                progressBar.Value = 0;
                SetStatus("بدء الاستيراد إلى قاعدة البيانات...");

                ImportToDatabase(_headers, _items);

                progressBar.Value = 100;
                SetStatus("✅ تم استيراد المبيعات بنجاح");

                MessageBox.Show("تم الاستيراد بنجاح ✅", "استيراد المبيعات",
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
        // Excel Reading
        // =========================================================
        private void ReadExcel_SingleSheet_ToTables(string filePath)
        {
            _headers = CreateHeadersDataTable();
            _items = CreateItemsDataTable();
            _tempHeaders.Clear();

            var parties = LoadPartiesCache(); // Parties (Customers)

            using (var package = new ExcelPackage(new FileInfo(filePath)))
            {
                var ws = package.Workbook.Worksheets["SalesInvoices"];
                if (ws == null)
                    throw new Exception("Sheet 'SalesInvoices' غير موجود. (تأكد من الاسم)");

                int lastRow = ws.Dimension?.End.Row ?? 0;
                int lastCol = ws.Dimension?.End.Column ?? 0;

                if (lastRow < 2)
                    throw new Exception("الشيت لا يحتوي بيانات.");

                var colMap = BuildColumnMap(ws, lastCol);

                // Required columns
                string[] required =
                {
                    "BatchKey","InvoiceDate","CustomerName","ItemCode","Weight","Price"
                };

                var missing = required.Where(r => !colMap.ContainsKey(r)).ToList();
                if (missing.Count > 0)
                    throw new Exception("أعمدة ناقصة في الشيت: " + string.Join(", ", missing));

                bool hasDamaged = colMap.ContainsKey("DamagedQty");
                bool hasPaid = colMap.ContainsKey("Paid");

                // rowNo per BatchKey (أفضل من رقم عالمي)
                var rowNoByBatch = new Dictionary<string, int>(StringComparer.OrdinalIgnoreCase);

                for (int r = 2; r <= lastRow; r++)
                {
                    string batchKey = GetText(ws.Cells[r, colMap["BatchKey"]].Value);
                    if (string.IsNullOrWhiteSpace(batchKey)) continue;
                    batchKey = batchKey.Trim();

                    DateTime invoiceDate = GetDate(ws.Cells[r, colMap["InvoiceDate"]].Value);

                    string customerName = GetText(ws.Cells[r, colMap["CustomerName"]].Value);
                    int customerPartyId = ResolveParty(parties, customerName, "Customer", $"BatchKey={batchKey}");

                    string carNumber = colMap.ContainsKey("CarNumber")
                        ? GetText(ws.Cells[r, colMap["CarNumber"]].Value)
                        : "";

                    int itemCode = GetInt(ws.Cells[r, colMap["ItemCode"]].Value);

                    string itemName = colMap.ContainsKey("ItemName")
                        ? GetText(ws.Cells[r, colMap["ItemName"]].Value)
                        : "";

                    decimal weight = GetDecimal(ws.Cells[r, colMap["Weight"]].Value);
                    decimal price = GetDecimal(ws.Cells[r, colMap["Price"]].Value);

                    decimal damagedQty = hasDamaged
                        ? GetDecimal(ws.Cells[r, colMap["DamagedQty"]].Value)
                        : 0m;

                    decimal paid = hasPaid
                        ? GetDecimal(ws.Cells[r, colMap["Paid"]].Value)
                        : 0m;

                    decimal discPercent = colMap.ContainsKey("DiscountPercent")
                        ? GetDecimal(ws.Cells[r, colMap["DiscountPercent"]].Value)
                        : 0m;

                    // rowNo per invoice
                    if (!rowNoByBatch.ContainsKey(batchKey))
                        rowNoByBatch[batchKey] = 0;
                    rowNoByBatch[batchKey]++;
                    int rowNo = rowNoByBatch[batchKey];

                    // TotalAfterDiscount based on damaged
                    decimal totalAfter = CalcTotalAfterDamaged(weight, price, damagedQty);

                    // ✅✅ أهم سطر: ترتيب الإضافة مطابق للـ TVP
                    // TVP: BatchKey, RowNo, ItemCode, ItemName, Weight, Price, DamagedQty, DiscountPercent, TotalAfterDiscount
                    _items.Rows.Add(batchKey, rowNo, itemCode, itemName, weight, price, damagedQty, discPercent, totalAfter);

                    if (!_tempHeaders.ContainsKey(batchKey))
                    {
                        _tempHeaders.Add(batchKey, new HeaderTemp
                        {
                            BatchKey = batchKey,
                            InvoiceDate = invoiceDate,
                            CustomerPartyID = customerPartyId,
                            CarNumber = carNumber,
                            Paid = paid,
                            DamagedQty = 0m
                        });
                    }

                    _tempHeaders[batchKey].DamagedQty += damagedQty;

                    if (_tempHeaders[batchKey].Paid == 0m && paid != 0m)
                        _tempHeaders[batchKey].Paid = paid;
                }
            }

            foreach (var h in _tempHeaders.Values.OrderBy(x => x.BatchKey))
            {
                _headers.Rows.Add(
                    h.BatchKey,
                    h.InvoiceDate,
                    h.CustomerPartyID,
                    NullIfEmpty(h.CarNumber),
                    h.DamagedQty,
                    h.Paid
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

        private decimal CalcTotalAfterDamaged(decimal weight, decimal price, decimal damagedQty)
        {
            if (damagedQty < 0) damagedQty = 0;
            if (damagedQty > weight) damagedQty = weight;
            return (weight - damagedQty) * price;
        }

        // =========================================================
        // Validation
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

            // BatchKey unique in headers
            var dup = headers.AsEnumerable()
                .GroupBy(x => x.Field<string>("BatchKey"))
                .Where(g => g.Count() > 1)
                .Select(g => g.Key)
                .ToList();

            foreach (var k in dup)
                err.Rows.Add(k, 0, "BatchKey مكرر في Headers.");

            // each header must have items
            foreach (DataRow h in headers.Rows)
            {
                string k = Convert.ToString(h["BatchKey"]);
                bool hasAny = items.AsEnumerable().Any(x => string.Equals(x.Field<string>("BatchKey"), k, StringComparison.OrdinalIgnoreCase));
                if (!hasAny)
                    err.Rows.Add(k, 0, "هذه الفاتورة لا تحتوي Items.");
            }

            foreach (DataRow row in items.Rows)
            {
                string k = Convert.ToString(row["BatchKey"]);
                int rowNo = Convert.ToInt32(row["RowNo"]);

                if (Convert.ToInt32(row["ItemCode"]) <= 0)
                    err.Rows.Add(k, rowNo, "ItemCode غير صحيح.");

                decimal w = Convert.ToDecimal(row["Weight"]);
                decimal p = Convert.ToDecimal(row["Price"]);
                decimal d = Convert.ToDecimal(row["DamagedQty"]);

                if (w <= 0) err.Rows.Add(k, rowNo, "Weight يجب أن يكون > 0.");
                if (p <= 0) err.Rows.Add(k, rowNo, "Price يجب أن يكون > 0.");
                if (d < 0) err.Rows.Add(k, rowNo, "DamagedQty لا يمكن أن يكون سالب.");
                if (d > w) err.Rows.Add(k, rowNo, "DamagedQty لا يمكن أن يكون أكبر من Weight.");
            }

            return err;
        }

        // =========================================================
        // Prevent duplicate import (App-level)
        // =========================================================
        private void EnsureNotImportedBefore(DataTable headers)
        {
            var keys = headers.AsEnumerable()
                .Select(r => r.Field<string>("BatchKey"))
                .Where(s => !string.IsNullOrWhiteSpace(s))
                .Distinct(StringComparer.OrdinalIgnoreCase)
                .ToList();

            if (keys.Count == 0) return;

            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand(@"
                SELECT TOP 1 ImportBatchKey
                FROM dbo.SalesInvoices
                WHERE ImportBatchKey IN (" + string.Join(",", keys.Select((k, i) => "@k" + i)) + @")", con))
            {
                for (int i = 0; i < keys.Count; i++)
                    cmd.Parameters.AddWithValue("@k" + i, keys[i]);

                con.Open();
                var exists = cmd.ExecuteScalar();
                if (exists != null && exists != DBNull.Value)
                    throw new Exception("هذه الفاتورة/الدفعة تم استيرادها من قبل (BatchKey): " + Convert.ToString(exists));
            }
        }

        // =========================================================
        // DB Import
        // =========================================================
        private void ImportToDatabase(DataTable headers, DataTable items)
        {
            using (SqlConnection con = new SqlConnection(cs))
            using (SqlCommand cmd = new SqlCommand("dbo.ImportSalesInvoicesBatch", con))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.CommandTimeout = 0;

                var pH = cmd.Parameters.AddWithValue("@Headers", headers);
                pH.SqlDbType = SqlDbType.Structured;
                pH.TypeName = "dbo.SalesInvoiceHeaderTVP";

                var pI = cmd.Parameters.AddWithValue("@Items", items);
                pI.SqlDbType = SqlDbType.Structured;
                pI.TypeName = "dbo.SalesItemTVP";

                con.Open();
                cmd.ExecuteNonQuery();
            }
        }

        // =========================================================
        // TVP Schemas (must match SQL types EXACT order)
        // =========================================================
        private DataTable CreateHeadersDataTable()
        {
            DataTable dt = new DataTable();
            dt.Columns.Add("BatchKey", typeof(string));
            dt.Columns.Add("InvoiceDate", typeof(DateTime));
            dt.Columns.Add("CustomerPartyID", typeof(int));
            dt.Columns.Add("CarNumber", typeof(string));
            dt.Columns.Add("DamagedQty", typeof(decimal));
            dt.Columns.Add("Paid", typeof(decimal));
            return dt;
        }

        private DataTable CreateItemsDataTable()
        {
            // ✅✅ مطابق لترتيب dbo.SalesItemTVP عندك
            DataTable dt = new DataTable();
            dt.Columns.Add("BatchKey", typeof(string));              // 1
            dt.Columns.Add("RowNo", typeof(int));                    // 2
            dt.Columns.Add("ItemCode", typeof(int));                 // 3
            dt.Columns.Add("ItemName", typeof(string));              // 4
            dt.Columns.Add("Weight", typeof(decimal));               // 5
            dt.Columns.Add("Price", typeof(decimal));                // 6
            dt.Columns.Add("DamagedQty", typeof(decimal));           // 7
            dt.Columns.Add("DiscountPercent", typeof(decimal));       // 8
            dt.Columns.Add("TotalAfterDiscount", typeof(decimal));    // 9
            return dt;
        }

        // =========================================================
        // Helpers
        // =========================================================
        private void SetStatus(string s) => lblStatus.Text = s;

        private void ShowError(string message)
        {
            MessageBox.Show(message, "استيراد المبيعات", MessageBoxButtons.OK, MessageBoxIcon.Error,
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