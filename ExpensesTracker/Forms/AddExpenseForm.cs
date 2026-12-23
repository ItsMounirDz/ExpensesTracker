using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Globalization;
using System.Windows.Forms;
using ExpensesTracker.Controls;
using ExpensesTracker.Models;
using ExpensesTracker.Services;
using ExpensesTracker.UI;

namespace ExpensesTracker.Forms
{
    public partial class AddExpenseForm : Form
    {
        public AddExpenseForm()
        {
            InitializeComponent();
            AcceptButton = btnSave;
            dtpDate.Value = DateTime.Today;
            WireEvents();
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

        protected override void OnLoad(EventArgs e)
        {
            base.OnLoad(e);
            if (DesignMode) return;

            LoadCategories();
        }

        protected override void OnShown(EventArgs e)
        {
            base.OnShown(e);
            txtAmount.Focus();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && e.Modifiers == Keys.None)
            {
                if (cmbCategory.DroppedDown)
                {
                    cmbCategory.DroppedDown = false;
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                e.Handled = true;
                e.SuppressKeyPress = true;
                CancelForm();
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(AppTheme.Ivory);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(s, s);

            // Subtle ledger rings on the ivory form background.
            using (Pen arcPen = new Pen(Color.FromArgb(0xEC, 0xE6, 0xDA), 1.2f))
            {
                float[] radii = { 150f, 220f, 300f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 520f - radius, 650f - radius, radius * 2f, radius * 2f);
                }
            }

            RectangleF card = new RectangleF(32f, 148f, 436f, 364f);

            using (GraphicsPath shadowFar = AppTheme.RoundedRect(new RectangleF(33f, 153f, 434f, 364f), 16f))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(14, 34, 46, 40)))
            {
                g.FillPath(shadowBrush, shadowFar);
            }

            using (GraphicsPath shadowNear = AppTheme.RoundedRect(new RectangleF(34f, 151f, 432f, 364f), 16f))
            using (SolidBrush shadowBrush = new SolidBrush(Color.FromArgb(16, 34, 46, 40)))
            {
                g.FillPath(shadowBrush, shadowNear);
            }

            using (GraphicsPath cardPath = AppTheme.RoundedRect(card, 16f))
            using (SolidBrush cardFill = new SolidBrush(AppTheme.Surface))
            using (Pen cardBorder = new Pen(AppTheme.Line, 1f))
            {
                g.FillPath(cardFill, cardPath);
                g.DrawPath(cardBorder, cardPath);
            }
        }

        private void WireEvents()
        {
            pnlHeader.Paint += PaintHeader;
            pnlHeader.MouseDown += OnHeaderMouseDown;
            lblKicker.MouseDown += OnHeaderMouseDown;
            lblHeading.MouseDown += OnHeaderMouseDown;
            lblSubtitle.MouseDown += OnHeaderMouseDown;

            btnClose.Click += delegate { CancelForm(); };
            btnSave.Click += delegate { SaveExpense(); };
            btnCancel.Click += delegate { CancelForm(); };

            txtAmount.HandleCreated += delegate
            {
                NativeMethods.SendMessage(txtAmount.Handle, NativeMethods.EM_SETCUEBANNER, (IntPtr)1, "0.00");
            };

            txtAmount.TextChanged += delegate { ClearError(); };
            cmbCategory.SelectedIndexChanged += delegate { ClearError(); };
            txtNote.TextChanged += delegate { ClearError(); };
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
                float[] radii = { 68f, 104f, 142f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 470f - radius, 126f - radius, radius * 2f, radius * 2f);
                }
            }

            using (Pen dash = new Pen(AppTheme.Gold, 2f))
            {
                dash.StartCap = LineCap.Round;
                dash.EndCap = LineCap.Round;
                g.DrawLine(dash, 40f, 31f, 56f, 31f);
            }
        }

        private void OnHeaderMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            NativeMethods.ReleaseCapture();
            NativeMethods.SendMessage(Handle, NativeMethods.WM_NCLBUTTONDOWN, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
        }

        private void LoadCategories()
        {
            cmbCategory.DisplayMember = "Name";
            cmbCategory.ValueMember = "Id";

            try
            {
                List<Category> categories = CategoryService.GetAll();
                cmbCategory.DataSource = categories;

                if (categories.Count > 0)
                {
                    cmbCategory.SelectedIndex = 0;
                    btnSave.Enabled = true;
                }
                else
                {
                    cmbCategory.DataSource = null;
                    btnSave.Enabled = false;
                    ShowError("No expense categories are available yet.");
                }
            }
            catch (Exception)
            {
                cmbCategory.DataSource = null;
                btnSave.Enabled = false;
                ShowError("Could not load expense categories. Please try again.");
            }
        }

        private void SaveExpense()
        {
            ClearError();

            decimal amount;
            if (!TryParseAmount(txtAmount.Text, out amount))
            {
                ShowError("Enter a valid amount greater than 0.");
                txtAmount.Focus();
                txtAmount.SelectAll();
                return;
            }

            int categoryId;
            if (!TryGetSelectedCategoryId(out categoryId))
            {
                ShowError("Choose a category.");
                cmbCategory.Focus();
                return;
            }

            string note = (txtNote.Text ?? string.Empty).Trim();
            DateTime date = dtpDate.Value.Date;

            try
            {
                bool saved = ExpenseService.AddExpense(amount, categoryId, date, note);
                if (!saved)
                {
                    ShowError("The expense could not be saved. Please try again.");
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                ShowError("Something went wrong while saving the expense. Please try again.");
            }
        }

        private bool TryGetSelectedCategoryId(out int categoryId)
        {
            categoryId = 0;
            if (cmbCategory.SelectedIndex < 0) return false;

            object selectedValue = cmbCategory.SelectedValue;
            if (selectedValue == null || selectedValue == DBNull.Value) return false;

            try
            {
                categoryId = Convert.ToInt32(selectedValue);
                return categoryId > 0;
            }
            catch (Exception)
            {
                return false;
            }
        }

        private static bool TryParseAmount(string text, out decimal amount)
        {
            amount = 0m;
            if (string.IsNullOrWhiteSpace(text)) return false;

            const NumberStyles style = NumberStyles.AllowDecimalPoint |
                                       NumberStyles.AllowThousands |
                                       NumberStyles.AllowLeadingWhite |
                                       NumberStyles.AllowTrailingWhite |
                                       NumberStyles.AllowCurrencySymbol;

            string candidate = text.Trim();
            if (!decimal.TryParse(candidate, style, CultureInfo.CurrentCulture, out amount) &&
                !decimal.TryParse(candidate, style, CultureInfo.InvariantCulture, out amount))
            {
                return false;
            }

            return amount > 0m;
        }

        private void CancelForm()
        {
            DialogResult = DialogResult.Cancel;
            Close();
        }

        private void ShowError(string message)
        {
            lblError.ForeColor = AppTheme.BrickRed;
            lblError.Text = message ?? string.Empty;
        }

        private void ClearError()
        {
            if (lblError.Text.Length > 0)
            {
                lblError.Text = string.Empty;
            }
        }

        private void AddExpenseForm_Load(object sender, EventArgs e)
        {

        }
    }
}
