using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmPurchaseInvoice : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";
        private int currentInvoiceId = 0;
        private bool _isLoadingSuppliers = false;
        private Timer _itemCodeTimer;
        private DataTable dtContractors;

        // ✅ للتعديل
        private int? editingInvoiceId = null;

        // ===================== CONSTRUCTORS =====================
        public frmPurchaseInvoice()
        {
            InitializeComponent();
            PrepareGrid();
            HookEvents();
            LoadSuppliers();
            LoadContractors();
            InitItemCodeTimer();
            NewInvoice();
        }

        // ✅ Constructor للتعديل
        public frmPurchaseInvoice(int invoiceId)
        {
            InitializeComponent();
            PrepareGrid();
            HookEvents();
            LoadSuppliers();
            LoadContractors();
            InitItemCodeTimer();

            editingInvoiceId = invoiceId;
            LoadInvoiceForEdit(invoiceId);
        }

        // ===================== GRID SETUP =====================
        private void PrepareGrid()
        {
            dgvItems.Columns.Clear();
            dgvItems.BackgroundColor = Color.White;
            dgvItems.BorderStyle = BorderStyle.None;
            dgvItems.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            dgvItems.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvItems.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvItems.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvItems.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvItems.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvItems.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvItems.ColumnHeadersHeight = 40;
            dgvItems.EnableHeadersVisualStyles = false;

            dgvItems.Columns.Add("ItemCode", "كود الصنف");
            dgvItems.Columns.Add("ItemName", "اسم الصنف");
            dgvItems.Columns.Add("Weight", "الوزن (كجم)");
            dgvItems.Columns.Add("Price", "السعر/كجم");
            dgvItems.Columns.Add("DiscountPercent", "خصم %");
            dgvItems.Columns.Add("TotalAfterDiscount", "الإجمالي");

            var btnDelete = new DataGridViewButtonColumn
            {
                Name = "Delete",
                HeaderText = "حذف",
                Text = "❌",
                UseColumnTextForButtonValue = true,
                Width = 60
            };
            dgvItems.Columns.Add(btnDelete);

            dgvItems.AllowUserToAddRows = false;
            dgvItems.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvItems.RowTemplate.Height = 35;
        }

        // ===================== EVENTS =====================
        private void HookEvents()
        {
            btnAddItem.Click += btnAddItem_Click;
            btnSave.Click += btnSave_Click;
            btnNew.Click += btnNew_Click;

            if (btnImportExcel != null)
                btnImportExcel.Click += btnImportExcel_Click;

            numWeight.ValueChanged += AnyValueChanged;
            numPrice.ValueChanged += AnyValueChanged;
            numDiscountPercent.ValueChanged += AnyValueChanged;

            numLaborCostPerKg.ValueChanged += CalculateLaborTotal_Event;
            numSortingCost.ValueChanged += CalculateTotals_Event;
            numSupervisorCost.ValueChanged += CalculateTotals_Event;

            txtItemCode.Leave += txtItemCode_Leave;
            txtItemCode.TextChanged += txtItemCode_TextChanged;

            dgvItems.CellClick += dgvItems_CellClick;

            cmbLaborContractor.SelectedIndexChanged += (s, e) =>
            {
                txtLaborContractor.Text = cmbLaborContractor.SelectedIndex >= 0 ? cmbLaborContractor.Text : "";
            };
            cmbSortingContractor.SelectedIndexChanged += (s, e) =>
            {
                txtSortingContractor.Text = cmbSortingContractor.SelectedIndex >= 0 ? cmbSortingContractor.Text : "";
            };
            cmbSupervisorContractor.SelectedIndexChanged += (s, e) =>
            {
                txtSortingSupervisor.Text = cmbSupervisorContractor.SelectedIndex >= 0 ? cmbSupervisorContractor.Text : "";
            };
        }

        private void dgvItems_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            if (e.ColumnIndex == dgvItems.Columns["Delete"].Index)
            {
                if (MessageBox.Show("هل تريد حذف هذا الصنف؟", "تأكيد الحذف",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) == DialogResult.Yes)
                {
                    dgvItems.Rows.RemoveAt(e.RowIndex);
                    CalculateTotals();
                }
            }
        }

        private void InitItemCodeTimer()
        {
            _itemCodeTimer = new Timer { Interval = 350 };
            _itemCodeTimer.Tick += (s, e) => { _itemCodeTimer.Stop(); TryLookupItemName(); };
        }

        // ===================== LOAD DATA =====================
        private void LoadSuppliers()
        {
            _isLoadingSuppliers = true;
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
            finally { _isLoadingSuppliers = false; }
        }

        private void LoadContractors()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT PartyID, PartyName
