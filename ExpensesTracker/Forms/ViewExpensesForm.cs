using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ExpensesTracker.UI;
using ExpensesTracker.Models;
using ExpensesTracker.Services;
namespace ExpensesTracker.Forms
{
    public partial class ViewExpensesForm : Form
    {
        public ViewExpensesForm()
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
                float[] radii = { 150f, 235f, 330f, 435f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 1050f - radius, 710f - radius, radius * 2f, radius * 2f);
                }
            }

            DrawCard(g, new RectangleF(32f, 132f, 976f, 78f));
            DrawCard(g, new RectangleF(32f, 222f, 976f, 356f));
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
                float[] radii = { 74f, 116f, 160f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 980f - radius, 112f - radius, radius * 2f, radius * 2f);
                }
            }

            using (Pen dash = new Pen(AppTheme.Gold, 2f))
            {
                dash.StartCap = LineCap.Round;
                dash.EndCap = LineCap.Round;
                g.DrawLine(dash, 40f, 25f, 56f, 25f);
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

        private void LoadExpenses()
        {
            
            dgvExpenses.Rows.Clear();
            dgvExpenses.Columns.Clear();
            int year = dtpMonth.Value.Year;
            int month = dtpMonth.Value.Month;
            dgvExpenses.Columns.Add("Id", "Id");
            dgvExpenses.Columns.Add("Amount", "Amount");
            dgvExpenses.Columns.Add("Category", "Category");
            dgvExpenses.Columns.Add("Date", "Date");
            dgvExpenses.Columns.Add("Note", "Note");
            foreach ( Expense x in ExpenseService.GetExpensesByMonth(year, month))
            {
               
                dgvExpenses.Rows.Add(x.Id, CurrencyService.FormatCurrency(x.Amount), CategoryService.GetAll().Find(c => c.Id == x.Category_id).Name, x.Date.ToString("yyyy-MM-dd"), x.Note);
            }
        }
        private void LoadCategoriesFilter()
        {
            cmbCategoryFilter.Items.Clear();
            cmbCategoryFilter.Items.Add("All");
            cmbCategoryFilter.SelectedIndex = 0;
            foreach (Category x in CategoryService.GetAll())
            {
                cmbCategoryFilter.Items.Add(x.Name);
            }
        }
        private void btnAdd_Click(object sender, EventArgs e)
        {
            /* I will write this */
            AddExpenseForm addExpenseForm = new AddExpenseForm();
            addExpenseForm.ShowDialog();
            LoadExpenses();
        }

        private void btnDelete_Click(object sender, EventArgs e)
        {
            /* I will write this */
            if (dgvExpenses.SelectedRows.Count > 0)
            {
                DialogResult result = MessageBox.Show("Are you sure you want to delete this expense?", "Confirm Delete", MessageBoxButtons.YesNo, MessageBoxIcon.Warning);
                if (result == DialogResult.Yes)
                {
                    int id = Convert.ToInt32(dgvExpenses.SelectedRows[0].Cells["Id"].Value);
                    ExpenseService.removeExpense(id);
                    LoadExpenses();
                }
            }
        }

        private void btnRefresh_Click(object sender, EventArgs e)
        {
            /* I will write this */
            
            LoadCategoriesFilter();
            LoadExpenses();

        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            if (Modal)
            {
                DialogResult = DialogResult.Cancel;
            }
            else
            {
                Close();
            }
        }

        private void ViewExpensesForm_Load(object sender, EventArgs e)
        {
            LoadCategoriesFilter();
            LoadExpenses();
        }

        private void dtpMonth_ValueChanged(object sender, EventArgs e)
        {
            LoadExpenses();
        }

        private void cmbCategoryFilter_SelectedIndexChanged(object sender, EventArgs e)
        {
            for (int i = 0; i < dgvExpenses.Rows.Count; i++)
            {
                if (cmbCategoryFilter.SelectedIndex == 0)
                {
                    dgvExpenses.Rows[i].Visible = true;
                }
                else
                {
                    string categoryName = dgvExpenses.Rows[i].Cells["Category"].Value.ToString();
                    dgvExpenses.Rows[i].Visible = categoryName == cmbCategoryFilter.SelectedItem.ToString();
                }
            }
        }
    }
}
