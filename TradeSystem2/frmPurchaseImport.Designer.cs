namespace TradeSystem2
{
    partial class frmPurchaseImport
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
            this.btnChooseFile = new System.Windows.Forms.Button();
            this.btnValidate = new System.Windows.Forms.Button();
            this.btnImport = new System.Windows.Forms.Button();
            this.txtFilePath = new System.Windows.Forms.TextBox();
            this.lblFile = new System.Windows.Forms.Label();
            this.dgvHeaders = new System.Windows.Forms.DataGridView();
            this.dgvItems = new System.Windows.Forms.DataGridView();
            this.dgvErrors = new System.Windows.Forms.DataGridView();
            this.lblHeaders = new System.Windows.Forms.Label();
            this.lblItems = new System.Windows.Forms.Label();
            this.lblErrors = new System.Windows.Forms.Label();
            this.progressBar = new System.Windows.Forms.ProgressBar();
            this.lblStatus = new System.Windows.Forms.Label();

            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaders)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).BeginInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrors)).BeginInit();
            this.SuspendLayout();

            // btnChooseFile
            this.btnChooseFile.Location = new System.Drawing.Point(20, 20);
            this.btnChooseFile.Name = "btnChooseFile";
            this.btnChooseFile.Size = new System.Drawing.Size(160, 40);
            this.btnChooseFile.TabIndex = 0;
            this.btnChooseFile.Text = "اختيار ملف Excel";
            this.btnChooseFile.UseVisualStyleBackColor = true;
            this.btnChooseFile.Click += new System.EventHandler(this.btnChooseFile_Click);

            // btnValidate
            this.btnValidate.Location = new System.Drawing.Point(190, 20);
            this.btnValidate.Name = "btnValidate";
            this.btnValidate.Size = new System.Drawing.Size(160, 40);
            this.btnValidate.TabIndex = 1;
            this.btnValidate.Text = "تحقق + Preview";
            this.btnValidate.UseVisualStyleBackColor = true;
            this.btnValidate.Click += new System.EventHandler(this.btnValidate_Click);

            // btnImport
            this.btnImport.Location = new System.Drawing.Point(360, 20);
            this.btnImport.Name = "btnImport";
            this.btnImport.Size = new System.Drawing.Size(160, 40);
            this.btnImport.TabIndex = 2;
            this.btnImport.Text = "استيراد";
            this.btnImport.UseVisualStyleBackColor = true;
            this.btnImport.Click += new System.EventHandler(this.btnImport_Click);

            // txtFilePath
            this.txtFilePath.Location = new System.Drawing.Point(540, 26);
            this.txtFilePath.Name = "txtFilePath";
            this.txtFilePath.ReadOnly = true;
            this.txtFilePath.Size = new System.Drawing.Size(640, 31);
            this.txtFilePath.TabIndex = 3;

            // lblFile
            this.lblFile.AutoSize = true;
            this.lblFile.Location = new System.Drawing.Point(1185, 30);
            this.lblFile.Name = "lblFile";
            this.lblFile.Size = new System.Drawing.Size(71, 25);
            this.lblFile.TabIndex = 4;
            this.lblFile.Text = "الملف:";

            // progressBar
            this.progressBar.Location = new System.Drawing.Point(20, 70);
            this.progressBar.Name = "progressBar";
            this.progressBar.Size = new System.Drawing.Size(1160, 18);
            this.progressBar.TabIndex = 5;

            // lblStatus
            this.lblStatus.AutoSize = true;
            this.lblStatus.Location = new System.Drawing.Point(20, 95);
            this.lblStatus.Name = "lblStatus";
            this.lblStatus.Size = new System.Drawing.Size(119, 25);
            this.lblStatus.TabIndex = 6;
            this.lblStatus.Text = "جاهز للاستيراد";

            // lblHeaders
            this.lblHeaders.AutoSize = true;
            this.lblHeaders.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblHeaders.Location = new System.Drawing.Point(20, 130);
            this.lblHeaders.Name = "lblHeaders";
            this.lblHeaders.Size = new System.Drawing.Size(156, 28);
            this.lblHeaders.TabIndex = 7;
            this.lblHeaders.Text = "الفواتير (Header)";

            // dgvHeaders
            this.dgvHeaders.Location = new System.Drawing.Point(20, 160);
            this.dgvHeaders.Name = "dgvHeaders";
            this.dgvHeaders.RowHeadersWidth = 62;
            this.dgvHeaders.Size = new System.Drawing.Size(1160, 170);
            this.dgvHeaders.TabIndex = 8;

            // lblItems
            this.lblItems.AutoSize = true;
            this.lblItems.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblItems.Location = new System.Drawing.Point(20, 340);
            this.lblItems.Name = "lblItems";
            this.lblItems.Size = new System.Drawing.Size(155, 28);
            this.lblItems.TabIndex = 9;
            this.lblItems.Text = "الأصناف (Items)";

            // dgvItems
            this.dgvItems.Location = new System.Drawing.Point(20, 370);
            this.dgvItems.Name = "dgvItems";
            this.dgvItems.RowHeadersWidth = 62;
            this.dgvItems.Size = new System.Drawing.Size(1160, 220);
            this.dgvItems.TabIndex = 10;

            // lblErrors
            this.lblErrors.AutoSize = true;
            this.lblErrors.Font = new System.Drawing.Font("Segoe UI", 10F, System.Drawing.FontStyle.Bold);
            this.lblErrors.Location = new System.Drawing.Point(20, 600);
            this.lblErrors.Name = "lblErrors";
            this.lblErrors.Size = new System.Drawing.Size(130, 28);
            this.lblErrors.TabIndex = 11;
            this.lblErrors.Text = "الأخطاء (Errors)";

            // dgvErrors
            this.dgvErrors.Location = new System.Drawing.Point(20, 630);
            this.dgvErrors.Name = "dgvErrors";
            this.dgvErrors.RowHeadersWidth = 62;
            this.dgvErrors.Size = new System.Drawing.Size(1160, 170);
            this.dgvErrors.TabIndex = 12;

            // frmPurchaseImport
            this.AutoScaleDimensions = new System.Drawing.SizeF(10F, 25F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Font;
            this.ClientSize = new System.Drawing.Size(1280, 820);
            this.Controls.Add(this.dgvErrors);
            this.Controls.Add(this.lblErrors);
            this.Controls.Add(this.dgvItems);
            this.Controls.Add(this.lblItems);
            this.Controls.Add(this.dgvHeaders);
            this.Controls.Add(this.lblHeaders);
            this.Controls.Add(this.lblStatus);
            this.Controls.Add(this.progressBar);
            this.Controls.Add(this.lblFile);
            this.Controls.Add(this.txtFilePath);
            this.Controls.Add(this.btnImport);
            this.Controls.Add(this.btnValidate);
            this.Controls.Add(this.btnChooseFile);
            this.Font = new System.Drawing.Font("Segoe UI", 9F);
            this.Name = "frmPurchaseImport";
            this.RightToLeft = System.Windows.Forms.RightToLeft.Yes;
            this.RightToLeftLayout = true;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "استيراد فواتير المشتريات من Excel";

            ((System.ComponentModel.ISupportInitialize)(this.dgvHeaders)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvItems)).EndInit();
            ((System.ComponentModel.ISupportInitialize)(this.dgvErrors)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();
        }

        #endregion

        private System.Windows.Forms.Button btnChooseFile;
        private System.Windows.Forms.Button btnValidate;
        private System.Windows.Forms.Button btnImport;
        private System.Windows.Forms.TextBox txtFilePath;
        private System.Windows.Forms.Label lblFile;

        private System.Windows.Forms.DataGridView dgvHeaders;
        private System.Windows.Forms.DataGridView dgvItems;
        private System.Windows.Forms.DataGridView dgvErrors;

        private System.Windows.Forms.Label lblHeaders;
        private System.Windows.Forms.Label lblItems;
        private System.Windows.Forms.Label lblErrors;

        private System.Windows.Forms.ProgressBar progressBar;
        private System.Windows.Forms.Label lblStatus;
    }
}