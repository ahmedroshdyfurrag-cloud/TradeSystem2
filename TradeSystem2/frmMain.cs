using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using System.IO;

namespace TradeSystem2
{
    public partial class frmMain : BaseForm
    {
        private Image logoImage;
        private float logoRotation = 0f;
        private int sloganOffset = 0;
        private bool sloganDirection = true;

        public frmMain()
        {
            InitializeComponent();
            LoadLogo();
            LoadCardIcons();
            LoadUserInfo();
            ApplyCardStyles();
            ApplyHoverEffects();
            ApplyFadeIn();
        }

        private void frmMain_Load(object sender, EventArgs e)
        {
            timerAnimation.Start();
        }

        // ==================== LOAD LOGO ====================
        private void LoadLogo()
        {
            try
            {
                // محاولة تحميل الشعار من مسارات مختلفة
                string[] possiblePaths = {
                    Path.Combine(Application.StartupPath, "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "Resources", "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "Images", "logo.jpeg"),
                    Path.Combine(Application.StartupPath, "logo.png"),
                    Path.Combine(Application.StartupPath, "Resources", "logo.png")
                };

                bool logoLoaded = false;
                foreach (string logoPath in possiblePaths)
                {
                    if (File.Exists(logoPath))
                    {
                        logoImage = Image.FromFile(logoPath);
                        
                        picLogoSmall.Image = logoImage;
                        logoLoaded = true;
                        break;
                    }
                }

                if (!logoLoaded)
                {
                    CreateDefaultLogo();
                }

                ApplyBackgroundLogo();
            }
            catch
            {
                CreateDefaultLogo();
            }
        }

        private void CreateDefaultLogo()
        {
            Bitmap bmp = new Bitmap(200, 200);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // رسم دائرة خضراء
                using (SolidBrush brush = new SolidBrush(Color.FromArgb(45, 80, 22)))
                {
                    g.FillEllipse(brush, 20, 20, 160, 160);
                }

                // رسم برتقالة
                using (SolidBrush orangeBrush = new SolidBrush(Color.FromArgb(255, 140, 0)))
                {
                    g.FillEllipse(orangeBrush, 70, 70, 60, 60);
                }

                // كتابة ثمار
                using (Font font = new Font("Arial", 24, FontStyle.Bold))
                using (SolidBrush textBrush = new SolidBrush(Color.White))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString("ثمار", font, textBrush, new RectangleF(0, 140, 200, 50), sf);
                }
            }

            logoImage = bmp;
            
