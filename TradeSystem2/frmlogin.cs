using System;
using System.Data.SqlClient;
using System.Drawing;
using System.Threading.Tasks;
using System.Windows.Forms;

namespace TradeSystem2
{
    public partial class frmLogin : Form
    {
        private int loginAttempts = 0;
        private const int MAX_LOGIN_ATTEMPTS = 3;
        private Timer welcomeTimer;
        private int welcomePosition = 0;
        private string welcomeText = "Welcome to Thimar Trading Company System";

        public frmLogin()
        {
            InitializeComponent();
            InitializeWelcomeAnimation();
            this.KeyPreview = true;
            this.Opacity = 0;
        }

        private void frmLogin_Load(object sender, EventArgs e)
        {
            FadeIn();
            welcomeTimer.Start();
            txtUser.Focus();
        }

        private async void FadeIn()
        {
            while (this.Opacity < 1.0)
            {
                await Task.Delay(20);
                this.Opacity += 0.05;
            }
            this.Opacity = 1;
        }

        private void InitializeWelcomeAnimation()
        {
            welcomeTimer = new Timer();
            welcomeTimer.Interval = 150;
            welcomeTimer.Tick += WelcomeTimer_Tick;
        }

        private void WelcomeTimer_Tick(object sender, EventArgs e)
        {
            if (welcomePosition <= welcomeText.Length)
            {
                lblWelcome.Text = welcomeText.Substring(0, welcomePosition);
                welcomePosition++;
            }
            else
            {
                welcomePosition = 0;
            }
        }

        private void btnLogin_Click(object sender, EventArgs e)
        {
            PerformLogin();
        }

        private async void PerformLogin()
        {
            // التحقق من الإدخال
            if (string.IsNullOrWhiteSpace(txtUser.Text))
            {
                ShowCustomMessage("الرجاء إدخال اسم المستخدم", "تنبيه", MessageType.Warning);
                txtUser.Focus();
                return;
            }

            if (string.IsNullOrWhiteSpace(txtPass.Text))
            {
                ShowCustomMessage("الرجاء إدخال كلمة المرور", "تنبيه", MessageType.Warning);
                txtPass.Focus();
                return;
            }

            // التحقق من القفل
            if (loginAttempts >= MAX_LOGIN_ATTEMPTS)
            {
                ShowCustomMessage("تم قفل الحساب بسبب محاولات دخول فاشلة متعددة.\nالرجاء الاتصال بالمسؤول.", "خطأ", MessageType.Error);
                return;
            }

            ShowLoading(true);

            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    await con.OpenAsync();

                    string query = @"SELECT UserID, UserName, FullName, RoleName, IsActive, Password 
                                   FROM Users WHERE UserName = @username";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", txtUser.Text.Trim());

