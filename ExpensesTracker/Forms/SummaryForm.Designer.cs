namespace ExpensesTracker.Forms
{
    partial class SummaryForm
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
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle4 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle5 = new System.Windows.Forms.DataGridViewCellStyle();
            System.Windows.Forms.DataGridViewCellStyle dataGridViewCellStyle6 = new System.Windows.Forms.DataGridViewCellStyle();
            this.pnlHeader = new System.Windows.Forms.Panel();
            this.btnHeaderClose = new System.Windows.Forms.Button();
            this.lblSubtitle = new System.Windows.Forms.Label();
            this.lblTitle = new System.Windows.Forms.Label();
            this.lblKicker = new System.Windows.Forms.Label();
            this.lblMonth = new System.Windows.Forms.Label();
            this.dtpMonth = new System.Windows.Forms.DateTimePicker();
            this.lblTotalCaption = new System.Windows.Forms.Label();
            this.lblTotal = new System.Windows.Forms.Label();
            this.lblVsLastMonth = new System.Windows.Forms.Label();
            this.lblBreakdownKicker = new System.Windows.Forms.Label();
            this.lblBreakdownTitle = new System.Windows.Forms.Label();
            this.dgvBreakdown = new System.Windows.Forms.DataGridView();
            this.lblFooter = new System.Windows.Forms.Label();
            this.btnExportCsv = new ExpensesTracker.Controls.SecondaryButton();
            this.btnClose = new ExpensesTracker.Controls.SecondaryButton();
            this.pnlHeader.SuspendLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBreakdown)).BeginInit();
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
            this.pnlHeader.Size = new System.Drawing.Size(640, 126);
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
            this.btnHeaderClose.Location = new System.Drawing.Point(590, 12);
            this.btnHeaderClose.Name = "btnHeaderClose";
            this.btnHeaderClose.Size = new System.Drawing.Size(34, 34);
            this.btnHeaderClose.TabIndex = 3;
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
            this.lblSubtitle.Size = new System.Drawing.Size(255, 17);
            this.lblSubtitle.TabIndex = 2;
            this.lblSubtitle.Text = "See where your spending went this month.";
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
            this.lblTitle.Size = new System.Drawing.Size(169, 36);
            this.lblTitle.TabIndex = 1;
            this.lblTitle.Text = "Summary";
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
            this.lblKicker.Size = new System.Drawing.Size(114, 13);
            this.lblKicker.TabIndex = 0;
            this.lblKicker.Text = "MONTHLY SUMMARY";
            this.lblKicker.UseMnemonic = false;
            // 
            // lblMonth
            // 
            this.lblMonth.AutoSize = true;
            this.lblMonth.BackColor = System.Drawing.Color.White;
            this.lblMonth.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(39)))), ((int)(((byte)(52)))), ((int)(((byte)(46)))));
            this.lblMonth.Location = new System.Drawing.Point(60, 172);
            this.lblMonth.Name = "lblMonth";
            this.lblMonth.Size = new System.Drawing.Size(43, 15);
            this.lblMonth.TabIndex = 1;
            this.lblMonth.Text = "Month";
            this.lblMonth.UseMnemonic = false;
            // 
            // dtpMonth
            // 
            this.dtpMonth.AccessibleName = "Month";
            this.dtpMonth.BackColor = System.Drawing.Color.White;
            this.dtpMonth.CustomFormat = "yyyy-MM";
            this.dtpMonth.Font = new System.Drawing.Font("Segoe UI", 11.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.dtpMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.dtpMonth.Format = System.Windows.Forms.DateTimePickerFormat.Custom;
            this.dtpMonth.Location = new System.Drawing.Point(58, 191);
            this.dtpMonth.Name = "dtpMonth";
            this.dtpMonth.ShowUpDown = true;
            this.dtpMonth.Size = new System.Drawing.Size(190, 28);
            this.dtpMonth.TabIndex = 0;
            this.dtpMonth.ValueChanged += new System.EventHandler(this.dtpMonth_ValueChanged);
            // 
            // lblTotalCaption
            // 
            this.lblTotalCaption.AutoSize = true;
            this.lblTotalCaption.BackColor = System.Drawing.Color.White;
            this.lblTotalCaption.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotalCaption.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblTotalCaption.Location = new System.Drawing.Point(368, 172);
            this.lblTotalCaption.Name = "lblTotalCaption";
            this.lblTotalCaption.Size = new System.Drawing.Size(73, 13);
            this.lblTotalCaption.TabIndex = 2;
            this.lblTotalCaption.Text = "TOTAL SPENT";
            this.lblTotalCaption.UseMnemonic = false;
            // 
            // lblTotal
            // 
            this.lblTotal.AutoSize = true;
            this.lblTotal.BackColor = System.Drawing.Color.White;
            this.lblTotal.Font = new System.Drawing.Font("Cambria", 24F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblTotal.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblTotal.Location = new System.Drawing.Point(366, 186);
            this.lblTotal.Name = "lblTotal";
            this.lblTotal.Size = new System.Drawing.Size(94, 38);
            this.lblTotal.TabIndex = 3;
            this.lblTotal.Text = "0.00";
            this.lblTotal.UseMnemonic = false;
            // 
            // lblVsLastMonth
            // 
            this.lblVsLastMonth.AutoSize = true;
            this.lblVsLastMonth.BackColor = System.Drawing.Color.White;
            this.lblVsLastMonth.Font = new System.Drawing.Font("Segoe UI Semibold", 9.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblVsLastMonth.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.lblVsLastMonth.Location = new System.Drawing.Point(60, 257);
            this.lblVsLastMonth.Name = "lblVsLastMonth";
            this.lblVsLastMonth.Size = new System.Drawing.Size(111, 17);
            this.lblVsLastMonth.TabIndex = 4;
            this.lblVsLastMonth.Text = "vs last month: —";
            this.lblVsLastMonth.UseMnemonic = false;
            // 
            // lblBreakdownKicker
            // 
            this.lblBreakdownKicker.AutoSize = true;
            this.lblBreakdownKicker.BackColor = System.Drawing.Color.White;
            this.lblBreakdownKicker.Font = new System.Drawing.Font("Segoe UI Semibold", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakdownKicker.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(146)))), ((int)(((byte)(100)))), ((int)(((byte)(24)))));
            this.lblBreakdownKicker.Location = new System.Drawing.Point(60, 350);
            this.lblBreakdownKicker.Name = "lblBreakdownKicker";
            this.lblBreakdownKicker.Size = new System.Drawing.Size(133, 13);
            this.lblBreakdownKicker.TabIndex = 5;
            this.lblBreakdownKicker.Text = "CATEGORY BREAKDOWN";
            this.lblBreakdownKicker.UseMnemonic = false;
            // 
            // lblBreakdownTitle
            // 
            this.lblBreakdownTitle.AutoSize = true;
            this.lblBreakdownTitle.BackColor = System.Drawing.Color.White;
            this.lblBreakdownTitle.Font = new System.Drawing.Font("Georgia", 13.5F, System.Drawing.FontStyle.Bold, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblBreakdownTitle.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            this.lblBreakdownTitle.Location = new System.Drawing.Point(58, 364);
            this.lblBreakdownTitle.Name = "lblBreakdownTitle";
            this.lblBreakdownTitle.Size = new System.Drawing.Size(208, 21);
            this.lblBreakdownTitle.TabIndex = 6;
            this.lblBreakdownTitle.Text = "Spending by category";
            this.lblBreakdownTitle.UseMnemonic = false;
            // 
            // dgvBreakdown
            // 
            this.dgvBreakdown.AccessibleName = "Category breakdown";
            this.dgvBreakdown.AllowUserToAddRows = false;
            this.dgvBreakdown.AllowUserToDeleteRows = false;
            this.dgvBreakdown.AllowUserToResizeRows = false;
            dataGridViewCellStyle4.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(251)))), ((int)(((byte)(249)))), ((int)(((byte)(244)))));
            dataGridViewCellStyle4.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle4.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.dgvBreakdown.AlternatingRowsDefaultCellStyle = dataGridViewCellStyle4;
            this.dgvBreakdown.AutoSizeColumnsMode = System.Windows.Forms.DataGridViewAutoSizeColumnsMode.Fill;
            this.dgvBreakdown.BackgroundColor = System.Drawing.Color.White;
            this.dgvBreakdown.BorderStyle = System.Windows.Forms.BorderStyle.None;
            this.dgvBreakdown.CellBorderStyle = System.Windows.Forms.DataGridViewCellBorderStyle.SingleHorizontal;
            this.dgvBreakdown.ColumnHeadersBorderStyle = System.Windows.Forms.DataGridViewHeaderBorderStyle.None;
            dataGridViewCellStyle5.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle5.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle5.Font = new System.Drawing.Font("Segoe UI Semibold", 9F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle5.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle5.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle5.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle5.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(246)))), ((int)(((byte)(241)))), ((int)(((byte)(229)))));
            dataGridViewCellStyle5.WrapMode = System.Windows.Forms.DataGridViewTriState.True;
            this.dgvBreakdown.ColumnHeadersDefaultCellStyle = dataGridViewCellStyle5;
            this.dgvBreakdown.ColumnHeadersHeight = 38;
            this.dgvBreakdown.ColumnHeadersHeightSizeMode = System.Windows.Forms.DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            dataGridViewCellStyle6.Alignment = System.Windows.Forms.DataGridViewContentAlignment.MiddleLeft;
            dataGridViewCellStyle6.BackColor = System.Drawing.Color.White;
            dataGridViewCellStyle6.Font = new System.Drawing.Font("Segoe UI", 9.5F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            dataGridViewCellStyle6.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(27)))), ((int)(((byte)(37)))), ((int)(((byte)(32)))));
            dataGridViewCellStyle6.Padding = new System.Windows.Forms.Padding(8, 0, 8, 0);
            dataGridViewCellStyle6.SelectionBackColor = System.Drawing.Color.FromArgb(((int)(((byte)(227)))), ((int)(((byte)(236)))), ((int)(((byte)(231)))));
            dataGridViewCellStyle6.SelectionForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            dataGridViewCellStyle6.WrapMode = System.Windows.Forms.DataGridViewTriState.False;
            this.dgvBreakdown.DefaultCellStyle = dataGridViewCellStyle6;
            this.dgvBreakdown.EnableHeadersVisualStyles = false;
            this.dgvBreakdown.GridColor = System.Drawing.Color.FromArgb(((int)(((byte)(236)))), ((int)(((byte)(231)))), ((int)(((byte)(220)))));
            this.dgvBreakdown.Location = new System.Drawing.Point(56, 398);
            this.dgvBreakdown.MultiSelect = false;
            this.dgvBreakdown.Name = "dgvBreakdown";
            this.dgvBreakdown.ReadOnly = true;
            this.dgvBreakdown.RowHeadersVisible = false;
            this.dgvBreakdown.RowTemplate.Height = 34;
            this.dgvBreakdown.SelectionMode = System.Windows.Forms.DataGridViewSelectionMode.FullRowSelect;
            this.dgvBreakdown.Size = new System.Drawing.Size(528, 188);
            this.dgvBreakdown.TabIndex = 1;
            // 
            // lblFooter
            // 
            this.lblFooter.AutoSize = true;
            this.lblFooter.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.lblFooter.Font = new System.Drawing.Font("Segoe UI", 8.25F, System.Drawing.FontStyle.Regular, System.Drawing.GraphicsUnit.Point, ((byte)(0)));
            this.lblFooter.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(102)))), ((int)(((byte)(115)))), ((int)(((byte)(108)))));
            this.lblFooter.Location = new System.Drawing.Point(40, 646);
            this.lblFooter.Name = "lblFooter";
            this.lblFooter.Size = new System.Drawing.Size(170, 13);
            this.lblFooter.TabIndex = 11;
            this.lblFooter.Text = "ExpensesTracker  ·  Quiet Ledger";
            this.lblFooter.UseMnemonic = false;
            // 
            // btnExportCsv
            // 
            this.btnExportCsv.AccessibleName = "Export to CSV";
            this.btnExportCsv.AccessibleRole = System.Windows.Forms.AccessibleRole.PushButton;
            this.btnExportCsv.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.btnExportCsv.Cursor = System.Windows.Forms.Cursors.Hand;
            this.btnExportCsv.FlatStyle = System.Windows.Forms.FlatStyle.Flat;
            this.btnExportCsv.Font = new System.Drawing.Font("Segoe UI Semibold", 10.5F);
            this.btnExportCsv.ForeColor = System.Drawing.Color.FromArgb(((int)(((byte)(18)))), ((int)(((byte)(61)))), ((int)(((byte)(51)))));
            this.btnExportCsv.Location = new System.Drawing.Point(296, 630);
            this.btnExportCsv.Name = "btnExportCsv";
            this.btnExportCsv.Size = new System.Drawing.Size(160, 46);
            this.btnExportCsv.TabIndex = 2;
            this.btnExportCsv.Text = "Export to CSV";
            this.btnExportCsv.UseVisualStyleBackColor = false;
            this.btnExportCsv.Click += new System.EventHandler(this.btnExportCsv_Click);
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
            this.btnClose.Location = new System.Drawing.Point(472, 630);
            this.btnClose.Name = "btnClose";
            this.btnClose.Size = new System.Drawing.Size(136, 46);
            this.btnClose.TabIndex = 3;
            this.btnClose.Text = "Close";
            this.btnClose.UseVisualStyleBackColor = false;
            this.btnClose.Click += new System.EventHandler(this.btnClose_Click);
            // 
            // SummaryForm
            // 
            this.AutoScaleDimensions = new System.Drawing.SizeF(96F, 96F);
            this.AutoScaleMode = System.Windows.Forms.AutoScaleMode.Dpi;
            this.BackColor = System.Drawing.Color.FromArgb(((int)(((byte)(247)))), ((int)(((byte)(244)))), ((int)(((byte)(237)))));
            this.ClientSize = new System.Drawing.Size(640, 700);
            this.Controls.Add(this.btnClose);
            this.Controls.Add(this.btnExportCsv);
            this.Controls.Add(this.lblFooter);
            this.Controls.Add(this.dgvBreakdown);
            this.Controls.Add(this.lblBreakdownTitle);
            this.Controls.Add(this.lblBreakdownKicker);
            this.Controls.Add(this.lblVsLastMonth);
            this.Controls.Add(this.lblTotal);
            this.Controls.Add(this.lblTotalCaption);
            this.Controls.Add(this.dtpMonth);
            this.Controls.Add(this.lblMonth);
            this.Controls.Add(this.pnlHeader);
            this.DoubleBuffered = true;
            this.FormBorderStyle = System.Windows.Forms.FormBorderStyle.None;
            this.MaximizeBox = false;
            this.MinimizeBox = false;
            this.Name = "SummaryForm";
            this.ShowInTaskbar = false;
            this.StartPosition = System.Windows.Forms.FormStartPosition.CenterParent;
            this.Text = "Summary — ExpensesTracker";
            this.Load += new System.EventHandler(this.SummaryForm_Load);
            this.pnlHeader.ResumeLayout(false);
            this.pnlHeader.PerformLayout();
            ((System.ComponentModel.ISupportInitialize)(this.dgvBreakdown)).EndInit();
            this.ResumeLayout(false);
            this.PerformLayout();

        }

        #endregion

        private System.Windows.Forms.Panel pnlHeader;
        private System.Windows.Forms.Button btnHeaderClose;
        private System.Windows.Forms.Label lblSubtitle;
        private System.Windows.Forms.Label lblTitle;
        private System.Windows.Forms.Label lblKicker;
        private System.Windows.Forms.Label lblMonth;
        private System.Windows.Forms.DateTimePicker dtpMonth;
        private System.Windows.Forms.Label lblTotalCaption;
        private System.Windows.Forms.Label lblTotal;
        private System.Windows.Forms.Label lblVsLastMonth;
        private System.Windows.Forms.Label lblBreakdownKicker;
        private System.Windows.Forms.Label lblBreakdownTitle;
        private System.Windows.Forms.DataGridView dgvBreakdown;
        private System.Windows.Forms.Label lblFooter;
        private ExpensesTracker.Controls.SecondaryButton btnExportCsv;
        private ExpensesTracker.Controls.SecondaryButton btnClose;
    }
}
