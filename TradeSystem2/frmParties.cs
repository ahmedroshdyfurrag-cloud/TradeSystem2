using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmParties : BaseForm
    {
        private readonly string cs =
            @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";

        private int _editingPartyId = 0;

        // نخزن في DB إنجليزي ثابت — ونعرض عربي في الواجهة
        private enum PartyTypeKey { Customer, Supplier, Contractor }

        private sealed class PartyTypeItem
        {
            public PartyTypeKey Key { get; set; }
            public string TitleAr { get; set; }
            public override string ToString() => TitleAr;
        }

        public frmParties()
        {
            InitializeComponent();
            StyleGrid();
            InitTypeCombos();
            ResetForm();
            LoadParties();
        }

        private void InitTypeCombos()
        {
            cmbType.Items.Clear();
            cmbType.Items.Add(new PartyTypeItem { Key = PartyTypeKey.Customer, TitleAr = "عميل" });
            cmbType.Items.Add(new PartyTypeItem { Key = PartyTypeKey.Supplier, TitleAr = "مورد" });
            cmbType.Items.Add(new PartyTypeItem { Key = PartyTypeKey.Contractor, TitleAr = "مقاول" });
            cmbType.SelectedIndex = 0;

            cmbFilterType.Items.Clear();
            cmbFilterType.Items.Add("All");
            cmbFilterType.Items.Add("Customer");
            cmbFilterType.Items.Add("Supplier");
            cmbFilterType.Items.Add("Contractor");
            cmbFilterType.SelectedIndex = 0;
        }

        private static string NormalizeName(string s)
        {
            if (s == null) return "";
            // Trim + توحيد مسافات متعددة
            s = s.Trim();
            while (s.Contains("  ")) s = s.Replace("  ", " ");
            return s;
        }

        private string GetSelectedTypeDbValue()
        {
            var item = cmbType.SelectedItem as PartyTypeItem;
            if (item == null) return "Customer";
            return item.Key.ToString(); // Customer/Supplier/Contractor
        }

        private void SetSelectedTypeFromDb(string dbValue)
        {
            dbValue = (dbValue ?? "").Trim();
            for (int i = 0; i < cmbType.Items.Count; i++)
            {
                var it = cmbType.Items[i] as PartyTypeItem;
                if (it != null && string.Equals(it.Key.ToString(), dbValue, StringComparison.OrdinalIgnoreCase))
                {
                    cmbType.SelectedIndex = i;
                    return;
                }
            }
            cmbType.SelectedIndex = 0;
        }

        private void StyleGrid()
        {
            dgvParties.BackgroundColor = Color.White;
            dgvParties.BorderStyle = BorderStyle.None;
            dgvParties.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;

            dgvParties.DefaultCellStyle.SelectionBackColor = Color.FromArgb(255, 140, 0);
            dgvParties.DefaultCellStyle.SelectionForeColor = Color.White;
            dgvParties.DefaultCellStyle.Font = new Font("Segoe UI", 10F);

            dgvParties.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvParties.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvParties.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvParties.ColumnHeadersHeight = 40;
            dgvParties.EnableHeadersVisualStyles = false;

            dgvParties.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            dgvParties.RowTemplate.Height = 34;
            dgvParties.ReadOnly = true;
            dgvParties.AllowUserToAddRows = false;
            dgvParties.MultiSelect = false;
            dgvParties.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
        }

        private void LoadParties()
        {
            try
            {
                string q = NormalizeName(txtSearch.Text ?? "");
                string type = cmbFilterType.SelectedItem?.ToString() ?? "All";

                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(@"
SELECT PartyID, PartyName, PartyType, Phone, Address, OpeningBalance
FROM dbo.Parties
WHERE (@q = N'' OR PartyName LIKE N'%' + @q + N'%' OR Phone LIKE N'%' + @q + N'%')
  AND (@type = 'All' OR PartyType = @type)
ORDER BY PartyName;", con))
                {
                    cmd.Parameters.Add("@q", SqlDbType.NVarChar, 300).Value = q;
                    cmd.Parameters.Add("@type", SqlDbType.NVarChar, 100).Value = type;

                    DataTable dt = new DataTable();
                    using (SqlDataAdapter da = new SqlDataAdapter(cmd))
                        da.Fill(dt);

                    dgvParties.DataSource = dt;

                    if (dgvParties.Columns["PartyID"] != null)
                        dgvParties.Columns["PartyID"].Visible = false;

                    // عناوين عربية
                    if (dgvParties.Columns["PartyName"] != null) dgvParties.Columns["PartyName"].HeaderText = "الاسم";
                    if (dgvParties.Columns["PartyType"] != null) dgvParties.Columns["PartyType"].HeaderText = "النوع";
                    if (dgvParties.Columns["Phone"] != null) dgvParties.Columns["Phone"].HeaderText = "الهاتف";
                    if (dgvParties.Columns["Address"] != null) dgvParties.Columns["Address"].HeaderText = "العنوان";
                    if (dgvParties.Columns["OpeningBalance"] != null)
                    {
                        dgvParties.Columns["OpeningBalance"].HeaderText = "رصيد افتتاحي";
                        dgvParties.Columns["OpeningBalance"].DefaultCellStyle.Format = "N2";
                        dgvParties.Columns["OpeningBalance"].DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleRight;
                    }
                }
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ تحميل الأطراف: " + ex.Message, "Parties",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
        }

        private void ResetForm()
        {
            _editingPartyId = 0;
            txtName.Clear();
            txtPhone.Clear();
            txtAddress.Clear();
            numOpening.Value = 0;
            cmbType.SelectedIndex = 0; // عميل افتراضي
            btnSave.Text = "إضافة";
            txtName.Focus();
        }

        private bool ValidateInputs(out string name, out string typeDb)
        {
            name = NormalizeName(txtName.Text);
            typeDb = GetSelectedTypeDbValue();

            if (string.IsNullOrWhiteSpace(name))
            {
                MessageBox.Show("أدخل اسم الطرف", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                txtName.Focus();
                return false;
            }

            if (cmbType.SelectedIndex < 0)
            {
                MessageBox.Show("اختر النوع", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                cmbType.Focus();
                return false;
            }

            return true;
        }

        private void btnNew_Click(object sender, EventArgs e)
        {
            ResetForm();
        }

        private void btnSave_Click(object sender, EventArgs e)
        {
            if (!ValidateInputs(out string name, out string typeDb)) return;

            string phone = NormalizeName(txtPhone.Text ?? "");
            string address = NormalizeName(txtAddress.Text ?? "");
            decimal opening = numOpening.Value;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlTransaction tr = con.BeginTransaction())
                    {
                        if (_editingPartyId == 0)
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
INSERT INTO dbo.Parties (PartyName, PartyType, Phone, Address, OpeningBalance)
VALUES (@n, @t, @p, @a, @ob);", con, tr))
                            {
                                cmd.Parameters.Add("@n", SqlDbType.NVarChar, 300).Value = name;
                                cmd.Parameters.Add("@t", SqlDbType.NVarChar, 100).Value = typeDb; // ثابت
                                cmd.Parameters.Add("@p", SqlDbType.NVarChar, 100).Value = (object)phone ?? DBNull.Value;
                                cmd.Parameters.Add("@a", SqlDbType.NVarChar, 500).Value = (object)address ?? DBNull.Value;
                                cmd.Parameters.Add("@ob", SqlDbType.Decimal).Value = opening;

                                cmd.ExecuteNonQuery();
                            }
                        }
                        else
                        {
                            using (SqlCommand cmd = new SqlCommand(@"
UPDATE dbo.Parties
SET PartyName=@n, PartyType=@t, Phone=@p, Address=@a, OpeningBalance=@ob
WHERE PartyID=@id;", con, tr))
                            {
                                cmd.Parameters.Add("@n", SqlDbType.NVarChar, 300).Value = name;
                                cmd.Parameters.Add("@t", SqlDbType.NVarChar, 100).Value = typeDb;
                                cmd.Parameters.Add("@p", SqlDbType.NVarChar, 100).Value = (object)phone ?? DBNull.Value;
                                cmd.Parameters.Add("@a", SqlDbType.NVarChar, 500).Value = (object)address ?? DBNull.Value;
                                cmd.Parameters.Add("@ob", SqlDbType.Decimal).Value = opening;
                                cmd.Parameters.Add("@id", SqlDbType.Int).Value = _editingPartyId;

                                cmd.ExecuteNonQuery();
                            }
                        }

                        tr.Commit();
                    }
                }

                LoadParties();
                ResetForm();
            }
            catch (SqlException ex) when (ex.Number == 2601 || ex.Number == 2627)
            {
                // Unique Index: UX_Parties_Type_Name => PartyType + PartyName
                MessageBox.Show("هذا الطرف موجود بالفعل بنفس النوع.\nغيّر الاسم أو النوع.", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                MessageBox.Show("خطأ حفظ الطرف: " + ex.Message, "Parties",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            if (_editingPartyId == 0)
            {
                MessageBox.Show("اختر طرفاً من الجدول أولاً", "تنبيه",
                    MessageBoxButtons.OK, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
                return;
            }

            if (MessageBox.Show("هل تريد حذف الطرف؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) != DialogResult.Yes)
                return;

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM dbo.Parties WHERE PartyID=@id;", con))
                    {
                        cmd.Parameters.Add("@id", SqlDbType.Int).Value = _editingPartyId;
                        cmd.ExecuteNonQuery();
                    }
                }

                LoadParties();
                ResetForm();
            }
            catch (SqlException ex) when (ex.Number == 547) // FK violation
            {
                MessageBox.Show("لا يمكن حذف الطرف لأنه مرتبط بحركات/فواتير/مصروفات.\nيمكنك تعطيله بدل الحذف (لو أضفنا حقل IsActive).",
                    "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
            catch (Exception ex)
            {
                MessageBox.Show("تعذر حذف الطرف: " + ex.Message, "Parties",
                    MessageBoxButtons.OK, MessageBoxIcon.Error, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
            }
        }

        private void dgvParties_CellClick(object sender, DataGridViewCellEventArgs e)
        {
            if (e.RowIndex < 0) return;
            var row = dgvParties.Rows[e.RowIndex];

            _editingPartyId = Convert.ToInt32(row.Cells["PartyID"].Value);
            txtName.Text = Convert.ToString(row.Cells["PartyName"].Value);
            SetSelectedTypeFromDb(Convert.ToString(row.Cells["PartyType"].Value));
            txtPhone.Text = Convert.ToString(row.Cells["Phone"].Value);
            txtAddress.Text = Convert.ToString(row.Cells["Address"].Value);

            decimal ob = 0;
            decimal.TryParse(Convert.ToString(row.Cells["OpeningBalance"].Value), out ob);
            numOpening.Value = ob;

            btnSave.Text = "تعديل";
        }

        private void txtSearch_TextChanged(object sender, EventArgs e)
        {
            LoadParties();
        }

        private void cmbFilterType_SelectedIndexChanged(object sender, EventArgs e)
        {
            LoadParties();
        }
    }
}