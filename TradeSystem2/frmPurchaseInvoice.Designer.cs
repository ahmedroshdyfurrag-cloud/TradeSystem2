namespace TradeSystem2
{
    partial class frmPurchaseInvoice
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null)) components.Dispose();
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle1 = new System.Windows.Forms.DataGridViewCellStyle();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.btnAddItem = new System.Windows.Forms.Button();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnNew = new System.Windows.Forms.Button();
            this.btnImportExcel = new System.Windows.Forms.Button();
            this.txtItemCode = new System.Windows.Forms.TextBox();
            this.txtItemName = new System.Windows.Forms.TextBox();
            this.txtLineTotal = new System.Windows.Forms.TextBox();
            this.numWeight = new System.Windows.Forms.NumericUpDown();
            this.numPrice = new System.Windows.Forms.NumericUpDown();
            this.numDiscountPercent = new System.Windows.Forms.NumericUpDown();
            this.dtInvoiceDate = new System.Windows.Forms.DateTimePicker();
            this.txtInvoiceNo = new System.Windows.Forms.TextBox();
            this.txtCarNumber = new System.Windows.Forms.TextBox();
            this.cmbSuppliers = new System.Windows.Forms.ComboBox();
            this.txtItemsTotal = new System.Windows.Forms.TextBox();
            this.numLaborCostPerKg = new System.Windows.Forms.NumericUpDown();
            this.txtLaborTotal = new System.Windows.Forms.TextBox();
            this.numSortingCost = new System.Windows.Forms.NumericUpDown();
            this.numSupervisorCost = new System.Windows.Forms.NumericUpDown();
            this.txtGrandTotal = new System.Windows.Forms.TextBox();
            this.txtLaborContractor = new System.Windows.Forms.TextBox();
            this.txtSortingContractor = new System.Windows.Forms.TextBox();
            this.txtSortingSupervisor = new System.Windows.Forms.TextBox();
            this.cmbLaborContractor = new System.Windows.Forms.ComboBox();
            this.cmbSortingContractor = new System.Windows.Forms.ComboBox();
            this.cmbSupervisorContractor = new System.Windows.Forms.ComboBox();
            this.lblHeader = new System.Windows.Forms.Label();
            this.lblInvoiceNo = new System.Windows.Forms.Label();
            this.lblDate = new System.Windows.Forms.Label();
            this.lblSupplier = new System.Windows.Forms.Label();
            this.lblCar = new System.Windows.Forms.Label();
            this.lblItemCode = new System.Windows.Forms.Label();
            this.lblItemName = new System.Windows.Forms.Label();
            this.lblWeight = new System.Windows.Forms.Label();
            this.lblPrice = new System.Windows.Forms.Label();
            this.lblDisc = new System.Windows.Forms.Label();
            this.lblLineTotal = new System.Windows.Forms.Label();
            this.lblItemsTotal = new System.Windows.Forms.Label();
            this.lblLaborContractor = new System.Windows.Forms.Label();
            this.lblLaborCostKg = new System.Windows.Forms.Label();
            this.lblLaborTotal = new System.Windows.Forms.Label();
            this.lblSortingContractor = new System.Windows.Forms.Label();
            this.lblSortingCost = new System.Windows.Forms.Label();
            this.lblSupervisorContractor = new System.Windows.Forms.Label();
            this.lblSupervisorCost = new System.Windows.Forms.Label();
            this.lblGrandTotal = new System.Windows.Forms.Label();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountPercent)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLaborCostPerKg)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSortingCost)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSupervisorCost)).BeginInit();
            this.SuspendLayout();
            // 
            // dgvItems
            // 
            dataGridViewCellStyle1.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle1.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            dataGridViewCellStyle1.Font = new System.Drawing.Font("Segoe UI", 9F);
            dataGridViewCellStyle1.ForeColor = System.Drawing.Color.White;
            dataGridViewCellStyle1.SelectionBackColor = System.Drawing.SystemColors.Highlight;
            dataGridViewCellStyle1.SelectionForeColor = System.Drawing.SystemColors.HighlightText;
            dataGridViewCellStyle1.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvItems.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle1;
            this.dgvItems.ColumnHeadersHeight = 34;
            this.dgvItems.EnableHeadersVisualStyles = false;
            this.dgvItems.Location = new System.Drawing.Point(28, 230);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersWidth = 62;
            this.dgvItems.Size = new System.Drawing.Size(1022, 237);
            this.dgvItems.TabIndex = 22;
            // 
            // btnAddItem
            // 
            this.btnAddItem.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnAddItem.FlatAppearance.BorderSize = 0;
            this.btnAddItem.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddItem.ForeColor = System.Drawing.Color.White;
            this.btnAddItem.Location = new System.Drawing.Point(28, 192);
            this.btnAddItem.Name = "btnAddItem";
            this.btnAddItem.Size = new System.Drawing.Size(692, 32);
            this.btnAddItem.TabIndex = 21;
            this.btnAddItem.Text = "إضافة صنف";
            this.btnAddItem.UseVisualStyleBackColor = false;
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnSave.FlatAppearance.BorderSize = 0;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(1057, 258);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(128, 40);
            this.btnSave.TabIndex = 44;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnNew
            // 
            this.btnNew.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnNew.FlatAppearance.BorderSize = 0;
            this.btnNew.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnNew.ForeColor = System.Drawing.Color.White;
            this.btnNew.Location = new System.Drawing.Point(1057, 337);
            this.btnNew.Name = "btnNew";
            this.btnNew.Size = new System.Drawing.Size(124, 40);
            this.btnNew.TabIndex = 45;
            this.btnNew.Text = "فاتورة جديدة";
            this.btnNew.UseVisualStyleBackColor = false;
            // 
            // btnImportExcel
            // 
            this.btnImportExcel.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(255)))), ((int)(((byte)(140)))), ((int)(((byte)(0)))));
            this.btnImportExcel.FlatAppearance.BorderSize = 0;
            this.btnImportExcel.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnImportExcel.ForeColor = System.Drawing.Color.White;
            this.btnImportExcel.Location = new System.Drawing.Point(1056, 410);
            this.btnImportExcel.Name = "btnImportExcel";
            this.btnImportExcel.Size = new System.Drawing.Size(120, 40);
            this.btnImportExcel.TabIndex = 46;
            this.btnImportExcel.Text = "Import Excel";
            this.btnImportExcel.UseVisualStyleBackColor = false;
            // 
            // txtItemCode
            // 
            this.txtItemCode.Location = new System.Drawing.Point(798, 156);
            this.txtItemCode.Name = "txtItemCode";
            this.txtItemCode.Size = new System.Drawing.Size(252, 31);
            this.txtItemCode.TabIndex = 10;
            // 
            // txtItemName
            // 
            this.txtItemName.Location = new System.Drawing.Point(798, 193);
            this.txtItemName.Name = "txtItemName";
            this.txtItemName.ReadOnly = true;
            this.txtItemName.Size = new System.Drawing.Size(252, 31);
            this.txtItemName.TabIndex = 12;
            // 
            // txtLineTotal
            // 
            this.txtLineTotal.Location = new System.Drawing.Point(412, 120);
            this.txtLineTotal.Name = "txtLineTotal";
            this.txtLineTotal.ReadOnly = true;
            this.txtLineTotal.Size = new System.Drawing.Size(255, 31);
            this.txtLineTotal.TabIndex = 20;
            this.txtLineTotal.Text = "0.00";
            // 
            // numWeight
            // 
            this.numWeight.DecimalPlaces = 2;
            this.numWeight.Location = new System.Drawing.Point(412, 0);
            this.numWeight.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numWeight.Name = "numWeight";
            this.numWeight.Size = new System.Drawing.Size(255, 31);
            this.numWeight.TabIndex = 14;
            // 
            // numPrice
            // 
            this.numPrice.DecimalPlaces = 2;
            this.numPrice.Location = new System.Drawing.Point(529, 42);
            this.numPrice.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numPrice.Name = "numPrice";
            this.numPrice.Size = new System.Drawing.Size(138, 31);
            this.numPrice.TabIndex = 16;
            // 
            // numDiscountPercent
            // 
            this.numDiscountPercent.DecimalPlaces = 2;
            this.numDiscountPercent.Location = new System.Drawing.Point(529, 81);
            this.numDiscountPercent.Name = "numDiscountPercent";
            this.numDiscountPercent.Size = new System.Drawing.Size(138, 31);
            this.numDiscountPercent.TabIndex = 18;
            // 
            // dtInvoiceDate
            // 
            this.dtInvoiceDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtInvoiceDate.Location = new System.Drawing.Point(798, 39);
            this.dtInvoiceDate.Name = "dtInvoiceDate";
            this.dtInvoiceDate.Size = new System.Drawing.Size(252, 31);
            this.dtInvoiceDate.TabIndex = 4;
            // 
            // txtInvoiceNo
            // 
            this.txtInvoiceNo.Location = new System.Drawing.Point(798, -1);
            this.txtInvoiceNo.Name = "txtInvoiceNo";
            this.txtInvoiceNo.ReadOnly = true;
            this.txtInvoiceNo.Size = new System.Drawing.Size(252, 31);
            this.txtInvoiceNo.TabIndex = 2;
            // 
            // txtCarNumber
            // 
            this.txtCarNumber.Location = new System.Drawing.Point(798, 119);
            this.txtCarNumber.Name = "txtCarNumber";
            this.txtCarNumber.Size = new System.Drawing.Size(252, 31);
            this.txtCarNumber.TabIndex = 8;
            // 
            // cmbSuppliers
            // 
            this.cmbSuppliers.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSuppliers.Location = new System.Drawing.Point(798, 79);
            this.cmbSuppliers.Name = "cmbSuppliers";
            this.cmbSuppliers.Size = new System.Drawing.Size(252, 33);
            this.cmbSuppliers.TabIndex = 6;
            // 
            // txtItemsTotal
            // 
            this.txtItemsTotal.Location = new System.Drawing.Point(834, 476);
            this.txtItemsTotal.Name = "txtItemsTotal";
            this.txtItemsTotal.ReadOnly = true;
            this.txtItemsTotal.Size = new System.Drawing.Size(195, 31);
            this.txtItemsTotal.TabIndex = 24;
            this.txtItemsTotal.Text = "0.00";
            // 
            // numLaborCostPerKg
            // 
            this.numLaborCostPerKg.DecimalPlaces = 2;
            this.numLaborCostPerKg.Location = new System.Drawing.Point(927, 557);
            this.numLaborCostPerKg.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numLaborCostPerKg.Name = "numLaborCostPerKg";
            this.numLaborCostPerKg.Size = new System.Drawing.Size(102, 31);
            this.numLaborCostPerKg.TabIndex = 29;
            // 
            // txtLaborTotal
            // 
            this.txtLaborTotal.Location = new System.Drawing.Point(834, 603);
            this.txtLaborTotal.Name = "txtLaborTotal";
            this.txtLaborTotal.ReadOnly = true;
            this.txtLaborTotal.Size = new System.Drawing.Size(195, 31);
            this.txtLaborTotal.TabIndex = 31;
            this.txtLaborTotal.Text = "0.00";
            // 
            // numSortingCost
            // 
            this.numSortingCost.DecimalPlaces = 2;
            this.numSortingCost.Location = new System.Drawing.Point(329, 561);
            this.numSortingCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSortingCost.Name = "numSortingCost";
            this.numSortingCost.Size = new System.Drawing.Size(246, 31);
            this.numSortingCost.TabIndex = 36;
            // 
            // numSupervisorCost
            // 
            this.numSupervisorCost.DecimalPlaces = 2;
            this.numSupervisorCost.Location = new System.Drawing.Point(28, 561);
            this.numSupervisorCost.Maximum = new decimal(new int[] {
            1000000,
            0,
            0,
            0});
            this.numSupervisorCost.Name = "numSupervisorCost";
            this.numSupervisorCost.Size = new System.Drawing.Size(181, 31);
            this.numSupervisorCost.TabIndex = 41;
            // 
            // txtGrandTotal
            // 
            this.txtGrandTotal.Location = new System.Drawing.Point(19, 473);
            this.txtGrandTotal.Name = "txtGrandTotal";
            this.txtGrandTotal.ReadOnly = true;
            this.txtGrandTotal.Size = new System.Drawing.Size(190, 31);
            this.txtGrandTotal.TabIndex = 43;
            this.txtGrandTotal.Text = "0.00";
            // 
            // txtLaborContractor
            // 
            this.txtLaborContractor.Location = new System.Drawing.Point(582, 603);
            this.txtLaborContractor.Name = "txtLaborContractor";
            this.txtLaborContractor.Size = new System.Drawing.Size(207, 31);
            this.txtLaborContractor.TabIndex = 27;
            // 
            // txtSortingContractor
            // 
            this.txtSortingContractor.Location = new System.Drawing.Point(329, 603);
            this.txtSortingContractor.Name = "txtSortingContractor";
            this.txtSortingContractor.Size = new System.Drawing.Size(246, 31);
            this.txtSortingContractor.TabIndex = 34;
            // 
            // txtSortingSupervisor
            // 
            this.txtSortingSupervisor.Location = new System.Drawing.Point(28, 603);
            this.txtSortingSupervisor.Name = "txtSortingSupervisor";
            this.txtSortingSupervisor.Size = new System.Drawing.Size(181, 31);
            this.txtSortingSupervisor.TabIndex = 39;
            // 
            // cmbLaborContractor
            // 
            this.cmbLaborContractor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbLaborContractor.Location = new System.Drawing.Point(834, 516);
            this.cmbLaborContractor.Name = "cmbLaborContractor";
            this.cmbLaborContractor.Size = new System.Drawing.Size(195, 33);
            this.cmbLaborContractor.TabIndex = 26;
            // 
            // cmbSortingContractor
            // 
            this.cmbSortingContractor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSortingContractor.Location = new System.Drawing.Point(329, 521);
            this.cmbSortingContractor.Name = "cmbSortingContractor";
            this.cmbSortingContractor.Size = new System.Drawing.Size(246, 33);
            this.cmbSortingContractor.TabIndex = 33;
            // 
            // cmbSupervisorContractor
            // 
            this.cmbSupervisorContractor.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbSupervisorContractor.Location = new System.Drawing.Point(28, 516);
            this.cmbSupervisorContractor.Name = "cmbSupervisorContractor";
            this.cmbSupervisorContractor.Size = new System.Drawing.Size(181, 33);
            this.cmbSupervisorContractor.TabIndex = 38;
            // 
            // lblHeader
            // 
            this.lblHeader.AutoSize = true;
            this.lblHeader.Font = new System.Drawing.Font("Segoe UI", 14F, System.Drawing.FontStyle.Bold);
            this.lblHeader.Location = new System.Drawing.Point(20, 15);
            this.lblHeader.Name = "lblHeader";
            this.lblHeader.Size = new System.Drawing.Size(197, 38);
            this.lblHeader.TabIndex = 0;
            this.lblHeader.Text = "فاتورة مشتريات";
            // 
            // lblInvoiceNo
            // 
            this.lblInvoiceNo.AutoSize = true;
            this.lblInvoiceNo.Location = new System.Drawing.Point(1056, 0);
            this.lblInvoiceNo.Name = "lblInvoiceNo";
            this.lblInvoiceNo.Size = new System.Drawing.Size(102, 25);
            this.lblInvoiceNo.TabIndex = 1;
            this.lblInvoiceNo.Text = "رقم الفاتورة:";
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Location = new System.Drawing.Point(1056, 40);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(65, 25);
            this.lblDate.TabIndex = 3;
            this.lblDate.Text = "التاريخ:";
            // 
            // lblSupplier
            // 
            this.lblSupplier.AutoSize = true;
            this.lblSupplier.Location = new System.Drawing.Point(1056, 80);
            this.lblSupplier.Name = "lblSupplier";
            this.lblSupplier.Size = new System.Drawing.Size(62, 25);
            this.lblSupplier.TabIndex = 5;
            this.lblSupplier.Text = "المورد:";
            // 
            // lblCar
            // 
            this.lblCar.AutoSize = true;
            this.lblCar.Location = new System.Drawing.Point(1056, 120);
            this.lblCar.Name = "lblCar";
            this.lblCar.Size = new System.Drawing.Size(99, 25);
            this.lblCar.TabIndex = 7;
            this.lblCar.Text = "رقم السيارة:";
            // 
            // lblItemCode
            // 
            this.lblItemCode.AutoSize = true;
            this.lblItemCode.Location = new System.Drawing.Point(1056, 159);
            this.lblItemCode.Name = "lblItemCode";
            this.lblItemCode.Size = new System.Drawing.Size(101, 25);
            this.lblItemCode.TabIndex = 9;
            this.lblItemCode.Text = "كود الصنف:";
            // 
            // lblItemName
            // 
            this.lblItemName.AutoSize = true;
            this.lblItemName.Location = new System.Drawing.Point(1060, 199);
            this.lblItemName.Name = "lblItemName";
            this.lblItemName.Size = new System.Drawing.Size(105, 25);
            this.lblItemName.TabIndex = 11;
            this.lblItemName.Text = "اسم الصنف:";
            // 
            // lblWeight
            // 
            this.lblWeight.AutoSize = true;
            this.lblWeight.Location = new System.Drawing.Point(682, 0);
            this.lblWeight.Name = "lblWeight";
            this.lblWeight.Size = new System.Drawing.Size(56, 25);
            this.lblWeight.TabIndex = 13;
            this.lblWeight.Text = "الوزن:";
            // 
            // lblPrice
            // 
            this.lblPrice.AutoSize = true;
            this.lblPrice.Location = new System.Drawing.Point(673, 42);
            this.lblPrice.Name = "lblPrice";
            this.lblPrice.Size = new System.Drawing.Size(61, 25);
            this.lblPrice.TabIndex = 15;
            this.lblPrice.Text = "السعر:";
            // 
            // lblDisc
            // 
            this.lblDisc.AutoSize = true;
            this.lblDisc.Location = new System.Drawing.Point(673, 83);
            this.lblDisc.Name = "lblDisc";
            this.lblDisc.Size = new System.Drawing.Size(76, 25);
            this.lblDisc.TabIndex = 17;
            this.lblDisc.Text = "خصم %:";
            // 
            // lblLineTotal
            // 
            this.lblLineTotal.AutoSize = true;
            this.lblLineTotal.Location = new System.Drawing.Point(682, 122);
            this.lblLineTotal.Name = "lblLineTotal";
            this.lblLineTotal.Size = new System.Drawing.Size(80, 25);
            this.lblLineTotal.TabIndex = 19;
            this.lblLineTotal.Text = "الإجمالي:";
            // 
            // lblItemsTotal
            // 
            this.lblItemsTotal.AutoSize = true;
            this.lblItemsTotal.Location = new System.Drawing.Point(1041, 479);
            this.lblItemsTotal.Name = "lblItemsTotal";
            this.lblItemsTotal.Size = new System.Drawing.Size(137, 25);
            this.lblItemsTotal.TabIndex = 23;
            this.lblItemsTotal.Text = "إجمالي الأصناف:";
            // 
            // lblLaborContractor
            // 
            this.lblLaborContractor.AutoSize = true;
            this.lblLaborContractor.Location = new System.Drawing.Point(1039, 524);
            this.lblLaborContractor.Name = "lblLaborContractor";
            this.lblLaborContractor.Size = new System.Drawing.Size(120, 25);
            this.lblLaborContractor.TabIndex = 25;
            this.lblLaborContractor.Text = "مقاول العمالة:";
            // 
            // lblLaborCostKg
            // 
            this.lblLaborCostKg.AutoSize = true;
            this.lblLaborCostKg.Location = new System.Drawing.Point(1052, 559);
            this.lblLaborCostKg.Name = "lblLaborCostKg";
            this.lblLaborCostKg.Size = new System.Drawing.Size(93, 25);
            this.lblLaborCostKg.TabIndex = 28;
            this.lblLaborCostKg.Text = "تكلفة/كجم:";
            // 
            // lblLaborTotal
            // 
            this.lblLaborTotal.AutoSize = true;
            this.lblLaborTotal.Location = new System.Drawing.Point(1056, 603);
            this.lblLaborTotal.Name = "lblLaborTotal";
            this.lblLaborTotal.Size = new System.Drawing.Size(127, 25);
            this.lblLaborTotal.TabIndex = 30;
            this.lblLaborTotal.Text = "إجمالي العمالة:";
            // 
            // lblSortingContractor
            // 
            this.lblSortingContractor.AutoSize = true;
            this.lblSortingContractor.Location = new System.Drawing.Point(595, 521);
            this.lblSortingContractor.Name = "lblSortingContractor";
            this.lblSortingContractor.Size = new System.Drawing.Size(101, 25);
            this.lblSortingContractor.TabIndex = 32;
            this.lblSortingContractor.Text = "مقاول الفرز:";
            // 
            // lblSortingCost
            // 
            this.lblSortingCost.AutoSize = true;
            this.lblSortingCost.Location = new System.Drawing.Point(595, 563);
            this.lblSortingCost.Name = "lblSortingCost";
            this.lblSortingCost.Size = new System.Drawing.Size(94, 25);
            this.lblSortingCost.TabIndex = 35;
            this.lblSortingCost.Text = "تكلفة الفرز:";
            // 
            // lblSupervisorContractor
            // 
            this.lblSupervisorContractor.AutoSize = true;
            this.lblSupervisorContractor.Location = new System.Drawing.Point(215, 519);
            this.lblSupervisorContractor.Name = "lblSupervisorContractor";
            this.lblSupervisorContractor.Size = new System.Drawing.Size(104, 25);
            this.lblSupervisorContractor.TabIndex = 37;
            this.lblSupervisorContractor.Text = "مشرف الفرز:";
            // 
            // lblSupervisorCost
            // 
            this.lblSupervisorCost.AutoSize = true;
            this.lblSupervisorCost.Location = new System.Drawing.Point(215, 561);
            this.lblSupervisorCost.Name = "lblSupervisorCost";
            this.lblSupervisorCost.Size = new System.Drawing.Size(119, 25);
            this.lblSupervisorCost.TabIndex = 40;
            this.lblSupervisorCost.Text = "تكلفة الإشراف:";
            // 
            // lblGrandTotal
            // 
            this.lblGrandTotal.AutoSize = true;
            this.lblGrandTotal.Location = new System.Drawing.Point(393, 479);
            this.lblGrandTotal.Name = "lblGrandTotal";
            this.lblGrandTotal.Size = new System.Drawing.Size(137, 25);
            this.lblGrandTotal.TabIndex = 42;
            this.lblGrandTotal.Text = "الإجمالي النهائي:";
            // 
            // frmPurchaseInvoice
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1200, 740);
            this.Controls.Add(this.lblHeader);
            this.Controls.Add(this.lblInvoiceNo);
            this.Controls.Add(this.txtInvoiceNo);
            this.Controls.Add(this.lblDate);
            this.Controls.Add(this.dtInvoiceDate);
            this.Controls.Add(this.lblSupplier);
            this.Controls.Add(this.cmbSuppliers);
            this.Controls.Add(this.lblCar);
            this.Controls.Add(this.txtCarNumber);
            this.Controls.Add(this.lblItemCode);
            this.Controls.Add(this.txtItemCode);
            this.Controls.Add(this.lblItemName);
            this.Controls.Add(this.txtItemName);
            this.Controls.Add(this.lblWeight);
            this.Controls.Add(this.numWeight);
            this.Controls.Add(this.lblPrice);
            this.Controls.Add(this.numPrice);
            this.Controls.Add(this.lblDisc);
            this.Controls.Add(this.numDiscountPercent);
            this.Controls.Add(this.lblLineTotal);
            this.Controls.Add(this.txtLineTotal);
            this.Controls.Add(this.btnAddItem);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.lblItemsTotal);
            this.Controls.Add(this.txtItemsTotal);
            this.Controls.Add(this.lblLaborContractor);
            this.Controls.Add(this.cmbLaborContractor);
            this.Controls.Add(this.txtLaborContractor);
            this.Controls.Add(this.lblLaborCostKg);
            this.Controls.Add(this.numLaborCostPerKg);
            this.Controls.Add(this.lblLaborTotal);
            this.Controls.Add(this.txtLaborTotal);
            this.Controls.Add(this.lblSortingContractor);
            this.Controls.Add(this.cmbSortingContractor);
            this.Controls.Add(this.txtSortingContractor);
            this.Controls.Add(this.lblSortingCost);
            this.Controls.Add(this.numSortingCost);
            this.Controls.Add(this.lblSupervisorContractor);
            this.Controls.Add(this.cmbSupervisorContractor);
            this.Controls.Add(this.txtSortingSupervisor);
            this.Controls.Add(this.lblSupervisorCost);
            this.Controls.Add(this.numSupervisorCost);
            this.Controls.Add(this.lblGrandTotal);
            this.Controls.Add(this.txtGrandTotal);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnNew);
            this.Controls.Add(this.btnImportExcel);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(33)))), ((int)(((byte)(37)))), ((int)(((byte)(41)))));
            this.Name = "frmPurchaseInvoice";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.Text = "فاتورة مشتريات";
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numWeight)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numPrice)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numDiscountPercent)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numLaborCostPerKg)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSortingCost)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.numSupervisorCost)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.Button btnAddItem;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnNew;

        private System.Windows.Forms.Button btnImportExcel;

        private System.Windows.Forms.TextBox txtItemCode;
        private System.Windows.Forms.TextBox txtItemName;
        private System.Windows.Forms.TextBox txtLineTotal;

        private System.Windows.Forms.NumericUpDown numWeight;
        private System.Windows.Forms.NumericUpDown numPrice;
        private System.Windows.Forms.NumericUpDown numDiscountPercent;

        private System.Windows.Forms.DateTimePicker dtInvoiceDate;
        private System.Windows.Forms.TextBox txtInvoiceNo;
        private System.Windows.Forms.TextBox txtCarNumber;
        private System.Windows.Forms.ComboBox cmbSuppliers;

        private System.Windows.Forms.TextBox txtItemsTotal;
        private System.Windows.Forms.NumericUpDown numLaborCostPerKg;
        private System.Windows.Forms.TextBox txtLaborTotal;

        private System.Windows.Forms.NumericUpDown numSortingCost;
        private System.Windows.Forms.NumericUpDown numSupervisorCost;
        private System.Windows.Forms.TextBox txtGrandTotal;

        private System.Windows.Forms.TextBox txtLaborContractor;
        private System.Windows.Forms.TextBox txtSortingContractor;
        private System.Windows.Forms.TextBox txtSortingSupervisor;

        private System.Windows.Forms.ComboBox cmbLaborContractor;
        private System.Windows.Forms.ComboBox cmbSortingContractor;
        private System.Windows.Forms.ComboBox cmbSupervisorContractor;

        private System.Windows.Forms.Label lblHeader;
        private System.Windows.Forms.Label lblInvoiceNo;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.Label lblSupplier;
        private System.Windows.Forms.Label lblCar;

        private System.Windows.Forms.Label lblItemCode;
        private System.Windows.Forms.Label lblItemName;
        private System.Windows.Forms.Label lblWeight;
        private System.Windows.Forms.Label lblPrice;
        private System.Windows.Forms.Label lblDisc;
        private System.Windows.Forms.Label lblLineTotal;

        private System.Windows.Forms.Label lblItemsTotal;
        private System.Windows.Forms.Label lblLaborContractor;
        private System.Windows.Forms.Label lblLaborCostKg;
        private System.Windows.Forms.Label lblLaborTotal;

        private System.Windows.Forms.Label lblSortingContractor;
        private System.Windows.Forms.Label lblSortingCost;

        private System.Windows.Forms.Label lblSupervisorContractor;
        private System.Windows.Forms.Label lblSupervisorCost;

        private System.Windows.Forms.Label lblGrandTotal;
    }
}