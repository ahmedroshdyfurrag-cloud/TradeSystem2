using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.IO;
using System.Text;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmInvoicesHub : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";
        private DataTable allInvoicesData;
        private PrintDocument printDocument;
        private PrintPreviewDialog printPreviewDialog;
        private Image logoImage;
        private int currentPrintRow = 0;

        public frmInvoicesHub()
        {
            InitializeComponent();
            InitializePrinting();
            LoadLogo();
            InitializeForm();
        }

        private void LoadLogo()
        {
            try
            {
                string[] possiblePaths = {
                    Path.Combine(Application.StartupPath, "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "ThimarLogo.png"),
                    Path.Combine(Application.StartupPath, "Resources", "logo.jpeg")
                };

                foreach (string path in possiblePaths)
                {
                    if (File.Exists(path))
                    {
                        logoImage = Image.FromFile(path);
                        break;
                    }
                }
            }
            catch { logoImage = null; }
        }

        private void InitializePrinting()
        {
            printDocument = new PrintDocument();
            printDocument.PrintPage += PrintDocument_PrintPage;

            printPreviewDialog = new PrintPreviewDialog
            {
                Document = printDocument,
                Width = 1000,
                Height = 700
            };
        }

        private void InitializeForm()
        {
            dtFrom.Value = DateTime.Today.AddMonths(-3);
            dtTo.Value = DateTime.Today;
            cmbInvoiceType.SelectedIndex = 0;

            LoadAllInvoices();
            FormatDataGridView();

            txtSearch.TextChanged += (s, e) => ApplyFilters();
            cmbInvoiceType.SelectedIndexChanged += (s, e) => ApplyFilters();
            chkShowPaid.CheckedChanged += (s, e) => ApplyFilters();
            chkShowUnpaid.CheckedChanged += (s, e) => ApplyFilters();

            dgvInvoices.CellDoubleClick += dgvInvoices_CellDoubleClick;
        }

        private void FormatDataGridView()
        {
            dgvInvoices.BackgroundColor = Color.White;
            dgvInvoices.BorderStyle = BorderStyle.None;
            dgvInvoices.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvInvoices.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvInvoices.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvInvoices.DefaultCellStyle.Font = new Font("Segoe UI", 9.5F);
            dgvInvoices.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvInvoices.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvInvoices.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvInvoices.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 10F, FontStyle.Bold);
            dgvInvoices.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;

            dgvInvoices.ColumnHeadersHeight = 45;
            dgvInvoices.RowTemplate.Height = 38;
            dgvInvoices.EnableHeadersVisualStyles = false;

            dgvInvoices.ReadOnly = true;
            dgvInvoices.AllowUserToAddRows = false;
            dgvInvoices.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvInvoices.MultiSelect = false;
            dgvInvoices.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;

            dgvInvoices.CellFormatting += (s, e) =>
            {
                if (e.RowIndex < 0) return;

                if (e.ColumnIndex == dgvInvoices.Columns["InvoiceType"]?.Index && e.Value != null)
                {
                    string type = e.Value.ToString();
                    if (type == "مبيعات")
                    {
                        e.CellStyle.BackColor = Color.FromArgb(220, 255, 220);
                        e.CellStyle.ForeColor = Color.FromArgb(40, 167, 69);
                    }
                    else if (type == "مشتريات")
                    {
                        e.CellStyle.BackColor = Color.FromArgb(255, 240, 220);
                        e.CellStyle.ForeColor = Color.FromArgb(255, 140, 0);
                    }
                }

                if (e.ColumnIndex == dgvInvoices.Columns["Remaining"]?.Index && e.Value != null)
                {
                    decimal remaining = Convert.ToDecimal(e.Value);
                    if (remaining > 0)
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(220, 53, 69);
                        e.CellStyle.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
                    }
                    else
                    {
                        e.CellStyle.ForeColor = Color.FromArgb(40, 167, 69);
                    }
                }

                if (e.RowIndex % 2 == 0)
                {
                    if (e.CellStyle.BackColor == Color.Empty || e.CellStyle.BackColor == Color.White)
                        e.CellStyle.BackColor = Color.FromArgb(250, 250, 250);
                }
            };
        }

        private void LoadAllInvoices()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