            picLogoSmall.Image = logoImage;
        }

        private void ApplyBackgroundLogo()
        {
            try
            {
                if (logoImage != null)
                {
                    pnlHeader.BackgroundImage = logoImage;
                    pnlHeader.BackgroundImageLayout = ImageLayout.Center;
                }
            }
            catch
            {
                // تجاهل الخطأ
            }
        }

        // ==================== LOAD CARD ICONS ====================
        private void LoadCardIcons()
        {
            // إنشاء أيقونات دائرية 3D لكل بطاقة
            
            picSales.Image = CreateCircularIcon("📋", Color.FromArgb(46, 204, 113));
            picPurchase.Image = CreateCircularIcon("🛒", Color.FromArgb(241, 196, 15));
            picSalesManager.Image = CreateCircularIcon("📊", Color.FromArgb(230, 126, 34));
            picInvoicesHub.Image = CreateCircularIcon("📑", Color.FromArgb(231, 76, 60));
            picExpenses.Image = CreateCircularIcon("💰", Color.FromArgb(26, 188, 156));
            picDashboard.Image = CreateCircularIcon("📈", Color.FromArgb(52, 73, 94));
            picParties.Image = CreateCircularIcon("🤝", Color.FromArgb(22, 160, 133));
            picReports.Image = CreateCircularIcon("📄", Color.FromArgb(211, 84, 0));
            picAccounting.Image = CreateCircularIcon("🧮", Color.FromArgb(41, 128, 185));
            picSettings.Image = CreateCircularIcon("⚙️", Color.FromArgb(127, 140, 141));
        }

        private Bitmap CreateCircularIcon(string emoji, Color bgColor)
        {
            Bitmap bmp = new Bitmap(100, 100);
            using (Graphics g = Graphics.FromImage(bmp))
            {
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.Clear(Color.Transparent);

                // رسم دائرة مع تأثير 3D
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddEllipse(5, 5, 90, 90);

                    // تأثير الظل
                    using (PathGradientBrush shadowBrush = new PathGradientBrush(path))
                    {
                        shadowBrush.CenterColor = Color.FromArgb(100, Color.Black);
                        shadowBrush.SurroundColors = new[] { Color.Transparent };
                        g.FillEllipse(shadowBrush, 8, 8, 90, 90);
                    }

                    // الدائرة الرئيسية مع Gradient
                    using (LinearGradientBrush brush = new LinearGradientBrush(
                        new Rectangle(5, 5, 90, 90),
                        bgColor,
                        ControlPaint.Dark(bgColor, 0.3f),
                        LinearGradientMode.Vertical))
                    {
                        g.FillEllipse(brush, 5, 5, 90, 90);
                    }

                    // تأثير اللمعان
                    using (LinearGradientBrush glossBrush = new LinearGradientBrush(
                        new Rectangle(5, 5, 90, 45),
                        Color.FromArgb(100, Color.White),
                        Color.FromArgb(0, Color.White),
                        LinearGradientMode.Vertical))
                    {
                        g.FillEllipse(glossBrush, 5, 5, 90, 45);
                    }

                    // رسم الحدود
                    using (Pen borderPen = new Pen(Color.FromArgb(200, Color.White), 2))
                    {
                        g.DrawEllipse(borderPen, 5, 5, 90, 90);
                    }
                }

                // رسم الأيقونة (Emoji)
                using (Font font = new Font("Segoe UI Emoji", 36))
                {
                    StringFormat sf = new StringFormat();
                    sf.Alignment = StringAlignment.Center;
                    sf.LineAlignment = StringAlignment.Center;
                    g.DrawString(emoji, font, Brushes.White, new RectangleF(0, 0, 100, 100), sf);
                }
            }

            return bmp;
        }

        // ==================== CARD STYLES ====================
        private void ApplyCardStyles()
        {
            foreach (Control ctrl in pnlCards.Controls)
            {
                if (ctrl is Panel card && card.Tag != null && card.Tag.ToString() == "card")
                {
                    // تطبيق تأثير الظل والحواف الدائرية
                    card.Paint += Card_Paint;
                }
            }
        }

        private void Card_Paint(object sender, PaintEventArgs e)
        {
            Panel p = sender as Panel;
            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            // رسم ظل خفيف
            using (GraphicsPath shadowPath = GetRoundedRect(new Rectangle(2, 2, p.Width - 2, p.Height - 2), 15))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(30, Color.Black)))
            {
                g.FillPath(shadowBrush, shadowPath);
            }

            // رسم الخلفية البيضاء
            using (GraphicsPath path = GetRoundedRect(new Rectangle(0, 0, p.Width - 4, p.Height - 4), 15))
            using (SolidBrush brush = new SolidBrush(p.BackColor))
            {
                g.FillPath(brush, path);
            }
        }

        private GraphicsPath GetRoundedRect(Rectangle bounds, int radius)
        {
            GraphicsPath path = new GraphicsPath();
            path.AddArc(bounds.X, bounds.Y, radius, radius, 180, 90);
            path.AddArc(bounds.Right - radius, bounds.Y, radius, radius, 270, 90);
            path.AddArc(bounds.Right - radius, bounds.Bottom - radius, radius, radius, 0, 90);
            path.AddArc(bounds.X, bounds.Bottom - radius, radius, radius, 90, 90);
            path.CloseFigure();
            return path;
        }

        // ==================== HOVER EFFECTS ====================
        private void ApplyHoverEffects()
        {
            foreach (Control ctrl in pnlCards.Controls)
            {
                if (ctrl is Panel card && card.Tag != null && card.Tag.ToString() == "card")
                {
                    card.MouseEnter += Card_MouseEnter;
                    card.MouseLeave += Card_MouseLeave;

                    foreach (Control innerCtrl in card.Controls)
                    {
                        innerCtrl.MouseEnter += (s, ev) => Card_MouseEnter(card, ev);
                        innerCtrl.MouseLeave += (s, ev) => Card_MouseLeave(card, ev);
                    }
                }
            }
        }

        private void Card_MouseEnter(object sender, EventArgs e)
        {
            Panel card = sender as Panel;
            card.BackColor = Color.FromArgb(255, 140, 0);

            foreach (Control ctrl in card.Controls)
            {
                if (ctrl is Label lbl)
                    lbl.ForeColor = Color.White;
            }

            // تأثير الارتفاع
            card.Location = new Point(card.Location.X, card.Location.Y - 5);
        }

        private void Card_MouseLeave(object sender, EventArgs e)
        {
            Panel card = sender as Panel;
            card.BackColor = Color.White;

            foreach (Control ctrl in card.Controls)
            {
                if (ctrl is Label lbl)
                    lbl.ForeColor = Color.FromArgb(45, 80, 22);
            }

            // إعادة الموضع
            card.Location = new Point(card.Location.X, card.Location.Y + 5);
        }

        // ==================== ANIMATION ====================
        private void timerAnimation_Tick(object sender, EventArgs e)
        {
            // تحريك الشعار (دوران خفيف)
            logoRotation += 0.5f;
            if (logoRotation >= 360) logoRotation = 0;

            // تحريك الشعار
            if (sloganDirection)
            {
                sloganOffset++;
                if (sloganOffset >= 10) sloganDirection = false;
            }
            else
            {
                sloganOffset--;
                if (sloganOffset <= -10) sloganDirection = true;
            }

            lblSlogan.Location = new Point(lblSlogan.Location.X, 95 + sloganOffset);

            // تأثير التلاشي للعنوان
            int alpha = (int)(128 + 127 * Math.Sin(logoRotation * Math.PI / 180));
            lblSystemTitle.ForeColor = Color.FromArgb(alpha, Color.White);
        }

        // ==================== FADE IN ====================
        private void ApplyFadeIn()
        {
            this.Opacity = 0;
            Timer fadeTimer = new Timer { Interval = 20 };
            fadeTimer.Tick += (s, ev) =>
            {
                if (this.Opacity < 1)
                    this.Opacity += 0.05;
                else
                {
                    fadeTimer.Stop();
                    fadeTimer.Dispose();
                }
            };
            fadeTimer.Start();
        }

        // ==================== LOAD USER INFO ====================
        private void LoadUserInfo()
        {
            if (UserSession.IsLoggedIn)
            {
                lblWelcome.Text = $"مرحباً، {UserSession.FullName}";
                lblRole.Text = UserSession.Role;
                lblDate.Text = DateTime.Now.ToString("dddd، dd MMMM yyyy",
                    new System.Globalization.CultureInfo("ar-SA"));
            }
            else
            {
                lblWelcome.Text = "مرحباً بك";
                lblRole.Text = "مستخدم";
                lblDate.Text = DateTime.Now.ToString("dddd، dd MMMM yyyy",
                    new System.Globalization.CultureInfo("ar-SA"));
            }
        }

        // ==================== EVENT HANDLERS ====================
        private void cardCustomers_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmParties());
        }

        private void cardSuppliers_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmParties());
        }

        

        private void cardSales_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmSalesInvoice());
        }

        private void cardPurchase_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmPurchaseInvoice());
        }

        private void cardSalesManager_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmSalesInvoicesManager());
        }

        private void cardInvoicesHub_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmInvoicesHub());
        }

        private void cardExpenses_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmExpenses());
        }

        private void cardDashboard_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmDashboard());
        }

        private void cardParties_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmParties());
        }

        private void cardSettings_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmSettings()); 
        }

        private void cardReports_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmReports());
        }

        private void cardAccounting_Click(object sender, EventArgs e)
        {
            OpenForm(() => new frmPaymentsAndIncome());
        }

        private void OpenMdiChild(Type formType)
        {
            foreach (Form f in this.MdiChildren)
            {
                if (f.GetType() == formType)
                {
                    f.Activate();
                    return;
                }
            }

            Form frm = (Form)Activator.CreateInstance(formType);
            frm.MdiParent = this;
            frm.WindowState = FormWindowState.Maximized;
            frm.Show();
        }

        private void OpenForm(Func<Form> formCreator)
        {
            try
            {
                Form frm = formCreator();
                frm.ShowDialog();
            }
            catch (Exception exception)
            {
                ShowMessage($"خطأ في فتح النافذة:\n{exception.Message}", MessageBoxIcon.Error);
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد تسجيل الخروج؟", "تأكيد",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) == DialogResult.Yes)
            {
                UserSession.Clear();
                this.Close();
            }
        }

        private void btnExit_Click(object sender, EventArgs e)
        {
            if (MessageBox.Show("هل تريد الخروج من البرنامج؟", "تأكيد الخروج",
                MessageBoxButtons.YesNo, MessageBoxIcon.Question,
                MessageBoxDefaultButton.Button2, MessageBoxOptions.RtlReading) == DialogResult.Yes)
            {
                Application.Exit();
            }
        }

        private void ShowMessage(string message, MessageBoxIcon icon)
        {
            MessageBox.Show(message, "ثمار", MessageBoxButtons.OK, icon,
                MessageBoxDefaultButton.Button1, MessageBoxOptions.RtlReading);
        }

        private void frmMain_FormClosing(object sender, FormClosingEventArgs e)
        {
            timerAnimation.Stop();
            if (e.CloseReason == CloseReason.UserClosing)
            {
                Application.Exit();
            }
        }

       
      

        private void cardReports_Paint(object sender, PaintEventArgs e)
        {

        }
        public static void LoadThemeFromDb(string cs)
        {
            try
            {
                using (var con = new System.Data.SqlClient.SqlConnection(cs))
                using (var cmd = new System.Data.SqlClient.SqlCommand(
                    "SELECT TOP 1 SettingValue FROM SystemSettings WHERE SettingKey='Theme'", con))
                {
                    con.Open();
                    var v = cmd.ExecuteScalar()?.ToString() ?? "Green";

                    if (Enum.TryParse(v, true, out AppTheme th))
                        UiTheme.SetTheme(th);
                    else
                        UiTheme.SetTheme(AppTheme.Green);
                }
            }
            catch
            {
                UiTheme.SetTheme(AppTheme.Green);
            }
        }
    }
}

