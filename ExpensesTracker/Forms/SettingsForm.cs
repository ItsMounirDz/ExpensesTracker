using ExpensesTracker.Services;
using ExpensesTracker.UI;
using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
namespace ExpensesTracker.Forms
{
    public partial class SettingsForm : Form
    {
        public SettingsForm()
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
                float[] radii = { 150f, 235f, 360f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 600f - radius, 480f - radius, radius * 2f, radius * 2f);
                }
            }

            DrawCard(g, new RectangleF(32f, 154f, 536f, 154f));

            using (Pen divider = new Pen(Color.FromArgb(0xEC, 0xE7, 0xDC), 1f))
            {
                g.DrawLine(divider, 362f, 180f, 362f, 282f);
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
                    g.DrawEllipse(arcPen, 550f - radius, 122f - radius, radius * 2f, radius * 2f);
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

        private void SettingsForm_Load(object sender, EventArgs e)
        {
            cmbCurrency.Items.Clear();
            cmbCurrency.Items.Add("$");
            cmbCurrency.Items.Add("€");
            cmbCurrency.Items.Add("DA");
            cmbCurrency.SelectedItem = SettingsService.GetSetting("currency", "$");

        }


        private void btnSave_Click(object sender, EventArgs e)
        {
            SettingsService.SetSetting("currency", cmbCurrency.SelectedItem.ToString());
            DialogResult dialog = MessageBox.Show("Settings saved successfully.", "Success", MessageBoxButtons.OK);
            if (dialog == DialogResult.OK)
            {
                Close();
            }
        }

        private void btnClose_Click(object sender, EventArgs e)
        {
            Close();
        }

    }
}