SELECT 
    'S' + CAST(SI.InvoiceID AS VARCHAR) AS [InvoiceFullID],
    SI.InvoiceID AS [InvoiceID],
    'مبيعات' AS [InvoiceType],
    SI.InvoiceDate AS [InvoiceDate],
    P.PartyName AS [CustomerSupplierName],
    ISNULL(SI.CarNumber, '') AS [CarNumber],
    '' AS [Items],
    ISNULL(SI.Total, 0) AS [Total],
    ISNULL(SI.Discount, 0) AS [Discount],
    ISNULL(SI.NetTotal, 0) AS [NetTotal],
    ISNULL(SI.Paid, 0) AS [Paid],
    (ISNULL(SI.NetTotal, 0) - ISNULL(SI.Paid, 0)) AS [Remaining]
FROM SalesInvoices SI
LEFT JOIN Parties P ON SI.PartyID = P.PartyID

UNION ALL

SELECT 
    'P' + CAST(PI.InvoiceID AS VARCHAR) AS [InvoiceFullID],
    PI.InvoiceID AS [InvoiceID],
    'مشتريات' AS [InvoiceType],
    PI.InvoiceDate AS [InvoiceDate],
    P.PartyName AS [CustomerSupplierName],
    ISNULL(PI.CarNumber, '') AS [CarNumber],
    '' AS [Items],
    ISNULL(PI.GrandTotal, 0) AS [Total],
    0 AS [Discount],
    ISNULL(PI.GrandTotal, 0) AS [NetTotal],
    ISNULL(PI.Paid, 0) AS [Paid],
    (ISNULL(PI.GrandTotal, 0) - ISNULL(PI.Paid, 0)) AS [Remaining]
FROM PurchaseInvoices PI
LEFT JOIN Parties P ON PI.PartyID = P.PartyID

