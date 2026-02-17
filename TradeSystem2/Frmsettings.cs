using System;
using System.Data;
using System.Data.SqlClient;
using System.Drawing;
using System.IO;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmSettings : BaseForm
    {
        private readonly string cs = @"Server=ROSHDY\SQLEXPRESS;Database=AccountingDB;Integrated Security=True;Encrypt=False;";
        private Image currentLogo;
        private string logoPath = "";

        public frmSettings()
        {
            InitializeComponent();
            LoadAllSettings();
        }

        private void LoadAllSettings()
        {
            LoadCompanyInfo();
            LoadUsers();
            LoadSystemSettings();
            LoadDatabaseInfo();
            LoadPurgeOptions();
        }

        private void LoadPurgeOptions()
        {
            // لو المصمم حط العناصر بالفعل، نتأكد فقط
            if (cmbPurgeMode.Items.Count == 0)
            {
                cmbPurgeMode.Items.AddRange(new object[]
                {
                    "فواتير البيع",
                    "فواتير الشراء",
                    "الحركات المالية",
                    "الأطراف",
                    "دفعات الاستيراد",
                    "الكل"
                });
            }
            if (cmbPurgeMode.SelectedIndex < 0)
                cmbPurgeMode.SelectedIndex = 0;
        }

        // ==================== 1. معلومات الشركة ====================
        private void LoadCompanyInfo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string checkTable = @"
IF NOT EXISTS (SELECT * FROM sys.tables WHERE name = 'SystemSettings')
BEGIN
    CREATE TABLE SystemSettings (
        SettingID INT PRIMARY KEY IDENTITY(1,1),
        SettingKey NVARCHAR(100) NOT NULL UNIQUE,
        SettingValue NVARCHAR(MAX) NULL,
        UpdatedDate DATETIME DEFAULT GETDATE()
    );

    INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES
    ('CompanyName', N'شركة ثمار للتجارة والتوريدات'),
    ('CompanyNameEn', 'Thimar Trading Company'),
    ('Address', N'جدة - المملكة العربية السعودية'),
    ('Phone', '0500000000'),
    ('Email', 'info@thimar.com'),
    ('TaxNumber', '123456789'),
    ('Logo', ''),
    ('Theme', 'Green'),
    ('Language', 'Arabic');
END";

                    using (SqlCommand cmd = new SqlCommand(checkTable, con))
                        cmd.ExecuteNonQuery();

                    string query = "SELECT SettingKey, SettingValue FROM SystemSettings";
                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string key = reader["SettingKey"].ToString();
                            string value = reader["SettingValue"].ToString();

                            switch (key)
                            {
                                case "CompanyName": txtCompanyName.Text = value; break;
                                case "CompanyNameEn": txtCompanyNameEn.Text = value; break;
                                case "Address": txtAddress.Text = value; break;
                                case "Phone": txtPhone.Text = value; break;
                                case "Email": txtEmail.Text = value; break;
                                case "TaxNumber": txtTaxNumber.Text = value; break;
                                case "Logo":
                                    logoPath = value;
                                    LoadLogoImage();
                                    break;
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل معلومات الشركة", ex.Message);
            }
        }

        private void btnSaveCompany_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string[] keys = { "CompanyName", "CompanyNameEn", "Address", "Phone", "Email", "TaxNumber", "Logo" };
                    string[] values = { txtCompanyName.Text, txtCompanyNameEn.Text, txtAddress.Text,
                                       txtPhone.Text, txtEmail.Text, txtTaxNumber.Text, logoPath };

                    for (int i = 0; i < keys.Length; i++)
                    {
                        string query = @"
UPDATE SystemSettings SET SettingValue = @Value, UpdatedDate = GETDATE() WHERE SettingKey = @Key
IF @@ROWCOUNT = 0
    INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES (@Key, @Value)";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.Parameters.AddWithValue("@Key", keys[i]);
                            cmd.Parameters.AddWithValue("@Value", values[i]);
                            cmd.ExecuteNonQuery();
                        }
                    }
                }

                ShowSuccess("✓ تم حفظ معلومات الشركة بنجاح");
            }
            catch (Exception ex)
            {
                ShowError("خطأ في حفظ معلومات الشركة", ex.Message);
            }
        }

        private void btnBrowseLogo_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Image Files|*.jpg;*.jpeg;*.png;*.bmp",
                Title = "اختر شعار الشركة"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    string destPath = Path.Combine(Application.StartupPath, "logo" + Path.GetExtension(ofd.FileName));
                    File.Copy(ofd.FileName, destPath, true);
                    logoPath = destPath;

                    LoadLogoImage();
                    ShowSuccess("✓ تم تحميل الشعار بنجاح");
                }
                catch (Exception ex)
                {
                    ShowError("خطأ في تحميل الشعار", ex.Message);
                }
            }
        }

        private void LoadLogoImage()
        {
            try
            {
                if (!string.IsNullOrEmpty(logoPath) && File.Exists(logoPath))
                {
                    // منع قفل الملف
                    using (var fs = new FileStream(logoPath, FileMode.Open, FileAccess.Read))
                    {
                        currentLogo = Image.FromStream(fs);
                    }
                    picCompanyLogo.Image = currentLogo;
                }
            }
            catch { }
        }

        // ==================== 2. إدارة المستخدمين ====================
        private void LoadUsers()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlDataAdapter da = new SqlDataAdapter(
                    "SELECT UserID [رقم], Username [اسم المستخدم], FullName [الاسم الكامل], Role [الدور], IsActive [نشط] FROM Users ORDER BY UserID", con))
                {
                    DataTable dt = new DataTable();
                    da.Fill(dt);
                    dgvUsers.DataSource = dt;
                    FormatUsersGrid();
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل المستخدمين", ex.Message);
            }
        }

        private void FormatUsersGrid()
        {
            dgvUsers.DefaultCellStyle.Font = new Font("Segoe UI", 10F);
            dgvUsers.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter;
            dgvUsers.ColumnHeadersDefaultCellStyle.BackColor = Color.FromArgb(45, 80, 22);
            dgvUsers.ColumnHeadersDefaultCellStyle.ForeColor = Color.White;
            dgvUsers.ColumnHeadersDefaultCellStyle.Font = new Font("Segoe UI", 11F, FontStyle.Bold);
            dgvUsers.ColumnHeadersHeight = 40;
            dgvUsers.RowTemplate.Height = 35;
            dgvUsers.EnableHeadersVisualStyles = false;
            dgvUsers.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
        }

        private void btnAddUser_Click(object sender, EventArgs e)
        {
            if (string.IsNullOrWhiteSpace(txtNewUsername.Text) || string.IsNullOrWhiteSpace(txtNewPassword.Text))
            {
                ShowWarning("الرجاء إدخال اسم المستخدم وكلمة المرور");
                return;
            }

            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                using (SqlCommand cmd = new SqlCommand(
                    "INSERT INTO Users (Username, Password, FullName, Role, IsActive) VALUES (@User, @Pass, @Full, @Role, 1)", con))
                {
                    cmd.Parameters.AddWithValue("@User", txtNewUsername.Text);
                    cmd.Parameters.AddWithValue("@Pass", txtNewPassword.Text);
                    cmd.Parameters.AddWithValue("@Full", txtNewFullName.Text);
                    cmd.Parameters.AddWithValue("@Role", cmbRole.Text);

                    con.Open();
                    cmd.ExecuteNonQuery();
                }

                ShowSuccess("✓ تم إضافة المستخدم بنجاح");
                LoadUsers();
                ClearUserFields();
            }
            catch (Exception ex)
            {
                ShowError("خطأ في إضافة المستخدم", ex.Message);
            }
        }

        private void btnDeleteUser_Click(object sender, EventArgs e)
        {
            if (dgvUsers.CurrentRow == null)
            {
                ShowWarning("اختر مستخدم للحذف");
                return;
            }

            int userId = Convert.ToInt32(dgvUsers.CurrentRow.Cells["رقم"].Value);
            string username = dgvUsers.CurrentRow.Cells["اسم المستخدم"].Value.ToString();

            if (username.ToLower() == "admin")
            {
                ShowWarning("لا يمكن حذف مستخدم المدير");
                return;
            }

            if (MessageBox.Show($"هل تريد حذف المستخدم: {username}؟", "تأكيد الحذف",
                MessageBoxButtons.YesNo, MessageBoxIcon.Warning, MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading) == DialogResult.Yes)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    using (SqlCommand cmd = new SqlCommand("DELETE FROM Users WHERE UserID = @ID", con))
                    {
                        cmd.Parameters.AddWithValue("@ID", userId);
                        con.Open();
                        cmd.ExecuteNonQuery();
                    }

                    ShowSuccess("✓ تم حذف المستخدم بنجاح");
                    LoadUsers();
                }
                catch (Exception ex)
                {
                    ShowError("خطأ في حذف المستخدم", ex.Message);
                }
            }
        }

        private void ClearUserFields()
        {
            txtNewUsername.Clear();
            txtNewPassword.Clear();
            txtNewFullName.Clear();
            cmbRole.SelectedIndex = 0;
        }

        // ==================== 3. إعدادات النظام ====================
        private void LoadSystemSettings()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    string query = "SELECT SettingKey, SettingValue FROM SystemSettings WHERE SettingKey IN ('Theme', 'Language')";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        while (reader.Read())
                        {
                            string key = reader["SettingKey"].ToString();
                            string value = reader["SettingValue"].ToString();

                            if (key == "Theme")
                                cmbTheme.Text = value;
                            else if (key == "Language")
                                cmbLanguage.Text = value;
                        }
                    }
                }
            }
            catch { }
        }

        private void btnSaveSystem_Click(object sender, EventArgs e)
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"
UPDATE SystemSettings SET SettingValue = @Value WHERE SettingKey = @Key
IF @@ROWCOUNT = 0
    INSERT INTO SystemSettings (SettingKey, SettingValue) VALUES (@Key, @Value)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@Key", "Theme");
                        cmd.Parameters.AddWithValue("@Value", cmbTheme.Text);
                        cmd.ExecuteNonQuery();

                        cmd.Parameters["@Key"].Value = "Language";
                        cmd.Parameters["@Value"].Value = cmbLanguage.Text;
                        cmd.ExecuteNonQuery();
                    }
                }

                ShowSuccess("✓ تم حفظ إعدادات النظام");
            }
            catch (Exception ex)
            {
                ShowError("خطأ في حفظ إعدادات النظام", ex.Message);
            }
        }

        // ==================== 4. قاعدة البيانات ====================
        private void LoadDatabaseInfo()
        {
            try
            {
                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();

                    string query = @"
SELECT 
    DB_NAME() AS DatabaseName,
    (SELECT COUNT(*) FROM Customers) AS CustomersCount,
    (SELECT COUNT(*) FROM Suppliers) AS SuppliersCount,
    (SELECT COUNT(*) FROM SalesInvoices) AS SalesInvoicesCount,
    (SELECT COUNT(*) FROM PurchaseInvoices) AS PurchaseInvoicesCount";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    using (SqlDataReader reader = cmd.ExecuteReader())
                    {
                        if (reader.Read())
                        {
                            lblDbName.Text = $"قاعدة البيانات: {reader["DatabaseName"]}";
                            lblCustomersCount.Text = $"العملاء: {reader["CustomersCount"]:N0}";
                            lblSuppliersCount.Text = $"الموردون: {reader["SuppliersCount"]:N0}";
                            lblSalesCount.Text = $"فواتير المبيعات: {reader["SalesInvoicesCount"]:N0}";
                            lblPurchasesCount.Text = $"فواتير المشتريات: {reader["PurchaseInvoicesCount"]:N0}";
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowError("خطأ في تحميل معلومات قاعدة البيانات", ex.Message);
            }
        }

        private void btnBackup_Click(object sender, EventArgs e)
        {
            SaveFileDialog sfd = new SaveFileDialog
            {
                Filter = "Backup Files|*.bak",
                FileName = $"AccountingDB_Backup_{DateTime.Now:yyyyMMdd_HHmmss}.bak"
            };

            if (sfd.ShowDialog() == DialogResult.OK)
            {
                try
                {
                    using (SqlConnection con = new SqlConnection(cs))
                    {
                        con.Open();
                        string query = $"BACKUP DATABASE AccountingDB TO DISK = '{sfd.FileName}'";

                        using (SqlCommand cmd = new SqlCommand(query, con))
                        {
                            cmd.CommandTimeout = 300;
                            cmd.ExecuteNonQuery();
                        }
                    }

                    ShowSuccess($"✓ تم إنشاء النسخة الاحتياطية\n{sfd.FileName}");
                }
                catch (Exception ex)
                {
                    ShowError("خطأ في النسخ الاحتياطي", ex.Message);
                }
            }
        }

        private void btnRestore_Click(object sender, EventArgs e)
        {
            OpenFileDialog ofd = new OpenFileDialog
            {
                Filter = "Backup Files|*.bak",
                Title = "اختر ملف النسخة الاحتياطية"
            };

            if (ofd.ShowDialog() == DialogResult.OK)
            {
                if (MessageBox.Show(
                    "⚠️ تحذير: سيتم استبدال البيانات الحالية!\n\nهل تريد المتابعة؟",
                    "استعادة",
                    MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                    MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) == DialogResult.Yes)
                {
                    try
                    {
                        string masterCs = @"Server=ROSHDY\SQLEXPRESS;Database=master;Integrated Security=True;Encrypt=False;";

                        using (SqlConnection con = new SqlConnection(masterCs))
                        {
                            con.Open();

                            string killConnections = @"
ALTER DATABASE AccountingDB SET SINGLE_USER WITH ROLLBACK IMMEDIATE;
RESTORE DATABASE AccountingDB FROM DISK = @BackupFile WITH REPLACE;
ALTER DATABASE AccountingDB SET MULTI_USER;";

                            using (SqlCommand cmd = new SqlCommand(killConnections, con))
                            {
                                cmd.Parameters.AddWithValue("@BackupFile", ofd.FileName);
                                cmd.CommandTimeout = 300;
                                cmd.ExecuteNonQuery();
                            }
                        }

                        ShowSuccess("✓ تم الاستعادة بنجاح\nسيتم إعادة التشغيل");
                        Application.Restart();
                    }
                    catch (Exception ex)
                    {
                        ShowError("خطأ في الاستعادة", ex.Message);
                    }
                }
            }
        }

        // ==================== 5. تنظيف البيانات (حذف) ====================
        private void btnPurge_Click(object sender, EventArgs e)
        {
            if (cmbPurgeMode.SelectedItem == null)
            {
                ShowWarning("اختر نوع الحذف أولاً");
                return;
            }

            // تأكيد قوي
            string choice = cmbPurgeMode.SelectedItem.ToString();
            var msg = $"⚠️ تحذير شديد\n\nسيتم حذف: {choice}\nوكل ما ترتب عليه.\n\nيفضل أخذ Backup قبل التنفيذ.\n\nهل تريد المتابعة؟";
            if (MessageBox.Show(msg, "تنبيه حذف", MessageBoxButtons.YesNo, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) != DialogResult.Yes)
                return;

            try
            {
                Cursor = Cursors.WaitCursor;
                btnPurge.Enabled = false;

                using (SqlConnection con = new SqlConnection(cs))
                {
                    con.Open();
                    using (SqlTransaction tx = con.BeginTransaction())
                    {
                        try
                        {
                            switch (choice)
                            {
                                case "فواتير البيع":
                                    ExecPurgeInvoices(con, tx, "SALES");
                                    break;

                                case "فواتير الشراء":
                                    ExecPurgeInvoices(con, tx, "PURCHASE");
                                    break;

                                case "الكل":
                                    // حذف فواتير (بيع+شراء) + حركات مالية + Import + أطراف
                                    ExecPurgeInvoices(con, tx, "ALL");
                                    ExecPurgeFinancial(con, tx);
                                    ExecPurgeImports(con, tx);
                                    ExecPurgeParties(con, tx);
                                    break;

                                case "الحركات المالية":
                                    ExecPurgeFinancial(con, tx);
                                    break;

                                case "الأطراف":
                                    // الأفضل: تتأكد أن الفواتير اتحذفت قبل الأطراف
                                    ExecPurgeParties(con, tx);
                                    break;

                                case "دفعات الاستيراد":
                                    ExecPurgeImports(con, tx);
                                    break;

                                default:
                                    throw new Exception("اختيار غير معروف");
                            }

                            tx.Commit();
                        }
                        catch
                        {
                            tx.Rollback();
                            throw;
                        }
                    }
                }

                ShowSuccess("✓ تم تنفيذ الحذف بنجاح");
                LoadDatabaseInfo();
            }
            catch (Exception ex)
            {
                ShowError("خطأ أثناء الحذف", ex.Message);
            }
            finally
            {
                btnPurge.Enabled = true;
                Cursor = Cursors.Default;
            }
        }

        private void ExecPurgeInvoices(SqlConnection con, SqlTransaction tx, string mode)
        {
            // يعتمد على SP الذي أنشأناه: dbo.PurgeInvoicesCascade
            using (SqlCommand cmd = new SqlCommand("dbo.PurgeInvoicesCascade", con, tx))
            {
                cmd.CommandType = CommandType.StoredProcedure;
                cmd.Parameters.AddWithValue("@Mode", mode);
                cmd.CommandTimeout = 300;
                cmd.ExecuteNonQuery();
            }
        }

        private void ExecPurgeFinancial(SqlConnection con, SqlTransaction tx)
        {
            // حذف الحركات المالية (حسب الجداول الموجودة عندك)
            string sql = @"
IF OBJECT_ID('dbo.BankTransactions','U') IS NOT NULL DELETE FROM dbo.BankTransactions;
IF OBJECT_ID('dbo.FinancialTransactions','U') IS NOT NULL DELETE FROM dbo.FinancialTransactions;

IF OBJECT_ID('dbo.GL_JournalLines','U') IS NOT NULL DELETE FROM dbo.GL_JournalLines;
IF OBJECT_ID('dbo.GL_Journals','U') IS NOT NULL DELETE FROM dbo.GL_Journals;

IF OBJECT_ID('dbo.JournalEntries','U') IS NOT NULL DELETE FROM dbo.JournalEntries;
IF OBJECT_ID('dbo.LedgerTransactions','U') IS NOT NULL DELETE FROM dbo.LedgerTransactions;

-- مصروفات/حركات أخرى حسب مشروعك
IF OBJECT_ID('dbo.Expenses','U') IS NOT NULL DELETE FROM dbo.Expenses;
IF OBJECT_ID('dbo.PettyExpenses','U') IS NOT NULL DELETE FROM dbo.PettyExpenses;
IF OBJECT_ID('dbo.ContractorExpenses','U') IS NOT NULL DELETE FROM dbo.ContractorExpenses;
";
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.CommandTimeout = 300;
                cmd.ExecuteNonQuery();
            }
        }

        private void ExecPurgeImports(SqlConnection con, SqlTransaction tx)
        {
            string sql = @"
IF OBJECT_ID('dbo.ImportErrors','U') IS NOT NULL DELETE FROM dbo.ImportErrors;
IF OBJECT_ID('dbo.ImportBatches','U') IS NOT NULL DELETE FROM dbo.ImportBatches;
";
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.CommandTimeout = 300;
                cmd.ExecuteNonQuery();
            }
        }

        private void ExecPurgeParties(SqlConnection con, SqlTransaction tx)
        {
            // تحذير: لو فواتير لسه موجودة هتمنع FK الحذف.
            // لذلك يفضّل حذف الفواتير أولاً قبل الأطراف (أو اختيار "الكل")
            string sql = @"
-- Customers/Suppliers tables (إن وجدت)
IF OBJECT_ID('dbo.Customers','U') IS NOT NULL DELETE FROM dbo.Customers;
IF OBJECT_ID('dbo.Suppliers','U') IS NOT NULL DELETE FROM dbo.Suppliers;

-- Parties & PartyAccounts
IF OBJECT_ID('dbo.PartyAccounts','U') IS NOT NULL DELETE FROM dbo.PartyAccounts;
IF OBJECT_ID('dbo.Parties','U') IS NOT NULL DELETE FROM dbo.Parties;
";
            using (SqlCommand cmd = new SqlCommand(sql, con, tx))
            {
                cmd.CommandTimeout = 300;
                cmd.ExecuteNonQuery();
            }
        }

        // ==================== رسائل ====================
        private void ShowError(string title, string message)
        {
            MessageBox.Show(message, title, MessageBoxButtons.OK, MessageBoxIcon.Error,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void ShowWarning(string message)
        {
            MessageBox.Show(message, "تنبيه", MessageBoxButtons.OK, MessageBoxIcon.Warning,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void ShowSuccess(string message)
        {
            MessageBox.Show(message, "نجح", MessageBoxButtons.OK, MessageBoxIcon.Information,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }
    }
}