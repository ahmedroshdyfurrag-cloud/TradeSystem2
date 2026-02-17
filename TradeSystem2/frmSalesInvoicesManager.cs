using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmSalesInvoicesManager : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";
        private DataTable currentData;

        public frmSalesInvoicesManager()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;

            LoadInvoices();
            FormatDataGridView();

            txtSearch.TextChanged += (s, e) => FilterInvoices();
            dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
        }

        private static decimal SafeDecimal(object value)
        {
            if (value == null || value == DBNull.Value) return 0m;
            return Convert.ToDecimal(value);
        }

        private static string SafeString(object value)
        {
            return value == null || value == DBNull.Value ? "" : value.ToString();
        }

        private void FormatDataGridView()
        {
            dgvInvoices.BackgroundColor = Color.White;
            dgvInvoices.BorderStyle = BorderStyle.None;
            dgvInvoices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvInvoices.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvInvoices.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvInvoices.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvInvoices.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInvoices.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvInvoices.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInvoices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvInvoices.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvInvoices.ColumnHeadersHeight = 45;
            dgvInvoices.RowTemplate.Height = 40;
            dgvInvoices.EnableHeadersVisualStyles = false;
            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            if (dgvInvoices.Columns.Count == 0) return;

            if (dgvInvoices.Columns["InvoiceID"] != null) dgvInvoices.Columns["InvoiceID"].HeaderText = "رقم الفاتورة";
            if (dgvInvoices.Columns["InvoiceDate"] != null) dgvInvoices.Columns["InvoiceDate"].HeaderText = "التاريخ";
            if (dgvInvoices.Columns["PartyID"] != null) dgvInvoices.Columns["PartyID"].HeaderText = "رقم العميل";
            if (dgvInvoices.Columns["CustomerName"] != null) dgvInvoices.Columns["CustomerName"].HeaderText = "اسم العميل";

            if (dgvInvoices.Columns["Total"] != null) dgvInvoices.Columns["Total"].HeaderText = "الإجمالي";
            if (dgvInvoices.Columns["PaidAmount"] != null) dgvInvoices.Columns["PaidAmount"].HeaderText = "المدفوع";
            if (dgvInvoices.Columns["DiscountAmount"] != null) dgvInvoices.Columns["DiscountAmount"].HeaderText = "الخصم";
            if (dgvInvoices.Columns["Remaining"] != null) dgvInvoices.Columns["Remaining"].HeaderText = "المتبقي";

            if (dgvInvoices.Columns["InvoiceID"] != null) dgvInvoices.Columns["InvoiceID"].Width = 100;
            if (dgvInvoices.Columns["InvoiceDate"] != null) dgvInvoices.Columns["InvoiceDate"].Width = 150;
            if (dgvInvoices.Columns["PartyID"] != null) dgvInvoices.Columns["PartyID"].Width = 120;

            if (dgvInvoices.Columns["Total"] != null) dgvInvoices.Columns["Total"].DefaultCellStyle.Format = "N2";
            if (dgvInvoices.Columns["PaidAmount"] != null) dgvInvoices.Columns["PaidAmount"].DefaultCellStyle.Format = "N2";
            if (dgvInvoices.Columns["DiscountAmount"] != null) dgvInvoices.Columns["DiscountAmount"].DefaultCellStyle.Format = "N2";
            if (dgvInvoices.Columns["Remaining"] != null) dgvInvoices.Columns["Remaining"].DefaultCellStyle.Format = "N2";

            // امن ضد DBNull
            dgvInvoices.CellFormatting -= DgvInvoices_CellFormatting;
            dgvInvoices.CellFormatting += DgvInvoices_CellFormatting;
        }

        private void DgvInvoices_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (dgvInvoices.Columns.Count == 0) return;

            var col = dgvInvoices.Columns[e.ColumnIndex];
            if (col == null) return;

            if (col.Name == "Remaining")
            {
                decimal remaining = 0m;
                if (e.Value != null && e.Value != DBNull.Value)
                    remaining = Convert.ToDecimal(e.Value);

                if (remaining > 0)
                    e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                else
                    e.CellStyle.ForeColor = Color.FromArgb(40, 167, 69);
            }
        }

        private void LoadInvoices()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    // ملاحظة مهمة:
                    // يعتمد هذا على وجود (InvoiceType, InvoiceID) داخل dbo.FinancialTransactions
                    // TransactionType: (تحصيل من عميل) و (خصم عميل)
                    string query = @"
