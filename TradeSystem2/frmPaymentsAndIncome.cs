using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmPaymentsAndIncome : BaseForm
    {
        private readonly string cs =
            @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private DataTable dtCustomers;
        private DataTable dtSuppliers;
        private DataTable dtContractors;
        private DataTable dtInvoices;

        public frmPaymentsAndIncome()
        {
            InitializeComponent();
            InitializeForm();
        }

        private void InitializeForm()
        {
            dtpDate.Value = DateTime.Today;

            // Payment Methods
            if (cmbPaymentMethod.Items.Count == 0)
            {
                cmbPaymentMethod.Items.Add("Cash");
                cmbPaymentMethod.Items.Add("Bank");
                cmbPaymentMethod.Items.Add("Transfer");
                cmbPaymentMethod.Items.Add("Cheque");
                cmbPaymentMethod.Items.Add("Discount");
            }
            if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;

            // Transaction Types
            cmbTransactionType.Items.Clear();
            cmbTransactionType.Items.Add("تحصيل من عميل");
            cmbTransactionType.Items.Add("خصم عميل");
            cmbTransactionType.Items.Add("دفعة مقدمة من عميل");
            cmbTransactionType.Items.Add("مرتجع عميل");

            cmbTransactionType.Items.Add("سداد مورد");
            cmbTransactionType.Items.Add("دفعة مقدمة لمورد");
            cmbTransactionType.Items.Add("مرتجع مورد");

            cmbTransactionType.Items.Add("سداد مقاول");
            cmbTransactionType.Items.Add("تحصيلات أخرى");

            cmbTransactionType.SelectedIndex = 0;

            // Events
            cmbTransactionType.SelectedIndexChanged += (s, e) => OnTransactionTypeChanged();
            cmbParty.SelectedIndexChanged += (s, e) => ReloadInvoicesIfNeeded();
            chkLinkToInvoice.CheckedChanged += (s, e) => ToggleInvoiceControls();

            btnSave.Click += btnSave_Click;
            btnClear.Click += (s, e) => ClearForm();
            btnRefresh.Click += (s, e) => LoadRecentTransactions();
            btnDeleteSelected.Click += btnDeleteSelected_Click;
            txtSearch.TextChanged += (s, e) => ApplySearch();

            txtAmount.KeyPress += TxtAmount_KeyPress;

            // Load lookups
            LoadCustomers();
            LoadSuppliers();
            LoadContractors();

            // UI init
            OnTransactionTypeChanged();
            LoadRecentTransactions();
        }

        private void TxtAmount_KeyPress(object sender, KeyPressEventArgs e)
        {
            if (char.IsControl(e.KeyChar)) return;
            if (char.IsDigit(e.KeyChar)) return;

            if (e.KeyChar == '.' || e.KeyChar == ',')
            {
                if (txtAmount.Text.Contains(".") || txtAmount.Text.Contains(","))
                    e.Handled = true;
                return;
            }

            e.Handled = true;
        }

        #region Lookups

        private void LoadCustomers()
        {
            dtCustomers = new DataTable();
            using (var con = new SqlConnection(cs))
            using (var da = new SqlDataAdapter(@"
SELECT PartyID,
       CustomerName,
       (CustomerName + N' - #' + CAST(PartyID AS NVARCHAR(20))) AS CustomerDisplay
FROM dbo.Customers
WHERE PartyID IS NOT NULL
ORDER BY CustomerName, PartyID;", con))
            {
                da.Fill(dtCustomers);
            }
        }

        private void LoadSuppliers()
        {
            dtSuppliers = new DataTable();
            using (var con = new SqlConnection(cs))
            using (var da = new SqlDataAdapter(@"
SELECT PartyID, SupplierName
FROM dbo.Suppliers
WHERE PartyID IS NOT NULL
ORDER BY SupplierName, PartyID;", con))
            {
                da.Fill(dtSuppliers);
            }
        }

        private void LoadContractors()
        {
            dtContractors = new DataTable();
            using (var con = new SqlConnection(cs))
            using (var da = new SqlDataAdapter(@"
SELECT PartyID, PartyName
FROM dbo.Parties
WHERE PartyType = 'Contractor'
  AND PartyID IS NOT NULL
ORDER BY PartyName, PartyID;", con))
            {
                da.Fill(dtContractors);
            }
        }

        private void LoadSalesInvoicesForCustomer(int partyId)
        {
            dtInvoices = new DataTable();
            using (var con = new SqlConnection(cs))
            using (var da = new SqlDataAdapter(@"
SELECT InvoiceID, InvoiceDate, Total
FROM dbo.SalesInvoices
WHERE PartyID = @cid
ORDER BY InvoiceID DESC;", con))
            {
                da.SelectCommand.Parameters.AddWithValue("@cid", partyId);
                da.Fill(dtInvoices);
            }

            cmbInvoice.DisplayMember = "InvoiceID";
            cmbInvoice.ValueMember = "InvoiceID";
            cmbInvoice.DataSource = dtInvoices;

            lblInvoiceHint.Text = (dtInvoices.Rows.Count == 0)
                ? "لا توجد فواتير لهذا العميل"
                : ("عدد فواتير العميل: " + dtInvoices.Rows.Count);
        }

        #endregion

        #region UI State

        private void OnTransactionTypeChanged()
        {
            string t = (cmbTransactionType.SelectedItem ?? "").ToString();

            bool isCustomer =
                t == "تحصيل من عميل" || t == "خصم عميل" ||
                t == "دفعة مقدمة من عميل" || t == "مرتجع عميل";

            bool isSupplier =
                t == "سداد مورد" || t == "دفعة مقدمة لمورد" || t == "مرتجع مورد";

            // reset party control
            cmbParty.DataSource = null;
            cmbParty.Enabled = true;
            lblParty.Visible = true;
            cmbParty.Visible = true;

            // reset invoice controls
            chkLinkToInvoice.Visible = false;
            chkLinkToInvoice.Checked = false;
            chkLinkToInvoice.Enabled = true;

            pnlInvoice.Visible = false;
            cmbInvoice.DataSource = null;
            lblInvoiceHint.Text = "";

            // reset affects cash
            chkAffectsCash.Visible = false;
            chkAffectsCash.Checked = true;
            chkAffectsCash.Enabled = true;

            cmbPaymentMethod.Enabled = true;

            if (isCustomer)
            {
                cmbParty.DisplayMember = "CustomerDisplay";
                cmbParty.ValueMember = "PartyID";
                cmbParty.DataSource = dtCustomers;
                lblParty.Text = "العميل";

                chkLinkToInvoice.Visible = true;

                if (t == "خصم عميل")
                {
                    chkLinkToInvoice.Checked = true;
                    chkLinkToInvoice.Enabled = false;

                    chkAffectsCash.Visible = true;
                    chkAffectsCash.Checked = false;
                    chkAffectsCash.Enabled = false;

                    SelectPaymentMethodIfExists("Discount");
                }

                if (t == "دفعة مقدمة من عميل")
                {
                    chkLinkToInvoice.Checked = false;
                    chkLinkToInvoice.Enabled = false;
                }

                ToggleInvoiceControls();
            }
            else if (isSupplier)
            {
                cmbParty.DisplayMember = "SupplierName";
                cmbParty.ValueMember = "PartyID";
                cmbParty.DataSource = dtSuppliers;
                lblParty.Text = "المورد";
            }
            else if (t == "سداد مقاول")
            {
                cmbParty.DisplayMember = "PartyName";
                cmbParty.ValueMember = "PartyID";
                cmbParty.DataSource = dtContractors;
                lblParty.Text = "المقاول";
            }
            else // تحصيلات أخرى
            {
                lblParty.Visible = false;
                cmbParty.Visible = false;

                chkAffectsCash.Visible = true;
                chkAffectsCash.Checked = true;
                chkAffectsCash.Enabled = true;
            }

            ReloadInvoicesIfNeeded();
        }

        private void ToggleInvoiceControls()
        {
            string t = (cmbTransactionType.SelectedItem ?? "").ToString();

            bool canLinkInvoice =
                t == "تحصيل من عميل" ||
                t == "خصم عميل" ||
                t == "مرتجع عميل";

            bool show = canLinkInvoice && chkLinkToInvoice.Checked;

            pnlInvoice.Visible = show;

            if (show)
                ReloadInvoicesIfNeeded();
            else
            {
                cmbInvoice.DataSource = null;
                lblInvoiceHint.Text = "";
            }
        }

        private void ReloadInvoicesIfNeeded()
        {
            string t = (cmbTransactionType.SelectedItem ?? "").ToString();

            bool needsInvoices =
                (t == "تحصيل من عميل" || t == "خصم عميل" || t == "مرتجع عميل")
                && chkLinkToInvoice.Checked;

            if (!needsInvoices) return;

            int partyId = GetSelectedPartyIdSafe();
            if (partyId > 0)
                LoadSalesInvoicesForCustomer(partyId);
        }

        private void SelectPaymentMethodIfExists(string method)
        {
            if (string.IsNullOrWhiteSpace(method)) return;

            for (int i = 0; i < cmbPaymentMethod.Items.Count; i++)
            {
                if (string.Equals(cmbPaymentMethod.Items[i].ToString(), method, StringComparison.OrdinalIgnoreCase))
                {
                    cmbPaymentMethod.SelectedIndex = i;
                    return;
                }
            }
        }

        #endregion

        #region Save / Clear

        private int GetSelectedPartyIdSafe()
        {
            try
            {
                if (!cmbParty.Visible || cmbParty.SelectedValue == null || cmbParty.SelectedValue == DBNull.Value)
                    return 0;

                return Convert.ToInt32(cmbParty.SelectedValue);
            }
            catch { return 0; }
        }

        private decimal GetAmountSafe()
        {
            string text = (txtAmount.Text ?? "").Trim().Replace(",", ".");
            if (!decimal.TryParse(text, out var v)) return 0m;
            return v;
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            try
            {
                string transactionType = (cmbTransactionType.SelectedItem ?? "").ToString();
                if (string.IsNullOrWhiteSpace(transactionType))
                {
                    ShowWarning("اختر نوع الحركة");
                    return;
                }

                decimal amount = GetAmountSafe();
                if (amount <= 0m)
                {
                    ShowWarning("أدخل مبلغ صحيح أكبر من صفر");
                    return;
                }

                // Party
                string partyType = null;
                int? partyId = null;

                bool isCustomer =
                    transactionType == "تحصيل من عميل" ||
                    transactionType == "خصم عميل" ||
                    transactionType == "دفعة مقدمة من عميل" ||
                    transactionType == "مرتجع عميل";

                bool isSupplier =
                    transactionType == "سداد مورد" ||
                    transactionType == "دفعة مقدمة لمورد" ||
                    transactionType == "مرتجع مورد";

                if (isCustomer)
                {
                    int cid = GetSelectedPartyIdSafe();
                    if (cid <= 0) { ShowWarning("اختر العميل"); return; }
                    partyType = "Customer";
                    partyId = cid;
                }
                else if (isSupplier)
                {
                    int sid = GetSelectedPartyIdSafe();
                    if (sid <= 0) { ShowWarning("اختر المورد"); return; }
                    partyType = "Supplier";
                    partyId = sid;
                }
                else if (transactionType == "سداد مقاول")
                {
                    int pid = GetSelectedPartyIdSafe();
                    if (pid <= 0) { ShowWarning("اختر المقاول"); return; }
                    partyType = "Contractor";
                    partyId = pid;
                }

                // Invoice link
                string invoiceType = null;
                int? invoiceId = null;

                bool canLinkInvoice =
                    transactionType == "تحصيل من عميل" ||
                    transactionType == "خصم عميل" ||
                    transactionType == "مرتجع عميل";

                if (canLinkInvoice && chkLinkToInvoice.Checked)
                {
                    if (cmbInvoice.SelectedValue == null || cmbInvoice.SelectedValue == DBNull.Value)
                    {
                        ShowWarning("اختر الفاتورة");
                        return;
                    }
                    invoiceType = "Sales";
                    invoiceId = Convert.ToInt32(cmbInvoice.SelectedValue);
                }

                if (transactionType == "خصم عميل" && (!invoiceId.HasValue || invoiceId.Value <= 0))
                {
                    ShowWarning("خصم العميل يجب أن يكون مرتبط بفاتورة");
                    return;
                }

                if (transactionType == "دفعة مقدمة من عميل")
                {
                    invoiceType = null;
                    invoiceId = null;
                }

                // AffectsCash + PaymentMethod
                bool affectsCash = chkAffectsCash.Visible ? chkAffectsCash.Checked : true;

                string paymentMethod = (cmbPaymentMethod.SelectedItem ?? "").ToString();
                if (string.IsNullOrWhiteSpace(paymentMethod)) paymentMethod = null;

                // خصم عميل = بدون خزنة
                if (transactionType == "خصم عميل")
                {
                    affectsCash = false;
                    paymentMethod = null;
                }

                string refNo = (txtReference.Text ?? "").Trim();
                string notes = (txtNotes.Text ?? "").Trim();
                DateTime transDate = dtpDate.Value.Date;

                using (var con = new SqlConnection(cs))
                {
                    con.Open();

                    // ✅ مهم: لا نكتب Direction لأنه Computed Column
                    using (var cmd = new SqlCommand(@"
INSERT INTO dbo.FinancialTransactions
(TransactionDate, TransactionType, PartyType, PartyID, Amount, PaymentMethod, ReferenceNo, Notes, InvoiceType, InvoiceID, AffectsCash)
VALUES
(@d, @tt, @pt, @pid, @amt, @pm, @ref, @notes, @invType, @invId, @aff);", con))
                    {
                        cmd.Parameters.AddWithValue("@d", transDate);
                        cmd.Parameters.AddWithValue("@tt", transactionType);

                        cmd.Parameters.AddWithValue("@pt", (object)partyType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@pid", (object)partyId ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@amt", amount);
                        cmd.Parameters.AddWithValue("@pm", (object)paymentMethod ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@ref", string.IsNullOrWhiteSpace(refNo) ? (object)DBNull.Value : refNo);
                        cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);

                        cmd.Parameters.AddWithValue("@invType", (object)invoiceType ?? DBNull.Value);
                        cmd.Parameters.AddWithValue("@invId", (object)invoiceId ?? DBNull.Value);

                        cmd.Parameters.AddWithValue("@aff", affectsCash);

                        cmd.ExecuteNonQuery();
                    }
                }

                ShowSuccess("✓ تم حفظ الحركة بنجاح");
                LoadRecentTransactions();
                ClearForm();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في حفظ الحركة", ex.Message);
            }
        }

        private void ClearForm()
        {
            dtpDate.Value = DateTime.Today;
            txtAmount.Text = "";
            txtReference.Text = "";
            txtNotes.Text = "";

            if (cmbPaymentMethod.Items.Count > 0) cmbPaymentMethod.SelectedIndex = 0;
            if (cmbTransactionType.Items.Count > 0) cmbTransactionType.SelectedIndex = 0;

            OnTransactionTypeChanged();
        }

        #endregion

        #region Grid / Search / Delete

        private void LoadRecentTransactions()
        {
            try
            {
                using (var con = new SqlConnection(cs))
                {
                    string q = @"
SELECT TOP 200
    FT.TransactionID,
    FT.TransactionDate,
    FT.TransactionType,
    FT.Direction,
    FT.AffectsCash,
    CASE 
        WHEN FT.PartyType = 'Customer' THEN C.CustomerName
        WHEN FT.PartyType = 'Supplier' THEN S.SupplierName
        WHEN FT.PartyType = 'Contractor' THEN P.PartyName
        ELSE N'' 
    END AS PartyName,
    FT.Amount,
    FT.PaymentMethod,
    FT.ReferenceNo,
    FT.InvoiceType,
    FT.InvoiceID,
    FT.Notes,
    FT.CreatedAt
FROM dbo.FinancialTransactions FT
LEFT JOIN dbo.Customers C ON FT.PartyType = 'Customer' AND FT.PartyID = C.PartyID
LEFT JOIN dbo.Suppliers S ON FT.PartyType = 'Supplier' AND FT.PartyID = S.PartyID
LEFT JOIN dbo.Parties   P ON FT.PartyType = 'Contractor' AND FT.PartyID = P.PartyID
ORDER BY FT.TransactionID DESC;";

                    var da = new SqlDataAdapter(q, con);
                    var dt = new DataTable();
                    da.Fill(dt);
                    dgvTransactions.DataSource = dt;
                }

                FormatGrid();
                ApplySearch();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل الحركات", ex.Message);
            }
        }

        private void FormatGrid()
        {
            dgvTransactions.ReadOnly = true;
            dgvTransactions.AllowUserToAddRows = false;
            dgvTransactions.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            dgvTransactions.MultiSelect = false;
            dgvTransactions.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvTransactions.RowTemplate.Height = 34;

            if (dgvTransactions.Columns.Count == 0) return;

            dgvTransactions.Columns["TransactionID"].HeaderText = "ID";
            dgvTransactions.Columns["TransactionDate"].HeaderText = "التاريخ";
            dgvTransactions.Columns["TransactionType"].HeaderText = "نوع الحركة";
            dgvTransactions.Columns["Direction"].HeaderText = "اتجاه";
            dgvTransactions.Columns["AffectsCash"].HeaderText = "خزنة";
            dgvTransactions.Columns["PartyName"].HeaderText = "الطرف";
            dgvTransactions.Columns["Amount"].HeaderText = "المبلغ";
            dgvTransactions.Columns["PaymentMethod"].HeaderText = "طريقة السداد";
            dgvTransactions.Columns["ReferenceNo"].HeaderText = "مرجع";
            dgvTransactions.Columns["InvoiceID"].HeaderText = "فاتورة";
            dgvTransactions.Columns["Notes"].HeaderText = "ملاحظات";

            dgvTransactions.Columns["Amount"].DefaultCellStyle.Format = "N2";
            dgvTransactions.Columns["TransactionDate"].DefaultCellStyle.Format = "yyyy-MM-dd";

            if (dgvTransactions.Columns["InvoiceType"] != null) dgvTransactions.Columns["InvoiceType"].Visible = false;
            if (dgvTransactions.Columns["CreatedAt"] != null) dgvTransactions.Columns["CreatedAt"].Visible = false;

            dgvTransactions.CellFormatting -= dgvTransactions_CellFormatting;
            dgvTransactions.CellFormatting += dgvTransactions_CellFormatting;
        }

        private void dgvTransactions_CellFormatting(object sender, DataGridViewCellFormattingEventArgs e)
        {
            try
            {
                if (dgvTransactions.Columns[e.ColumnIndex].Name == "Direction" && e.Value != null)
                {
                    string v = e.Value.ToString();
                    if (v == "IN") e.CellStyle.ForeColor = Color.Green;
                    else if (v == "OUT") e.CellStyle.ForeColor = Color.Red;
                }
            }
            catch { }
        }

        private void ApplySearch()
        {
            var dt = dgvTransactions.DataSource as DataTable;
            if (dt == null) return;

            string s = (txtSearch.Text ?? "").Trim().Replace("'", "''");
            DataView dv = dt.DefaultView;

            if (string.IsNullOrWhiteSpace(s))
            {
                dv.RowFilter = "";
                return;
            }

            dv.RowFilter =
                "Convert(TransactionID,'System.String') LIKE '%" + s + "%' OR " +
                "Convert(TransactionType,'System.String') LIKE '%" + s + "%' OR " +
                "Convert(PartyName,'System.String') LIKE '%" + s + "%' OR " +
                "Convert(ReferenceNo,'System.String') LIKE '%" + s + "%' OR " +
                "Convert(Direction,'System.String') LIKE '%" + s + "%'";
        }

        private void btnDeleteSelected_Click(object sender, EventArgs e)
        {
            if (dgvTransactions.SelectedRows.Count == 0)
            {
                ShowWarning("اختر حركة للحذف");
                return;
            }

            int id = Convert.ToInt32(dgvTransactions.SelectedRows[0].Cells["TransactionID"].Value);

            var res = MessageBox.Show(
                "هل تريد حذف الحركة رقم " + id + " ؟",
                "تأكيد الحذف",
                MessageBoxButtons.YesNo,
                MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading);

            if (res != DialogResult.Yes) return;

            try
            {
                using (var con = new SqlConnection(cs))
                {
                    con.Open();
                    using (var cmd = new SqlCommand("DELETE FROM dbo.FinancialTransactions WHERE TransactionID=@id", con))
                    {
                        cmd.Parameters.AddWithValue("@id", id);
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowSuccess("✓ تم حذف الحركة");
                LoadRecentTransactions();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في الحذف", ex.Message);
            }
        }

        #endregion

        #region Messages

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
            MessageBox.Show(title + "\n\n" + message, "خطأ", MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        #endregion
    }
}