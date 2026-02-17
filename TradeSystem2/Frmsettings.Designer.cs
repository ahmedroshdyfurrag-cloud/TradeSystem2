namespace TradeSystem2
{
    partial class frmSettings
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle2 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.lblTitle = new System.Windows.Forms.Label();
            this.tabSettings = new System.Windows.Forms.TabControl();
            this.tabCompany = new System.Windows.Forms.TabPage();
            this.btnSaveCompany = new System.Windows.Forms.Button();
            this.grpLogo = new System.Windows.Forms.GroupBox();
            this.btnBrowseLogo = new System.Windows.Forms.Button();
            this.grpCompanyInfo = new System.Windows.Forms.GroupBox();
            this.txtTaxNumber = new System.Windows.Forms.TextBox();
            this.lblTaxNumber = new System.Windows.Forms.Label();
            this.txtEmail = new System.Windows.Forms.TextBox();
            this.lblEmail = new System.Windows.Forms.Label();
            this.txtPhone = new System.Windows.Forms.TextBox();
            this.lblPhone = new System.Windows.Forms.Label();
            this.txtAddress = new System.Windows.Forms.TextBox();
            this.lblAddress = new System.Windows.Forms.Label();
            this.txtCompanyNameEn = new System.Windows.Forms.TextBox();
            this.lblCompanyNameEn = new System.Windows.Forms.Label();
            this.txtCompanyName = new System.Windows.Forms.TextBox();
            this.lblCompanyName = new System.Windows.Forms.Label();
            this.tabUsers = new System.Windows.Forms.TabPage();
            this.grpAddUser = new System.Windows.Forms.GroupBox();
            this.btnAddUser = new System.Windows.Forms.Button();
            this.cmbRole = new System.Windows.Forms.ComboBox();
            this.lblRole = new System.Windows.Forms.Label();
            this.txtNewFullName = new System.Windows.Forms.TextBox();
            this.lblNewFullName = new System.Windows.Forms.Label();
            this.txtNewPassword = new System.Windows.Forms.TextBox();
            this.lblNewPassword = new System.Windows.Forms.Label();
            this.txtNewUsername = new System.Windows.Forms.TextBox();
            this.lblNewUsername = new System.Windows.Forms.Label();
            this.grpUsersList = new System.Windows.Forms.GroupBox();
            this.btnDeleteUser = new System.Windows.Forms.Button();
            this.dgvUsers = new System.Windows.Forms.DataGridView();
            this.tabSystem = new System.Windows.Forms.TabPage();
            this.grpAppearance = new System.Windows.Forms.GroupBox();
            this.btnSaveSystem = new System.Windows.Forms.Button();
            this.cmbLanguage = new System.Windows.Forms.ComboBox();
            this.lblLanguage = new System.Windows.Forms.Label();
            this.cmbTheme = new System.Windows.Forms.ComboBox();
            this.lblTheme = new System.Windows.Forms.Label();
            this.tabDatabase = new System.Windows.Forms.TabPage();
            this.grpPurgeData = new System.Windows.Forms.GroupBox();
            this.lblPurgeHint = new System.Windows.Forms.Label();
            this.cmbPurgeMode = new System.Windows.Forms.ComboBox();
            this.btnPurge = new System.Windows.Forms.Button();
            this.grpDbActions = new System.Windows.Forms.GroupBox();
            this.btnRestore = new System.Windows.Forms.Button();
            this.btnBackup = new System.Windows.Forms.Button();
            this.grpDbInfo = new System.Windows.Forms.GroupBox();
            this.lblPurchasesCount = new System.Windows.Forms.Label();
            this.lblSalesCount = new System.Windows.Forms.Label();
            this.lblSuppliersCount = new System.Windows.Forms.Label();
            this.lblCustomersCount = new System.Windows.Forms.Label();
            this.lblDbName = new System.Windows.Forms.Label();
            this.picCompanyLogo = new System.Windows.Forms.PictureBox();
            this.pnlHeader.SuspendLayout();
            this.tabSettings.SuspendLayout();
            this.tabCompany.SuspendLayout();
            this.grpLogo.SuspendLayout();
            this.grpCompanyInfo.SuspendLayout();
            this.tabUsers.SuspendLayout();
            this.grpAddUser.SuspendLayout();
            this.grpUsersList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).BeginInit();
            this.tabSystem.SuspendLayout();
            this.grpAppearance.SuspendLayout();
            this.tabDatabase.SuspendLayout();
            this.grpPurgeData.SuspendLayout();
            this.grpDbActions.SuspendLayout();
            this.grpDbInfo.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.picCompanyLogo)).BeginInit();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Dock = System.Windows.Forms.DockStyle.Top;
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(1200, 80);
            this.pnlHeader.TabIndex = 0;
            // 
            // lblTitle
            // 
            this.lblTitle.Font = new System.Drawing.Font("Segoe UI", 24F, System.Drawing.FontStyle.Bold);
            this.lblTitle.ForeColor = System.Drawing.Color.White;
            this.lblTitle.Location = new System.Drawing.Point(304, 9);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(600, 50);
            this.lblTitle.TabIndex = 0;
            this.lblTitle.Text = "⚙️ الإعدادات - Settings";
            this.lblTitle.TextAlign = System.Drawing.ContentAlignment.MiddleCenter;
            // 
            // tabSettings
            // 
            this.tabSettings.Controls.Add(this.tabCompany);
            this.tabSettings.Controls.Add(this.tabUsers);
            this.tabSettings.Controls.Add(this.tabSystem);
            this.tabSettings.Controls.Add(this.tabDatabase);
            this.tabSettings.Dock = System.Windows.Forms.DockStyle.Fill;
            this.tabSettings.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.tabSettings.Location = new System.Drawing.Point(0, 80);
            this.tabSettings.Name = "tabSettings";
            this.tabSettings.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.tabSettings.RightToLeftLayout = true;
            this.tabSettings.SelectedIndex = 0;
            this.tabSettings.Size = new System.Drawing.Size(1200, 670);
            this.tabSettings.TabIndex = 1;
            // 
            // tabCompany
            // 
            this.tabCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tabCompany.Controls.Add(this.btnSaveCompany);
            this.tabCompany.Controls.Add(this.grpLogo);
            this.tabCompany.Controls.Add(this.grpCompanyInfo);
            this.tabCompany.Location = new System.Drawing.Point(4, 39);
            this.tabCompany.Name = "tabCompany";
            this.tabCompany.Padding = new System.Windows.Forms.Padding(3);
            this.tabCompany.Size = new System.Drawing.Size(1192, 627);
            this.tabCompany.TabIndex = 0;
            this.tabCompany.Text = "🏢 معلومات الشركة";
            // 
            // btnSaveCompany
            // 
            this.btnSaveCompany.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnSaveCompany.FlatAppearance.BorderSize = 0;
            this.btnSaveCompany.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveCompany.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.btnSaveCompany.ForeColor = System.Drawing.Color.White;
            this.btnSaveCompany.Location = new System.Drawing.Point(824, 326);
            this.btnSaveCompany.Name = "btnSaveCompany";
            this.btnSaveCompany.Size = new System.Drawing.Size(300, 60);
            this.btnSaveCompany.TabIndex = 2;
            this.btnSaveCompany.Text = "💾 حفظ معلومات الشركة";
            this.btnSaveCompany.UseVisualStyleBackColor = false;
            this.btnSaveCompany.Click += new System.EventHandler(this.btnSaveCompany_Click);
            // 
            // grpLogo
            // 
            this.grpLogo.Controls.Add(this.btnBrowseLogo);
            this.grpLogo.Controls.Add(this.picCompanyLogo);
            this.grpLogo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpLogo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpLogo.Location = new System.Drawing.Point(800, 20);
            this.grpLogo.Name = "grpLogo";
            this.grpLogo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpLogo.Size = new System.Drawing.Size(370, 300);
            this.grpLogo.TabIndex = 1;
            this.grpLogo.TabStop = false;
            this.grpLogo.Text = "شعار الشركة";
            // 
            // btnBrowseLogo
            // 
            this.btnBrowseLogo.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnBrowseLogo.FlatAppearance.BorderSize = 0;
            this.btnBrowseLogo.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBrowseLogo.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnBrowseLogo.ForeColor = System.Drawing.Color.White;
            this.btnBrowseLogo.Location = new System.Drawing.Point(85, 235);
            this.btnBrowseLogo.Name = "btnBrowseLogo";
            this.btnBrowseLogo.Size = new System.Drawing.Size(200, 45);
            this.btnBrowseLogo.TabIndex = 1;
            this.btnBrowseLogo.Text = "📁 اختر الشعار";
            this.btnBrowseLogo.UseVisualStyleBackColor = false;
            this.btnBrowseLogo.Click += new System.EventHandler(this.btnBrowseLogo_Click);
            // 
            // grpCompanyInfo
            // 
            this.grpCompanyInfo.Controls.Add(this.txtTaxNumber);
            this.grpCompanyInfo.Controls.Add(this.lblTaxNumber);
            this.grpCompanyInfo.Controls.Add(this.txtEmail);
            this.grpCompanyInfo.Controls.Add(this.lblEmail);
            this.grpCompanyInfo.Controls.Add(this.txtPhone);
            this.grpCompanyInfo.Controls.Add(this.lblPhone);
            this.grpCompanyInfo.Controls.Add(this.txtAddress);
            this.grpCompanyInfo.Controls.Add(this.lblAddress);
            this.grpCompanyInfo.Controls.Add(this.txtCompanyNameEn);
            this.grpCompanyInfo.Controls.Add(this.lblCompanyNameEn);
            this.grpCompanyInfo.Controls.Add(this.txtCompanyName);
            this.grpCompanyInfo.Controls.Add(this.lblCompanyName);
            this.grpCompanyInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpCompanyInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpCompanyInfo.Location = new System.Drawing.Point(20, 20);
            this.grpCompanyInfo.Name = "grpCompanyInfo";
            this.grpCompanyInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpCompanyInfo.Size = new System.Drawing.Size(764, 365);
            this.grpCompanyInfo.TabIndex = 0;
            this.grpCompanyInfo.TabStop = false;
            this.grpCompanyInfo.Text = "بيانات الشركة";
            // 
            // txtTaxNumber
            // 
            this.txtTaxNumber.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtTaxNumber.Location = new System.Drawing.Point(400, 297);
            this.txtTaxNumber.Name = "txtTaxNumber";
            this.txtTaxNumber.Size = new System.Drawing.Size(210, 37);
            this.txtTaxNumber.TabIndex = 11;
            // 
            // lblTaxNumber
            // 
            this.lblTaxNumber.AutoSize = true;
            this.lblTaxNumber.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTaxNumber.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblTaxNumber.Location = new System.Drawing.Point(620, 300);
            this.lblTaxNumber.Name = "lblTaxNumber";
            this.lblTaxNumber.Size = new System.Drawing.Size(145, 30);
            this.lblTaxNumber.TabIndex = 10;
            this.lblTaxNumber.Text = "الرقم الضريبي:";
            // 
            // txtEmail
            // 
            this.txtEmail.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtEmail.Location = new System.Drawing.Point(30, 247);
            this.txtEmail.Name = "txtEmail";
            this.txtEmail.Size = new System.Drawing.Size(240, 37);
            this.txtEmail.TabIndex = 9;
            // 
            // lblEmail
            // 
            this.lblEmail.AutoSize = true;
            this.lblEmail.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblEmail.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblEmail.Location = new System.Drawing.Point(276, 250);
            this.lblEmail.Name = "lblEmail";
            this.lblEmail.Size = new System.Drawing.Size(161, 30);
            this.lblEmail.TabIndex = 8;
            this.lblEmail.Text = "البريد الإلكتروني:";
            // 
            // txtPhone
            // 
            this.txtPhone.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtPhone.Location = new System.Drawing.Point(400, 247);
            this.txtPhone.Name = "txtPhone";
            this.txtPhone.Size = new System.Drawing.Size(250, 37);
            this.txtPhone.TabIndex = 7;
            // 
            // lblPhone
            // 
            this.lblPhone.AutoSize = true;
            this.lblPhone.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblPhone.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblPhone.Location = new System.Drawing.Point(660, 250);
            this.lblPhone.Name = "lblPhone";
            this.lblPhone.Size = new System.Drawing.Size(78, 30);
            this.lblPhone.TabIndex = 6;
            this.lblPhone.Text = "الهاتف:";
            // 
            // txtAddress
            // 
            this.txtAddress.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtAddress.Location = new System.Drawing.Point(30, 147);
            this.txtAddress.Multiline = true;
            this.txtAddress.Name = "txtAddress";
            this.txtAddress.Size = new System.Drawing.Size(620, 80);
            this.txtAddress.TabIndex = 5;
            // 
            // lblAddress
            // 
            this.lblAddress.AutoSize = true;
            this.lblAddress.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblAddress.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblAddress.Location = new System.Drawing.Point(660, 150);
            this.lblAddress.Name = "lblAddress";
            this.lblAddress.Size = new System.Drawing.Size(84, 30);
            this.lblAddress.TabIndex = 4;
            this.lblAddress.Text = "العنوان:";
            // 
            // txtCompanyNameEn
            // 
            this.txtCompanyNameEn.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCompanyNameEn.Location = new System.Drawing.Point(30, 97);
            this.txtCompanyNameEn.Name = "txtCompanyNameEn";
            this.txtCompanyNameEn.Size = new System.Drawing.Size(530, 37);
            this.txtCompanyNameEn.TabIndex = 3;
            // 
            // lblCompanyNameEn
            // 
            this.lblCompanyNameEn.AutoSize = true;
            this.lblCompanyNameEn.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCompanyNameEn.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblCompanyNameEn.Location = new System.Drawing.Point(570, 100);
            this.lblCompanyNameEn.Name = "lblCompanyNameEn";
            this.lblCompanyNameEn.Size = new System.Drawing.Size(164, 30);
            this.lblCompanyNameEn.TabIndex = 2;
            this.lblCompanyNameEn.Text = "الاسم بالإنجليزية:";
            // 
            // txtCompanyName
            // 
            this.txtCompanyName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtCompanyName.Location = new System.Drawing.Point(30, 47);
            this.txtCompanyName.Name = "txtCompanyName";
            this.txtCompanyName.Size = new System.Drawing.Size(580, 37);
            this.txtCompanyName.TabIndex = 1;
            // 
            // lblCompanyName
            // 
            this.lblCompanyName.AutoSize = true;
            this.lblCompanyName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblCompanyName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblCompanyName.Location = new System.Drawing.Point(620, 50);
            this.lblCompanyName.Name = "lblCompanyName";
            this.lblCompanyName.Size = new System.Drawing.Size(121, 30);
            this.lblCompanyName.TabIndex = 0;
            this.lblCompanyName.Text = "اسم الشركة:";
            // 
            // tabUsers
            // 
            this.tabUsers.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tabUsers.Controls.Add(this.grpAddUser);
            this.tabUsers.Controls.Add(this.grpUsersList);
            this.tabUsers.Location = new System.Drawing.Point(4, 39);
            this.tabUsers.Name = "tabUsers";
            this.tabUsers.Size = new System.Drawing.Size(1192, 627);
            this.tabUsers.TabIndex = 1;
            this.tabUsers.Text = "👥 المستخدمون";
            // 
            // grpAddUser
            // 
            this.grpAddUser.Controls.Add(this.btnAddUser);
            this.grpAddUser.Controls.Add(this.cmbRole);
            this.grpAddUser.Controls.Add(this.lblRole);
            this.grpAddUser.Controls.Add(this.txtNewFullName);
            this.grpAddUser.Controls.Add(this.lblNewFullName);
            this.grpAddUser.Controls.Add(this.txtNewPassword);
            this.grpAddUser.Controls.Add(this.lblNewPassword);
            this.grpAddUser.Controls.Add(this.txtNewUsername);
            this.grpAddUser.Controls.Add(this.lblNewUsername);
            this.grpAddUser.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpAddUser.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpAddUser.Location = new System.Drawing.Point(800, 20);
            this.grpAddUser.Name = "grpAddUser";
            this.grpAddUser.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpAddUser.Size = new System.Drawing.Size(370, 450);
            this.grpAddUser.TabIndex = 1;
            this.grpAddUser.TabStop = false;
            this.grpAddUser.Text = "إضافة مستخدم جديد";
            // 
            // btnAddUser
            // 
            this.btnAddUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnAddUser.FlatAppearance.BorderSize = 0;
            this.btnAddUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddUser.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnAddUser.ForeColor = System.Drawing.Color.White;
            this.btnAddUser.Location = new System.Drawing.Point(85, 280);
            this.btnAddUser.Name = "btnAddUser";
            this.btnAddUser.Size = new System.Drawing.Size(200, 50);
            this.btnAddUser.TabIndex = 8;
            this.btnAddUser.Text = "➕ إضافة مستخدم";
            this.btnAddUser.UseVisualStyleBackColor = false;
            this.btnAddUser.Click += new System.EventHandler(this.btnAddUser_Click);
            // 
            // cmbRole
            // 
            this.cmbRole.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbRole.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbRole.FormattingEnabled = true;
            this.cmbRole.Items.AddRange(new object[] {
            "مدير",
            "محاسب",
            "موظف"});
            this.cmbRole.Location = new System.Drawing.Point(20, 197);
            this.cmbRole.Name = "cmbRole";
            this.cmbRole.Size = new System.Drawing.Size(200, 38);
            this.cmbRole.TabIndex = 7;
            // 
            // lblRole
            // 
            this.lblRole.AutoSize = true;
            this.lblRole.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblRole.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblRole.Location = new System.Drawing.Point(300, 200);
            this.lblRole.Name = "lblRole";
            this.lblRole.Size = new System.Drawing.Size(63, 30);
            this.lblRole.TabIndex = 6;
            this.lblRole.Text = "الدور:";
            // 
            // txtNewFullName
            // 
            this.txtNewFullName.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNewFullName.Location = new System.Drawing.Point(20, 147);
            this.txtNewFullName.Name = "txtNewFullName";
            this.txtNewFullName.Size = new System.Drawing.Size(200, 37);
            this.txtNewFullName.TabIndex = 5;
            // 
            // lblNewFullName
            // 
            this.lblNewFullName.AutoSize = true;
            this.lblNewFullName.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNewFullName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblNewFullName.Location = new System.Drawing.Point(250, 150);
            this.lblNewFullName.Name = "lblNewFullName";
            this.lblNewFullName.Size = new System.Drawing.Size(133, 30);
            this.lblNewFullName.TabIndex = 4;
            this.lblNewFullName.Text = "الاسم الكامل:";
            // 
            // txtNewPassword
            // 
            this.txtNewPassword.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNewPassword.Location = new System.Drawing.Point(20, 97);
            this.txtNewPassword.Name = "txtNewPassword";
            this.txtNewPassword.PasswordChar = '●';
            this.txtNewPassword.Size = new System.Drawing.Size(200, 37);
            this.txtNewPassword.TabIndex = 3;
            // 
            // lblNewPassword
            // 
            this.lblNewPassword.AutoSize = true;
            this.lblNewPassword.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNewPassword.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblNewPassword.Location = new System.Drawing.Point(250, 100);
            this.lblNewPassword.Name = "lblNewPassword";
            this.lblNewPassword.Size = new System.Drawing.Size(120, 30);
            this.lblNewPassword.TabIndex = 2;
            this.lblNewPassword.Text = "كلمة المرور:";
            // 
            // txtNewUsername
            // 
            this.txtNewUsername.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.txtNewUsername.Location = new System.Drawing.Point(20, 47);
            this.txtNewUsername.Name = "txtNewUsername";
            this.txtNewUsername.Size = new System.Drawing.Size(200, 37);
            this.txtNewUsername.TabIndex = 1;
            // 
            // lblNewUsername
            // 
            this.lblNewUsername.AutoSize = true;
            this.lblNewUsername.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblNewUsername.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblNewUsername.Location = new System.Drawing.Point(235, 50);
            this.lblNewUsername.Name = "lblNewUsername";
            this.lblNewUsername.Size = new System.Drawing.Size(150, 30);
            this.lblNewUsername.TabIndex = 0;
            this.lblNewUsername.Text = "اسم المستخدم:";
            // 
            // grpUsersList
            // 
            this.grpUsersList.Controls.Add(this.btnDeleteUser);
            this.grpUsersList.Controls.Add(this.dgvUsers);
            this.grpUsersList.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpUsersList.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpUsersList.Location = new System.Drawing.Point(20, 20);
            this.grpUsersList.Name = "grpUsersList";
            this.grpUsersList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpUsersList.Size = new System.Drawing.Size(750, 590);
            this.grpUsersList.TabIndex = 0;
            this.grpUsersList.TabStop = false;
            this.grpUsersList.Text = "قائمة المستخدمين";
            // 
            // btnDeleteUser
            // 
            this.btnDeleteUser.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteUser.FlatAppearance.BorderSize = 0;
            this.btnDeleteUser.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteUser.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnDeleteUser.ForeColor = System.Drawing.Color.White;
            this.btnDeleteUser.Location = new System.Drawing.Point(275, 525);
            this.btnDeleteUser.Name = "btnDeleteUser";
            this.btnDeleteUser.Size = new System.Drawing.Size(200, 45);
            this.btnDeleteUser.TabIndex = 1;
            this.btnDeleteUser.Text = "❌ حذف المستخدم";
            this.btnDeleteUser.UseVisualStyleBackColor = false;
            this.btnDeleteUser.Click += new System.EventHandler(this.btnDeleteUser_Click);
            // 
            // dgvUsers
            // 
            this.dgvUsers.AllowUserToAddRows = false;
            this.dgvUsers.AllowUserToDeleteRows = false;
            this.dgvUsers.BackgroundColor = System.Drawing.Color.White;
            this.dgvUsers.BorderStyle = System.Windows.Forms.BorderStyle.None;
            dataGridViewCellStyle2.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle2.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle2.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            dataGridViewCellStyle2.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle2.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle2.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle2.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvUsers.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle2;
            this.dgvUsers.ColumnHeadersHeight = 40;
            this.dgvUsers.EnableHeadersVisualStyles = false;
            this.dgvUsers.Location = new System.Drawing.Point(20, 40);
            this.dgvUsers.Name = "dgvUsers";
            this.dgvUsers.ReadOnly = true;
            this.dgvUsers.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.dgvUsers.RowHeadersWidth = 51;
            this.dgvUsers.RowTemplate.Height = 35;
            this.dgvUsers.Size = new System.Drawing.Size(710, 470);
            this.dgvUsers.TabIndex = 0;
            // 
            // tabSystem
            // 
            this.tabSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tabSystem.Controls.Add(this.grpAppearance);
            this.tabSystem.Location = new System.Drawing.Point(4, 39);
            this.tabSystem.Name = "tabSystem";
            this.tabSystem.Size = new System.Drawing.Size(1192, 627);
            this.tabSystem.TabIndex = 2;
            this.tabSystem.Text = "🎨 النظام";
            // 
            // grpAppearance
            // 
            this.grpAppearance.Controls.Add(this.btnSaveSystem);
            this.grpAppearance.Controls.Add(this.cmbLanguage);
            this.grpAppearance.Controls.Add(this.lblLanguage);
            this.grpAppearance.Controls.Add(this.cmbTheme);
            this.grpAppearance.Controls.Add(this.lblTheme);
            this.grpAppearance.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpAppearance.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpAppearance.Location = new System.Drawing.Point(350, 50);
            this.grpAppearance.Name = "grpAppearance";
            this.grpAppearance.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpAppearance.Size = new System.Drawing.Size(500, 350);
            this.grpAppearance.TabIndex = 0;
            this.grpAppearance.TabStop = false;
            this.grpAppearance.Text = "المظهر واللغة";
            // 
            // btnSaveSystem
            // 
            this.btnSaveSystem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnSaveSystem.FlatAppearance.BorderSize = 0;
            this.btnSaveSystem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSaveSystem.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnSaveSystem.ForeColor = System.Drawing.Color.White;
            this.btnSaveSystem.Location = new System.Drawing.Point(150, 240);
            this.btnSaveSystem.Name = "btnSaveSystem";
            this.btnSaveSystem.Size = new System.Drawing.Size(200, 50);
            this.btnSaveSystem.TabIndex = 4;
            this.btnSaveSystem.Text = "💾 حفظ الإعدادات";
            this.btnSaveSystem.UseVisualStyleBackColor = false;
            this.btnSaveSystem.Click += new System.EventHandler(this.btnSaveSystem_Click);
            // 
            // cmbLanguage
            // 
            this.cmbLanguage.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLanguage.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbLanguage.FormattingEnabled = true;
            this.cmbLanguage.Items.AddRange(new object[] {
            "Arabic",
            "English"});
            this.cmbLanguage.Location = new System.Drawing.Point(50, 147);
            this.cmbLanguage.Name = "cmbLanguage";
            this.cmbLanguage.Size = new System.Drawing.Size(300, 38);
            this.cmbLanguage.TabIndex = 3;
            // 
            // lblLanguage
            // 
            this.lblLanguage.AutoSize = true;
            this.lblLanguage.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblLanguage.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblLanguage.Location = new System.Drawing.Point(410, 150);
            this.lblLanguage.Name = "lblLanguage";
            this.lblLanguage.Size = new System.Drawing.Size(63, 30);
            this.lblLanguage.TabIndex = 2;
            this.lblLanguage.Text = "اللغة:";
            // 
            // cmbTheme
            // 
            this.cmbTheme.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTheme.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbTheme.FormattingEnabled = true;
            this.cmbTheme.Items.AddRange(new object[] {
            "Green",
            "Blue",
            "Orange",
            "Red"});
            this.cmbTheme.Location = new System.Drawing.Point(50, 77);
            this.cmbTheme.Name = "cmbTheme";
            this.cmbTheme.Size = new System.Drawing.Size(300, 38);
            this.cmbTheme.TabIndex = 1;
            // 
            // lblTheme
            // 
            this.lblTheme.AutoSize = true;
            this.lblTheme.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.lblTheme.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblTheme.Location = new System.Drawing.Point(365, 80);
            this.lblTheme.Name = "lblTheme";
            this.lblTheme.Size = new System.Drawing.Size(124, 30);
            this.lblTheme.TabIndex = 0;
            this.lblTheme.Text = "السمة/الثيم:";
            // 
            // tabDatabase
            // 
            this.tabDatabase.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.tabDatabase.Controls.Add(this.grpPurgeData);
            this.tabDatabase.Controls.Add(this.grpDbActions);
            this.tabDatabase.Controls.Add(this.grpDbInfo);
            this.tabDatabase.Location = new System.Drawing.Point(4, 39);
            this.tabDatabase.Name = "tabDatabase";
            this.tabDatabase.Size = new System.Drawing.Size(1192, 627);
            this.tabDatabase.TabIndex = 3;
            this.tabDatabase.Text = "💾 قاعدة البيانات";
            // 
            // grpPurgeData
            // 
            this.grpPurgeData.Controls.Add(this.lblPurgeHint);
            this.grpPurgeData.Controls.Add(this.cmbPurgeMode);
            this.grpPurgeData.Controls.Add(this.btnPurge);
            this.grpPurgeData.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpPurgeData.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpPurgeData.Location = new System.Drawing.Point(8, 294);
            this.grpPurgeData.Name = "grpPurgeData";
            this.grpPurgeData.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpPurgeData.Size = new System.Drawing.Size(1161, 171);
            this.grpPurgeData.TabIndex = 2;
            this.grpPurgeData.TabStop = false;
            this.grpPurgeData.Text = "🧹 تنظيف البيانات (حذف تجريبي)";
            // 
            // lblPurgeHint
            // 
            this.lblPurgeHint.Font = new System.Drawing.Font("Segoe UI", 9.5F);
            this.lblPurgeHint.ForeColor = System.Drawing.Color.Maroon;
            this.lblPurgeHint.Location = new System.Drawing.Point(11, 35);
            this.lblPurgeHint.Name = "lblPurgeHint";
            this.lblPurgeHint.Size = new System.Drawing.Size(644, 32);
            this.lblPurgeHint.TabIndex = 0;
            this.lblPurgeHint.Text = "⚠️ ينصح بعمل نسخة احتياطية قبل الحذف. هذا الخيار لحذف بيانات الاختبار فقط.";
            this.lblPurgeHint.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // cmbPurgeMode
            // 
            this.cmbPurgeMode.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPurgeMode.Font = new System.Drawing.Font("Segoe UI", 11F);
            this.cmbPurgeMode.FormattingEnabled = true;
            this.cmbPurgeMode.Location = new System.Drawing.Point(361, 116);
            this.cmbPurgeMode.Name = "cmbPurgeMode";
            this.cmbPurgeMode.Size = new System.Drawing.Size(250, 38);
            this.cmbPurgeMode.TabIndex = 1;
            // 
            // btnPurge
            // 
            this.btnPurge.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnPurge.FlatAppearance.BorderSize = 0;
            this.btnPurge.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnPurge.Font = new System.Drawing.Font("Segoe UI", 11F, System.Drawing.FontStyle.Bold);
            this.btnPurge.ForeColor = System.Drawing.Color.White;
            this.btnPurge.Location = new System.Drawing.Point(31, 114);
            this.btnPurge.Name = "btnPurge";
            this.btnPurge.Size = new System.Drawing.Size(260, 40);
            this.btnPurge.TabIndex = 2;
            this.btnPurge.Text = "🧹 تنفيذ الحذف";
            this.btnPurge.UseVisualStyleBackColor = false;
            this.btnPurge.Click += new System.EventHandler(this.btnPurge_Click);
            // 
            // grpDbActions
            // 
            this.grpDbActions.Controls.Add(this.btnRestore);
            this.grpDbActions.Controls.Add(this.btnBackup);
            this.grpDbActions.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpDbActions.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpDbActions.Location = new System.Drawing.Point(19, 20);
            this.grpDbActions.Name = "grpDbActions";
            this.grpDbActions.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDbActions.Size = new System.Drawing.Size(600, 207);
            this.grpDbActions.TabIndex = 1;
            this.grpDbActions.TabStop = false;
            this.grpDbActions.Text = "النسخ الاحتياطي";
            // 
            // btnRestore
            // 
            this.btnRestore.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnRestore.FlatAppearance.BorderSize = 0;
            this.btnRestore.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRestore.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnRestore.ForeColor = System.Drawing.Color.White;
            this.btnRestore.Location = new System.Drawing.Point(49, 108);
            this.btnRestore.Name = "btnRestore";
            this.btnRestore.Size = new System.Drawing.Size(220, 60);
            this.btnRestore.TabIndex = 1;
            this.btnRestore.Text = "♻️ استعادة نسخة احتياطية";
            this.btnRestore.UseVisualStyleBackColor = false;
            this.btnRestore.Click += new System.EventHandler(this.btnRestore_Click);
            // 
            // btnBackup
            // 
            this.btnBackup.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnBackup.FlatAppearance.BorderSize = 0;
            this.btnBackup.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnBackup.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.btnBackup.ForeColor = System.Drawing.Color.White;
            this.btnBackup.Location = new System.Drawing.Point(353, 108);
            this.btnBackup.Name = "btnBackup";
            this.btnBackup.Size = new System.Drawing.Size(220, 60);
            this.btnBackup.TabIndex = 0;
            this.btnBackup.Text = "💾 إنشاء نسخة احتياطية";
            this.btnBackup.UseVisualStyleBackColor = false;
            this.btnBackup.Click += new System.EventHandler(this.btnBackup_Click);
            // 
            // grpDbInfo
            // 
            this.grpDbInfo.Controls.Add(this.lblPurchasesCount);
            this.grpDbInfo.Controls.Add(this.lblSalesCount);
            this.grpDbInfo.Controls.Add(this.lblSuppliersCount);
            this.grpDbInfo.Controls.Add(this.lblCustomersCount);
            this.grpDbInfo.Controls.Add(this.lblDbName);
            this.grpDbInfo.Font = new System.Drawing.Font("Segoe UI", 12F, System.Drawing.FontStyle.Bold);
            this.grpDbInfo.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.grpDbInfo.Location = new System.Drawing.Point(645, 20);
            this.grpDbInfo.Name = "grpDbInfo";
            this.grpDbInfo.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpDbInfo.Size = new System.Drawing.Size(524, 250);
            this.grpDbInfo.TabIndex = 0;
            this.grpDbInfo.TabStop = false;
            this.grpDbInfo.Text = "معلومات قاعدة البيانات";
            // 
            // lblPurchasesCount
            // 
            this.lblPurchasesCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblPurchasesCount.Location = new System.Drawing.Point(50, 195);
            this.lblPurchasesCount.Name = "lblPurchasesCount";
            this.lblPurchasesCount.Size = new System.Drawing.Size(500, 30);
            this.lblPurchasesCount.TabIndex = 4;
            this.lblPurchasesCount.Text = "فواتير المشتريات: 0";
            this.lblPurchasesCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSalesCount
            // 
            this.lblSalesCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSalesCount.Location = new System.Drawing.Point(50, 160);
            this.lblSalesCount.Name = "lblSalesCount";
            this.lblSalesCount.Size = new System.Drawing.Size(500, 30);
            this.lblSalesCount.TabIndex = 3;
            this.lblSalesCount.Text = "فواتير المبيعات: 0";
            this.lblSalesCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblSuppliersCount
            // 
            this.lblSuppliersCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblSuppliersCount.Location = new System.Drawing.Point(50, 120);
            this.lblSuppliersCount.Name = "lblSuppliersCount";
            this.lblSuppliersCount.Size = new System.Drawing.Size(500, 40);
            this.lblSuppliersCount.TabIndex = 2;
            this.lblSuppliersCount.Text = "الموردون: 0";
            this.lblSuppliersCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblCustomersCount
            // 
            this.lblCustomersCount.Font = new System.Drawing.Font("Segoe UI", 12F);
            this.lblCustomersCount.Location = new System.Drawing.Point(50, 90);
            this.lblCustomersCount.Name = "lblCustomersCount";
            this.lblCustomersCount.Size = new System.Drawing.Size(500, 30);
            this.lblCustomersCount.TabIndex = 1;
            this.lblCustomersCount.Text = "العملاء: 0";
            this.lblCustomersCount.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // lblDbName
            // 
            this.lblDbName.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Bold);
            this.lblDbName.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.lblDbName.Location = new System.Drawing.Point(50, 40);
            this.lblDbName.Name = "lblDbName";
            this.lblDbName.Size = new System.Drawing.Size(500, 35);
            this.lblDbName.TabIndex = 0;
            this.lblDbName.Text = "قاعدة البيانات: AccountingDB";
            this.lblDbName.TextAlign = System.Drawing.ContentAlignment.MiddleRight;
            // 
            // picCompanyLogo
            // 
            this.picCompanyLogo.BackColor = System.Drawing.Color.White;
            this.picCompanyLogo.BorderStyle = System.Windows.Forms.BorderStyle.FixedSingle;
            this.picCompanyLogo.Location = new System.Drawing.Point(35, 40);
            this.picCompanyLogo.Name = "picCompanyLogo";
            this.picCompanyLogo.Size = new System.Drawing.Size(300, 180);
            this.picCompanyLogo.SizeMode = System.Windows.Forms.PictureBoxSizeMode.Zoom;
            this.picCompanyLogo.TabIndex = 0;
            this.picCompanyLogo.TabStop = false;
            // 
            // frmSettings
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(9F, 23F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(240)))), ((int)(((byte)(240)))), ((int)(((byte)(240)))));
            this.ClientSize = new System.Drawing.Size(1200, 750);
            this.Controls.Add(this.tabSettings);
            this.Controls.Add(this.pnlHeader);
            this.Font = new System.Drawing.Font("Segoe UI", 8.25F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.FixedSingle;
            this.MaximizeBox = false;
            this.Name = "frmSettings";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "الإعدادات - Thimar Settings";
            this.pnlHeader.ResumeLayout(false);
            this.tabSettings.ResumeLayout(false);
            this.tabCompany.ResumeLayout(false);
            this.grpLogo.ResumeLayout(false);
            this.grpCompanyInfo.ResumeLayout(false);
            this.grpCompanyInfo.PerformLayout();
            this.tabUsers.ResumeLayout(false);
            this.grpAddUser.ResumeLayout(false);
            this.grpAddUser.PerformLayout();
            this.grpUsersList.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.dgvUsers)).EndInit();
            this.tabSystem.ResumeLayout(false);
            this.grpAppearance.ResumeLayout(false);
            this.grpAppearance.PerformLayout();
            this.tabDatabase.ResumeLayout(false);
            this.grpPurgeData.ResumeLayout(false);
            this.grpDbActions.ResumeLayout(false);
            this.grpDbInfo.ResumeLayout(false);
            ((System.ComponentModel.ISupportInitialize)(this.picCompanyLogo)).EndInit();
            this.ResumeLayout(false);

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.TabControl tabSettings;
        private System.Windows.Forms.TabPage tabCompany;
        private System.Windows.Forms.GroupBox grpCompanyInfo;
        private System.Windows.Forms.TextBox txtTaxNumber;
        private System.Windows.Forms.Label lblTaxNumber;
        private System.Windows.Forms.TextBox txtEmail;
        private System.Windows.Forms.Label lblEmail;
        private System.Windows.Forms.TextBox txtPhone;
        private System.Windows.Forms.Label lblPhone;
        private System.Windows.Forms.TextBox txtAddress;
        private System.Windows.Forms.Label lblAddress;
        private System.Windows.Forms.TextBox txtCompanyNameEn;
        private System.Windows.Forms.Label lblCompanyNameEn;
        private System.Windows.Forms.TextBox txtCompanyName;
        private System.Windows.Forms.Label lblCompanyName;
        private System.Windows.Forms.Button btnSaveCompany;
        private System.Windows.Forms.GroupBox grpLogo;
        private System.Windows.Forms.Button btnBrowseLogo;
        private System.Windows.Forms.PictureBox picCompanyLogo;

        private System.Windows.Forms.TabPage tabUsers;
        private System.Windows.Forms.GroupBox grpAddUser;
        private System.Windows.Forms.Button btnAddUser;
        private System.Windows.Forms.ComboBox cmbRole;
        private System.Windows.Forms.Label lblRole;
        private System.Windows.Forms.TextBox txtNewFullName;
        private System.Windows.Forms.Label lblNewFullName;
        private System.Windows.Forms.TextBox txtNewPassword;
        private System.Windows.Forms.Label lblNewPassword;
        private System.Windows.Forms.TextBox txtNewUsername;
        private System.Windows.Forms.Label lblNewUsername;
        private System.Windows.Forms.GroupBox grpUsersList;
        private System.Windows.Forms.Button btnDeleteUser;
        private System.Windows.Forms.DataGridView dgvUsers;

        private System.Windows.Forms.TabPage tabSystem;
        private System.Windows.Forms.GroupBox grpAppearance;
        private System.Windows.Forms.Button btnSaveSystem;
        private System.Windows.Forms.ComboBox cmbLanguage;
        private System.Windows.Forms.Label lblLanguage;
        private System.Windows.Forms.ComboBox cmbTheme;
        private System.Windows.Forms.Label lblTheme;

        private System.Windows.Forms.TabPage tabDatabase;
        private System.Windows.Forms.GroupBox grpDbActions;
        private System.Windows.Forms.Button btnRestore;
        private System.Windows.Forms.Button btnBackup;
        private System.Windows.Forms.GroupBox grpDbInfo;
        private System.Windows.Forms.Label lblPurchasesCount;
        private System.Windows.Forms.Label lblSalesCount;
        private System.Windows.Forms.Label lblSuppliersCount;
        private System.Windows.Forms.Label lblCustomersCount;
        private System.Windows.Forms.Label lblDbName;

        // NEW: Purge
        private System.Windows.Forms.GroupBox grpPurgeData;
        private System.Windows.Forms.Label lblPurgeHint;
        private System.Windows.Forms.ComboBox cmbPurgeMode;
        private System.Windows.Forms.Button btnPurge;
    }
}