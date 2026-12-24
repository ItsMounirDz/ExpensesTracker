using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ExpensesTracker.Services;
using ExpensesTracker.UI;

namespace ExpensesTracker.Forms
{
    public partial class SummaryForm : Form
    {
        public SummaryForm()
        {
            InitializeComponent();
            WireChrome();
        }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);

            try
            {
                int round = 2; // DWMWCP_ROUND
                NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_WINDOW_CORNER_PREFERENCE, ref round, sizeof(int));

                int borderColor = ColorTranslator.ToWin32(AppTheme.Line);
                NativeMethods.DwmSetWindowAttribute(Handle, NativeMethods.DWMWA_BORDER_COLOR, ref borderColor, sizeof(int));
            }
            catch (DllNotFoundException)
            {
            }
            catch (EntryPointNotFoundException)
            {
            }
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(AppTheme.Ivory);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(s, s);

            // Subtle ledger rings on the ivory background.
            using (Pen arcPen = new Pen(Color.FromArgb(0xEC, 0xE6, 0xDA), 1.2f))
            {
                float[] radii = { 160f, 270f, 400f, 535f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 640f - radius, 700f - radius, radius * 2f, radius * 2f);
                }
            }

            DrawCard(g, new RectangleF(32f, 152f, 576f, 156f));
            DrawCard(g, new RectangleF(32f, 332f, 576f, 276f));

            using (Pen divider = new Pen(Color.FromArgb(0xEC, 0xE7, 0xDC), 1f))
            {
                g.DrawLine(divider, 336f, 172f, 336f, 222f);
                g.DrawLine(divider, 60f, 240f, 580f, 240f);
            }
        }

        private void WireChrome()
        {
            pnlHeader.Paint += PaintHeader;
            pnlHeader.MouseDown += OnHeaderMouseDown;
            lblKicker.MouseDown += OnHeaderMouseDown;
            lblTitle.MouseDown += OnHeaderMouseDown;
            lblSubtitle.MouseDown += OnHeaderMouseDown;
        }

        private void PaintHeader(object sender, PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(AppTheme.Evergreen);

            float s = AppTheme.Scale(pnlHeader);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(s, s);

            using (Pen arcPen = new Pen(Color.FromArgb(24, 255, 255, 255), 1.2f))
            {
                float[] radii = { 72f, 112f, 156f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 590f - radius, 122f - radius, radius * 2f, radius * 2f);
                }
            }

            using (Pen dash = new Pen(AppTheme.Gold, 2f))
            {
                dash.StartCap = LineCap.Round;
                dash.EndCap = LineCap.Round;
                g.DrawLine(dash, 40f, 29f, 56f, 29f);
            }
        }

        private void OnHeaderMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            NativeMethods.ReleaseCapture();
            NativeMethods.SendMessage(Handle, NativeMethods.WM_NCLBUTTONDOWN, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
        }

        private static void DrawCard(Graphics g, RectangleF rect)
        {
            using (GraphicsPath shadowFar = AppTheme.RoundedRect(new RectangleF(rect.X + 1f, rect.Y + 5f, rect.Width - 2f, rect.Height), 16f))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(14, 34, 46, 40)))
            {
                g.FillPath(shadowBrush, shadowFar);
            }

            using (GraphicsPath shadowNear = AppTheme.RoundedRect(new RectangleF(rect.X + 2f, rect.Y + 3f, rect.Width - 4f, rect.Height), 16f))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(16, 34, 46, 40)))
            {
                g.FillPath(shadowBrush, shadowNear);
            }

            using (GraphicsPath path = AppTheme.RoundedRect(rect, 16f))
            using (SolidBrush fill = new SolidBrush(AppTheme.Surface))
            using (Pen border = new Pen(AppTheme.Line, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }
        }

        private void LoadSummary()
        {
            int year = dtpMonth.Value.Year;
            int month = dtpMonth.Value.Month;
            int prev = dtpMonth.Value.AddMonths(-1).Month;
            decimal total = ExpenseService.GetMonthlyTotal(year, month);
            
            Dictionary<string, decimal> totalsByCategory = ExpenseService.GetTotalsByCategory(year, month);
            if (total == 0 && totalsByCategory.Count == 0)
            {
                lblTotal.Text = CurrencyService.FormatCurrency(0);
                dgvBreakdown.Rows.Clear();
                lblVsLastMonth.Text = CurrencyService.FormatCurrency(0) + " vs last month";
                return;
            }
            lblTotal.Text = CurrencyService.FormatCurrency(total);
            dgvBreakdown.Rows.Clear();
            dgvBreakdown.Columns.Clear();
            dgvBreakdown.Columns.Add("Category", "Category");
            dgvBreakdown.Columns.Add("Amount", "Amount");
            dgvBreakdown.Columns[0].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            dgvBreakdown.Columns[1].AutoSizeMode = DataGridViewAutoSizeColumnMode.Fill;
            
            for (int i = 0; i < dgvBreakdown.Columns.Count; i++)
            {
                dgvBreakdown.Columns[i].SortMode = DataGridViewColumnSortMode.NotSortable;
            }
            foreach (var kvp in totalsByCategory)
            {
                dgvBreakdown.Rows.Add(kvp.Key, CurrencyService.FormatCurrency(kvp.Value));
            }
            decimal prevTotal = ExpenseService.GetMonthlyTotal(year, prev);
            decimal change = total - prevTotal;
            lblVsLastMonth.Text = (change>0 ? "+" : change<0 ? "-" : "")+CurrencyService.FormatCurrency(Math.Abs(change)) + " vs last month";
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            
            this.Close();
        }

        private void btnExportCsv_Click(object sender, EventArgs e)
        {
            int year = dtpMonth.Value.Year;
            int month = dtpMonth.Value.Month;

            using (var dialog = new SaveFileDialog())
            {
                dialog.Title = "Export monthly expenses to CSV";
                dialog.Filter = "CSV files (*.csv)|*.csv|All files (*.*)|*.*";
                dialog.FileName = "expenses_" + dtpMonth.Value.ToString("yyyy-MM") + ".csv";
                dialog.DefaultExt = "csv";
                dialog.AddExtension = true;
                dialog.OverwritePrompt = true;

                if (dialog.ShowDialog(this) != DialogResult.OK)
                {
                    return;
                }

                try
                {
                    var expenses = ExpenseService.GetExpensesByMonth(year, month);
                    var categories = CategoryService.GetAll();

                    System.Func<string, string> escapeCsv = value =>
                    {
                        value = value ?? string.Empty;
                        if (value.IndexOfAny(new[] { ',', '"', '\r', '\n' }) >= 0)
                        {
                            return "\"" + value.Replace("\"", "\"\"") + "\"";
                        }
                        return value;
                    };

                    using (var writer = new System.IO.StreamWriter(dialog.FileName, false, new System.Text.UTF8Encoding(true)))
                    {
                        writer.WriteLine("Id,Amount,Category,Date,Note");

                        foreach (var expense in expenses)
                        {
                            string categoryName = expense.Category_id.ToString(System.Globalization.CultureInfo.InvariantCulture);
                            foreach (var category in categories)
                            {
                                if (category.Id == expense.Category_id)
                                {
                                    categoryName = category.Name;
                                    break;
                                }
                            }

                            writer.WriteLine(string.Join(",",
                                expense.Id.ToString(System.Globalization.CultureInfo.InvariantCulture),
                                expense.Amount.ToString("0.00", System.Globalization.CultureInfo.InvariantCulture),
                                escapeCsv(categoryName),
                                expense.Date.ToString("yyyy-MM-dd", System.Globalization.CultureInfo.InvariantCulture),
                                escapeCsv(expense.Note)));
                        }
                    }

                    MessageBox.Show(this,
                        "Exported " + expenses.Count + " expense(s) for " + dtpMonth.Value.ToString("yyyy-MM") + " to:\n" + dialog.FileName,
                        "Export complete",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Information);
                }
                catch (Exception ex)
                {
                    MessageBox.Show(this,
                        "Could not export expenses.\n" + ex.Message,
                        "Export failed",
                        MessageBoxButtons.OK,
                        MessageBoxIcon.Error);
                }
            }
        }

        private void SummaryForm_Load(object sender, EventArgs e)
        {
            dtpMonth.Value = DateTime.Today;
            LoadSummary();
        }

        private void dtpMonth_ValueChanged(object sender, EventArgs e)
        {
            LoadSummary();
        }
    }
}
