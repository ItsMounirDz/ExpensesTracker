namespace ExpensesTracker.Forms
{
    partial class SettingsForm
    {
        /// <summary>
        /// Required designer variable.
        /// </summary>
        private System.ComponentModel.IContainer components = null;

        /// <summary>
        /// Clean up any resources being used.
        /// </summary>
        /// <param name="disposing">true if managed resources should be disposed; otherwise, false.</param>
        protected override void Dispose(bool disposing)
        {
            if (disposing && (components != null))
            {
                components.Dispose();
            }
            base.Dispose(disposing);
        }

        #region Windows Form Designer generated code

        /// <summary>
        /// Required method for Designer support - do not modify
        /// the contents of this method with the code editor.
        /// </summary>
        private void InitializeComponent()
        {
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnHeaderClose = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblKicker = new System.Windows.Forms.Label();
            this.lblCurrencyKicker = new System.Windows.Forms.Label();
            this.lblCurrencyTitle = new System.Windows.Forms.Label();
            this.lblCurrencyDescription = new System.Windows.Forms.Label();
            this.cmbCurrency = new ExpensesTracker.Controls.RoundedComboBox();
            this.btnClose = new ExpensesTracker.Controls.SecondaryButton();
            this.btnSave = new ExpensesTracker.Controls.PrimaryButton();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.pnlHeader.Controls.Add(this.btnHeaderClose);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblKicker);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(600, 126);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnHeaderClose
            // 
            this.btnHeaderClose.AccessibleName = "Close";
            this.btnHeaderClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnHeaderClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnHeaderClose.FlatAppearance.BorderSize = 0;
            this.btnHeaderClose.FlatAppearance.MouseDownBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(9)))), ((int)(((byte)(38)))), ((int)(((byte)(32)))));
            this.btnHeaderClose.FlatAppearance.MouseOverBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(74)))), ((int)(((byte)(63)))));
            this.btnHeaderClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnHeaderClose.Font = new System.Drawing.Font("Segoe UI", 13F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.btnHeaderClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(220)))), ((int)(((byte)(231)))), ((int)(((byte)(224)))));
            this.btnHeaderClose.Location = new System.Drawing.Point(550, 12);
            this.btnHeaderClose.Name = "btnHeaderClose";
            this.btnHeaderClose.Size = new System.Drawing.Size(34, 34);
            this.btnHeaderClose.TabIndex = 4;
            this.btnHeaderClose.TabStop = false;
            this.btnHeaderClose.Text = "×";
            this.btnHeaderClose.UseVisualStyleBackColor = false;
            this.btnHeaderClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(209)))), ((int)(((byte)(199)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 89);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(259, 17);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Choose how amounts appear across your ledger.";
            this.lblSubtitle.UseMnemonic = false;
            // 
            // lblTitle
            // 
            this.lblTitle.AutoSize = true;
            this.lblTitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.lblTitle.Font = new System.Drawing.Font("Georgia", 23F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(248)))), ((int)(((byte)(241)))));
            this.lblTitle.Location = new System.Drawing.Point(38, 40);
            this.lblTitle.Name = "lblTitle";
            this.lblTitle.Size = new System.Drawing.Size(143, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Settings";
            this.lblTitle.UseMnemonic = false;
            // 
            // lblKicker
            // 
            this.lblKicker.AutoSize = true;
            this.lblKicker.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.lblKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(233)))), ((int)(((byte)(188)))), ((int)(((byte)(106)))));
            this.lblKicker.Location = new System.Drawing.Point(66, 22);
            this.lblKicker.Name = "lblKicker";
            this.lblKicker.Size = new System.Drawing.Size(78, 13);
            this.lblKicker.TabIndex = 0;
            this.lblKicker.Text = "PREFERENCES";
            this.lblKicker.UseMnemonic = false;
            // 
            // lblCurrencyKicker
            // 
            this.lblCurrencyKicker.AutoSize = true;
            this.lblCurrencyKicker.BackColor = System.Drawing.Color.White;
            this.lblCurrencyKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrencyKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblCurrencyKicker.Location = new System.Drawing.Point(60, 178);
            this.lblCurrencyKicker.Name = "lblCurrencyKicker";
            this.lblCurrencyKicker.Size = new System.Drawing.Size(47, 13);
            this.lblCurrencyKicker.TabIndex = 1;
            this.lblCurrencyKicker.Text = "DISPLAY";
            this.lblCurrencyKicker.UseMnemonic = false;
            // 
            // lblCurrencyTitle
            // 
            this.lblCurrencyTitle.AutoSize = true;
            this.lblCurrencyTitle.BackColor = System.Drawing.Color.White;
            this.lblCurrencyTitle.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrencyTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblCurrencyTitle.Location = new System.Drawing.Point(58, 192);
            this.lblCurrencyTitle.Name = "lblCurrencyTitle";
            this.lblCurrencyTitle.Size = new System.Drawing.Size(97, 21);
            this.lblCurrencyTitle.TabIndex = 2;
            this.lblCurrencyTitle.Text = "Currency";
            this.lblCurrencyTitle.UseMnemonic = false;
            // 
            // lblCurrencyDescription
            // 
            this.lblCurrencyDescription.BackColor = System.Drawing.Color.White;
            this.lblCurrencyDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblCurrencyDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblCurrencyDescription.Location = new System.Drawing.Point(60, 224);
            this.lblCurrencyDescription.Name = "lblCurrencyDescription";
            this.lblCurrencyDescription.Size = new System.Drawing.Size(288, 44);
            this.lblCurrencyDescription.TabIndex = 3;
            this.lblCurrencyDescription.Text = "Choose the symbol shown beside totals and summaries throughout the ledger.";
            this.lblCurrencyDescription.UseMnemonic = false;
            // 
            // cmbCurrency
            // 
            this.cmbCurrency.AccessibleName = "Currency";
            this.cmbCurrency.AccessibleRole = System.Windows.Forms.AccessibleRole.ComboBox;
            this.cmbCurrency.BackColor = System.Drawing.Color.White;
            this.cmbCurrency.Cursor = System.Windows.Forms.Cursors.Hand;
            this.cmbCurrency.Font = new System.Drawing.Font("Segoe UI", 10.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.cmbCurrency.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.cmbCurrency.Location = new System.Drawing.Point(378, 207);
            this.cmbCurrency.Name = "cmbCurrency";
            this.cmbCurrency.PlaceholderText = "Select a currency";
            this.cmbCurrency.Size = new System.Drawing.Size(160, 48);
            this.cmbCurrency.TabIndex = 0;
            
            // 
            // btnClose
            // 
            this.btnClose.AccessibleName = "Close";
            this.btnClose.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnClose.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.btnClose.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnClose.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnClose.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnClose.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnClose.Location = new System.Drawing.Point(240, 357);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(136, 46);
            this.btnClose.TabIndex = 1;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // btnSave
            // 
            this.btnSave.AccessibleName = "Save changes";
            this.btnSave.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnSave.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.btnSave.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSave.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSave.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnSave.ForeColor = System.Drawing.Color.White;
            this.btnSave.IsLoading = false;
            this.btnSave.Location = new System.Drawing.Point(392, 354);
            this.btnSave.Name = "btnSave";
            this.btnSave.Size = new System.Drawing.Size(176, 52);
            this.btnSave.TabIndex = 2;
            this.btnSave.Text = "Save changes";
            this.btnSave.UseVisualStyleBackColor = false;
            this.btnSave.Click += new System.EventHandler(this.btnSave_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblFooter.Location = new System.Drawing.Point(40, 444);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(170, 13);
            this.lblFooter.TabIndex = 11;
            this.lblFooter.Text = "ExpensesTracker  ·  Quiet Ledger";
            this.lblFooter.UseMnemonic = false;
            // 
            // SettingsForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(600, 480);
            this.Controls.Add(this.btnSave);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.cmbCurrency);
            this.Controls.Add(this.lblCurrencyDescription);
            this.Controls.Add(this.lblCurrencyTitle);
            this.Controls.Add(this.lblCurrencyKicker);
            this.Controls.Add(this.pnlHeader);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SettingsForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Settings — ExpensesTracker";
            this.Load += new System.EventHandler(this.SettingsForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKicker;
        private System.Windows.Forms.Label lblCurrencyKicker;
        private System.Windows.Forms.Label lblCurrencyTitle;
        private System.Windows.Forms.Label lblCurrencyDescription;
        private ExpensesTracker.Controls.RoundedComboBox cmbCurrency;
        private ExpensesTracker.Controls.SecondaryButton btnClose;
        private ExpensesTracker.Controls.PrimaryButton btnSave;
        private System.Windows.Forms.Label lblFooter;
    }
}