FROM dbo.Parties
WHERE PartyType = N'Contractor'
ORDER BY PartyName;", con))
                {
                    dtContractors = new DataTable();
                    da.Fill(dtContractors);
                }

                cmbLaborContractor.DataSource = dtContractors.Copy();
                cmbLaborContractor.DisplayMember = "PartyName";
                cmbLaborContractor.ValueMember = "PartyID";
                cmbLaborContractor.SelectedIndex = -1;

                cmbSortingContractor.DataSource = dtContractors.Copy();
                cmbSortingContractor.DisplayMember = "PartyName";
                cmbSortingContractor.ValueMember = "PartyID";
                cmbSortingContractor.SelectedIndex = -1;

                cmbSupervisorContractor.DataSource = dtContractors.Copy();
                cmbSupervisorContractor.DisplayMember = "PartyName";
                cmbSupervisorContractor.ValueMember = "PartyID";
                cmbSupervisorContractor.SelectedIndex = -1;
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في تحميل المقاولين: " + ex.Message, MessageType.Error);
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

                    // Header
                    using (SqlCommand cmd = new SqlCommand(@"
SELECT InvoiceDate, PartyID, CarNumber, ItemsTotal,
       LaborContractor, LaborContractorPartyID, LaborCostPerKg, LaborTotal,
       SortingContractor, SortingContractorPartyID, SortingCost,
       SortingSupervisor, SupervisorContractorPartyID, SupervisorCost,
       GrandTotal
FROM PurchaseInvoices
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
                                    cmbSuppliers.SelectedValue = Convert.ToInt32(reader["PartyID"]);

                                txtLaborContractor.Text = reader["LaborContractor"]?.ToString() ?? "";
                                if (reader["LaborContractorPartyID"] != DBNull.Value)
                                    cmbLaborContractor.SelectedValue = Convert.ToInt32(reader["LaborContractorPartyID"]);

                                numLaborCostPerKg.Value = ClampNumeric(numLaborCostPerKg, ParseDecimalSafe(reader["LaborCostPerKg"]));

                                txtSortingContractor.Text = reader["SortingContractor"]?.ToString() ?? "";
                                if (reader["SortingContractorPartyID"] != DBNull.Value)
                                    cmbSortingContractor.SelectedValue = Convert.ToInt32(reader["SortingContractorPartyID"]);

                                numSortingCost.Value = ClampNumeric(numSortingCost, ParseDecimalSafe(reader["SortingCost"]));

                                txtSortingSupervisor.Text = reader["SortingSupervisor"]?.ToString() ?? "";
                                if (reader["SupervisorContractorPartyID"] != DBNull.Value)
                                    cmbSupervisorContractor.SelectedValue = Convert.ToInt32(reader["SupervisorContractorPartyID"]);

                                numSupervisorCost.Value = ClampNumeric(numSupervisorCost, ParseDecimalSafe(reader["SupervisorCost"]));
                            }
                        }
                    }

                    // Items
                    using (SqlCommand cmd = new SqlCommand(@"
SELECT ItemCode, ItemName, Weight, Price, DiscountPercent, TotalAfterDiscount
FROM PurchaseInvoiceItems
WHERE InvoiceID = @id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", invoiceId);
                        using (SqlDataReader reader = cmd.ExecuteReader())
                        {
                            dgvItems.Rows.Clear();
                            while (reader.Read())
                            {
                                decimal weight = ParseDecimalSafe(reader["Weight"]);
                                decimal price = ParseDecimalSafe(reader["Price"]);
                                decimal discountPercent = ParseDecimalSafe(reader["DiscountPercent"]);
                                decimal total = ParseDecimalSafe(reader["TotalAfterDiscount"]);

                                dgvItems.Rows.Add(
                                    reader["ItemCode"].ToString(),
                                    reader["ItemName"].ToString(),
                                    weight.ToString("N2", CultureInfo.InvariantCulture),
                                    price.ToString("N2", CultureInfo.InvariantCulture),
                                    discountPercent.ToString("N2", CultureInfo.InvariantCulture),
                                    total.ToString("N2", CultureInfo.InvariantCulture)
                                );
                            }
                        }
                    }

                    CalculateLaborTotal();
                    CalculateTotals();
                }

                this.Text = $"تعديل فاتورة مشتريات رقم {currentInvoiceId}";
                btnSave.Text = "💾 حفظ التعديل";
                ShowMessage($"تم تحميل فاتورة المشتريات رقم {currentInvoiceId} للتعديل", MessageType.Success);
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في تحميل الفاتورة: " + ex.Message, MessageType.Error);
            }
        }

        private decimal ClampNumeric(NumericUpDown ctrl, decimal value)
        {
            if (value < ctrl.Minimum) return ctrl.Minimum;
            if (value > ctrl.Maximum) return ctrl.Maximum;
            return value;
        }

        // ===================== ITEM LOOKUP =====================
        private void txtItemCode_Leave(object sender, EventArgs e) => TryLookupItemName();

        private void txtItemCode_TextChanged(object sender, EventArgs e)
        {
            txtItemName.Clear();
            _itemCodeTimer.Stop();
            _itemCodeTimer.Start();
        }

        private void TryLookupItemName()
        {
            txtItemName.Clear();
            string t = txtItemCode.Text.Trim();
            if (t.Length == 0) return;
            if (!int.TryParse(t, out int code)) return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT ItemName FROM Items WHERE ItemCode=@code", con))
                {
                    cmd.Parameters.AddWithValue("@code", code);
                    con.Open();
                    object result = cmd.ExecuteScalar();
                    if (result != null && result != DBNull.Value)
                        txtItemName.Text = result.ToString();
                }
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في البحث عن الصنف: " + ex.Message, MessageType.Error);
            }
        }

        // ===================== CALCULATIONS =====================
        private void AnyValueChanged(object sender, EventArgs e) => CalculateLineTotal();

        private void CalculateLineTotal()
        {
            decimal weight = numWeight.Value;
            decimal price = numPrice.Value;
            decimal discountPercent = numDiscountPercent.Value;

            decimal totalBeforeDiscount = weight * price;
            decimal discountAmount = totalBeforeDiscount * (discountPercent / 100);
            decimal totalAfterDiscount = totalBeforeDiscount - discountAmount;

            txtLineTotal.Text = totalAfterDiscount.ToString("N2", CultureInfo.InvariantCulture);
        }

        private void CalculateLaborTotal_Event(object sender, EventArgs e) => CalculateLaborTotal();

        private void CalculateLaborTotal()
        {
            decimal totalWeight = GetTotalWeight();
            decimal costPerKg = numLaborCostPerKg.Value;
            decimal laborTotal = totalWeight * costPerKg;

            txtLaborTotal.Text = laborTotal.ToString("N2", CultureInfo.InvariantCulture);
            CalculateTotals();
        }

        private void CalculateTotals_Event(object sender, EventArgs e) => CalculateTotals();

        private decimal GetTotalWeight()
        {
            decimal totalWeight = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                object val = row.Cells["Weight"].Value;
                if (val != null)
                    totalWeight += ParseDecimalSafe(val);
            }
            return totalWeight;
        }

        private void CalculateTotals()
        {
            decimal itemsTotal = 0;
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;
                object val = row.Cells["TotalAfterDiscount"].Value;
                if (val != null)
                    itemsTotal += ParseDecimalSafe(val);
            }

            decimal laborTotal = ParseDecimalSafe(txtLaborTotal.Text);
            decimal sortingCost = numSortingCost.Value;
            decimal supervisorCost = numSupervisorCost.Value;

            decimal grandTotal = itemsTotal + laborTotal + sortingCost + supervisorCost;

            txtItemsTotal.Text = itemsTotal.ToString("N2", CultureInfo.InvariantCulture);
            txtGrandTotal.Text = grandTotal.ToString("N2", CultureInfo.InvariantCulture);
        }

        private decimal ParseDecimalSafe(object v)
        {
            if (v == null || v == DBNull.Value) return 0;
            if (v is decimal d) return d;
            string s = Convert.ToString(v);
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.InvariantCulture, out decimal x)) return x;
            if (decimal.TryParse(s, NumberStyles.Any, CultureInfo.CurrentCulture, out x)) return x;
            return 0;
        }

        // ===================== ADD ITEM =====================
        private void btnAddItem_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtItemName.Text))
            {
                ShowMessage("الرجاء إدخال كود صنف صحيح", MessageType.Warning);
                txtItemCode.Focus();
                return;
            }

            if (numWeight.Value <= 0)
            {
                ShowMessage("الرجاء إدخال وزن صحيح", MessageType.Warning);
                numWeight.Focus();
                return;
            }

            if (numPrice.Value <= 0)
            {
                ShowMessage("الرجاء إدخال سعر صحيح", MessageType.Warning);
                numPrice.Focus();
                return;
            }

            decimal weight = numWeight.Value;
            decimal price = numPrice.Value;
            decimal discountPercent = numDiscountPercent.Value;

            decimal totalBeforeDiscount = weight * price;
            decimal discountAmount = totalBeforeDiscount * (discountPercent / 100);
            decimal totalAfterDiscount = totalBeforeDiscount - discountAmount;

            dgvItems.Rows.Add(
                txtItemCode.Text.Trim(),
                txtItemName.Text.Trim(),
                weight.ToString("N2", CultureInfo.InvariantCulture),
                price.ToString("N2", CultureInfo.InvariantCulture),
                discountPercent.ToString("N2", CultureInfo.InvariantCulture),
                totalAfterDiscount.ToString("N2", CultureInfo.InvariantCulture)
            );

            ClearItem();
            CalculateLaborTotal();
            CalculateTotals();
            txtItemCode.Focus();
        }

        private void ClearItem()
        {
            txtItemCode.Clear();
            txtItemName.Clear();
            numWeight.Value = 0;
            numPrice.Value = 0;
            numDiscountPercent.Value = 0;
            txtLineTotal.Text = "0.00";
        }

        // ===================== SAVE =====================
        private int GetNextInvoiceNo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT ISNULL(MAX(InvoiceID),0) + 1 FROM PurchaseInvoices", con))
                {
                    con.Open();
                    return Convert.ToInt32(cmd.ExecuteScalar());
                }
            }
            catch { return 1; }
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (_isLoadingSuppliers) return;

            if (cmbSuppliers.SelectedIndex == -1 || cmbSuppliers.SelectedValue == null)
            {
                ShowMessage("الرجاء اختيار المورد", MessageType.Warning);
                return;
            }

            if (dgvItems.Rows.Count == 0)
            {
                ShowMessage("الرجاء إضافة أصناف للفاتورة", MessageType.Warning);
                return;
            }

            int PartyID = Convert.ToInt32(cmbSuppliers.SelectedValue);
            decimal itemsTotal = ParseDecimalSafe(txtItemsTotal.Text);
            decimal laborTotal = ParseDecimalSafe(txtLaborTotal.Text);
            decimal sortingCost = numSortingCost.Value;
            decimal supervisorCost = numSupervisorCost.Value;
            decimal grandTotal = ParseDecimalSafe(txtGrandTotal.Text);

            int? laborContractorId = (cmbLaborContractor.SelectedValue == null) ? (int?)null : Convert.ToInt32(cmbLaborContractor.SelectedValue);
            int? sortingContractorId = (cmbSortingContractor.SelectedValue == null) ? (int?)null : Convert.ToInt32(cmbSortingContractor.SelectedValue);
            int? supervisorContractorId = (cmbSupervisorContractor.SelectedValue == null) ? (int?)null : Convert.ToInt32(cmbSupervisorContractor.SelectedValue);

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
                                UpdateInvoiceWithAccounting(con, tr, editingInvoiceId.Value, PartyID,
                                    itemsTotal, laborTotal, sortingCost, supervisorCost, grandTotal,
                                    laborContractorId, sortingContractorId, supervisorContractorId);
                            }
                            else
                            {
                                InsertNewInvoiceWithAccounting(con, tr, PartyID,
                                    itemsTotal, laborTotal, sortingCost, supervisorCost, grandTotal,
                                    laborContractorId, sortingContractorId, supervisorContractorId);
                            }

                            tr.Commit();
                            frmReports.NotifyDataChanged();

                            ShowMessage($"✓ تم حفظ فاتورة المشتريات رقم {currentInvoiceId} بنجاح", MessageType.Success);

                            if (editingInvoiceId.HasValue)
                            {
                                this.DialogResult = DialogResult.OK;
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
                ShowMessage("خطأ في حفظ الفاتورة: " + ex.Message, MessageType.Error);
            }
        }

        // ✅ إنشاء فاتورة جديدة مع القيود
        private void InsertNewInvoiceWithAccounting(SqlConnection con, SqlTransaction tr, int partyId,
            decimal itemsTotal, decimal laborTotal, decimal sortingCost, decimal supervisorCost, decimal grandTotal,
            int? laborContractorId, int? sortingContractorId, int? supervisorContractorId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO PurchaseInvoices 
(InvoiceDate, PartyID, CarNumber, ItemsTotal,
 LaborContractor, LaborContractorPartyID, LaborCostPerKg, LaborTotal, 
 SortingContractor, SortingContractorPartyID, SortingCost, 
 SortingSupervisor, SupervisorContractorPartyID, SupervisorCost, 
 GrandTotal)
OUTPUT INSERTED.InvoiceID
VALUES 
(@Date, @Supp, @Car, @ItemsTotal,
 @LaborCont, @LaborContID, @LaborCostKg, @LaborTotal,
 @SortCont, @SortContID, @SortCost,
 @SortSuper, @SuperContID, @SuperCost,
 @GrandTotal)", con, tr))
            {
                cmd.Parameters.AddWithValue("@Date", dtInvoiceDate.Value);
                cmd.Parameters.AddWithValue("@Supp", partyId);
                cmd.Parameters.AddWithValue("@Car", txtCarNumber.Text ?? "");
                cmd.Parameters.AddWithValue("@ItemsTotal", itemsTotal);
                cmd.Parameters.AddWithValue("@LaborCont", txtLaborContractor.Text ?? "");
                cmd.Parameters.AddWithValue("@LaborContID", (object)laborContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LaborCostKg", numLaborCostPerKg.Value);
                cmd.Parameters.AddWithValue("@LaborTotal", laborTotal);
                cmd.Parameters.AddWithValue("@SortCont", txtSortingContractor.Text ?? "");
                cmd.Parameters.AddWithValue("@SortContID", (object)sortingContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SortCost", sortingCost);
                cmd.Parameters.AddWithValue("@SortSuper", txtSortingSupervisor.Text ?? "");
                cmd.Parameters.AddWithValue("@SuperContID", (object)supervisorContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SuperCost", supervisorCost);
                cmd.Parameters.AddWithValue("@GrandTotal", grandTotal);

                currentInvoiceId = Convert.ToInt32(cmd.ExecuteScalar());
                txtInvoiceNo.Text = currentInvoiceId.ToString();
            }

            InsertPurchaseItems(con, tr, currentInvoiceId);
            CreateAccountingEntries(con, tr, dtInvoiceDate.Value, partyId, itemsTotal, laborTotal, sortingCost, supervisorCost);
        }

        // ✅ تحديث فاتورة موجودة مع القيود
        private void UpdateInvoiceWithAccounting(SqlConnection con, SqlTransaction tr, int invoiceId, int partyId,
            decimal itemsTotal, decimal laborTotal, decimal sortingCost, decimal supervisorCost, decimal grandTotal,
            int? laborContractorId, int? sortingContractorId, int? supervisorContractorId)
        {
            DeleteOldAccountingEntries(con, tr, invoiceId);

            using (SqlCommand cmd = new SqlCommand(@"
UPDATE PurchaseInvoices
SET InvoiceDate = @Date,
    PartyID = @Supp,
    CarNumber = @Car,
    ItemsTotal = @ItemsTotal,
    LaborContractor = @LaborCont,
    LaborContractorPartyID = @LaborContID,
    LaborCostPerKg = @LaborCostKg,
    LaborTotal = @LaborTotal,
    SortingContractor = @SortCont,
    SortingContractorPartyID = @SortContID,
    SortingCost = @SortCost,
    SortingSupervisor = @SortSuper,
    SupervisorContractorPartyID = @SuperContID,
    SupervisorCost = @SuperCost,
    GrandTotal = @GrandTotal
WHERE InvoiceID = @InvoiceID", con, tr))
            {
                cmd.Parameters.AddWithValue("@Date", dtInvoiceDate.Value);
                cmd.Parameters.AddWithValue("@Supp", partyId);
                cmd.Parameters.AddWithValue("@Car", txtCarNumber.Text ?? "");
                cmd.Parameters.AddWithValue("@ItemsTotal", itemsTotal);
                cmd.Parameters.AddWithValue("@LaborCont", txtLaborContractor.Text ?? "");
                cmd.Parameters.AddWithValue("@LaborContID", (object)laborContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@LaborCostKg", numLaborCostPerKg.Value);
                cmd.Parameters.AddWithValue("@LaborTotal", laborTotal);
                cmd.Parameters.AddWithValue("@SortCont", txtSortingContractor.Text ?? "");
                cmd.Parameters.AddWithValue("@SortContID", (object)sortingContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SortCost", sortingCost);
                cmd.Parameters.AddWithValue("@SortSuper", txtSortingSupervisor.Text ?? "");
                cmd.Parameters.AddWithValue("@SuperContID", (object)supervisorContractorId ?? DBNull.Value);
                cmd.Parameters.AddWithValue("@SuperCost", supervisorCost);
                cmd.Parameters.AddWithValue("@GrandTotal", grandTotal);
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);

                cmd.ExecuteNonQuery();
            }

            using (SqlCommand delCmd = new SqlCommand("DELETE FROM PurchaseInvoiceItems WHERE InvoiceID = @InvoiceID", con, tr))
            {
                delCmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                delCmd.ExecuteNonQuery();
            }

            InsertPurchaseItems(con, tr, invoiceId);
            CreateAccountingEntries(con, tr, dtInvoiceDate.Value, partyId, itemsTotal, laborTotal, sortingCost, supervisorCost);

            currentInvoiceId = invoiceId;
        }

        private void InsertPurchaseItems(SqlConnection con, SqlTransaction tr, int invoiceId)
        {
            foreach (DataGridViewRow row in dgvItems.Rows)
            {
                if (row.IsNewRow) continue;

                int itemCode = int.Parse(Convert.ToString(row.Cells["ItemCode"].Value));
                string itemName = Convert.ToString(row.Cells["ItemName"].Value);
                decimal weight = ParseDecimalSafe(row.Cells["Weight"].Value);
                decimal price = ParseDecimalSafe(row.Cells["Price"].Value);
                decimal discountPercent = ParseDecimalSafe(row.Cells["DiscountPercent"].Value);
                decimal total = ParseDecimalSafe(row.Cells["TotalAfterDiscount"].Value);

                using (SqlCommand cmdItem = new SqlCommand(@"
INSERT INTO PurchaseInvoiceItems 
(InvoiceID, ItemCode, ItemName, Weight, Price, DiscountPercent, TotalAfterDiscount)
VALUES (@Inv, @Code, @Name, @Weight, @Price, @Discount, @Total)", con, tr))
                {
                    cmdItem.Parameters.AddWithValue("@Inv", invoiceId);
                    cmdItem.Parameters.AddWithValue("@Code", itemCode);
                    cmdItem.Parameters.AddWithValue("@Name", itemName ?? "");
                    cmdItem.Parameters.AddWithValue("@Weight", weight);
                    cmdItem.Parameters.AddWithValue("@Price", price);
                    cmdItem.Parameters.AddWithValue("@Discount", discountPercent);
                    cmdItem.Parameters.AddWithValue("@Total", total);
                    cmdItem.ExecuteNonQuery();
                }
            }
        }

        // ✅ حذف القيود القديمة
        private void DeleteOldAccountingEntries(SqlConnection con, SqlTransaction tr, int invoiceId)
        {
            using (SqlCommand cmd = new SqlCommand(@"
DELETE FROM JournalEntries 
WHERE InvoiceID = @InvoiceID AND InvoiceType = 'Purchase'", con, tr))
            {
                cmd.Parameters.AddWithValue("@InvoiceID", invoiceId);
                cmd.ExecuteNonQuery();
            }
        }

        // ✅ إنشاء القيود المحاسبية
        private void CreateAccountingEntries(SqlConnection con, SqlTransaction tr, DateTime date, int partyId,
            decimal itemsTotal, decimal laborTotal, decimal sortingCost, decimal supervisorCost)
        {
            string supplierName = GetSupplierName(partyId);

            // قيد البضاعة
            InsertJournalEntry(con, tr, date, "المشتريات", itemsTotal, 0);
            InsertJournalEntry(con, tr, date, supplierName, 0, itemsTotal);

            // قيد العمالة
            if (laborTotal > 0 && !string.IsNullOrWhiteSpace(txtLaborContractor.Text))
            {
                InsertJournalEntry(con, tr, date, "مصروفات العمالة", laborTotal, 0);
                InsertJournalEntry(con, tr, date, $"مقاول العمالة - {txtLaborContractor.Text}", 0, laborTotal);
            }

            // قيد الفرز
            if (sortingCost > 0 && !string.IsNullOrWhiteSpace(txtSortingContractor.Text))
            {
                InsertJournalEntry(con, tr, date, "مصروفات الفرز", sortingCost, 0);
                InsertJournalEntry(con, tr, date, $"مقاول الفرز - {txtSortingContractor.Text}", 0, sortingCost);
            }

            // قيد الإشراف
            if (supervisorCost > 0 && !string.IsNullOrWhiteSpace(txtSortingSupervisor.Text))
            {
                InsertJournalEntry(con, tr, date, "مصروفات الإشراف", supervisorCost, 0);
                InsertJournalEntry(con, tr, date, $"مشرف الفرز - {txtSortingSupervisor.Text}", 0, supervisorCost);
            }
        }

        private void InsertJournalEntry(SqlConnection con, SqlTransaction tr, DateTime date, string accountName, decimal debit, decimal credit)
        {
            if (debit == 0 && credit == 0) return;

            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO JournalEntries (EntryDate, AccountName, Debit, Credit, InvoiceID, InvoiceType)
VALUES (@Date, @Acc, @Dr, @Cr, @Inv, 'Purchase')", con, tr))
            {
                cmd.Parameters.AddWithValue("@Date", date);
                cmd.Parameters.AddWithValue("@Acc", accountName);
                cmd.Parameters.AddWithValue("@Dr", debit);
                cmd.Parameters.AddWithValue("@Cr", credit);
                cmd.Parameters.AddWithValue("@Inv", currentInvoiceId);
                cmd.ExecuteNonQuery();
            }
        }

        private string GetSupplierName(int partyId)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("SELECT PartyName FROM Parties WHERE PartyID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", partyId);
                    con.Open();
                    return cmd.ExecuteScalar()?.ToString() ?? "المورد";
                }
            }
            catch { return "المورد"; }
        }

        // ===================== NEW INVOICE =====================
        private void NewInvoice()
        {
            editingInvoiceId = null;
            currentInvoiceId = 0;
            dtInvoiceDate.Value = DateTime.Today;
            txtCarNumber.Clear();
            cmbSuppliers.SelectedIndex = -1;
            dgvItems.Rows.Clear();

            txtItemsTotal.Text = "0.00";
            txtLaborContractor.Clear();
            numLaborCostPerKg.Value = 0;
            txtLaborTotal.Text = "0.00";
            txtSortingContractor.Clear();
            numSortingCost.Value = 0;
            txtSortingSupervisor.Clear();
            numSupervisorCost.Value = 0;
            txtGrandTotal.Text = "0.00";

            cmbLaborContractor.SelectedIndex = -1;
            cmbSortingContractor.SelectedIndex = -1;
            cmbSupervisorContractor.SelectedIndex = -1;

            ClearItem();

            int next = GetNextInvoiceNo();
            txtInvoiceNo.Text = next.ToString();
            txtItemCode.Focus();

            this.Text = "فاتورة المشتريات";
            btnSave.Text = "💾 حفظ";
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

        // ===================== IMPORT =====================
        private void btnImportExcel_Click(object sender, EventArgs e)
        {
            try
            {
                using (var f = new frmPurchaseImport())
                {
                    f.ShowDialog(this);
                }
                frmReports.NotifyDataChanged();
            }
            catch (Exception ex)
            {
                ShowMessage("خطأ في فتح الاستيراد: " + ex.Message, MessageType.Error);
            }
        }

        // ===================== MESSAGES =====================
        private void ShowMessage(string message, MessageType type)
        {
            MessageBoxIcon icon = type == MessageType.Success ? MessageBoxIcon.Information :
                                 type == MessageType.Warning ? MessageBoxIcon.Warning : MessageBoxIcon.Error;

            MessageBox.Show(message, "ثمار - فاتورة المشتريات", MessageBoxButtons.OK, icon,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private enum MessageType { Success, Warning, Error }
    }
}