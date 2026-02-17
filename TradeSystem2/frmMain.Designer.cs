using TradeSystem2.Properties;

namespace TradeSystem2
{
    partial class frmMain
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
                components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.components = new System.ComponentModel.Container();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblSlogan = new System.Windows.Forms.Label();
            this.lblSystemTitle = new System.Windows.Forms.Label();
            this.picLogoMain = new System.Windows.Forms.PictureBox();
            this.pnlTop = new System.Windows.Forms.Panel();
            this.picLogoSmall = new System.Windows.Forms.PictureBox();
            this.btnExit = new System.Windows.Forms.Button();
            this.lblWelcome = new System.Windows.Forms.Label();
            this.btnLogout = new System.Windows.Forms.Button();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblRole = new System.Windows.Forms.Label();
            this.pnlCards = new System.Windows.Forms.Panel();
            this.cardSales = new System.Windows.Forms.Panel();
            this.lblSalesTitle = new System.Windows.Forms.Label();
            this.picSales = new System.Windows.Forms.PictureBox();
            this.cardPurchase = new System.Windows.Forms.Panel();
            this.lblPurchaseTitle = new System.Windows.Forms.Label();
            this.picPurchase = new System.Windows.Forms.PictureBox();
            this.cardSalesManager = new System.Windows.Forms.Panel();
            this.lblSalesManagerTitle = new System.Windows.Forms.Label();
            this.picSalesManager = new System.Windows.Forms.PictureBox();
            this.cardInvoicesHub = new System.Windows.Forms.Panel();
            this.lblInvoicesHubTitle = new System.Windows.Forms.Label();
            this.picInvoicesHub = new System.Windows.Forms.PictureBox();
            this.cardExpenses = new System.Windows.Forms.Panel();
            this.lblExpensesTitle = new System.Windows.Forms.Label();
            this.picExpenses = new System.Windows.Forms.PictureBox();
            this.cardDashboard = new System.Windows.Forms.Panel();
            this.lblDashboardTitle = new System.Windows.Forms.Label();
            this.picDashboard = new System.Windows.Forms.PictureBox();
            this.cardParties = new System.Windows.Forms.Panel();
            this.lblPartiesTitle = new System.Windows.Forms.Label();
            this.picParties = new System.Windows.Forms.PictureBox();
            this.cardReports = new System.Windows.Forms.Panel();
            this.lblReportsTitle = new System.Windows.Forms.Label();
            this.picReports = new System.Windows.Forms.PictureBox();
            this.cardAccounting = new System.Windows.Forms.Panel();
            this.lblAccountingTitle = new System.Windows.Forms.Label();
            this.picAccounting = new System.Windows.Forms.PictureBox();
            this.cardSettings = new System.Windows.Forms.Panel();
            this.lblSettingsTitle = new System.Windows.Forms.Label();
            this.picSettings = new System.Windows.Forms.PictureBox();
            this.pnlFooter = new System.Windows.Forms.Panel();
            this.lblFooter = new System.Windows.Forms.Label();
            this.timerAnimation = new System.Windows.Forms.Timer(this.components);
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoMain)).BeginInit();
            this.pnlTop.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picLogoSmall)).BeginInit();
            this.pnlCards.SuspendLayout();
            this.cardSales.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSales)).BeginInit();
            this.cardPurchase.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picPurchase)).BeginInit();
            this.cardSalesManager.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSalesManager)).BeginInit();
            this.cardInvoicesHub.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picInvoicesHub)).BeginInit();
            this.cardExpenses.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picExpenses)).BeginInit();
            this.cardDashboard.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picDashboard)).BeginInit();
            this.cardParties.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picParties)).BeginInit();
            this.cardReports.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picReports)).BeginInit();
            this.cardAccounting.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picAccounting)).BeginInit();
            this.cardSettings.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picSettings)).BeginInit();
            this.pnlFooter.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.pnlHeader.BackgroundImage = global::TradeSystem2.Properties.Resources.background_logo;
            this.pnlHeader.BackgroundImageLayout = System.Windows.Forms.ImageLayout.Center;
            this.pnlHeader.Controls.Add(this.lblSlogan);
            this.pnlHeader.Controls.Add(this.lblSystemTitle);
            this.pnlHeader.Controls.Add(this.picLogoMain);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1600, 150);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblSlogan
            // 
            this.lblSlogan.BackColor = System.Drawing.Color.Transparent;
            this.lblSlogan.Font = new System.Drawing.Font("Arial", 16F, System.Drawing.FontStyle.Bold);
            this.lblSlogan.ForeColor = System.Drawing.Color.White;
            this.lblSlogan.Location = new System.Drawing.Point(326, 99);
            this.lblSlogan.Name = "lblSlogan";
            this.lblSlogan.Size = new System.Drawing.Size(554, 40);
            this.lblSlogan.TabIndex = 2;
            this.lblSlogan.Text = "معاً نجني، معاً نكبر...";
            this.lblSlogan.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // lblSystemTitle
            // 
            this.lblSystemTitle.BackColor = System.Drawing.Color.Transparent;
            this.lblSystemTitle.Font = new System.Drawing.Font("Arial", 32F, System.Drawing.FontStyle.Bold);
            this.lblSystemTitle.ForeColor = System.Drawing.Color.White;
            this.lblSystemTitle.Location = new System.Drawing.Point(241, 28);
            this.lblSystemTitle.Name = "lblSystemTitle";
            this.lblSystemTitle.Size = new System.Drawing.Size(971, 71);
            this.lblSystemTitle.TabIndex = 1;
            this.lblSystemTitle.Text = "Thimar - نظام ثمار للتجارة والتوريدات";
            this.lblSystemTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // picLogoMain
            // 
            this.picLogoMain.BackColor = System.Drawing.Color.Transparent;
            this.picLogoMain.Image = global::TradeSystem2.Properties.Resources.logo;
            this.picLogoMain.Location = new System.Drawing.Point(35, 17);
            this.picLogoMain.Name = "picLogoMain";
            this.picLogoMain.Size = new System.Drawing.Size(200, 130);
            this.picLogoMain.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoMain.TabIndex = 0;
            this.picLogoMain.TabStop = false;
            // 
            // pnlTop
            // 
            this.pnlTop.BackColor = System.Drawing.Color.White;
            this.pnlTop.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.pnlTop.Controls.Add(this.picLogoSmall);
            this.pnlTop.Controls.Add(this.btnExit);
            this.pnlTop.Controls.Add(this.lblWelcome);
            this.pnlTop.Controls.Add(this.btnLogout);
            this.pnlTop.Controls.Add(this.lblDate);
            this.pnlTop.Controls.Add(this.lblRole);
            this.pnlTop.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlTop.Location = new System.Drawing.Point(0, 150);
            this.pnlTop.Name = "pnlTop";
            this.pnlTop.Size = new System.Drawing.Size(1600, 77);
            this.pnlTop.TabIndex = 1;
            // 
            // picLogoSmall
            // 
            this.picLogoSmall.Image = global::TradeSystem2.Properties.Resources.logo;
            this.picLogoSmall.Location = new System.Drawing.Point(34, -17);
            this.picLogoSmall.Name = "picLogoSmall";
            this.picLogoSmall.Size = new System.Drawing.Size(200, 142);
            this.picLogoSmall.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picLogoSmall.TabIndex = 5;
            this.picLogoSmall.TabStop = false;
            // 
            // btnExit
            // 
            this.btnExit.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnExit.FlatAppearance.BorderSize = 0;
            this.btnExit.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExit.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnExit.ForeColor = System.Drawing.Color.White;
            this.btnExit.Location = new System.Drawing.Point(547, 17);
            this.btnExit.Name = "btnExit";
            this.btnExit.Size = new System.Drawing.Size(140, 40);
            this.btnExit.TabIndex = 4;
            this.btnExit.Text = "❌ خروج";
            this.btnExit.UseVisualStyleBackColor = false;
            this.btnExit.Click += new System.EventHandler(this.btnExit_Click);
            // 
            // lblWelcome
            // 
            this.lblWelcome.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblWelcome.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblWelcome.Location = new System.Drawing.Point(1087, 15);
            this.lblWelcome.Name = "lblWelcome";
            this.lblWelcome.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblWelcome.Size = new System.Drawing.Size(126, 56);
            this.lblWelcome.TabIndex = 0;
            this.lblWelcome.Text = "مرحباً بك";
            this.lblWelcome.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // btnLogout
            // 
            this.btnLogout.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnLogout.FlatAppearance.BorderSize = 0;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnLogout.ForeColor = System.Drawing.Color.White;
            this.btnLogout.Location = new System.Drawing.Point(702, 18);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(209, 40);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "🚪 تسجيل الخروج";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblDate
            // 
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.lblDate.ForeColor = System.Drawing.Color.Gray;
            this.lblDate.Location = new System.Drawing.Point(157, 20);
            this.lblDate.Name = "lblDate";
            this.lblDate.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.lblDate.Size = new System.Drawing.Size(373, 30);
            this.lblDate.TabIndex = 2;
            this.lblDate.Text = "التاريخ";
            this.lblDate.TextAlign = System.Drawing.ContentAlignment.MiddleLeft;
            // 
            // lblRole
            // 
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.lblRole.Location = new System.Drawing.Point(906, 15);
            this.lblRole.Name = "lblRole";
            this.lblRole.RightToLeft = System.Windows.Forms.RightToLeft.No;
            this.lblRole.Size = new System.Drawing.Size(175, 43);
            this.lblRole.TabIndex = 1;
            this.lblRole.Text = "مستخدم";
            this.lblRole.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // pnlCards
            // 
            this.pnlCards.AutoScroll = true;
            this.pnlCards.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.pnlCards.Controls.Add(this.cardSales);
            this.pnlCards.Controls.Add(this.cardPurchase);
            this.pnlCards.Controls.Add(this.cardSalesManager);
            this.pnlCards.Controls.Add(this.cardInvoicesHub);
            this.pnlCards.Controls.Add(this.cardExpenses);
            this.pnlCards.Controls.Add(this.cardDashboard);
            this.pnlCards.Controls.Add(this.cardParties);
            this.pnlCards.Controls.Add(this.cardReports);
            this.pnlCards.Controls.Add(this.cardAccounting);
            this.pnlCards.Controls.Add(this.cardSettings);
            this.pnlCards.Dock = System.Windows.Forms.DockStyle.Fill;
            this.pnlCards.Location = new System.Drawing.Point(0, 227);
            this.pnlCards.Name = "pnlCards";
            this.pnlCards.Padding = new System.Windows.Forms.Padding(40, 30, 40, 30);
            this.pnlCards.Size = new System.Drawing.Size(1600, 633);
            this.pnlCards.TabIndex = 2;
            // 
            // cardSales
            // 
            this.cardSales.BackColor = System.Drawing.Color.White;
            this.cardSales.Controls.Add(this.lblSalesTitle);
            this.cardSales.Controls.Add(this.picSales);
            this.cardSales.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSales.Location = new System.Drawing.Point(1123, 6);
            this.cardSales.Name = "cardSales";
            this.cardSales.Size = new System.Drawing.Size(160, 160);
            this.cardSales.TabIndex = 2;
            this.cardSales.Tag = "card";
            this.cardSales.Click += new System.EventHandler(this.cardSales_Click);
            // 
            // lblSalesTitle
            // 
            this.lblSalesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblSalesTitle.Location = new System.Drawing.Point(3, 113);
            this.lblSalesTitle.Name = "lblSalesTitle";
            this.lblSalesTitle.Size = new System.Drawing.Size(154, 40);
            this.lblSalesTitle.TabIndex = 1;
            this.lblSalesTitle.Text = "فاتورة مبيعات";
            this.lblSalesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSalesTitle.Click += new System.EventHandler(this.cardSales_Click);
            // 
            // picSales
            // 
            this.picSales.Location = new System.Drawing.Point(42, 20);
            this.picSales.Name = "picSales";
            this.picSales.Size = new System.Drawing.Size(80, 80);
            this.picSales.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSales.TabIndex = 0;
            this.picSales.TabStop = false;
            this.picSales.Click += new System.EventHandler(this.cardSales_Click);
            // 
            // cardPurchase
            // 
            this.cardPurchase.BackColor = System.Drawing.Color.White;
            this.cardPurchase.Controls.Add(this.lblPurchaseTitle);
            this.cardPurchase.Controls.Add(this.picPurchase);
            this.cardPurchase.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardPurchase.Location = new System.Drawing.Point(912, 6);
            this.cardPurchase.Name = "cardPurchase";
            this.cardPurchase.Size = new System.Drawing.Size(160, 160);
            this.cardPurchase.TabIndex = 3;
            this.cardPurchase.Tag = "card";
            this.cardPurchase.Click += new System.EventHandler(this.cardPurchase_Click);
            // 
            // lblPurchaseTitle
            // 
            this.lblPurchaseTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPurchaseTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblPurchaseTitle.Location = new System.Drawing.Point(3, 119);
            this.lblPurchaseTitle.Name = "lblPurchaseTitle";
            this.lblPurchaseTitle.Size = new System.Drawing.Size(147, 34);
            this.lblPurchaseTitle.TabIndex = 1;
            this.lblPurchaseTitle.Text = "فاتورة مشتريات";
            this.lblPurchaseTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPurchaseTitle.Click += new System.EventHandler(this.cardPurchase_Click);
            // 
            // picPurchase
            // 
            this.picPurchase.Location = new System.Drawing.Point(42, 21);
            this.picPurchase.Name = "picPurchase";
            this.picPurchase.Size = new System.Drawing.Size(80, 80);
            this.picPurchase.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picPurchase.TabIndex = 0;
            this.picPurchase.TabStop = false;
            this.picPurchase.Click += new System.EventHandler(this.cardPurchase_Click);
            // 
            // cardSalesManager
            // 
            this.cardSalesManager.BackColor = System.Drawing.Color.White;
            this.cardSalesManager.Controls.Add(this.lblSalesManagerTitle);
            this.cardSalesManager.Controls.Add(this.picSalesManager);
            this.cardSalesManager.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSalesManager.Location = new System.Drawing.Point(1126, 198);
            this.cardSalesManager.Name = "cardSalesManager";
            this.cardSalesManager.Size = new System.Drawing.Size(160, 160);
            this.cardSalesManager.TabIndex = 4;
            this.cardSalesManager.Tag = "card";
            this.cardSalesManager.Click += new System.EventHandler(this.cardSalesManager_Click);
            // 
            // lblSalesManagerTitle
            // 
            this.lblSalesManagerTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSalesManagerTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblSalesManagerTitle.Location = new System.Drawing.Point(3, 102);
            this.lblSalesManagerTitle.Name = "lblSalesManagerTitle";
            this.lblSalesManagerTitle.Size = new System.Drawing.Size(154, 51);
            this.lblSalesManagerTitle.TabIndex = 1;
            this.lblSalesManagerTitle.Text = "إدارة فواتير\r\nالمبيعات";
            this.lblSalesManagerTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSalesManagerTitle.Click += new System.EventHandler(this.cardSalesManager_Click);
            // 
            // picSalesManager
            // 
            this.picSalesManager.Location = new System.Drawing.Point(41, 19);
            this.picSalesManager.Name = "picSalesManager";
            this.picSalesManager.Size = new System.Drawing.Size(80, 80);
            this.picSalesManager.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSalesManager.TabIndex = 0;
            this.picSalesManager.TabStop = false;
            this.picSalesManager.Click += new System.EventHandler(this.cardSalesManager_Click);
            // 
            // cardInvoicesHub
            // 
            this.cardInvoicesHub.BackColor = System.Drawing.Color.White;
            this.cardInvoicesHub.Controls.Add(this.lblInvoicesHubTitle);
            this.cardInvoicesHub.Controls.Add(this.picInvoicesHub);
            this.cardInvoicesHub.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardInvoicesHub.Location = new System.Drawing.Point(703, 198);
            this.cardInvoicesHub.Name = "cardInvoicesHub";
            this.cardInvoicesHub.Size = new System.Drawing.Size(160, 160);
            this.cardInvoicesHub.TabIndex = 5;
            this.cardInvoicesHub.Tag = "card";
            this.cardInvoicesHub.Click += new System.EventHandler(this.cardInvoicesHub_Click);
            // 
            // lblInvoicesHubTitle
            // 
            this.lblInvoicesHubTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblInvoicesHubTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblInvoicesHubTitle.Location = new System.Drawing.Point(15, 99);
            this.lblInvoicesHubTitle.Name = "lblInvoicesHubTitle";
            this.lblInvoicesHubTitle.Size = new System.Drawing.Size(134, 57);
            this.lblInvoicesHubTitle.TabIndex = 1;
            this.lblInvoicesHubTitle.Text = "مركز إدارة\r\nجميع الفواتير";
            this.lblInvoicesHubTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblInvoicesHubTitle.Click += new System.EventHandler(this.cardInvoicesHub_Click);
            // 
            // picInvoicesHub
            // 
            this.picInvoicesHub.Location = new System.Drawing.Point(41, 19);
            this.picInvoicesHub.Name = "picInvoicesHub";
            this.picInvoicesHub.Size = new System.Drawing.Size(80, 80);
            this.picInvoicesHub.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picInvoicesHub.TabIndex = 0;
            this.picInvoicesHub.TabStop = false;
            this.picInvoicesHub.Click += new System.EventHandler(this.cardInvoicesHub_Click);
            // 
            // cardExpenses
            // 
            this.cardExpenses.BackColor = System.Drawing.Color.White;
            this.cardExpenses.Controls.Add(this.lblExpensesTitle);
            this.cardExpenses.Controls.Add(this.picExpenses);
            this.cardExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardExpenses.Location = new System.Drawing.Point(703, 6);
            this.cardExpenses.Name = "cardExpenses";
            this.cardExpenses.Size = new System.Drawing.Size(160, 160);
            this.cardExpenses.TabIndex = 6;
            this.cardExpenses.Tag = "card";
            this.cardExpenses.Click += new System.EventHandler(this.cardExpenses_Click);
            // 
            // lblExpensesTitle
            // 
            this.lblExpensesTitle.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.lblExpensesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblExpensesTitle.Location = new System.Drawing.Point(11, 120);
            this.lblExpensesTitle.Name = "lblExpensesTitle";
            this.lblExpensesTitle.Size = new System.Drawing.Size(136, 33);
            this.lblExpensesTitle.TabIndex = 1;
            this.lblExpensesTitle.Text = "المصروفات";
            this.lblExpensesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblExpensesTitle.Click += new System.EventHandler(this.cardExpenses_Click);
            // 
            // picExpenses
            // 
            this.picExpenses.Location = new System.Drawing.Point(42, 30);
            this.picExpenses.Name = "picExpenses";
            this.picExpenses.Size = new System.Drawing.Size(80, 80);
            this.picExpenses.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picExpenses.TabIndex = 0;
            this.picExpenses.TabStop = false;
            this.picExpenses.Click += new System.EventHandler(this.cardExpenses_Click);
            // 
            // cardDashboard
            // 
            this.cardDashboard.BackColor = System.Drawing.Color.White;
            this.cardDashboard.Controls.Add(this.lblDashboardTitle);
            this.cardDashboard.Controls.Add(this.picDashboard);
            this.cardDashboard.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardDashboard.Location = new System.Drawing.Point(912, 198);
            this.cardDashboard.Name = "cardDashboard";
            this.cardDashboard.Size = new System.Drawing.Size(160, 160);
            this.cardDashboard.TabIndex = 7;
            this.cardDashboard.Tag = "card";
            this.cardDashboard.Click += new System.EventHandler(this.cardDashboard_Click);
            // 
            // lblDashboardTitle
            // 
            this.lblDashboardTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblDashboardTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblDashboardTitle.Location = new System.Drawing.Point(3, 113);
            this.lblDashboardTitle.Name = "lblDashboardTitle";
            this.lblDashboardTitle.Size = new System.Drawing.Size(149, 40);
            this.lblDashboardTitle.TabIndex = 1;
            this.lblDashboardTitle.Text = "لوحة المعلومات";
            this.lblDashboardTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblDashboardTitle.Click += new System.EventHandler(this.cardDashboard_Click);
            // 
            // picDashboard
            // 
            this.picDashboard.Location = new System.Drawing.Point(40, 30);
            this.picDashboard.Name = "picDashboard";
            this.picDashboard.Size = new System.Drawing.Size(80, 80);
            this.picDashboard.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picDashboard.TabIndex = 0;
            this.picDashboard.TabStop = false;
            this.picDashboard.Click += new System.EventHandler(this.cardDashboard_Click);
            // 
            // cardParties
            // 
            this.cardParties.BackColor = System.Drawing.Color.White;
            this.cardParties.Controls.Add(this.lblPartiesTitle);
            this.cardParties.Controls.Add(this.picParties);
            this.cardParties.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardParties.Location = new System.Drawing.Point(290, 6);
            this.cardParties.Name = "cardParties";
            this.cardParties.Size = new System.Drawing.Size(160, 160);
            this.cardParties.TabIndex = 8;
            this.cardParties.Tag = "card";
            this.cardParties.Click += new System.EventHandler(this.cardParties_Click);
            // 
            // lblPartiesTitle
            // 
            this.lblPartiesTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblPartiesTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblPartiesTitle.Location = new System.Drawing.Point(23, 120);
            this.lblPartiesTitle.Name = "lblPartiesTitle";
            this.lblPartiesTitle.Size = new System.Drawing.Size(129, 33);
            this.lblPartiesTitle.TabIndex = 1;
            this.lblPartiesTitle.Text = "الأطراف";
            this.lblPartiesTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblPartiesTitle.Click += new System.EventHandler(this.cardParties_Click);
            // 
            // picParties
            // 
            this.picParties.Location = new System.Drawing.Point(40, 30);
            this.picParties.Name = "picParties";
            this.picParties.Size = new System.Drawing.Size(80, 80);
            this.picParties.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picParties.TabIndex = 0;
            this.picParties.TabStop = false;
            this.picParties.Click += new System.EventHandler(this.cardParties_Click);
            // 
            // cardReports
            // 
            this.cardReports.BackColor = System.Drawing.Color.White;
            this.cardReports.Controls.Add(this.lblReportsTitle);
            this.cardReports.Controls.Add(this.picReports);
            this.cardReports.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardReports.Location = new System.Drawing.Point(493, 198);
            this.cardReports.Name = "cardReports";
            this.cardReports.Size = new System.Drawing.Size(160, 160);
            this.cardReports.TabIndex = 9;
            this.cardReports.Tag = "card";
            this.cardReports.Click += new System.EventHandler(this.cardReports_Click);
            // 
            // lblReportsTitle
            // 
            this.lblReportsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblReportsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblReportsTitle.Location = new System.Drawing.Point(13, 113);
            this.lblReportsTitle.Name = "lblReportsTitle";
            this.lblReportsTitle.Size = new System.Drawing.Size(144, 40);
            this.lblReportsTitle.TabIndex = 1;
            this.lblReportsTitle.Text = "التقارير";
            this.lblReportsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblReportsTitle.Click += new System.EventHandler(this.cardReports_Click);
            // 
            // picReports
            // 
            this.picReports.Location = new System.Drawing.Point(43, 30);
            this.picReports.Name = "picReports";
            this.picReports.Size = new System.Drawing.Size(80, 80);
            this.picReports.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picReports.TabIndex = 0;
            this.picReports.TabStop = false;
            this.picReports.Click += new System.EventHandler(this.cardReports_Click);
            // 
            // cardAccounting
            // 
            this.cardAccounting.BackColor = System.Drawing.Color.White;
            this.cardAccounting.Controls.Add(this.lblAccountingTitle);
            this.cardAccounting.Controls.Add(this.picAccounting);
            this.cardAccounting.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardAccounting.Location = new System.Drawing.Point(493, 6);
            this.cardAccounting.Name = "cardAccounting";
            this.cardAccounting.Size = new System.Drawing.Size(160, 160);
            this.cardAccounting.TabIndex = 10;
            this.cardAccounting.Tag = "card";
            this.cardAccounting.Click += new System.EventHandler(this.cardAccounting_Click);
            // 
            // lblAccountingTitle
            // 
            this.lblAccountingTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAccountingTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblAccountingTitle.Location = new System.Drawing.Point(3, 120);
            this.lblAccountingTitle.Name = "lblAccountingTitle";
            this.lblAccountingTitle.Size = new System.Drawing.Size(149, 33);
            this.lblAccountingTitle.TabIndex = 1;
            this.lblAccountingTitle.Text = "الحسابات";
            this.lblAccountingTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblAccountingTitle.Click += new System.EventHandler(this.cardAccounting_Click);
            // 
            // picAccounting
            // 
            this.picAccounting.Location = new System.Drawing.Point(41, 30);
            this.picAccounting.Name = "picAccounting";
            this.picAccounting.Size = new System.Drawing.Size(80, 80);
            this.picAccounting.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picAccounting.TabIndex = 0;
            this.picAccounting.TabStop = false;
            this.picAccounting.Click += new System.EventHandler(this.cardAccounting_Click);
            // 
            // cardSettings
            // 
            this.cardSettings.BackColor = System.Drawing.Color.White;
            this.cardSettings.Controls.Add(this.lblSettingsTitle);
            this.cardSettings.Controls.Add(this.picSettings);
            this.cardSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cardSettings.Location = new System.Drawing.Point(290, 198);
            this.cardSettings.Name = "cardSettings";
            this.cardSettings.Size = new System.Drawing.Size(160, 160);
            this.cardSettings.TabIndex = 11;
            this.cardSettings.Tag = "card";
            this.cardSettings.Click += new System.EventHandler(this.cardSettings_Click);
            // 
            // lblSettingsTitle
            // 
            this.lblSettingsTitle.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSettingsTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblSettingsTitle.Location = new System.Drawing.Point(15, 121);
            this.lblSettingsTitle.Name = "lblSettingsTitle";
            this.lblSettingsTitle.Size = new System.Drawing.Size(142, 32);
            this.lblSettingsTitle.TabIndex = 1;
            this.lblSettingsTitle.Text = "الإعدادات";
            this.lblSettingsTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            this.lblSettingsTitle.Click += new System.EventHandler(this.cardSettings_Click);
            // 
            // picSettings
            // 
            this.picSettings.Location = new System.Drawing.Point(38, 30);
            this.picSettings.Name = "picSettings";
            this.picSettings.Size = new System.Drawing.Size(80, 80);
            this.picSettings.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picSettings.TabIndex = 0;
            this.picSettings.TabStop = false;
            this.picSettings.Click += new System.EventHandler(this.cardSettings_Click);
            // 
            // pnlFooter
            // 
            this.pnlFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(30)))), ((int)(((byte)(50)))), ((int)(((byte)(30)))));
            this.pnlFooter.Controls.Add(this.lblFooter);
            this.pnlFooter.Dock = System.Windows.Forms.DockStyle.Bottom;
            this.pnlFooter.Location = new System.Drawing.Point(0, 860);
            this.pnlFooter.Name = "pnlFooter";
            this.pnlFooter.Size = new System.Drawing.Size(1600, 40);
            this.pnlFooter.TabIndex = 3;
            // 
            // lblFooter
            // 
            this.lblFooter.Dock = System.Windows.Forms.DockStyle.Fill;
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblFooter.ForeColor = System.Drawing.Color.White;
            this.lblFooter.Location = new System.Drawing.Point(0, 0);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(1600, 40);
            this.lblFooter.TabIndex = 0;
            this.lblFooter.Text = "© 2026 Thimar Trading Company - جميع الحقوق محفوظة";
            this.lblFooter.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // timerAnimation
            // 
            this.timerAnimation.Enabled = true;
            this.timerAnimation.Interval = 50;
            this.timerAnimation.Tick += new System.EventHandler(this.timerAnimation_Tick);
            // 
            // frmMain
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1600, 900);
            this.Controls.Add(this.pnlCards);
            this.Controls.Add(this.pnlFooter);
            this.Controls.Add(this.pnlTop);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmMain";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "نظام ثمار - Thimar ERP System";
            this.FormClosing += new System.Windows.Forms.FormClosingEventHandler(this.frmMain_FormClosing);
            this.Load += new System.EventHandler(this.frmMain_Load);
            this.pnlHeader.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoMain)).EndInit();
            this.pnlTop.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picLogoSmall)).EndInit();
            this.pnlCards.ResumeLayout(false);
            this.cardSales.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSales)).EndInit();
            this.cardPurchase.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picPurchase)).EndInit();
            this.cardSalesManager.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSalesManager)).EndInit();
            this.cardInvoicesHub.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picInvoicesHub)).EndInit();
            this.cardExpenses.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picExpenses)).EndInit();
            this.cardDashboard.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picDashboard)).EndInit();
            this.cardParties.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picParties)).EndInit();
            this.cardReports.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picReports)).EndInit();
            this.cardAccounting.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picAccounting)).EndInit();
            this.cardSettings.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picSettings)).EndInit();
            this.pnlFooter.ResumeLayout(false);
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblSlogan;
        private System.Windows.Forms.Label lblSystemTitle;
        private System.Windows.Forms.Panel pnlTop;
        private System.Windows.Forms.PictureBox picLogoSmall;
        private System.Windows.Forms.Button btnExit;
        private System.Windows.Forms.Button btnLogout;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.Label lblWelcome;
        private System.Windows.Forms.Panel pnlCards;
        private System.Windows.Forms.Panel cardSales;
        private System.Windows.Forms.Label lblSalesTitle;
        private System.Windows.Forms.PictureBox picSales;
        private System.Windows.Forms.Panel cardPurchase;
        private System.Windows.Forms.Label lblPurchaseTitle;
        private System.Windows.Forms.PictureBox picPurchase;
        private System.Windows.Forms.Panel cardSalesManager;
        private System.Windows.Forms.Label lblSalesManagerTitle;
        private System.Windows.Forms.PictureBox picSalesManager;
        private System.Windows.Forms.Panel cardInvoicesHub;
        private System.Windows.Forms.Label lblInvoicesHubTitle;
        private System.Windows.Forms.PictureBox picInvoicesHub;
        private System.Windows.Forms.Panel cardExpenses;
        private System.Windows.Forms.Label lblExpensesTitle;
        private System.Windows.Forms.PictureBox picExpenses;
        private System.Windows.Forms.Panel cardDashboard;
        private System.Windows.Forms.Label lblDashboardTitle;
        private System.Windows.Forms.PictureBox picDashboard;
        private System.Windows.Forms.Panel cardParties;
        private System.Windows.Forms.Label lblPartiesTitle;
        private System.Windows.Forms.PictureBox picParties;
        private System.Windows.Forms.Panel cardReports;
        private System.Windows.Forms.Label lblReportsTitle;
        private System.Windows.Forms.PictureBox picReports;
        private System.Windows.Forms.Panel cardAccounting;
        private System.Windows.Forms.Label lblAccountingTitle;
        private System.Windows.Forms.PictureBox picAccounting;
        private System.Windows.Forms.Panel cardSettings;
        private System.Windows.Forms.Label lblSettingsTitle;
        private System.Windows.Forms.PictureBox picSettings;
        private System.Windows.Forms.Panel pnlFooter;
        private System.Windows.Forms.Label lblFooter;
        private System.Windows.Forms.Timer timerAnimation;
        private System.Windows.Forms.PictureBox picLogoMain;
    }
}