SELECT 
    SI.InvoiceID AS [InvoiceID],
    SI.InvoiceDate AS [InvoiceDate],
    SI.PartyID AS [PartyID],
    C.CustomerName AS [CustomerName],
    ISNULL(SI.Total,0) AS [Total],
    ISNULL(P.PaidAmount,0) AS [PaidAmount],
    ISNULL(D.DiscountAmount,0) AS [DiscountAmount],
    ISNULL(SI.Total,0) 
        - ISNULL(P.PaidAmount,0) 
        - ISNULL(D.DiscountAmount,0) AS [Remaining]
FROM SalesInvoices SI
LEFT JOIN Customers C ON SI.PartyID = C.PartyID
OUTER APPLY (
    SELECT SUM(FT.Amount) AS PaidAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'تحصيل من عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) P
OUTER APPLY (
    SELECT SUM(FT.Amount) AS DiscountAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'خصم عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) D
ORDER BY SI.InvoiceID DESC;
";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    currentData = new DataTable();
                    da.Fill(currentData);

                    dgvInvoices.DataSource = currentData;

                    FormatDataGridView();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل الفواتير", ex.Message);
            }
        }

        private void FilterInvoices()
        {
            if (currentData == null) return;

            try
            {
                string searchText = txtSearch.Text.Trim();
                DataView dv = currentData.DefaultView;

                if (string.IsNullOrEmpty(searchText))
                {
                    dv.RowFilter = "";
                }
                else
                {
                    // CustomerName بدل [اسم العميل]
                    dv.RowFilter =
                        $"Convert(InvoiceID, 'System.String') LIKE '%{searchText}%' OR " +
                        $"Convert(PartyID, 'System.String') LIKE '%{searchText}%' OR " +
                        $"CustomerName LIKE '%{searchText}%'";
                }

                UpdateStatistics();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في البحث", ex.Message);
            }
        }

        private void btnSearch_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
SELECT 
    SI.InvoiceID AS [InvoiceID],
    SI.InvoiceDate AS [InvoiceDate],
    SI.PartyID AS [PartyID],
    C.CustomerName AS [CustomerName],
    ISNULL(SI.Total,0) AS [Total],
    ISNULL(P.PaidAmount,0) AS [PaidAmount],
    ISNULL(D.DiscountAmount,0) AS [DiscountAmount],
    ISNULL(SI.Total,0) 
        - ISNULL(P.PaidAmount,0) 
        - ISNULL(D.DiscountAmount,0) AS [Remaining]
