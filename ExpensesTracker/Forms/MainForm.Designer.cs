namespace ExpensesTracker.Forms
{
    partial class MainForm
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
            this.btnSettings = new ExpensesTracker.Controls.SecondaryButton();
            this.btnHeaderClose = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblKicker = new System.Windows.Forms.Label();
            this.lblAddKicker = new System.Windows.Forms.Label();
            this.lblAddTitle = new System.Windows.Forms.Label();
            this.lblAddDescription = new System.Windows.Forms.Label();
            this.lblAddMeta = new System.Windows.Forms.Label();
            this.btnAddExpense = new ExpensesTracker.Controls.PrimaryButton();
            this.lblViewKicker = new System.Windows.Forms.Label();
            this.lblViewTitle = new System.Windows.Forms.Label();
            this.lblViewDescription = new System.Windows.Forms.Label();
            this.lblViewMeta = new System.Windows.Forms.Label();
            this.btnViewExpenses = new ExpensesTracker.Controls.SecondaryButton();
            this.lblSummaryKicker = new System.Windows.Forms.Label();
            this.lblSummaryTitle = new System.Windows.Forms.Label();
            this.lblSummaryDescription = new System.Windows.Forms.Label();
            this.lblSummaryMeta = new System.Windows.Forms.Label();
            this.btnMonthlySummary = new ExpensesTracker.Controls.SecondaryButton();
            this.lblSessionTitle = new System.Windows.Forms.Label();
            this.lblSessionDescription = new System.Windows.Forms.Label();
            this.btnLogout = new ExpensesTracker.Controls.SecondaryButton();
            this.lblFooter = new System.Windows.Forms.Label();
            this.pnlHeader.SuspendLayout();
            this.SuspendLayout();
            // 
            // pnlHeader
            // 
            this.pnlHeader.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.pnlHeader.Controls.Add(this.btnSettings);
            this.pnlHeader.Controls.Add(this.btnHeaderClose);
            this.pnlHeader.Controls.Add(this.lblSubtitle);
            this.pnlHeader.Controls.Add(this.lblTitle);
            this.pnlHeader.Controls.Add(this.lblKicker);
            this.pnlHeader.Location = new System.Drawing.Point(0, 0);
            this.pnlHeader.Name = "pnlHeader";
            this.pnlHeader.Size = new System.Drawing.Size(980, 126);
            this.pnlHeader.TabIndex = 0;
            // 
            // btnSettings
            // 
            this.btnSettings.AccessibleName = "Settings";
            this.btnSettings.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnSettings.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnSettings.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnSettings.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnSettings.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnSettings.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnSettings.Location = new System.Drawing.Point(804, 11);
            this.btnSettings.Name = "btnSettings";
            this.btnSettings.Size = new System.Drawing.Size(112, 36);
            this.btnSettings.TabIndex = 4;
            this.btnSettings.Text = "Settings";
            this.btnSettings.UseVisualStyleBackColor = false;
            this.btnSettings.Click += new System.EventHandler(this.btnSettings_Click);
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
            this.btnHeaderClose.Location = new System.Drawing.Point(930, 12);
            this.btnHeaderClose.Name = "btnHeaderClose";
            this.btnHeaderClose.Size = new System.Drawing.Size(34, 34);
            this.btnHeaderClose.TabIndex = 4;
            this.btnHeaderClose.TabStop = false;
            this.btnHeaderClose.Text = "×";
            this.btnHeaderClose.UseVisualStyleBackColor = false;
            this.btnHeaderClose.Click += new System.EventHandler(this.btnHeaderClose_Click);
            // 
            // lblSubtitle
            // 
            this.lblSubtitle.AutoSize = true;
            this.lblSubtitle.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.lblSubtitle.Font = new System.Drawing.Font("Segoe UI", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSubtitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(188)))), ((int)(((byte)(209)))), ((int)(((byte)(199)))));
            this.lblSubtitle.Location = new System.Drawing.Point(40, 89);
            this.lblSubtitle.Name = "lblSubtitle";
            this.lblSubtitle.Size = new System.Drawing.Size(313, 17);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "Add, review, and summarize your monthly spending.";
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
            this.lblTitle.Size = new System.Drawing.Size(215, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Your ledger.";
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
            this.lblKicker.Size = new System.Drawing.Size(81, 13);
            this.lblKicker.TabIndex = 0;
            this.lblKicker.Text = "QUIET LEDGER";
            this.lblKicker.UseMnemonic = false;
            // 
            // lblAddKicker
            // 
            this.lblAddKicker.AutoSize = true;
            this.lblAddKicker.BackColor = System.Drawing.Color.White;
            this.lblAddKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblAddKicker.Location = new System.Drawing.Point(116, 180);
            this.lblAddKicker.Name = "lblAddKicker";
            this.lblAddKicker.Size = new System.Drawing.Size(76, 13);
            this.lblAddKicker.TabIndex = 1;
            this.lblAddKicker.Text = "QUICK ENTRY";
            this.lblAddKicker.UseMnemonic = false;
            // 
            // lblAddTitle
            // 
            this.lblAddTitle.AutoSize = true;
            this.lblAddTitle.BackColor = System.Drawing.Color.White;
            this.lblAddTitle.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblAddTitle.Location = new System.Drawing.Point(115, 194);
            this.lblAddTitle.Name = "lblAddTitle";
            this.lblAddTitle.Size = new System.Drawing.Size(157, 21);
            this.lblAddTitle.TabIndex = 2;
            this.lblAddTitle.Text = "Add an expense";
            this.lblAddTitle.UseMnemonic = false;
            // 
            // lblAddDescription
            // 
            this.lblAddDescription.BackColor = System.Drawing.Color.White;
            this.lblAddDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblAddDescription.Location = new System.Drawing.Point(60, 242);
            this.lblAddDescription.Name = "lblAddDescription";
            this.lblAddDescription.Size = new System.Drawing.Size(236, 68);
            this.lblAddDescription.TabIndex = 3;
            this.lblAddDescription.Text = "Log a purchase with an amount, category, date, and an optional note.";
            this.lblAddDescription.UseMnemonic = false;
            // 
            // lblAddMeta
            // 
            this.lblAddMeta.AutoSize = true;
            this.lblAddMeta.BackColor = System.Drawing.Color.White;
            this.lblAddMeta.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblAddMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblAddMeta.Location = new System.Drawing.Point(60, 333);
            this.lblAddMeta.Name = "lblAddMeta";
            this.lblAddMeta.Size = new System.Drawing.Size(194, 15);
            this.lblAddMeta.TabIndex = 4;
            this.lblAddMeta.Text = "Amount  ·  Category  ·  Date  ·  Note";
            this.lblAddMeta.UseMnemonic = false;
            // 
            // btnAddExpense
            // 
            this.btnAddExpense.AccessibleName = "Add expense";
            this.btnAddExpense.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnAddExpense.BackColor = System.Drawing.Color.White;
            this.btnAddExpense.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnAddExpense.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnAddExpense.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnAddExpense.ForeColor = System.Drawing.Color.White;
            this.btnAddExpense.IsLoading = false;
            this.btnAddExpense.Location = new System.Drawing.Point(60, 370);
            this.btnAddExpense.Name = "btnAddExpense";
            this.btnAddExpense.Size = new System.Drawing.Size(236, 52);
            this.btnAddExpense.TabIndex = 0;
            this.btnAddExpense.Text = "Add expense";
            this.btnAddExpense.UseVisualStyleBackColor = false;
            this.btnAddExpense.Click += new System.EventHandler(this.btnAddExpense_Click);
            // 
            // lblViewKicker
            // 
            this.lblViewKicker.AutoSize = true;
            this.lblViewKicker.BackColor = System.Drawing.Color.White;
            this.lblViewKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblViewKicker.Location = new System.Drawing.Point(428, 180);
            this.lblViewKicker.Name = "lblViewKicker";
            this.lblViewKicker.Size = new System.Drawing.Size(90, 13);
            this.lblViewKicker.TabIndex = 5;
            this.lblViewKicker.Text = "LEDGER REVIEW";
            this.lblViewKicker.UseMnemonic = false;
            // 
            // lblViewTitle
            // 
            this.lblViewTitle.AutoSize = true;
            this.lblViewTitle.BackColor = System.Drawing.Color.White;
            this.lblViewTitle.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblViewTitle.Location = new System.Drawing.Point(427, 194);
            this.lblViewTitle.Name = "lblViewTitle";
            this.lblViewTitle.Size = new System.Drawing.Size(145, 21);
            this.lblViewTitle.TabIndex = 6;
            this.lblViewTitle.Text = "View expenses";
            this.lblViewTitle.UseMnemonic = false;
            // 
            // lblViewDescription
            // 
            this.lblViewDescription.BackColor = System.Drawing.Color.White;
            this.lblViewDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblViewDescription.Location = new System.Drawing.Point(372, 242);
            this.lblViewDescription.Name = "lblViewDescription";
            this.lblViewDescription.Size = new System.Drawing.Size(236, 68);
            this.lblViewDescription.TabIndex = 7;
            this.lblViewDescription.Text = "Review monthly expenses, filter by category, and remove entries.";
            this.lblViewDescription.UseMnemonic = false;
            // 
            // lblViewMeta
            // 
            this.lblViewMeta.AutoSize = true;
            this.lblViewMeta.BackColor = System.Drawing.Color.White;
            this.lblViewMeta.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblViewMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblViewMeta.Location = new System.Drawing.Point(372, 333);
            this.lblViewMeta.Name = "lblViewMeta";
            this.lblViewMeta.Size = new System.Drawing.Size(208, 15);
            this.lblViewMeta.TabIndex = 8;
            this.lblViewMeta.Text = "Month view  ·  Category filter  ·  Delete";
            this.lblViewMeta.UseMnemonic = false;
            // 
            // btnViewExpenses
            // 
            this.btnViewExpenses.AccessibleName = "View expenses";
            this.btnViewExpenses.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnViewExpenses.BackColor = System.Drawing.Color.White;
            this.btnViewExpenses.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnViewExpenses.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnViewExpenses.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnViewExpenses.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnViewExpenses.Location = new System.Drawing.Point(372, 370);
            this.btnViewExpenses.Name = "btnViewExpenses";
            this.btnViewExpenses.Size = new System.Drawing.Size(236, 52);
            this.btnViewExpenses.TabIndex = 1;
            this.btnViewExpenses.Text = "View expenses";
            this.btnViewExpenses.UseVisualStyleBackColor = false;
            this.btnViewExpenses.Click += new System.EventHandler(this.btnViewExpenses_Click);
            // 
            // lblSummaryKicker
            // 
            this.lblSummaryKicker.AutoSize = true;
            this.lblSummaryKicker.BackColor = System.Drawing.Color.White;
            this.lblSummaryKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblSummaryKicker.Location = new System.Drawing.Point(740, 180);
            this.lblSummaryKicker.Name = "lblSummaryKicker";
            this.lblSummaryKicker.Size = new System.Drawing.Size(111, 13);
            this.lblSummaryKicker.TabIndex = 12;
            this.lblSummaryKicker.Text = "SPENDING INSIGHTS";
            this.lblSummaryKicker.UseMnemonic = false;
            // 
            // lblSummaryTitle
            // 
            this.lblSummaryTitle.AutoSize = true;
            this.lblSummaryTitle.BackColor = System.Drawing.Color.White;
            this.lblSummaryTitle.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblSummaryTitle.Location = new System.Drawing.Point(739, 194);
            this.lblSummaryTitle.Name = "lblSummaryTitle";
            this.lblSummaryTitle.Size = new System.Drawing.Size(184, 21);
            this.lblSummaryTitle.TabIndex = 13;
            this.lblSummaryTitle.Text = "Monthly Summary";
            this.lblSummaryTitle.UseMnemonic = false;
            // 
            // lblSummaryDescription
            // 
            this.lblSummaryDescription.BackColor = System.Drawing.Color.White;
            this.lblSummaryDescription.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblSummaryDescription.Location = new System.Drawing.Point(684, 242);
            this.lblSummaryDescription.Name = "lblSummaryDescription";
            this.lblSummaryDescription.Size = new System.Drawing.Size(236, 68);
            this.lblSummaryDescription.TabIndex = 14;
            this.lblSummaryDescription.Text = "See your monthly total, category breakdown, and change from last month.";
            this.lblSummaryDescription.UseMnemonic = false;
            // 
            // lblSummaryMeta
            // 
            this.lblSummaryMeta.AutoSize = true;
            this.lblSummaryMeta.BackColor = System.Drawing.Color.White;
            this.lblSummaryMeta.Font = new System.Drawing.Font("Segoe UI", 8.75F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSummaryMeta.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblSummaryMeta.Location = new System.Drawing.Point(684, 333);
            this.lblSummaryMeta.Name = "lblSummaryMeta";
            this.lblSummaryMeta.Size = new System.Drawing.Size(152, 15);
            this.lblSummaryMeta.TabIndex = 15;
            this.lblSummaryMeta.Text = "Total  ·  Breakdown  ·  Trend";
            this.lblSummaryMeta.UseMnemonic = false;
            // 
            // btnMonthlySummary
            // 
            this.btnMonthlySummary.AccessibleName = "Monthly Summary";
            this.btnMonthlySummary.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnMonthlySummary.BackColor = System.Drawing.Color.White;
            this.btnMonthlySummary.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnMonthlySummary.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnMonthlySummary.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnMonthlySummary.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnMonthlySummary.Location = new System.Drawing.Point(684, 370);
            this.btnMonthlySummary.Name = "btnMonthlySummary";
            this.btnMonthlySummary.Size = new System.Drawing.Size(236, 52);
            this.btnMonthlySummary.TabIndex = 2;
            this.btnMonthlySummary.Text = "Monthly Summary";
            this.btnMonthlySummary.UseVisualStyleBackColor = false;
            this.btnMonthlySummary.Click += new System.EventHandler(this.btnMonthlySummary_Click);
            // 
            // lblSessionTitle
            // 
            this.lblSessionTitle.AutoSize = true;
            this.lblSessionTitle.BackColor = System.Drawing.Color.White;
            this.lblSessionTitle.Font = new System.Drawing.Font("Georgia", 12.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblSessionTitle.Location = new System.Drawing.Point(62, 496);
            this.lblSessionTitle.Name = "lblSessionTitle";
            this.lblSessionTitle.Size = new System.Drawing.Size(172, 20);
            this.lblSessionTitle.TabIndex = 9;
            this.lblSessionTitle.Text = "Finished for now?";
            this.lblSessionTitle.UseMnemonic = false;
            // 
            // lblSessionDescription
            // 
            this.lblSessionDescription.AutoSize = true;
            this.lblSessionDescription.BackColor = System.Drawing.Color.White;
            this.lblSessionDescription.Font = new System.Drawing.Font("Segoe UI", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblSessionDescription.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblSessionDescription.Location = new System.Drawing.Point(62, 523);
            this.lblSessionDescription.Name = "lblSessionDescription";
            this.lblSessionDescription.Size = new System.Drawing.Size(285, 15);
            this.lblSessionDescription.TabIndex = 10;
            this.lblSessionDescription.Text = "Sign out of this ledger and return to the login screen.";
            this.lblSessionDescription.UseMnemonic = false;
            // 
            // btnLogout
            // 
            this.btnLogout.AccessibleName = "Log out";
            this.btnLogout.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnLogout.BackColor = System.Drawing.Color.White;
            this.btnLogout.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnLogout.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnLogout.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnLogout.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnLogout.Location = new System.Drawing.Point(784, 497);
            this.btnLogout.Name = "btnLogout";
            this.btnLogout.Size = new System.Drawing.Size(136, 46);
            this.btnLogout.TabIndex = 3;
            this.btnLogout.Text = "Log out";
            this.btnLogout.UseVisualStyleBackColor = false;
            this.btnLogout.Click += new System.EventHandler(this.btnLogout_Click);
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblFooter.Location = new System.Drawing.Point(40, 594);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(170, 13);
            this.lblFooter.TabIndex = 11;
            this.lblFooter.Text = "ExpensesTracker  ·  Quiet Ledger";
            this.lblFooter.UseMnemonic = false;
            // 
            // MainForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(980, 640);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.btnLogout);
            this.Controls.Add(this.lblSessionDescription);
            this.Controls.Add(this.lblSessionTitle);
            this.Controls.Add(this.btnMonthlySummary);
            this.Controls.Add(this.lblSummaryMeta);
            this.Controls.Add(this.lblSummaryDescription);
            this.Controls.Add(this.lblSummaryTitle);
            this.Controls.Add(this.lblSummaryKicker);
            this.Controls.Add(this.btnViewExpenses);
            this.Controls.Add(this.lblViewMeta);
            this.Controls.Add(this.lblViewDescription);
            this.Controls.Add(this.lblViewTitle);
            this.Controls.Add(this.lblViewKicker);
            this.Controls.Add(this.btnAddExpense);
            this.Controls.Add(this.lblAddMeta);
            this.Controls.Add(this.lblAddDescription);
            this.Controls.Add(this.lblAddTitle);
            this.Controls.Add(this.lblAddKicker);
            this.Controls.Add(this.pnlHeader);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "MainForm";
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterScreen;
            this.Text = "ExpensesTracker";
            this.Load += new System.EventHandler(this.MainForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private ExpensesTracker.Controls.SecondaryButton btnSettings;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKicker;
        private System.Windows.Forms.Label lblAddKicker;
        private System.Windows.Forms.Label lblAddTitle;
        private System.Windows.Forms.Label lblAddDescription;
        private System.Windows.Forms.Label lblAddMeta;
        private ExpensesTracker.Controls.PrimaryButton btnAddExpense;
        private System.Windows.Forms.Label lblViewKicker;
        private System.Windows.Forms.Label lblViewTitle;
        private System.Windows.Forms.Label lblViewDescription;
        private System.Windows.Forms.Label lblViewMeta;
        private ExpensesTracker.Controls.SecondaryButton btnViewExpenses;
        private System.Windows.Forms.Label lblSummaryKicker;
        private System.Windows.Forms.Label lblSummaryTitle;
        private System.Windows.Forms.Label lblSummaryDescription;
        private System.Windows.Forms.Label lblSummaryMeta;
        private ExpensesTracker.Controls.SecondaryButton btnMonthlySummary;
        private System.Windows.Forms.Label lblSessionTitle;
        private System.Windows.Forms.Label lblSessionDescription;
        private ExpensesTracker.Controls.SecondaryButton btnLogout;
        private System.Windows.Forms.Label lblFooter;
    }
}
