using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Globalization;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmExpenses : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private int _currentId = 0;
        private bool _loadingSuppliers = false;

        public frmExpenses()
        {
            InitializeComponent();
            StyleGrid();
            LoadSuppliers();
            LoadExpenseTypes();
            InitSearchDates();
            LoadGrid();
            NewEntry();
        }

        private void InitSearchDates()
        {
            dtFrom.Value = DateTime.Today.AddDays(-30);
            dtTo.Value = DateTime.Today;
        }

        private void LoadExpenseTypes()
        {
            cmbExpenseType.Items.Clear();
            cmbExpenseType.DropDownStyle = ComboBoxStyle.DropDownList;

            string[] types =
            {
                "اكرامية",
                "اشراف",
                "افطار",
                "بنزين",
                "كارتة ميزان",
                "سحب وتحصيل",
                "فرق فرزه",
                "صيانة واصلاح",
                "قطع غيار",
                "ادوات مكتبية",
                "عمالة",
                "فرز",
                "نقل",
                "غرامة",
                "تفييش",
                "تراخيص حكومية",
                "عمولات وسمسرة",
                "اخري"
            };

            cmbExpenseType.Items.AddRange(types);
            cmbExpenseType.SelectedIndex = cmbExpenseType.Items.IndexOf("اخري");
        }

        private void LoadSuppliers()
        {
            _loadingSuppliers = true;
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT PartyID, SupplierName FROM Suppliers ORDER BY SupplierName", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    cmbSupplier.DataSource = dt;
                    cmbSupplier.DisplayMember = "SupplierName";
                    cmbSupplier.ValueMember = "PartyID";
                    cmbSupplier.SelectedIndex = -1;

                    // Combo للفلترة (اختياري)
                    cmbSupplierFilter.DataSource = dt.Copy();
                    cmbSupplierFilter.DisplayMember = "SupplierName";
                    cmbSupplierFilter.ValueMember = "PartyID";
                    cmbSupplierFilter.SelectedIndex = -1;
                }
            }
            catch (Exception ex)
            {
                ShowMsg("خطأ في تحميل الموردين: " + ex.Message, MessageType.Error);
            }
            finally
            {
                _loadingSuppliers = false;
            }
        }

        private void StyleGrid()
        {
            dgvExpenses.BackgroundColor = Color.White;
            dgvExpenses.BorderStyle = BorderStyle.None;
            dgvExpenses.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvExpenses.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvExpenses.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvExpenses.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgvExpenses.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvExpenses.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvExpenses.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvExpenses.ColumnHeadersHeight = 40;
            dgvExpenses.EnableHeadersVisualStyles = false;

            dgvExpenses.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvExpenses.RowTemplate.Height = 34;
            dgvExpenses.AllowUserToAddRows = false;
            dgvExpenses.ReadOnly = true;
            dgvExpenses.MultiSelect = false;
            dgvExpenses.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadGrid()
        {
            try
            {
                int? PartyIDFilter = null;
                if (cmbSupplierFilter.SelectedIndex >= 0 && cmbSupplierFilter.SelectedValue != null)
                    PartyIDFilter = Convert.ToInt32(cmbSupplierFilter.SelectedValue);

                string q = (txtSearch.Text ?? "").Trim();

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(@"
SELECT
    E.ExpenseID AS [ID],
    E.PurchaseInvoiceNo AS [رقم فاتورة الشراء],
    E.ExpenseDate AS [التاريخ],
    ISNULL(S.SupplierName, N'') AS [المورد],
    E.Amount AS [المبلغ],
    E.ExpenseType AS [نوع المصروف],
    E.Notes AS [ملاحظات]
FROM Expenses E
LEFT JOIN Suppliers S ON S.PartyID = E.PartyID
WHERE E.ExpenseDate BETWEEN @d1 AND @d2
  AND (@supp IS NULL OR E.PartyID = @supp)
  AND (
        @q = '' OR
        ISNULL(S.SupplierName,'') LIKE '%' + @q + '%' OR
        ISNULL(E.ExpenseType,'') LIKE '%' + @q + '%' OR
        ISNULL(E.Notes,'') LIKE '%' + @q + '%' OR
        CAST(ISNULL(E.PurchaseInvoiceNo,0) AS NVARCHAR(20)) LIKE '%' + @q + '%'
      )
ORDER BY E.ExpenseDate DESC, E.ExpenseID DESC
", con))
                {
                    da.SelectCommand.Parameters.AddWithValue("@d1", dtFrom.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@d2", dtTo.Value.Date);
                    da.SelectCommand.Parameters.AddWithValue("@supp", (object)PartyIDFilter ?? DBNull.Value);
                    da.SelectCommand.Parameters.AddWithValue("@q", q);

                    DataTable dt = new DataTable();
                    da.Fill(dt);

                    dgvExpenses.DataSource = dt;

                    if (dgvExpenses.Columns["المبلغ"] != null)
                        dgvExpenses.Columns["المبلغ"].DefaultCellStyle.Format = "N2";

                    UpdateTotals(dt);
                }
            }
            catch (Exception ex)
            {
                ShowMsg("خطأ في تحميل المصروفات: " + ex.Message, MessageType.Error);
            }
        }

        private void UpdateTotals(DataTable dt)
        {
            decimal sum = 0;
            foreach (DataRow r in dt.Rows)
            {
                if (r["المبلغ"] != DBNull.Value)
                    sum += Convert.ToDecimal(r["المبلغ"], CultureInfo.InvariantCulture);
            }
            lblTotal.Text = "إجمالي المصروفات: " + sum.ToString("N2");
        }

        private void NewEntry()
        {
            _currentId = 0;
            dtExpenseDate.Value = DateTime.Today;

            txtPurchaseInvoiceNo.Clear();
            cmbSupplier.SelectedIndex = -1;

            if (cmbExpenseType.Items.Count > 0)
            {
                int idx = cmbExpenseType.Items.IndexOf("اخري");
                cmbExpenseType.SelectedIndex = (idx >= 0) ? idx : 0;
            }

            numAmount.Value = 0;
            txtNotes.Clear();

            btnSave.Text = "حفظ";
        }

        private bool ValidateEntry()
        {
            if (string.IsNullOrWhiteSpace(txtPurchaseInvoiceNo.Text))
            {
                ShowMsg("من فضلك أدخل رقم فاتورة الشراء", MessageType.Warning);
                txtPurchaseInvoiceNo.Focus();
                return false;
            }

            if (!int.TryParse(txtPurchaseInvoiceNo.Text.Trim(), out _))
            {
                ShowMsg("رقم فاتورة الشراء يجب أن يكون رقم صحيح", MessageType.Warning);
                txtPurchaseInvoiceNo.Focus();
                return false;
            }

            if (cmbSupplier.SelectedIndex < 0 || cmbSupplier.SelectedValue == null)
            {
                ShowMsg("من فضلك اختر المورد", MessageType.Warning);
                cmbSupplier.Focus();
                return false;
            }

            if (cmbExpenseType.SelectedIndex < 0)
            {
                ShowMsg("من فضلك اختر نوع المصروف", MessageType.Warning);
                cmbExpenseType.Focus();
                return false;
            }

            if (numAmount.Value <= 0)
            {
                ShowMsg("من فضلك أدخل مبلغ صحيح", MessageType.Warning);
                numAmount.Focus();
                return false;
            }

            return true;
        }

        private void btnNew_Click(object sender, EventArgs e) => NewEntry();

        private void btnSearch_Click(object sender, EventArgs e) => LoadGrid();

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateEntry()) return;

            int purchaseInvNo = int.Parse(txtPurchaseInvoiceNo.Text.Trim());
            int PartyID = Convert.ToInt32(cmbSupplier.SelectedValue);
            string type = Convert.ToString(cmbExpenseType.SelectedItem);
            decimal amount = numAmount.Value;
            string notes = (txtNotes.Text ?? "").Trim();

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    if (_currentId == 0)
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO Expenses (PurchaseInvoiceNo, ExpenseDate, PartyID, Amount, ExpenseType, Notes)
VALUES (@pinv, @d, @supp, @amt, @type, @notes)
", con))
                        {
                            cmd.Parameters.AddWithValue("@pinv", purchaseInvNo);
                            cmd.Parameters.AddWithValue("@d", dtExpenseDate.Value.Date);
                            cmd.Parameters.AddWithValue("@supp", PartyID);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@type", type);
                            cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);

                            cmd.ExecuteNonQuery();
                        }
                        ShowMsg("✓ تم حفظ المصروف", MessageType.Success);
                    }
                    else
                    {
                        using (SqlCommand cmd = new SqlCommand(@"
UPDATE Expenses
SET PurchaseInvoiceNo=@pinv,
    ExpenseDate=@d,
    PartyID=@supp,
    Amount=@amt,
    ExpenseType=@type,
    Notes=@notes
WHERE ExpenseID=@id
", con))
                        {
                            cmd.Parameters.AddWithValue("@pinv", purchaseInvNo);
                            cmd.Parameters.AddWithValue("@d", dtExpenseDate.Value.Date);
                            cmd.Parameters.AddWithValue("@supp", PartyID);
                            cmd.Parameters.AddWithValue("@amt", amount);
                            cmd.Parameters.AddWithValue("@type", type);
                            cmd.Parameters.AddWithValue("@notes", string.IsNullOrWhiteSpace(notes) ? (object)DBNull.Value : notes);
                            cmd.Parameters.AddWithValue("@id", _currentId);

                            cmd.ExecuteNonQuery();
                        }
                        ShowMsg("✓ تم تعديل المصروف", MessageType.Success);
                    }
                }

                LoadGrid();
                NewEntry();
            }
            catch (Exception ex)
            {
                ShowMsg("خطأ في الحفظ: " + ex.Message, MessageType.Error);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_currentId == 0)
            {
                ShowMsg("اختر سجل من الجدول أولاً (دبل كليك للتعديل)", MessageType.Warning);
                return;
            }

            if (MessageBox.Show("هل تريد حذف هذا المصروف؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand("DELETE FROM Expenses WHERE ExpenseID=@id", con))
                {
                    cmd.Parameters.AddWithValue("@id", _currentId);
                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowMsg("✓ تم الحذف", MessageType.Success);
                LoadGrid();
                NewEntry();
            }
            catch (Exception ex)
            {
                ShowMsg("خطأ في الحذف: " + ex.Message, MessageType.Error);
            }
        }

        private void dgvExpenses_CellDoubleClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;

            var row = dgvExpenses.Rows[e.RowIndex];

            _currentId = Convert.ToInt32(row.Cells["ID"].Value);

            txtPurchaseInvoiceNo.Text = Convert.ToString(row.Cells["رقم فاتورة الشراء"].Value);
            dtExpenseDate.Value = Convert.ToDateTime(row.Cells["التاريخ"].Value);

            string supplierName = Convert.ToString(row.Cells["المورد"].Value);
            SelectSupplierByName(supplierName);

            string type = Convert.ToString(row.Cells["نوع المصروف"].Value);
            int idx = cmbExpenseType.Items.IndexOf(type);
            cmbExpenseType.SelectedIndex = (idx >= 0) ? idx : (cmbExpenseType.Items.IndexOf("اخري"));

            numAmount.Value = Convert.ToDecimal(row.Cells["المبلغ"].Value);
            txtNotes.Text = Convert.ToString(row.Cells["ملاحظات"].Value);

            btnSave.Text = "تعديل";
        }

        private void SelectSupplierByName(string supplierName)
        {
            if (_loadingSuppliers) return;
            if (cmbSupplier.DataSource is DataTable dt)
            {
                for (int i = 0; i < dt.Rows.Count; i++)
                {
                    if (string.Equals(Convert.ToString(dt.Rows[i]["SupplierName"]), supplierName, StringComparison.OrdinalIgnoreCase))
                    {
                        cmbSupplier.SelectedIndex = i;
                        return;
                    }
                }
            }
            cmbSupplier.SelectedIndex = -1;
        }

        private void ShowMsg(string msg, MessageType type)
        {
            MessageBoxIcon icon =
                type == MessageType.Success ? MessageBoxIcon.Information :
                type == MessageType.Warning ? MessageBoxIcon.Warning :
                MessageBoxIcon.Error;

            MessageBox.Show(msg, "ثمار - المصروفات", MessageBoxButtons.OK, icon,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private enum MessageType { Success, Warning, Error }
    }
}