ORDER BY InvoiceDate DESC, InvoiceType, InvoiceID DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    allInvoicesData = new DataTable();
                    da.Fill(allInvoicesData);

                    AddItemsToInvoices();

                    dgvInvoices.DataSource = allInvoicesData;
                    FormatColumns();
                    UpdateStatistics();
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل الفواتير", ex.Message);
            }
        }

        private void AddItemsToInvoices()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    foreach (DataRow row in allInvoicesData.Rows)
                    {
                        string type = row["InvoiceType"].ToString();
                        int invoiceId = Convert.ToInt32(row["InvoiceID"]);
                        string items = "";

                        string tableName = type == "مبيعات" ? "SalesInvoiceItems" : "PurchaseInvoiceItems";
                        using (SqlCommand cmd = new SqlCommand($"SELECT ItemName FROM {tableName} WHERE InvoiceID = @id", con))
                        {
                            cmd.Parameters.AddWithValue("@id", invoiceId);

                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                while (reader.Read())
                                {
                                    if (items.Length > 0) items += ", ";
                                    items += reader["ItemName"].ToString();
                                }
                            }
                        }

                        row["Items"] = items;
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل الأصناف", ex.Message);
            }
        }

        private void FormatColumns()
        {
            if (dgvInvoices.Columns.Count == 0) return;

            if (dgvInvoices.Columns["InvoiceFullID"] != null)
                dgvInvoices.Columns["InvoiceFullID"].Visible = false;

            dgvInvoices.Columns["InvoiceID"].HeaderText = "رقم الفاتورة";
            dgvInvoices.Columns["InvoiceType"].HeaderText = "النوع";
            dgvInvoices.Columns["InvoiceDate"].HeaderText = "التاريخ";
            dgvInvoices.Columns["CustomerSupplierName"].HeaderText = "العميل/المورد";
            dgvInvoices.Columns["CarNumber"].HeaderText = "رقم السيارة";
            dgvInvoices.Columns["Items"].HeaderText = "الأصناف";
            dgvInvoices.Columns["Total"].HeaderText = "الإجمالي";
            dgvInvoices.Columns["Discount"].HeaderText = "الخصم";
            dgvInvoices.Columns["NetTotal"].HeaderText = "الصافي";
            dgvInvoices.Columns["Paid"].HeaderText = "المدفوع";
            dgvInvoices.Columns["Remaining"].HeaderText = "المتبقي";

            dgvInvoices.Columns["InvoiceID"].Width = 80;
            dgvInvoices.Columns["InvoiceType"].Width = 90;
            dgvInvoices.Columns["InvoiceDate"].Width = 120;
            dgvInvoices.Columns["CustomerSupplierName"].Width = 180;
            dgvInvoices.Columns["CarNumber"].Width = 100;
            dgvInvoices.Columns["Items"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;

            dgvInvoices.Columns["Total"].DefaultCellStyle.Format = "N2";
            dgvInvoices.Columns["Discount"].DefaultCellStyle.Format = "N2";
            dgvInvoices.Columns["NetTotal"].DefaultCellStyle.Format = "N2";
            dgvInvoices.Columns["Paid"].DefaultCellStyle.Format = "N2";
            dgvInvoices.Columns["Remaining"].DefaultCellStyle.Format = "N2";
            dgvInvoices.Columns["InvoiceDate"].DefaultCellStyle.Format = "yyyy-MM-dd";
        }

        private void ApplyFilters()
        {
            if (allInvoicesData == null) return;

            try
            {
                string filter = "";
                string searchText = txtSearch.Text.Trim().Replace("'", "''");

                if (!string.IsNullOrEmpty(searchText))
                {
                    filter = $"(Convert(InvoiceID, 'System.String') LIKE '%{searchText}%' OR " +
                             $"CustomerSupplierName LIKE '%{searchText}%' OR " +
                             $"CarNumber LIKE '%{searchText}%' OR " +
                             $"Items LIKE '%{searchText}%')";
                }

                if (cmbInvoiceType.SelectedIndex > 0)
                {
                    string typeFilter = $"InvoiceType = '{cmbInvoiceType.Text.Replace("'", "''")}'";
                    filter = string.IsNullOrEmpty(filter) ? typeFilter : $"{filter} AND {typeFilter}";
                }

                if (chkShowPaid.Checked && !chkShowUnpaid.Checked)
                {
                    string paidFilter = "Remaining = 0";
                    filter = string.IsNullOrEmpty(filter) ? paidFilter : $"{filter} AND {paidFilter}";
                }
                else if (!chkShowPaid.Checked && chkShowUnpaid.Checked)
                {
                    string unpaidFilter = "Remaining > 0";
                    filter = string.IsNullOrEmpty(filter) ? unpaidFilter : $"{filter} AND {unpaidFilter}";
                }

                allInvoicesData.DefaultView.RowFilter = filter;
                UpdateStatistics();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الفلترة", ex.Message);
            }
        }

        private void btnSearchByDate_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    string query = @"
SELECT 
    'S' + CAST(SI.InvoiceID AS VARCHAR) AS [InvoiceFullID],
    SI.InvoiceID, 'مبيعات' AS [InvoiceType], SI.InvoiceDate,
    P.PartyName AS [CustomerSupplierName], ISNULL(SI.CarNumber, '') AS [CarNumber], '' AS [Items],
    ISNULL(SI.Total, 0) AS [Total], ISNULL(SI.Discount, 0) AS [Discount],
    ISNULL(SI.NetTotal, 0) AS [NetTotal], ISNULL(SI.Paid, 0) AS [Paid],
    (ISNULL(SI.NetTotal, 0) - ISNULL(SI.Paid, 0)) AS [Remaining]
FROM SalesInvoices SI
LEFT JOIN Parties P ON SI.PartyID = P.PartyID
WHERE SI.InvoiceDate BETWEEN @from AND @to

UNION ALL

SELECT 
    'P' + CAST(PI.InvoiceID AS VARCHAR), PI.InvoiceID, 'مشتريات', PI.InvoiceDate,
    P.PartyName, ISNULL(PI.CarNumber, ''), '', ISNULL(PI.GrandTotal, 0), 0,
    ISNULL(PI.GrandTotal, 0), ISNULL(PI.Paid, 0),
    (ISNULL(PI.GrandTotal, 0) - ISNULL(PI.Paid, 0))
FROM PurchaseInvoices PI
LEFT JOIN Parties P ON PI.PartyID = P.PartyID
WHERE PI.InvoiceDate BETWEEN @from AND @to

ORDER BY InvoiceDate DESC";

                    SqlDataAdapter da = new SqlDataAdapter(query, con);
                    da.SelectCommand.Parameters.AddWithValue("@from", dtFrom.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@to", dtTo.Value.Date.AddDays(1).AddSeconds(-1));

                    allInvoicesData = new DataTable();
                    da.Fill(allInvoicesData);

                    AddItemsToInvoices();
                    dgvInvoices.DataSource = allInvoicesData;

                    FormatColumns();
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
            cmbInvoiceType.SelectedIndex = 0;
            chkShowPaid.Checked = true;
            chkShowUnpaid.Checked = true;
            dtFrom.Value = DateTime.Today.AddMonths(-3);
            dtTo.Value = DateTime.Today;
            LoadAllInvoices();
        }

        // ==================== 🔧 EDIT INVOICE (NEW) ====================
        private void btnEdit_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة للتعديل");
                return;
            }

            try
            {
                string type = dgvInvoices.SelectedRows[0].Cells["InvoiceType"].Value.ToString();
                int invoiceId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["InvoiceID"].Value);

                if (type == "مبيعات")
                {
                    // فتح فورم المبيعات في وضع التعديل
                    frmSalesInvoice frm = new frmSalesInvoice(invoiceId);
                    frm.ShowDialog();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        frmReports.NotifyDataChanged();
                        LoadAllInvoices();
                    }
                }
                else if (type == "مشتريات")
                {
                    // فتح فورم المشتريات في وضع التعديل
                    frmPurchaseInvoice frm = new frmPurchaseInvoice(invoiceId);
                    frm.ShowDialog();
                    if (frm.ShowDialog() == DialogResult.OK)
                    {
                        frmReports.NotifyDataChanged();
                        LoadAllInvoices();
                    }
                }

                // تحديث التقارير والبيانات
                frmReports.NotifyDataChanged();
                LoadAllInvoices();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في فتح الفاتورة للتعديل", ex.Message);
            }
        }

        // ==================== VIEW ====================
        private void dgvInvoices_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            btnView_Click(sender, e);
        }

        private void btnView_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة");
                return;
            }

            try
            {
                string type = dgvInvoices.SelectedRows[0].Cells["InvoiceType"].Value.ToString();
                int invoiceId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["InvoiceID"].Value);
                ShowInvoiceDetails(type, invoiceId);
            }
            catch (Exception ex)
            {
                ShowError("خطأ في عرض الفاتورة", ex.Message);
            }
        }

        private void ShowInvoiceDetails(string type, int invoiceId)
        {
            try
            {
                StringBuilder details = new StringBuilder();
                details.AppendLine($"نوع الفاتورة: {type}");
                details.AppendLine($"رقم الفاتورة: {invoiceId}");
                details.AppendLine($"───────────────────────");

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    if (type == "مبيعات")
                    {
                        string query = @"
SELECT SI.InvoiceDate, P.PartyName, SI.CarNumber, SI.Total, SI.Discount, SI.NetTotal, SI.Paid
FROM SalesInvoices SI
LEFT JOIN Parties P ON SI.PartyID = P.PartyID
WHERE SI.InvoiceID = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", invoiceId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    details.AppendLine($"التاريخ: {reader["InvoiceDate"]:yyyy-MM-dd}");
                                    details.AppendLine($"العميل: {reader["PartyName"]}");
                                    details.AppendLine($"رقم السيارة: {reader["CarNumber"]}");
                                    details.AppendLine($"───────────────────────");
                                    details.AppendLine($"الإجمالي: {reader["Total"]:N2} EGP");
                                    details.AppendLine($"الخصم: {reader["Discount"]:N2} EGP");
                                    details.AppendLine($"الصافي: {reader["NetTotal"]:N2} EGP");
                                    details.AppendLine($"المدفوع: {reader["Paid"]:N2} EGP");
                                    details.AppendLine($"المتبقي: {(Convert.ToDecimal(reader["NetTotal"]) - Convert.ToDecimal(reader["Paid"])):N2} EGP");
                                }
                            }
                        }
                    }
                    else
                    {
                        string query = @"
SELECT PI.InvoiceDate, P.PartyName, PI.CarNumber, PI.GrandTotal, PI.Paid
FROM PurchaseInvoices PI
LEFT JOIN Parties P ON PI.PartyID = P.PartyID
WHERE PI.InvoiceID = @id";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@id", invoiceId);
                            using (SqlDataReader reader = cmd.ExecuteReader())
                            {
                                if (reader.Read())
                                {
                                    details.AppendLine($"التاريخ: {reader["InvoiceDate"]:yyyy-MM-dd}");
                                    details.AppendLine($"المورد: {reader["PartyName"]}");
                                    details.AppendLine($"رقم السيارة: {reader["CarNumber"]}");
                                    details.AppendLine($"───────────────────────");
                                    details.AppendLine($"الإجمالي: {reader["GrandTotal"]:N2} EGP");
                                    details.AppendLine($"المدفوع: {reader["Paid"]:N2} EGP");
                                    details.AppendLine($"المتبقي: {(Convert.ToDecimal(reader["GrandTotal"]) - Convert.ToDecimal(reader["Paid"])):N2} EGP");
                                }
                            }
                        }
                    }
                }

                MessageBox.Show(details.ToString(), "تفاصيل الفاتورة", MessageBoxButtons.OK,
                    MessageBoxIcon.Information, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                ShowError("خطأ في عرض التفاصيل", ex.Message);
            }
        }

        // ==================== DELETE ====================
        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.SelectedRows.Count == 0)
            {
                ShowWarning("الرجاء اختيار فاتورة للحذف");
                return;
            }

            string type = Convert.ToString(dgvInvoices.SelectedRows[0].Cells["InvoiceType"].Value)?.Trim();
            int invoiceId = Convert.ToInt32(dgvInvoices.SelectedRows[0].Cells["InvoiceID"].Value);

            if (string.IsNullOrWhiteSpace(type))
            {
                ShowWarning("نوع الفاتورة غير معروف");
                return;
            }

            if (MessageBox.Show(
                $"هل تريد حذف فاتورة {type} رقم {invoiceId}؟\nسيتم حذف كل القيود والحركات المرتبطة بها.",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string spName;
                    if (type == "مبيعات")
                        spName = "dbo.HardDeleteSalesInvoice";
                    else if (type == "مشتريات")
                        spName = "dbo.HardDeletePurchaseInvoice";
                    else
                        throw new Exception("نوع الفاتورة غير مدعوم للحذف: " + type);

                    using (SqlCommand cmd = new SqlCommand(spName, con))
                    {
                        cmd.CommandType = CommandType.StoredProcedure;
                        cmd.CommandTimeout = 0;
                        cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowSuccess($"✓ تم حذف الفاتورة رقم {invoiceId} بنجاح");
                frmReports.NotifyDataChanged();
                LoadAllInvoices();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الحذف", ex.Message);
            }
        }

        // ==================== PRINT ====================
        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (dgvInvoices.Rows.Count == 0)
            {
                ShowWarning("لا توجد بيانات للطباعة");
                return;
            }

            try
            {
                currentPrintRow = 0;
                printPreviewDialog.ShowDialog();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الطباعة", ex.Message);
            }
        }

        private void PrintDocument_PrintPage(object sender, PrintPageEventArgs e)
        {
            try
            {
                Graphics g = e.Graphics;
                Font titleFont = new Font("Arial", 18, FontStyle.Bold);
                Font headerFont = new Font("Arial", 11, FontStyle.Bold);
                Font normalFont = new Font("Arial", 9);
                Font smallFont = new Font("Arial", 8);

                float y = 20;
                float pageWidth = e.MarginBounds.Width;

                if (logoImage != null)
                {
                    g.DrawImage(logoImage, (pageWidth / 2) - 50, y, 100, 100);
                    y += 110;
                }

                string title = "شركة ثمار للتجارة والتوريدات";
                SizeF titleSize = g.MeasureString(title, titleFont);
                g.DrawString(title, titleFont, Brushes.Black, (pageWidth - titleSize.Width) / 2, y);
                y += 35;

                string subtitle = "كشف الفواتير";
                SizeF subtitleSize = g.MeasureString(subtitle, headerFont);
                g.DrawString(subtitle, headerFont, new SolidBrush(Color.FromArgb(45, 80, 22)), (pageWidth - subtitleSize.Width) / 2, y);
                y += 30;

                g.DrawString($"من: {dtFrom.Value:yyyy-MM-dd} إلى: {dtTo.Value:yyyy-MM-dd}", smallFont, Brushes.Gray, 10, y);
                g.DrawString($"تاريخ الطباعة: {DateTime.Now:yyyy-MM-dd HH:mm}", smallFont, Brushes.Gray, pageWidth - 200, y);
                y += 25;

                g.DrawLine(new Pen(Color.FromArgb(45, 80, 22), 2), 10, y, pageWidth + 10, y);
                y += 10;

                float x = 10;
                float colWidth = pageWidth / 8;

                g.FillRectangle(new SolidBrush(Color.FromArgb(45, 80, 22)), x, y, pageWidth, 25);
                g.DrawString("م", headerFont, Brushes.White, x + 5, y + 5);
                g.DrawString("رقم", headerFont, Brushes.White, x + colWidth, y + 5);
                g.DrawString("النوع", headerFont, Brushes.White, x + colWidth * 2, y + 5);
                g.DrawString("التاريخ", headerFont, Brushes.White, x + colWidth * 3, y + 5);
                g.DrawString("العميل/المورد", headerFont, Brushes.White, x + colWidth * 4, y + 5);
                g.DrawString("الصافي", headerFont, Brushes.White, x + colWidth * 6, y + 5);
                g.DrawString("المتبقي", headerFont, Brushes.White, x + colWidth * 7, y + 5);
                y += 30;

                int rowNum = 1;

                while (currentPrintRow < dgvInvoices.Rows.Count)
                {
                    if (y > e.MarginBounds.Bottom - 50)
                    {
                        e.HasMorePages = true;
                        return;
                    }

                    DataGridViewRow row = dgvInvoices.Rows[currentPrintRow];
                    if (row.IsNewRow) { currentPrintRow++; continue; }

                    g.DrawString(rowNum.ToString(), normalFont, Brushes.Black, x + 5, y);
                    g.DrawString(row.Cells["InvoiceID"].Value?.ToString() ?? "", normalFont, Brushes.Black, x + colWidth, y);
                    g.DrawString(row.Cells["InvoiceType"].Value?.ToString() ?? "", normalFont, Brushes.Black, x + colWidth * 2, y);
                    g.DrawString(Convert.ToDateTime(row.Cells["InvoiceDate"].Value).ToString("yyyy-MM-dd"), normalFont, Brushes.Black, x + colWidth * 3, y);
                    g.DrawString(row.Cells["CustomerSupplierName"].Value?.ToString() ?? "", normalFont, Brushes.Black, x + colWidth * 4, y);

                    decimal netTotal = Convert.ToDecimal(row.Cells["NetTotal"].Value);
                    g.DrawString(netTotal.ToString("N2"), normalFont, Brushes.Black, x + colWidth * 6, y);

                    decimal remaining = Convert.ToDecimal(row.Cells["Remaining"].Value);
                    Brush remainingBrush = remaining > 0 ? Brushes.Red : Brushes.Green;
                    g.DrawString(remaining.ToString("N2"), normalFont, remainingBrush, x + colWidth * 7, y);

                    y += 20;
                    currentPrintRow++;
                    rowNum++;
                }

                y += 10;
                g.DrawLine(new Pen(Color.FromArgb(45, 80, 22), 2), 10, y, pageWidth + 10, y);
                y += 15;

                g.DrawString(lblStats.Text, headerFont, new SolidBrush(Color.FromArgb(45, 80, 22)), 10, y);

                y = e.MarginBounds.Bottom + 20;
                g.DrawString("ثمار .. معاً نجني، معاً نكبر...", smallFont, new SolidBrush(Color.FromArgb(255, 140, 0)), (pageWidth - 200) / 2, y);

                e.HasMorePages = false;
                currentPrintRow = 0;
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الطباعة", ex.Message);
                e.HasMorePages = false;
                currentPrintRow = 0;
            }
        }

        // ==================== EXPORT CSV ====================
        private void btnExportExcel_Click(object sender, EventArgs e)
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

                for (int i = 0; i < dgvInvoices.Columns.Count; i++)
                {
                    var col = dgvInvoices.Columns[i];
                    if (!col.Visible) continue;
                    if (col.Name == "InvoiceFullID") continue;

                    sb.Append(EscapeCsv(col.HeaderText));
                    sb.Append(",");
                }
                if (sb.Length > 0) sb.Length--;
                sb.AppendLine();

                foreach (DataGridViewRow row in dgvInvoices.Rows)
                {
                    if (row.IsNewRow) continue;

                    StringBuilder line = new StringBuilder();
                    foreach (DataGridViewCell cell in row.Cells)
                    {
                        var col = dgvInvoices.Columns[cell.ColumnIndex];
                        if (!col.Visible) continue;
                        if (col.Name == "InvoiceFullID") continue;

                        line.Append(EscapeCsv(cell.Value));
                        line.Append(",");
                    }

                    if (line.Length > 0) line.Length--;
                    sb.AppendLine(line.ToString());
                }

                File.WriteAllText(sfd.FileName, sb.ToString(), Encoding.UTF8);
                ShowSuccess($"✓ تم التصدير بنجاح\n{sfd.FileName}");
            }
            catch (Exception ex)
            {
                ShowError("خطأ في التصدير", ex.Message);
            }
        }

        private string EscapeCsv(object value)
        {
            string s = value == null ? "" : value.ToString();
            if (s.Contains("\"")) s = s.Replace("\"", "\"\"");
            if (s.Contains(",") || s.Contains("\n") || s.Contains("\r"))
                s = $"\"{s}\"";
            return s;
        }

        private void UpdateStatistics()
        {
            if (dgvInvoices.Rows.Count == 0)
            {
                lblStats.Text = "لا توجد فواتير";
                return;
            }

            int salesCount = 0, purchaseCount = 0;
            decimal salesTotal = 0, purchaseTotal = 0, totalRemaining = 0;

            foreach (DataGridViewRow row in dgvInvoices.Rows)
            {
                if (row.IsNewRow) continue;

                string type = row.Cells["InvoiceType"].Value.ToString();
                decimal netTotal = Convert.ToDecimal(row.Cells["NetTotal"].Value);
                decimal remaining = Convert.ToDecimal(row.Cells["Remaining"].Value);

                if (type == "مبيعات")
                {
                    salesCount++;
                    salesTotal += netTotal;
                }
                else
                {
                    purchaseCount++;
                    purchaseTotal += netTotal;
                }

                totalRemaining += remaining;
            }

            lblStats.Text =
                $"📊 الإجمالي: {dgvInvoices.Rows.Count} | " +
                $"🟢 مبيعات: {salesCount} ({salesTotal:N2} EGP) | " +
                $"🟠 مشتريات: {purchaseCount} ({purchaseTotal:N2} EGP) | " +
                $"⏳ المتبقي: {totalRemaining:N2} EGP";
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

        private void chkShowPaid_CheckedChanged(object sender, EventArgs e)
        {
            // يمكن إضافة كود إضافي هنا إذا لزم الأمر
        }
    }
}