FROM SalesInvoices SI
LEFT JOIN Customers C ON SI.PartyID = C.PartyID
OUTER APPLY (
    SELECT SUM(FT.Amount) AS PaidAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'تحصيل من عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) P
OUTER APPLY (
    SELECT SUM(FT.Amount) AS DiscountAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'خصم عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) D
WHERE SI.InvoiceDate BETWEEN @from AND @to
ORDER BY SI.InvoiceID DESC;
";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    currentData = new DataTable();
                    da.Fill(currentData);
                    dgvInvoices.DataSource = currentData;

                    FormatDataGridView();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في البحث", ex.Message);
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            txtSearch.Clear();
            dtFrom.Value = DateTime.Today.AddMonths(-1);
            dtTo.Value = DateTime.Today;
            LoadInvoices();
        }

        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0)
                btnView_Click(sender, e);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة للعرض");
                return;
            }

            try
            {
                int invoiceId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["InvoiceID"].Value);
                ShowInvoiceDetails(invoiceId);
            }
            catch (Exception ex)
            {
                ShowError("خطأ في عرض الفاتورة", ex.Message);
            }
        }

        private void ShowInvoiceDetails(int invoiceId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"
SELECT 
    SI.InvoiceID,
    SI.InvoiceDate,
    SI.PartyID,
    C.CustomerName,
    ISNULL(SI.Total,0) AS Total,
    ISNULL(P.PaidAmount,0) AS PaidAmount,
    ISNULL(D.DiscountAmount,0) AS DiscountAmount,
    ISNULL(SI.Total,0) 
        - ISNULL(P.PaidAmount,0) 
        - ISNULL(D.DiscountAmount,0) AS Remaining
FROM SalesInvoices SI
LEFT JOIN Customers C ON SI.PartyID = C.PartyID
OUTER APPLY (
    SELECT SUM(FT.Amount) AS PaidAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'تحصيل من عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) P
OUTER APPLY (
    SELECT SUM(FT.Amount) AS DiscountAmount
    FROM dbo.FinancialTransactions FT
    WHERE FT.TransactionType = N'خصم عميل'
      AND FT.InvoiceType = N'Sales'
      AND FT.InvoiceID = SI.InvoiceID
) D
WHERE SI.InvoiceID = @id;
";

                    SqlCommand cmd = new SqlCommand(query, con);
                    cmd.Parameters.AddWithValue("@id", invoiceId);

                    SqlDataReader reader = cmd.ExecuteReader();

                    if (reader.Read())
                    {
                        decimal total = SafeDecimal(reader["Total"]);
                        decimal paid = SafeDecimal(reader["PaidAmount"]);
                        decimal disc = SafeDecimal(reader["DiscountAmount"]);
                        decimal rem = SafeDecimal(reader["Remaining"]);

                        StringBuilder details = new StringBuilder();
                        details.AppendLine($"رقم الفاتورة: {reader["InvoiceID"]}");
                        details.AppendLine($"التاريخ: {Convert.ToDateTime(reader["InvoiceDate"]):yyyy-MM-dd}");
                        details.AppendLine($"العميل: {SafeString(reader["CustomerName"])}");
                        details.AppendLine($"الإجمالي: {total:N2}");
                        details.AppendLine($"المدفوع: {paid:N2}");
                        details.AppendLine($"الخصم: {disc:N2}");
                        details.AppendLine($"المتبقي: {rem:N2}");

                        reader.Close();

                        string itemsQuery = @"
SELECT ItemCode, ItemName, Qty, Price, (Qty * Price) AS Total
FROM SalesInvoiceItems
WHERE InvoiceID = @id;
";
                        SqlCommand itemsCmd = new SqlCommand(itemsQuery, con);
                        itemsCmd.Parameters.AddWithValue("@id", invoiceId);

                        SqlDataAdapter da = new SqlDataAdapter(itemsCmd);
                        DataTable dt = new DataTable();
                        da.Fill(dt);

                        details.AppendLine("\n--- الأصناف ---");
                        foreach (DataRow row in dt.Rows)
                        {
                            decimal qty = SafeDecimal(row["Qty"]);
                            decimal price = SafeDecimal(row["Price"]);
                            details.AppendLine($"• {SafeString(row["ItemName"])} - الكمية: {qty:N2} - السعر: {price:N2}");
                        }

                        MessageBox.Show(details.ToString(), "تفاصيل الفاتورة",
                            MessageBoxButtons.OK, MessageBoxIcon.Information,
                            MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                    }
                    else
                    {
                        reader.Close();
                        ShowWarning("لم يتم العثور على الفاتورة");
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في عرض التفاصيل", ex.Message);
            }
        }

        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة للتعديل");
                return;
            }

            ShowWarning("⚙️ قيد التطوير\n\nتعديل الفاتورة سيكون متاحاً قريباً");
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة للحذف");
                return;
            }

            int invoiceId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["InvoiceID"].Value);

            DialogResult result = MessageBox.Show(
                $"هل تريد حذف الفاتورة رقم {invoiceId}؟\n\n⚠️ سيتم حذف جميع البيانات المرتبطة بها",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading
            );

            if (result != DialogResult.Yes) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    SqlTransaction tr = con.BeginTransaction();

                    try
                    {
                        SqlCommand cmd1 = new SqlCommand("DELETE FROM SalesInvoiceItems WHERE InvoiceID=@id", con, tr);
                        cmd1.Parameters.AddWithValue("@id", invoiceId);
                        cmd1.ExecuteNonQuery();

                        SqlCommand cmd2 = new SqlCommand("DELETE FROM JournalEntries WHERE InvoiceID=@id", con, tr);
                        cmd2.Parameters.AddWithValue("@id", invoiceId);
                        cmd2.ExecuteNonQuery();

                        // إن كنت تربط التحصيل/الخصم بالفاتورة في FinancialTransactions
                        SqlCommand cmdFT = new SqlCommand(@"
DELETE FROM dbo.FinancialTransactions 
WHERE InvoiceType = N'Sales' AND InvoiceID = @id;", con, tr);
                        cmdFT.Parameters.AddWithValue("@id", invoiceId);
                        cmdFT.ExecuteNonQuery();

                        SqlCommand cmd3 = new SqlCommand("DELETE FROM SalesInvoices WHERE InvoiceID=@id", con, tr);
                        cmd3.Parameters.AddWithValue("@id", invoiceId);
                        cmd3.ExecuteNonQuery();

                        tr.Commit();

                        ShowSuccess($"✓ تم حذف الفاتورة رقم {invoiceId} بنجاح");
                        LoadInvoices();
                    }
                    catch
                    {
                        tr.Rollback();
                        throw;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في حذف الفاتورة", ex.Message);
            }
        }

        private void btnExport_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.Rows.Count == 0)
            {
                ShowWarning("لا توجد بيانات للتصدير");
                return;
            }

            try
            {
                SaveFileDialog sfd = new SaveFileDialog
                {
                    Filter = "CSV Files|*.csv",
                    FileName = $"Invoices_{DateTime.Now:yyyyMMdd_HHmmss}.csv"
                };

                if (sfd.ShowDialog() != DialogResult.OK) return;

                StringBuilder sb = new StringBuilder();

                foreach (DataGridViewColumn col in dgvInvoices.Columns)
                    sb.Append(col.HeaderText + ",");

                sb.AppendLine();

                foreach (DataGridViewRow row in dgvInvoices.Rows)
                {
                    if (row.IsNewRow) continue;

                    foreach (DataGridViewCell cell in row.Cells)
                        sb.Append((cell.Value == null || cell.Value == DBNull.Value ? "" : cell.Value.ToString()).Replace(",", ";") + ",");

                    sb.AppendLine();
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                ShowSuccess($"✓ تم التصدير بنجاح\n{sfd.FileName}");
            }
            catch (Exception ex)
            {
                ShowError("خطأ في التصدير", ex.Message);
            }
        }

        private void UpdateStatistics()
        {
            if (dgvInvoices.Rows.Count == 0)
            {
                lblStats.Text = "لا توجد فواتير";
                return;
            }

            decimal totalAmount = 0;
            decimal totalPaid = 0;
            decimal totalDiscount = 0;
            decimal totalRemaining = 0;

            foreach (DataGridViewRow row in dgvInvoices.Rows)
            {
                if (row.IsNewRow) continue;

                totalAmount += SafeDecimal(row.Cells["Total"]?.Value);
                totalPaid += SafeDecimal(row.Cells["PaidAmount"]?.Value);
                totalDiscount += SafeDecimal(row.Cells["DiscountAmount"]?.Value);
                totalRemaining += SafeDecimal(row.Cells["Remaining"]?.Value);
            }

            lblStats.Text = $"📊 عدد الفواتير: {dgvInvoices.Rows.Count} | " +
                           $"💰 الإجمالي: {totalAmount:N2} | " +
                           $"✅ المدفوع: {totalPaid:N2} | " +
                           $"🏷️ الخصم: {totalDiscount:N2} | " +
                           $"⏳ المتبقي: {totalRemaining:N2}";
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void ShowError(string title, string message)
        {
            MessageBox.Show($"{title}\n\n{message}", "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }
    }
}
