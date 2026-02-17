using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Drawing.Printing;
using System.Globalization;
using System.IO;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmSalesInvoice : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";
        private int currentInvoiceId = 0;
        private bool _isLoadingCustomers = false;
        private Timer _itemCodeTimer;
        private Image logoImage;

        // ✅ للتعديل
        private int? editingInvoiceId = null;

        // ✅ Constructor الأصلي
        public frmSalesInvoice()
        {
            InitializeComponent();
            printPreviewDialog1.Document = printDocument1;

            LoadLogo();
            PrepareGrid();
            HookEvents();
            LoadCustomers();
            LoadSuppliers();
            InitItemCodeTimer();
            NewInvoice();
        }

        // ✅ Constructor للتعديل
        public frmSalesInvoice(int invoiceId)
        {
            InitializeComponent();
            printPreviewDialog1.Document = printDocument1;

            LoadLogo();
            PrepareGrid();
            HookEvents();
            LoadCustomers();
            LoadSuppliers();
            InitItemCodeTimer();

            editingInvoiceId = invoiceId;
            LoadInvoiceForEdit(invoiceId);
        }

        // ===================== LOAD LOGO =====================
        private void LoadLogo()
        {
            try
            {
                string[] possiblePaths = {
                    Path.Combine(Application.StartupPath, "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "Resources", "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "logo.png")
                };

                foreach (string logoPath in possiblePaths)
                {
                    if (File.Exists(logoPath))
                    {
                        logoImage = Image.FromFile(logoPath);
                        picLogo.Image = logoImage;
                        break;
                    }
                }

                if (logoImage == null) CreateDefaultLogo();
            }
            catch
            {
                CreateDefaultLogo();
            }
        }

        private void CreateDefaultLogo()
        {
            Bitmap bmp = new Bitmap(150, 150);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.Clear(Color.Transparent);
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(45, 80, 22)))
                    g.FillEllipse(brush, 20, 20, 110, 110);
                using (SolidBrush orangeBrush = new SolidBrush(Color.FromArgb(255, 140, 0)))
                    g.FillEllipse(orangeBrush, 50, 50, 50, 50);
            }
            logoImage = bmp;
            picLogo.Image = logoImage;
        }

        // ===================== GRID SETUP =====================
        private void PrepareGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvItems.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvItems.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvItems.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvItems.ColumnHeadersDefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvItems.ColumnHeadersHeight = 40;
            dgvItems.EnableHeadersVisualStyles = false;
            dgvItems.RowTemplate.Height = 35;

            dgvItems.Columns.Add("ItemCode", "كود الصنف");
            dgvItems.Columns.Add("ItemName", "اسم الصنف");
            dgvItems.Columns.Add("Qty", "الكمية");
            dgvItems.Columns.Add("Price", "السعر");
            dgvItems.Columns.Add("Total", "الإجمالي");

            var btnDelete = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "حذف",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvItems.Columns.Add(btnDelete);

            dgvItems.Columns["ItemCode"].Width = 100;
            dgvItems.Columns["ItemName"].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvItems.Columns["Qty"].Width = 100;
            dgvItems.Columns["Price"].Width = 120;
            dgvItems.Columns["Total"].Width = 150;
            dgvItems.AllowUserToAddRows = false;
        }

        private void HookEvents()
        {
            numQty.ValueChanged += AnyValueChanged;
            numPrice.ValueChanged += AnyValueChanged;
            numPaid.ValueChanged += AnyValueChanged;
            numDiscount.ValueChanged += numDiscount_ValueChanged;

            txtItemCode.TextChanged += txtItemCode_TextChanged;
            txtItemCode.Leave += txtItemCode_Leave;

            btnAddItem.Click += btnAddItem_Click;
            btnSave.Click += btnSave_Click;
            btnNew.Click += btnNew_Click;
            btnPrint.Click += btnPrint_Click;
            btnExportPDF.Click += btnExportPDF_Click;

            dgvItems.CellClick += dgvItems_CellClick;
            cmbCustomers.SelectedIndexChanged += cmbCustomers_SelectedIndexChanged;
            printDocument1.PrintPage += printDocument1_PrintPage;

            if (btnImportExcel != null)
                btnImportExcel.Click += btnImportExcel_Click;
        }

        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new frmSalesImport())
                {
                    f.ShowDialog();
                }
                frmReports.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في فتح الاستيراد: " + ex.Message, MessageType.Error);
            }
        }

        private void InitItemCodeTimer()
        {
            _itemCodeTimer = new Timer { Interval = 350 };
            _itemCodeTimer.Tick += (s, e) => { _itemCodeTimer.Stop(); TryLookupItemName(); };
        }

        // ===================== LOAD DATA =====================
        private void LoadCustomers()
        {
            _isLoadingCustomers = true;
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT PartyID, PartyName
FROM dbo.Parties
WHERE PartyType = N'Customer'
ORDER BY PartyName;", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbCustomers.DataSource = dt;
                    cmbCustomers.DisplayMember = "PartyName";
                    cmbCustomers.ValueMember = "PartyID";
                    cmbCustomers.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في تحميل العملاء: " + ex.Message, MessageType.Error);
            }
            finally { _isLoadingCustomers = false; }
        }

        private void LoadSuppliers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT PartyID, PartyName
