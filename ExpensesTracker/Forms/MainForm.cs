using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Forms
{
    public partial class MainForm : Form
    {
        public MainForm()
        {
            InitializeComponent();
            WireChrome();

            try
            {
                Icon = AppTheme.CreateAppIcon();
            }
            catch
            {
                // The default window icon is fine if GDI+ cannot create one.
            }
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
                float[] radii = { 190f, 310f, 440f, 570f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 980f - radius, 660f - radius, radius * 2f, radius * 2f);
                }
            }

            DrawCard(g, new RectangleF(32f, 154f, 292f, 294f));
            DrawCard(g, new RectangleF(344f, 154f, 292f, 294f));
            DrawCard(g, new RectangleF(656f, 154f, 292f, 294f));
            DrawCard(g, new RectangleF(32f, 474f, 916f, 92f));

            DrawActionBadge(g, 60f, 182f, ActionBadge.Add);
            DrawActionBadge(g, 372f, 182f, ActionBadge.List);
            DrawActionBadge(g, 684f, 182f, ActionBadge.Summary);

            using (Pen divider = new Pen(Color.FromArgb(0xEC, 0xE7, 0xDC), 1f))
            {
                g.DrawLine(divider, 60f, 318f, 296f, 318f);
                g.DrawLine(divider, 372f, 318f, 608f, 318f);
                g.DrawLine(divider, 684f, 318f, 920f, 318f);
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
                    g.DrawEllipse(arcPen, 930f - radius, 122f - radius, radius * 2f, radius * 2f);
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

        private enum ActionBadge
        {
            Add,
            List,
            Summary
        }

        private static void DrawActionBadge(Graphics g, float x, float y, ActionBadge kind)
        {
            RectangleF badge = new RectangleF(x, y, 46f, 46f);
            using (GraphicsPath path = AppTheme.RoundedRect(badge, 12f))
            using (SolidBrush fill = new SolidBrush(Color.FromArgb(0xE6, 0xEF, 0xE9)))
            using (Pen border = new Pen(Color.FromArgb(0xD2, 0xE0, 0xD8), 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            float cx = x + badge.Width / 2f;
            float cy = y + badge.Height / 2f;

            using (Pen iconPen = new Pen(AppTheme.Evergreen, 1.9f))
            using (SolidBrush dotBrush = new SolidBrush(AppTheme.Evergreen))
            {
                iconPen.StartCap = LineCap.Round;
                iconPen.EndCap = LineCap.Round;
                iconPen.LineJoin = LineJoin.Round;

                if (kind == ActionBadge.Add)
                {
                    g.DrawLine(iconPen, cx - 8f, cy, cx + 8f, cy);
                    g.DrawLine(iconPen, cx, cy - 8f, cx, cy + 8f);
                }
                else if (kind == ActionBadge.List)
                {
                    for (int row = -1; row <= 1; row++)
                    {
                        float rowY = cy + row * 8f;
                        g.FillEllipse(dotBrush, cx - 10f, rowY - 1.5f, 3f, 3f);
                        g.DrawLine(iconPen, cx - 3.5f, rowY, cx + 10f, rowY);
                    }
                }
                else
                {
                    float baseY = cy + 7f;
                    float[] heights = { 8f, 14f, 20f };
                    for (int i = 0; i < heights.Length; i++)
                    {
                        float barX = cx - 8f + i * 8f;
                        g.DrawLine(iconPen, barX, baseY, barX, baseY - heights[i]);
                    }
                }
            }
        }

        private void MainForm_Load(object sender, EventArgs e)
        {
            //new ViewExpensesForm().ShowDialog();
        }

        private void btnHeaderClose_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnAddExpense_Click(object sender, EventArgs e)
        {
            using (var addExpenseForm = new AddExpenseForm())
            {
                addExpenseForm.ShowDialog();
            }
        }

        private void btnViewExpenses_Click(object sender, EventArgs e)
        {
            using ( var viewExpensesForm = new ViewExpensesForm())
            {
                viewExpensesForm.ShowDialog();
            }
        }

        private void btnLogout_Click(object sender, EventArgs e)
        {
            this.Close();
        }

        private void btnMonthlySummary_Click(object sender, EventArgs e)
        {
            using( var summaryForm = new SummaryForm())
            {
                summaryForm.ShowDialog();
            }
        }

        private void btnSettings_Click(object sender, EventArgs e)
        {
            using (var settingsForm = new SettingsForm())
            {
                settingsForm.ShowDialog(this);
            }
        }
    }
}