                        using (SqlDataReader reader = await cmd.ExecuteReaderAsync())
                        {
                            if (await reader.ReadAsync())
                            {
                                // التحقق من الحساب النشط
                                bool isActive = reader.GetBoolean(reader.GetOrdinal("IsActive"));
                                if (!isActive)
                                {
                                    ShowCustomMessage("هذا الحساب غير نشط. الرجاء الاتصال بالمسؤول.", "خطأ", MessageType.Error);
                                    LogLoginAttempt(txtUser.Text, false, "Account Inactive");
                                    return;
                                }

                                // التحقق من كلمة المرور (مقارنة مباشرة بدون تشفير)
                                string storedPassword = reader.GetString(reader.GetOrdinal("Password"));

                                if (txtPass.Text == storedPassword)
                                {
                                    // تسجيل دخول ناجح
                                    int userId = reader.GetInt32(reader.GetOrdinal("UserID"));
                                    string userName = reader.GetString(reader.GetOrdinal("UserName"));
                                    string fullName = reader.GetString(reader.GetOrdinal("FullName"));
                                    string role = reader.GetString(reader.GetOrdinal("RoleName"));

                                    reader.Close();

                                    // حفظ بيانات الجلسة
                                    UserSession.UserID = userId;
                                    UserSession.UserName = userName;
                                    UserSession.FullName = fullName;
                                    UserSession.Role = role;
                                    UserSession.LoginTime = DateTime.Now;

                                    // تسجيل الدخول الناجح
                                    LogLoginAttempt(userName, true, "Success");

                                    // تحديث آخر دخول
                                    await UpdateLastLogin(userId, con);

                                    // رسالة نجاح
                                    ShowCustomMessage($"مرحباً {fullName}!", "تسجيل دخول ناجح", MessageType.Success);

                                    await Task.Delay(800);

                                    // فتح الشاشة الرئيسية
                                    this.Hide();
                                    frmMain mainForm = new frmMain();
                                    mainForm.FormClosed += (s, args) => this.Close();
                                    mainForm.Show();
                                }
                                else
                                {
                                    // كلمة مرور خاطئة
                                    loginAttempts++;
                                    int remainingAttempts = MAX_LOGIN_ATTEMPTS - loginAttempts;

                                    reader.Close();
                                    LogLoginAttempt(txtUser.Text, false, "Wrong Password");

                                    if (remainingAttempts > 0)
                                    {
                                        ShowCustomMessage($"كلمة المرور غير صحيحة.\nالمحاولات المتبقية: {remainingAttempts}", "خطأ", MessageType.Error);
                                    }
                                    else
                                    {
                                        ShowCustomMessage("تم قفل الحساب بسبب محاولات دخول فاشلة متعددة.", "خطأ", MessageType.Error);
                                        btnLogin.Enabled = false;
                                    }

                                    txtPass.Clear();
                                    txtPass.Focus();
                                }
                            }
                            else
                            {
                                // المستخدم غير موجود
                                loginAttempts++;
                                int remainingAttempts = MAX_LOGIN_ATTEMPTS - loginAttempts;

                                LogLoginAttempt(txtUser.Text, false, "User Not Found");

                                if (remainingAttempts > 0)
                                {
                                    ShowCustomMessage($"اسم المستخدم غير موجود.\nالمحاولات المتبقية: {remainingAttempts}", "خطأ", MessageType.Error);
                                }
                                else
                                {
                                    ShowCustomMessage("تم قفل النموذج بسبب محاولات دخول فاشلة متعددة.", "خطأ", MessageType.Error);
                                    btnLogin.Enabled = false;
                                }

                                txtUser.Focus();
                            }
                        }
                    }
                }
            }
            catch (Exception ex)
            {
                ShowCustomMessage($"خطأ في الاتصال بقاعدة البيانات:\n{ex.Message}", "خطأ", MessageType.Error);
            }
            finally
            {
                ShowLoading(false);
            }
        }

        private async Task UpdateLastLogin(int userId, SqlConnection con)
        {
            string query = "UPDATE Users SET LastLogin = @lastLogin WHERE UserID = @userId";
            using (SqlCommand cmd = new SqlCommand(query, con))
            {
                cmd.Parameters.AddWithValue("@lastLogin", DateTime.Now);
                cmd.Parameters.AddWithValue("@userId", userId);
                await cmd.ExecuteNonQueryAsync();
            }
        }

        private void LogLoginAttempt(string username, bool success, string notes)
        {
            try
            {
                using (SqlConnection con = DB.GetConnection())
                {
                    con.Open();
                    string query = @"INSERT INTO LoginHistory (UserName, LoginDate, Success, IPAddress, Notes) 
                                   VALUES (@username, @loginDate, @success, @ip, @notes)";

                    using (SqlCommand cmd = new SqlCommand(query, con))
                    {
                        cmd.Parameters.AddWithValue("@username", username);
                        cmd.Parameters.AddWithValue("@loginDate", DateTime.Now);
                        cmd.Parameters.AddWithValue("@success", success);
                        cmd.Parameters.AddWithValue("@ip", GetLocalIPAddress());
                        cmd.Parameters.AddWithValue("@notes", notes);
                        cmd.ExecuteNonQuery();
                    }
                }
            }
            catch
            {
                // Silent fail for logging
            }
        }

        private string GetLocalIPAddress()
        {
            try
            {
                var host = System.Net.Dns.GetHostEntry(System.Net.Dns.GetHostName());
                foreach (var ip in host.AddressList)
                {
                    if (ip.AddressFamily == System.Net.Sockets.AddressFamily.InterNetwork)
                    {
                        return ip.ToString();
                    }
                }
                return "Unknown";
            }
            catch
            {
                return "Unknown";
            }
        }

        private void ShowLoading(bool show)
        {
            if (show)
            {
                progressBar.Visible = true;
                progressBar.Style = ProgressBarStyle.Marquee;
                btnLogin.Enabled = false;
                btnLogin.Text = "جاري تسجيل الدخول...";
            }
            else
            {
                progressBar.Visible = false;
                btnLogin.Enabled = true;
                btnLogin.Text = "تسجيل الدخول";
            }
        }

        private void ShowCustomMessage(string message, string title, MessageType type)
        {
            MessageBoxIcon icon;
            switch (type)
            {
                case MessageType.Success:
                    icon = MessageBoxIcon.Information;
                    break;
                case MessageType.Warning:
                    icon = MessageBoxIcon.Warning;
                    break;
                case MessageType.Error:
                    icon = MessageBoxIcon.Error;
                    break;
                default:
                    icon = MessageBoxIcon.Information;
                    break;
            }

            MessageBox.Show(message, title, MessageBoxButtons.OK, icon, MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد الخروج من البرنامج؟", "تأكيد الخروج",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question, MessageBoxDefaultButton.Button2,
                MessageBoxOptions.RtlReading) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void btnShowPassword_Click(object sender, EventArgs e)
        {
            if (txtPass.UseSystemPasswordChar)
            {
                txtPass.UseSystemPasswordChar = false;
                btnShowPassword.Text = "🔒";
            }
            else
            {
                txtPass.UseSystemPasswordChar = true;
                btnShowPassword.Text = "👁";
            }
        }

        private void txtUser_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void txtPass_TextChanged(object sender, EventArgs e)
        {
            ValidateInputs();
        }

        private void ValidateInputs()
        {
            btnLogin.Enabled = !string.IsNullOrWhiteSpace(txtUser.Text) &&
                              !string.IsNullOrWhiteSpace(txtPass.Text) &&
                              loginAttempts < MAX_LOGIN_ATTEMPTS;
        }

        private void frmLogin_KeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                if (btnLogin.Enabled)
                {
                    PerformLogin();
                }
            }
            else if (e.KeyCode == Keys.Escape)
            {
                btnExit_Click(sender, e);
            }
        }

        protected override void OnFormClosing(FormClosingEventArgs e)
        {
            if (welcomeTimer != null)
            {
                welcomeTimer.Stop();
                welcomeTimer.Dispose();
            }
            base.OnFormClosing(e);
        }
    }

    public enum MessageType
    {
        Success,
        Warning,
        Error
    }
}