FROM dbo.Parties
WHERE PartyType = N'Supplier'
ORDER BY PartyName;", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    cmbSuppliers.DataSource = dt;
                    cmbSuppliers.DisplayMember = "PartyName";
                    cmbSuppliers.ValueMember = "PartyID";
                    cmbSuppliers.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في تحميل الموردين: " + ex.Message, MessageType.Error);
            }
        }

        // ✅ تحميل الفاتورة للتعديل
        private void LoadInvoiceForEdit(int invoiceId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT InvoiceDate, PartyID, SupplierID, CarNumber, Total, Discount, NetTotal, Paid
FROM SalesInvoices
WHERE InvoiceID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", invoiceId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            if (reader.Read())
                            {
                                currentInvoiceId = invoiceId;
                                txtInvoiceNo.Text = invoiceId.ToString();
                                dtInvoiceDate.Value = Convert.ToDateTime(reader["InvoiceDate"]);
                                txtCarNumber.Text = reader["CarNumber"]?.ToString() ?? "";

                                if (reader["PartyID"] != DBNull.Value)
                                    cmbCustomers.SelectedValue = Convert.ToInt32(reader["PartyID"]);

                                if (reader["SupplierID"] != DBNull.Value)
                                    cmbSuppliers.SelectedValue = Convert.ToInt32(reader["SupplierID"]);

                                numDiscount.Value = Convert.ToDecimal(reader["Discount"]) /
                                    (dgvItems.Rows.Count > 0 ? ParseDecimal(dgvItems.Rows[0].Cells["Price"].Value) : 1);
                                numPaid.Value = Convert.ToDecimal(reader["Paid"]);
                            }
                        }
                    }

                    using (SqlCommand cmd = new SqlCommand(@"
SELECT ItemCode, ItemName, Qty, Price
FROM SalesInvoiceItems
WHERE InvoiceID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", invoiceId);

                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dgvItems.Rows.Clear();

                            while (reader.Read())
                            {
                                decimal qty = Convert.ToDecimal(reader["Qty"]);
                                decimal price = Convert.ToDecimal(reader["Price"]);

                                dgvItems.Rows.Add(
                                    reader["ItemCode"].ToString(),
                                    reader["ItemName"].ToString(),
                                    qty.ToString("N2"),
                                    price.ToString("N2"),
                                    (qty * price).ToString("N2")
                                );
                            }
                        }
                    }

                    CalculateTotals();
                }

                btnSave.Text = "💾 تحديث الفاتورة";
                btnNew.Text = "❌ إلغاء";
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في تحميل الفاتورة: " + ex.Message, MessageType.Error);
            }
        }

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Clear();
            _itemCodeTimer.Stop();
            _itemCodeTimer.Start();
        }

        private void txtItemCode_Leave(object sender, EventArgs e)
        {
            TryLookupItemName();
        }

        private void TryLookupItemName()
        {
            txtItemName.Clear();
            if (!int.TryParse(txtItemCode.Text.Trim(), out int code)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT ItemName FROM Items WHERE ItemCode=@code", con))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null) txtItemName.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ: " + ex.Message, MessageType.Error);
            }
        }

        // ===================== CALCULATIONS =====================
        private void AnyValueChanged(object sender, EventArgs e)
        {
            txtLineTotal.Text = (numQty.Value * numPrice.Value).ToString("N2");
            CalculateTotals();
        }

        private void numDiscount_ValueChanged(object sender, EventArgs e)
        {
            CalculateTotals();
        }

        private void CalculateTotals()
        {
            decimal subtotal = 0;
            decimal unitPrice = 0;
            decimal totalQty = 0;

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;

                decimal qty = ParseDecimal(row.Cells["Qty"].Value);
                decimal price = ParseDecimal(row.Cells["Price"].Value);
                decimal total = ParseDecimal(row.Cells["Total"].Value);

                subtotal += total;
                totalQty += qty;

                if (unitPrice == 0)
                    unitPrice = price;
            }

            txtSubtotal.Text = subtotal.ToString("N2");

            decimal damagedQty = numDiscount.Value;

            if (damagedQty > totalQty)
            {
                damagedQty = totalQty;
                numDiscount.Value = totalQty;
            }

            decimal discountValue = damagedQty * unitPrice;
            txtDiscountValue.Text = discountValue.ToString("N2");

            decimal netTotal = subtotal - discountValue;
            if (netTotal < 0) netTotal = 0;
            txtNetTotal.Text = netTotal.ToString("N2");

            decimal remaining = netTotal - numPaid.Value;
            if (remaining < 0) remaining = 0;
            txtRemaining.Text = remaining.ToString("N2");
        }

        private decimal ParseDecimal(object v)
        {
            if (v == null) return 0;
            string s = v.ToString();
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal x)) return x;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out x)) return x;
            return 0;
        }

        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrEmpty(txtItemName.Text))
            {
                ShowMessage("أدخل كود صنف صحيح", MessageType.Warning);
                return;
            }
            if (numQty.Value <= 0 || numPrice.Value <= 0)
            {
                ShowMessage("أدخل كمية وسعر صحيحين", MessageType.Warning);
                return;
            }

            dgvItems.Rows.Add(
                txtItemCode.Text,
                txtItemName.Text,
                numQty.Value.ToString("N2"),
                numPrice.Value.ToString("N2"),
                (numQty.Value * numPrice.Value).ToString("N2")
            );

            txtItemCode.Clear();
            txtItemName.Clear();
            numQty.Value = 1;
            numPrice.Value = 0;
            txtLineTotal.Text = "0.00";
            CalculateTotals();
            txtItemCode.Focus();
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex >= 0 && e.ColumnIndex == dgvItems.Columns["Delete"].Index)
            {
                if (MessageBox.Show("حذف؟", "تأكيد", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) == DialogResult.Yes)
                {
                    dgvItems.Rows.RemoveAt(e.RowIndex);
                    CalculateTotals();
                }
            }
        }

        private int GetNextInvoiceNo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(InvoiceID),0)+1 FROM SalesInvoices", con))
                {
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { return 1; }
        }

        // ===================== ✅ SAVE WITH ACCOUNTING =====================
        private void btnSave_Click(object sender, EventArgs e)
        {
            if (cmbCustomers.SelectedIndex == -1)
            {
                ShowMessage("اختر العميل", MessageType.Warning);
                return;
            }
            if (dgvItems.Rows.Count == 0)
            {
                ShowMessage("أضف أصناف", MessageType.Warning);
                return;
            }

            decimal subtotal = ParseDecimal(txtSubtotal.Text);
            decimal discount = ParseDecimal(txtDiscountValue.Text);
            decimal netTotal = ParseDecimal(txtNetTotal.Text);
            decimal paid = numPaid.Value;

            if (paid > netTotal)
            {
                ShowMessage("المدفوع لا يمكن أن يكون أكبر من الصافي", MessageType.Warning);
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlTransaction tr = con.BeginTransaction())
                    {
                        try
                        {
                            if (editingInvoiceId.HasValue)
                            {
                                UpdateInvoiceWithAccounting(con, tr, editingInvoiceId.Value, subtotal, discount, netTotal, paid);
                            }
                            else
                            {
                                InsertNewInvoiceWithAccounting(con, tr, subtotal, discount, netTotal, paid);
                            }

                            tr.Commit();
                            frmReports.NotifyDataChanged();

                            ShowMessage($"✓ تم حفظ الفاتورة {currentInvoiceId}", MessageType.Success);

                            if (MessageBox.Show("طباعة الآن؟", "طباعة", MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading) == DialogResult.Yes)
                            {
                                printPreviewDialog1.ShowDialog();
                            }

                            if (editingInvoiceId.HasValue)
                            {
                                this.Close();
                            }
                            else
                            {
                                NewInvoice();
                            }
                        }
                        catch
                        {
                            tr.Rollback();
                            throw;
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ: " + ex.Message, MessageType.Error);
            }
        }

        // ✅ إنشاء فاتورة جديدة
        private void InsertNewInvoiceWithAccounting(SqlConnection con, SqlTransaction tr, decimal subtotal, decimal discount, decimal netTotal, decimal paid)
        {
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.SalesInvoices (InvoiceDate, PartyID, SupplierID, CarNumber, Total, Discount, NetTotal, Paid)
VALUES (@Date, @PartyID, @Supp, @Car, @Total, @Discount, @NetTotal, @Paid);
SELECT CAST(SCOPE_IDENTITY() AS INT) AS InvoiceID;", con, tr))
            {
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = dtInvoiceDate.Value.Date;
                cmd.Parameters.Add("@PartyID", SqlDbType.Int).Value = Convert.ToInt32(cmbCustomers.SelectedValue);
                cmd.Parameters.Add("@Supp", SqlDbType.Int).Value = cmbSuppliers.SelectedIndex == -1 ?
                    (object)DBNull.Value : Convert.ToInt32(cmbSuppliers.SelectedValue);
                cmd.Parameters.Add("@Car", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(txtCarNumber.Text) ? (object)DBNull.Value : txtCarNumber.Text.Trim();
                cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = subtotal;
                cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = discount;
                cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = netTotal;
                cmd.Parameters.Add("@Paid", SqlDbType.Decimal).Value = paid;

                currentInvoiceId = Convert.ToInt32(cmd.ExecuteScalar());
                txtInvoiceNo.Text = currentInvoiceId.ToString();
            }

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;

                using (SqlCommand ci = new SqlCommand(@"
INSERT INTO dbo.SalesInvoiceItems (InvoiceID, ItemCode, ItemName, Qty, Price)
VALUES (@Inv, @Code, @Name, @Qty, @Price);", con, tr))
                {
                    ci.Parameters.Add("@Inv", SqlDbType.Int).Value = currentInvoiceId;
                    ci.Parameters.Add("@Code", SqlDbType.Int).Value = Convert.ToInt32(row.Cells["ItemCode"].Value);
                    ci.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = Convert.ToString(row.Cells["ItemName"].Value) ?? "";
                    ci.Parameters.Add("@Qty", SqlDbType.Decimal).Value = ParseDecimal(row.Cells["Qty"].Value);
                    ci.Parameters.Add("@Price", SqlDbType.Decimal).Value = ParseDecimal(row.Cells["Price"].Value);
                    ci.ExecuteNonQuery();
                }
            }

            CreateAccountingEntries(con, tr, dtInvoiceDate.Value.Date, GetCustomerName(), netTotal, paid);
        }

        // ✅ تحديث فاتورة موجودة
        private void UpdateInvoiceWithAccounting(SqlConnection con, SqlTransaction tr, int invoiceId, decimal subtotal, decimal discount, decimal netTotal, decimal paid)
        {
            DeleteOldAccountingEntries(con, tr, invoiceId);

            using (SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.SalesInvoices
SET InvoiceDate = @Date,
    PartyID = @PartyID,
    SupplierID = @Supp,
    CarNumber = @Car,
    Total = @Total,
    Discount = @Discount,
    NetTotal = @NetTotal,
    Paid = @Paid
WHERE InvoiceID = @InvoiceID", con, tr))
            {
                cmd.Parameters.Add("@Date", SqlDbType.Date).Value = dtInvoiceDate.Value.Date;
                cmd.Parameters.Add("@PartyID", SqlDbType.Int).Value = Convert.ToInt32(cmbCustomers.SelectedValue);
                cmd.Parameters.Add("@Supp", SqlDbType.Int).Value = cmbSuppliers.SelectedIndex == -1 ?
                    (object)DBNull.Value : Convert.ToInt32(cmbSuppliers.SelectedValue);
                cmd.Parameters.Add("@Car", SqlDbType.NVarChar, 50).Value =
                    string.IsNullOrWhiteSpace(txtCarNumber.Text) ? (object)DBNull.Value : txtCarNumber.Text.Trim();
                cmd.Parameters.Add("@Total", SqlDbType.Decimal).Value = subtotal;
                cmd.Parameters.Add("@Discount", SqlDbType.Decimal).Value = discount;
                cmd.Parameters.Add("@NetTotal", SqlDbType.Decimal).Value = netTotal;
                cmd.Parameters.Add("@Paid", SqlDbType.Decimal).Value = paid;
                cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;

                cmd.ExecuteNonQuery();
            }

            using (SqlCommand delCmd = new SqlCommand(@"
DELETE FROM dbo.SalesInvoiceItems WHERE InvoiceID = @InvoiceID", con, tr))
            {
                delCmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                delCmd.ExecuteNonQuery();
            }

            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;

                using (SqlCommand ci = new SqlCommand(@"
INSERT INTO dbo.SalesInvoiceItems (InvoiceID, ItemCode, ItemName, Qty, Price)
VALUES (@Inv, @Code, @Name, @Qty, @Price);", con, tr))
                {
                    ci.Parameters.Add("@Inv", SqlDbType.Int).Value = invoiceId;
                    ci.Parameters.Add("@Code", SqlDbType.Int).Value = Convert.ToInt32(row.Cells["ItemCode"].Value);
                    ci.Parameters.Add("@Name", SqlDbType.NVarChar, 200).Value = Convert.ToString(row.Cells["ItemName"].Value) ?? "";
                    ci.Parameters.Add("@Qty", SqlDbType.Decimal).Value = ParseDecimal(row.Cells["Qty"].Value);
                    ci.Parameters.Add("@Price", SqlDbType.Decimal).Value = ParseDecimal(row.Cells["Price"].Value);
                    ci.ExecuteNonQuery();
                }
            }

            CreateAccountingEntries(con, tr, dtInvoiceDate.Value.Date, GetCustomerName(), netTotal, paid);
            currentInvoiceId = invoiceId;
        }

        // ✅ حذف القيود القديمة
        private void DeleteOldAccountingEntries(SqlConnection con, SqlTransaction tr, int invoiceId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
DELETE FROM JournalEntries 
WHERE InvoiceID = @InvoiceID AND InvoiceType = 'Sales'", con, tr))
            {
                cmd.Parameters.Add("@InvoiceID", SqlDbType.Int).Value = invoiceId;
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ إنشاء القيود المحاسبية
        private void CreateAccountingEntries(SqlConnection con, SqlTransaction tr, DateTime date, string customerName, decimal netTotal, decimal paid)
        {
            InsertJournalEntry(con, tr, date, customerName, netTotal, 0);
            InsertJournalEntry(con, tr, date, "المبيعات", 0, netTotal);

            if (paid > 0)
            {
                InsertJournalEntry(con, tr, date, "الصندوق", paid, 0);
                InsertJournalEntry(con, tr, date, customerName, 0, paid);
            }
        }

        private void InsertJournalEntry(SqlConnection con, SqlTransaction tr, DateTime date, string accountName, decimal debit, decimal credit)
        {
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO JournalEntries (EntryDate, AccountName, Debit, Credit, InvoiceID, InvoiceType)
VALUES (@Date, @Acc, @Dr, @Cr, @Inv, 'Sales')", con, tr))
            {
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Acc", accountName);
                cmd.Parameters.AddWithValue("@Dr", debit);
                cmd.Parameters.AddWithValue("@Cr", credit);
                cmd.Parameters.AddWithValue("@Inv", currentInvoiceId);
                cmd.ExecuteNonQuery();
            }
        }

        private string GetCustomerName()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT PartyName FROM Parties WHERE PartyID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", cmbCustomers.SelectedValue);
                    con.Open();
                    return cmd.ExecuteScalar()?.ToString() ?? "العميل";
                }
            }
            catch { return "العميل"; }
        }

        private void cmbCustomers_SelectedIndexChanged(object sender, EventArgs e)
        {
            if (_isLoadingCustomers || cmbCustomers.SelectedIndex == -1) return;
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT JE.EntryDate [التاريخ], JE.InvoiceID [فاتورة], JE.Debit [مدين], JE.Credit [دائن],
(JE.Debit-JE.Credit) [الحركة]
FROM JournalEntries JE
INNER JOIN SalesInvoices SI ON JE.InvoiceID=SI.InvoiceID
WHERE SI.PartyID=@Cust AND JE.InvoiceType='Sales'
ORDER BY JE.EntryDate", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@Cust", cmbCustomers.SelectedValue);
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvStatement.DataSource = dt;
                }
            }
            catch { }
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            if (editingInvoiceId.HasValue)
            {
                this.Close();
            }
            else
            {
                NewInvoice();
            }
        }

        private void NewInvoice()
        {
            currentInvoiceId = 0;
            editingInvoiceId = null;
            txtInvoiceNo.Text = GetNextInvoiceNo().ToString();
            dtInvoiceDate.Value = DateTime.Today;
            txtCarNumber.Clear();
            cmbCustomers.SelectedIndex = -1;
            cmbSuppliers.SelectedIndex = -1;
            dgvItems.Rows.Clear();
            dgvStatement.DataSource = null;

            txtSubtotal.Text = "0.00";
            numDiscount.Value = 0;
            txtDiscountValue.Text = "0.00";
            txtNetTotal.Text = "0.00";
            numPaid.Value = 0;
            txtRemaining.Text = "0.00";

            txtItemCode.Clear();
            txtItemName.Clear();
            numQty.Value = 1;
            numPrice.Value = 0;
            txtLineTotal.Text = "0.00";

            btnSave.Text = "💾 حفظ";
            btnNew.Text = "🆕 جديد";

            txtItemCode.Focus();
        }

        private void btnPrint_Click(object sender, EventArgs e)
        {
            if (currentInvoiceId == 0)
            {
                ShowMessage("احفظ الفاتورة أولاً", MessageType.Warning);
                return;
            }
            printPreviewDialog1.Document = printDocument1;
            printPreviewDialog1.ShowDialog();
        }

        // ===================== PRINT =====================
        private void printDocument1_PrintPage(object sender, PrintPageEventArgs e)
        {
            Graphics g = e.Graphics;
            float y = 30, x = 40, w = e.MarginBounds.Width;

            if (logoImage != null)
            {
                g.DrawImage(logoImage, w / 2 - 60, y, 120, 120);
                y += 130;
            }

            Font t = new Font("Arial", 20, FontStyle.Bold);
            SizeF sz = g.MeasureString("شركة ثمار للتجارة والتوريدات", t);
            g.DrawString("شركة ثمار للتجارة والتوريدات", t, Brushes.Black, (w - sz.Width) / 2, y);
            y += 35;

            g.DrawString("Thimar Trading Company", new Font("Arial", 11), Brushes.Gray, (w - 200) / 2, y);
            y += 25;

            g.DrawString("معاً نجني، معاً نكبر...", new Font("Arial", 9), new SolidBrush(Color.FromArgb(255, 140, 0)), (w - 150) / 2, y);
            y += 30;

            g.DrawLine(new Pen(Color.FromArgb(45, 80, 22), 2), x, y, w, y);
            y += 15;

            g.DrawString($"فاتورة مبيعات رقم: {txtInvoiceNo.Text}", new Font("Arial", 12, FontStyle.Bold), Brushes.Black, x, y);
            g.DrawString($"التاريخ: {dtInvoiceDate.Value:yyyy-MM-dd}", new Font("Arial", 10), Brushes.Black, w - 150, y);
            y += 30;

            g.DrawString($"العميل: {cmbCustomers.Text}", new Font("Arial", 10), Brushes.Black, x, y);
            if (!string.IsNullOrEmpty(txtCarNumber.Text))
                g.DrawString($" رقم السيارة: {txtCarNumber.Text}", new Font("Arial", 10), Brushes.Black, w - 150, y);
            y += 40;

            float c = w / 5;
            g.FillRectangle(new SolidBrush(Color.FromArgb(45, 80, 22)), x, y, w - 30, 25);
            Font h = new Font("Arial", 10, FontStyle.Bold);
            g.DrawString("الكود", h, Brushes.White, x + 10, y + 5);
            g.DrawString("الصنف", h, Brushes.White, x + c, y + 5);
            g.DrawString("الكمية", h, Brushes.White, x + c * 2.5f, y + 5);
            g.DrawString("السعر", h, Brushes.White, x + c * 3.3f, y + 5);
            g.DrawString("الإجمالي", h, Brushes.White, x + c * 4.2f, y + 5);
            y += 30;

            Font n = new Font("Arial", 10);
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                g.DrawString(row.Cells["ItemCode"].Value.ToString(), n, Brushes.Black, x + 10, y);
                g.DrawString(row.Cells["ItemName"].Value.ToString(), n, Brushes.Black, x + c, y);
                g.DrawString(row.Cells["Qty"].Value.ToString(), n, Brushes.Black, x + c * 2.5f, y);
                g.DrawString(row.Cells["Price"].Value.ToString(), n, Brushes.Black, x + c * 3.3f, y);
                g.DrawString(row.Cells["Total"].Value.ToString(), n, Brushes.Black, x + c * 4.2f, y);
                y += 22;
            }

            y += 10;
            g.DrawLine(new Pen(Color.FromArgb(45, 80, 22), 2), x, y, w, y);
            y += 20;

            Font b = new Font("Arial", 12, FontStyle.Bold);

            g.DrawString("الإجمالي قبل التالف:", n, Brushes.Black, x + c * 2.8f, y);
            g.DrawString(txtSubtotal.Text, n, Brushes.Black, x + c * 4.2f, y);
            y += 25;

            if (numDiscount.Value > 0)
            {
                g.DrawString("كمية التالف:", new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(220, 53, 69)), x + c * 2.8f, y);
                g.DrawString(numDiscount.Value.ToString("N2"), new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(220, 53, 69)), x + c * 4.2f, y);
                y += 22;

                g.DrawString("قيمة التالف:", new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(220, 53, 69)), x + c * 2.8f, y);
                g.DrawString("- " + txtDiscountValue.Text, new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(220, 53, 69)), x + c * 4.2f, y);
                y += 25;

                g.DrawLine(Pens.Gray, x + c * 2.8f, y, w, y);
                y += 10;
            }

            g.DrawString("الصافي المستحق:", b, new SolidBrush(Color.FromArgb(45, 80, 22)), x + c * 2.8f, y);
            g.DrawString(txtNetTotal.Text, b, new SolidBrush(Color.FromArgb(45, 80, 22)), x + c * 4.2f, y);
            y += 30;

            g.DrawString("المدفوع:", n, Brushes.Black, x + c * 2.8f, y);
            g.DrawString(numPaid.Value.ToString("N2"), n, Brushes.Black, x + c * 4.2f, y);
            y += 25;

            g.DrawString("المتبقي:", new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(255, 140, 0)), x + c * 2.8f, y);
            g.DrawString(txtRemaining.Text, new Font("Arial", 11, FontStyle.Bold), new SolidBrush(Color.FromArgb(255, 140, 0)), x + c * 4.2f, y);

            y = e.MarginBounds.Bottom + 10;
            g.DrawLine(Pens.Gray, x, y, w, y);
            g.DrawString("شكراً لتعاملكم معنا - ثمار", new Font("Arial", 8), Brushes.Gray, (w - 150) / 2, y + 5);
        }

        private void btnExportPDF_Click(object sender, EventArgs e)
        {
            if (currentInvoiceId == 0)
            {
                ShowMessage("احفظ الفاتورة أولاً", MessageType.Warning);
                return;
            }
            ShowMessage("استخدم Print to PDF من الطباعة", MessageType.Success);
            printPreviewDialog1.ShowDialog();
        }

        private void ShowMessage(string msg, MessageType type)
        {
            MessageBoxIcon icon = type == MessageType.Success ? MessageBoxIcon.Information :
                                 type == MessageType.Warning ? MessageBoxIcon.Warning : MessageBoxIcon.Error;
            MessageBox.Show(msg, "ثمار", MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private enum MessageType { Success, Warning, Error }
    }
}