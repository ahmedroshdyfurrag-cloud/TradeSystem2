namespace TradeSystem2
{
    partial class frmPaymentsAndIncome
    {
        private System.ComponentModel.IContainer components = null;

        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        private void InitializeComponent()
        {
            this.grpEntry = new System.Windows.Forms.GroupBox();
            this.chkAffectsCash = new System.Windows.Forms.CheckBox();
            this.pnlInvoice = new System.Windows.Forms.Panel();
            this.lblInvoiceHint = new System.Windows.Forms.Label();
            this.cmbInvoice = new System.Windows.Forms.ComboBox();
            this.lblInvoice = new System.Windows.Forms.Label();
            this.chkLinkToInvoice = new System.Windows.Forms.CheckBox();
            this.txtNotes = new System.Windows.Forms.TextBox();
            this.lblNotes = new System.Windows.Forms.Label();
            this.txtReference = new System.Windows.Forms.TextBox();
            this.lblReference = new System.Windows.Forms.Label();
            this.cmbPaymentMethod = new System.Windows.Forms.ComboBox();
            this.lblPaymentMethod = new System.Windows.Forms.Label();
            this.txtAmount = new System.Windows.Forms.TextBox();
            this.lblAmount = new System.Windows.Forms.Label();
            this.cmbParty = new System.Windows.Forms.ComboBox();
            this.lblParty = new System.Windows.Forms.Label();
            this.cmbTransactionType = new System.Windows.Forms.ComboBox();
            this.lblTransactionType = new System.Windows.Forms.Label();
            this.dtpDate = new System.Windows.Forms.DateTimePicker();
            this.lblDate = new System.Windows.Forms.Label();
            this.btnSave = new System.Windows.Forms.Button();
            this.btnClear = new System.Windows.Forms.Button();
            this.grpList = new System.Windows.Forms.GroupBox();
            this.btnDeleteSelected = new System.Windows.Forms.Button();
            this.btnRefresh = new System.Windows.Forms.Button();
            this.txtSearch = new System.Windows.Forms.TextBox();
            this.lblSearch = new System.Windows.Forms.Label();
            this.dgvTransactions = new System.Windows.Forms.DataGridView();
            this.grpEntry.SuspendLayout();
            this.pnlInvoice.SuspendLayout();
            this.grpList.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).BeginInit();
            this.SuspendLayout();
            // 
            // grpEntry
            // 
            this.grpEntry.Anchor = ((System.Windows.Forms.AnchorStyles)(((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpEntry.Controls.Add(this.chkAffectsCash);
            this.grpEntry.Controls.Add(this.pnlInvoice);
            this.grpEntry.Controls.Add(this.chkLinkToInvoice);
            this.grpEntry.Controls.Add(this.txtNotes);
            this.grpEntry.Controls.Add(this.lblNotes);
            this.grpEntry.Controls.Add(this.txtReference);
            this.grpEntry.Controls.Add(this.lblReference);
            this.grpEntry.Controls.Add(this.cmbPaymentMethod);
            this.grpEntry.Controls.Add(this.lblPaymentMethod);
            this.grpEntry.Controls.Add(this.txtAmount);
            this.grpEntry.Controls.Add(this.lblAmount);
            this.grpEntry.Controls.Add(this.cmbParty);
            this.grpEntry.Controls.Add(this.lblParty);
            this.grpEntry.Controls.Add(this.cmbTransactionType);
            this.grpEntry.Controls.Add(this.lblTransactionType);
            this.grpEntry.Controls.Add(this.dtpDate);
            this.grpEntry.Controls.Add(this.lblDate);
            this.grpEntry.Controls.Add(this.btnSave);
            this.grpEntry.Controls.Add(this.btnClear);
            this.grpEntry.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpEntry.Location = new System.Drawing.Point(12, 12);
            this.grpEntry.Name = "grpEntry";
            this.grpEntry.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpEntry.Size = new System.Drawing.Size(1180, 230);
            this.grpEntry.TabIndex = 0;
            this.grpEntry.TabStop = false;
            this.grpEntry.Text = "إدخال حركة مالية";
            // 
            // chkAffectsCash
            // 
            this.chkAffectsCash.AutoSize = true;
            this.chkAffectsCash.Checked = true;
            this.chkAffectsCash.CheckState = System.Windows.Forms.CheckState.Checked;
            this.chkAffectsCash.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkAffectsCash.Location = new System.Drawing.Point(23, 24);
            this.chkAffectsCash.Name = "chkAffectsCash";
            this.chkAffectsCash.Size = new System.Drawing.Size(152, 29);
            this.chkAffectsCash.TabIndex = 50;
            this.chkAffectsCash.Text = "يؤثر على الخزنة";
            this.chkAffectsCash.UseVisualStyleBackColor = true;
            this.chkAffectsCash.Visible = false;
            // 
            // pnlInvoice
            // 
            this.pnlInvoice.Controls.Add(this.lblInvoiceHint);
            this.pnlInvoice.Controls.Add(this.cmbInvoice);
            this.pnlInvoice.Controls.Add(this.lblInvoice);
            this.pnlInvoice.Location = new System.Drawing.Point(23, 72);
            this.pnlInvoice.Name = "pnlInvoice";
            this.pnlInvoice.Size = new System.Drawing.Size(360, 68);
            this.pnlInvoice.TabIndex = 100;
            // 
            // lblInvoiceHint
            // 
            this.lblInvoiceHint.AutoSize = true;
            this.lblInvoiceHint.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.lblInvoiceHint.ForeColor = System.Drawing.Color.DimGray;
            this.lblInvoiceHint.Location = new System.Drawing.Point(6, 44);
            this.lblInvoiceHint.Name = "lblInvoiceHint";
            this.lblInvoiceHint.Size = new System.Drawing.Size(0, 25);
            this.lblInvoiceHint.TabIndex = 2;
            // 
            // cmbInvoice
            // 
            this.cmbInvoice.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbInvoice.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbInvoice.FormattingEnabled = true;
            this.cmbInvoice.Location = new System.Drawing.Point(6, 12);
            this.cmbInvoice.Name = "cmbInvoice";
            this.cmbInvoice.Size = new System.Drawing.Size(250, 36);
            this.cmbInvoice.TabIndex = 1;
            // 
            // lblInvoice
            // 
            this.lblInvoice.AutoSize = true;
            this.lblInvoice.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblInvoice.Location = new System.Drawing.Point(270, 15);
            this.lblInvoice.Name = "lblInvoice";
            this.lblInvoice.Size = new System.Drawing.Size(97, 28);
            this.lblInvoice.TabIndex = 0;
            this.lblInvoice.Text = "فاتورة بيع:";
            // 
            // chkLinkToInvoice
            // 
            this.chkLinkToInvoice.AutoSize = true;
            this.chkLinkToInvoice.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.chkLinkToInvoice.Location = new System.Drawing.Point(23, 46);
            this.chkLinkToInvoice.Name = "chkLinkToInvoice";
            this.chkLinkToInvoice.Size = new System.Drawing.Size(201, 29);
            this.chkLinkToInvoice.TabIndex = 8;
            this.chkLinkToInvoice.Text = "ربط الحركة بفاتورة بيع";
            this.chkLinkToInvoice.UseVisualStyleBackColor = true;
            // 
            // txtNotes
            // 
            this.txtNotes.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtNotes.Location = new System.Drawing.Point(23, 152);
            this.txtNotes.Multiline = true;
            this.txtNotes.Name = "txtNotes";
            this.txtNotes.Size = new System.Drawing.Size(360, 62);
            this.txtNotes.TabIndex = 9;
            // 
            // lblNotes
            // 
            this.lblNotes.AutoSize = true;
            this.lblNotes.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblNotes.Location = new System.Drawing.Point(392, 155);
            this.lblNotes.Name = "lblNotes";
            this.lblNotes.Size = new System.Drawing.Size(93, 28);
            this.lblNotes.TabIndex = 16;
            this.lblNotes.Text = "ملاحظات:";
            // 
            // txtReference
            // 
            this.txtReference.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtReference.Location = new System.Drawing.Point(410, 189);
            this.txtReference.Name = "txtReference";
            this.txtReference.Size = new System.Drawing.Size(220, 34);
            this.txtReference.TabIndex = 7;
            // 
            // lblReference
            // 
            this.lblReference.AutoSize = true;
            this.lblReference.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblReference.Location = new System.Drawing.Point(640, 192);
            this.lblReference.Name = "lblReference";
            this.lblReference.Size = new System.Drawing.Size(61, 28);
            this.lblReference.TabIndex = 14;
            this.lblReference.Text = "مرجع:";
            // 
            // cmbPaymentMethod
            // 
            this.cmbPaymentMethod.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbPaymentMethod.FormattingEnabled = true;
            this.cmbPaymentMethod.Location = new System.Drawing.Point(410, 152);
            this.cmbPaymentMethod.Name = "cmbPaymentMethod";
            this.cmbPaymentMethod.Size = new System.Drawing.Size(220, 36);
            this.cmbPaymentMethod.TabIndex = 6;
            // 
            // lblPaymentMethod
            // 
            this.lblPaymentMethod.AutoSize = true;
            this.lblPaymentMethod.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblPaymentMethod.Location = new System.Drawing.Point(640, 155);
            this.lblPaymentMethod.Name = "lblPaymentMethod";
            this.lblPaymentMethod.Size = new System.Drawing.Size(131, 28);
            this.lblPaymentMethod.TabIndex = 12;
            this.lblPaymentMethod.Text = "طريقة السداد:";
            // 
            // txtAmount
            // 
            this.txtAmount.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtAmount.Location = new System.Drawing.Point(410, 115);
            this.txtAmount.Name = "txtAmount";
            this.txtAmount.Size = new System.Drawing.Size(220, 34);
            this.txtAmount.TabIndex = 5;
            // 
            // lblAmount
            // 
            this.lblAmount.AutoSize = true;
            this.lblAmount.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblAmount.Location = new System.Drawing.Point(640, 118);
            this.lblAmount.Name = "lblAmount";
            this.lblAmount.Size = new System.Drawing.Size(67, 28);
            this.lblAmount.TabIndex = 10;
            this.lblAmount.Text = "المبلغ:";
            // 
            // cmbParty
            // 
            this.cmbParty.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbParty.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbParty.FormattingEnabled = true;
            this.cmbParty.Location = new System.Drawing.Point(410, 78);
            this.cmbParty.Name = "cmbParty";
            this.cmbParty.Size = new System.Drawing.Size(220, 36);
            this.cmbParty.TabIndex = 4;
            // 
            // lblParty
            // 
            this.lblParty.AutoSize = true;
            this.lblParty.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblParty.Location = new System.Drawing.Point(640, 81);
            this.lblParty.Name = "lblParty";
            this.lblParty.Size = new System.Drawing.Size(67, 28);
            this.lblParty.TabIndex = 8;
            this.lblParty.Text = "الطرف";
            // 
            // cmbTransactionType
            // 
            this.cmbTransactionType.DropDownStyle = System.Windows.Forms.ComboBoxStyle.DropDownList;
            this.cmbTransactionType.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.cmbTransactionType.FormattingEnabled = true;
            this.cmbTransactionType.Location = new System.Drawing.Point(410, 41);
            this.cmbTransactionType.Name = "cmbTransactionType";
            this.cmbTransactionType.Size = new System.Drawing.Size(220, 36);
            this.cmbTransactionType.TabIndex = 3;
            // 
            // lblTransactionType
            // 
            this.lblTransactionType.AutoSize = true;
            this.lblTransactionType.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblTransactionType.Location = new System.Drawing.Point(640, 44);
            this.lblTransactionType.Name = "lblTransactionType";
            this.lblTransactionType.Size = new System.Drawing.Size(102, 28);
            this.lblTransactionType.TabIndex = 6;
            this.lblTransactionType.Text = "نوع الحركة:";
            // 
            // dtpDate
            // 
            this.dtpDate.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.dtpDate.Format = System.Windows.Forms.DateTimePickerFormat.Short;
            this.dtpDate.Location = new System.Drawing.Point(760, 41);
            this.dtpDate.Name = "dtpDate";
            this.dtpDate.Size = new System.Drawing.Size(220, 34);
            this.dtpDate.TabIndex = 2;
            // 
            // lblDate
            // 
            this.lblDate.AutoSize = true;
            this.lblDate.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblDate.Location = new System.Drawing.Point(990, 44);
            this.lblDate.Name = "lblDate";
            this.lblDate.Size = new System.Drawing.Size(70, 28);
            this.lblDate.TabIndex = 4;
            this.lblDate.Text = "التاريخ:";
            // 
            // btnSave
            // 
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(45)))), ((int)(((byte)(80)))), ((int)(((byte)(22)))));
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.Location = new System.Drawing.Point(760, 115);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(220, 40);
            this.btnSave.TabIndex = 0;
            this.btnSave.Text = "حفظ";
            this.btnSave.UseVisualStyleBackColor = false;
            // 
            // btnClear
            // 
            this.btnClear.BackColor = System.Drawing.Color.Gray;
            this.btnClear.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClear.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.btnClear.ForeColor = System.Drawing.Color.White;
            this.btnClear.Location = new System.Drawing.Point(760, 164);
            this.btnClear.Name = "btnClear";
            this.btnClear.Size = new System.Drawing.Size(220, 40);
            this.btnClear.TabIndex = 1;
            this.btnClear.Text = "مسح الحقول";
            this.btnClear.UseVisualStyleBackColor = false;
            // 
            // grpList
            // 
            this.grpList.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.grpList.Controls.Add(this.btnDeleteSelected);
            this.grpList.Controls.Add(this.btnRefresh);
            this.grpList.Controls.Add(this.txtSearch);
            this.grpList.Controls.Add(this.lblSearch);
            this.grpList.Controls.Add(this.dgvTransactions);
            this.grpList.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.grpList.Location = new System.Drawing.Point(12, 248);
            this.grpList.Name = "grpList";
            this.grpList.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.grpList.Size = new System.Drawing.Size(1180, 430);
            this.grpList.TabIndex = 1;
            this.grpList.TabStop = false;
            this.grpList.Text = "الحركات الأخيرة";
            // 
            // btnDeleteSelected
            // 
            this.btnDeleteSelected.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(53)))), ((int)(((byte)(69)))));
            this.btnDeleteSelected.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnDeleteSelected.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnDeleteSelected.ForeColor = System.Drawing.Color.White;
            this.btnDeleteSelected.Location = new System.Drawing.Point(23, 28);
            this.btnDeleteSelected.Name = "btnDeleteSelected";
            this.btnDeleteSelected.Size = new System.Drawing.Size(140, 32);
            this.btnDeleteSelected.TabIndex = 4;
            this.btnDeleteSelected.Text = "حذف المحدد";
            this.btnDeleteSelected.UseVisualStyleBackColor = false;
            // 
            // btnRefresh
            // 
            this.btnRefresh.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(13)))), ((int)(((byte)(110)))), ((int)(((byte)(253)))));
            this.btnRefresh.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnRefresh.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Bold);
            this.btnRefresh.ForeColor = System.Drawing.Color.White;
            this.btnRefresh.Location = new System.Drawing.Point(169, 28);
            this.btnRefresh.Name = "btnRefresh";
            this.btnRefresh.Size = new System.Drawing.Size(120, 32);
            this.btnRefresh.TabIndex = 3;
            this.btnRefresh.Text = "تحديث";
            this.btnRefresh.UseVisualStyleBackColor = false;
            // 
            // txtSearch
            // 
            this.txtSearch.Font = new System.Drawing.Font("Segoe UI", 10F);
            this.txtSearch.Location = new System.Drawing.Point(650, 32);
            this.txtSearch.Name = "txtSearch";
            this.txtSearch.Size = new System.Drawing.Size(300, 34);
            this.txtSearch.TabIndex = 1;
            // 
            // lblSearch
            // 
            this.lblSearch.AutoSize = true;
            this.lblSearch.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblSearch.Location = new System.Drawing.Point(960, 35);
            this.lblSearch.Name = "lblSearch";
            this.lblSearch.Size = new System.Drawing.Size(54, 28);
            this.lblSearch.TabIndex = 0;
            this.lblSearch.Text = "بحث:";
            // 
            // dgvTransactions
            // 
            this.dgvTransactions.Anchor = ((System.Windows.Forms.AnchorStyles)((((System.Windows.Forms.AnchorStyles.Top | System.Windows.Forms.AnchorStyles.Bottom)
            | System.Windows.Forms.AnchorStyles.Left)
            | System.Windows.Forms.AnchorStyles.Right)));
            this.dgvTransactions.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.AutoSize;
            this.dgvTransactions.Location = new System.Drawing.Point(23, 72);
            this.dgvTransactions.Name = "dgvTransactions";
            this.dgvTransactions.RowHeadersWidth = 62;
            this.dgvTransactions.Size = new System.Drawing.Size(1134, 336);
            this.dgvTransactions.TabIndex = 2;
            // 
            // frmPaymentsAndIncome
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1204, 690);
            this.Controls.Add(this.grpList);
            this.Controls.Add(this.grpEntry);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmPaymentsAndIncome";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "المدفوعات والإيرادات";
            this.grpEntry.ResumeLayout(false);
            this.grpEntry.PerformLayout();
            this.pnlInvoice.ResumeLayout(false);
            this.pnlInvoice.PerformLayout();
            this.grpList.ResumeLayout(false);
            this.grpList.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvTransactions)).EndInit();
            this.ResumeLayout(false);
        }

        #endregion

        private System.Windows.Forms.GroupBox grpEntry;
        private System.Windows.Forms.DateTimePicker dtpDate;
        private System.Windows.Forms.Label lblDate;
        private System.Windows.Forms.ComboBox cmbTransactionType;
        private System.Windows.Forms.Label lblTransactionType;
        private System.Windows.Forms.ComboBox cmbParty;
        private System.Windows.Forms.Label lblParty;
        private System.Windows.Forms.TextBox txtAmount;
        private System.Windows.Forms.Label lblAmount;
        private System.Windows.Forms.ComboBox cmbPaymentMethod;
        private System.Windows.Forms.Label lblPaymentMethod;
        private System.Windows.Forms.TextBox txtReference;
        private System.Windows.Forms.Label lblReference;
        private System.Windows.Forms.TextBox txtNotes;
        private System.Windows.Forms.Label lblNotes;
        private System.Windows.Forms.Button btnSave;
        private System.Windows.Forms.Button btnClear;

        private System.Windows.Forms.CheckBox chkLinkToInvoice;
        private System.Windows.Forms.Panel pnlInvoice;
        private System.Windows.Forms.ComboBox cmbInvoice;
        private System.Windows.Forms.Label lblInvoice;
        private System.Windows.Forms.Label lblInvoiceHint;

        private System.Windows.Forms.CheckBox chkAffectsCash;

        private System.Windows.Forms.GroupBox grpList;
        private System.Windows.Forms.DataGridView dgvTransactions;
        private System.Windows.Forms.TextBox txtSearch;
        private System.Windows.Forms.Label lblSearch;
        private System.Windows.Forms.Button btnRefresh;
        private System.Windows.Forms.Button btnDeleteSelected;
    }
}