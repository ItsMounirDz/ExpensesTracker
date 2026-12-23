using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public class PrimaryButton : Button
    {
        private readonly Timer spinnerTimer;
        private bool hovered;
        private bool pressed;
        private bool isLoading;
        private float spinnerAngle;

        public PrimaryButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = AppTheme.Ivory;
            ForeColor = Color.White;
            Font = new Font(AppTheme.UiSemiboldFont, 10.5f);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;

            spinnerTimer = new Timer { Interval = 25 };
            spinnerTimer.Tick += delegate
            {
                spinnerAngle = (spinnerAngle + 14f) % 360f;
                Invalidate();
            };
        }

        public bool IsLoading
        {
            get { return isLoading; }
            set
            {
                if (isLoading == value) return;
                isLoading = value;

                if (isLoading)
                {
                    hovered = false;
                    pressed = false;
                    spinnerTimer.Start();
                }
                else
                {
                    spinnerTimer.Stop();
                }

                Invalidate();
            }
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(BackColor);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(s, s);

            float w = ClientSize.Width / s;
            float h = ClientSize.Height / s;

            if (Focused && Enabled)
            {
                using (Pen ring = new Pen(Color.FromArgb(185, AppTheme.Evergreen), 1.6f))
                using (GraphicsPath ringPath = AppTheme.RoundedRect(new RectangleF(0.8f, 0.8f, w - 1.6f, h - 1.6f), 12.4f))
                {
                    g.DrawPath(ring, ringPath);
                }
            }

            Color fillColor = !Enabled
                ? Color.FromArgb(0x9F, 0xB2, 0xAB)
                : isLoading
                    ? AppTheme.Evergreen
                    : pressed && hovered
                        ? AppTheme.EvergreenPressed
                        : hovered ? AppTheme.EvergreenHover : AppTheme.Evergreen;

            RectangleF fillRect = new RectangleF(3.5f, 3.5f, w - 7f, h - 7f);
            using (GraphicsPath path = AppTheme.RoundedRect(fillRect, 10f))
            using (SolidBrush brush = new SolidBrush(fillColor))
            {
                g.FillPath(brush, path);
            }

            string label = isLoading ? "Signing in\u2026" : Text;
            SizeF textSize = AppTheme.Measure(g, label, Font);
            float textX = (w - textSize.Width) / 2f;
            float textY = (h - textSize.Height) / 2f - 0.5f;
            AppTheme.DrawText(g, label, Font, Color.White, textX, textY);

            if (isLoading)
            {
                float cx = w - 29f;
                float cy = h / 2f;
                float radius = 6.2f;
                using (Pen track = new Pen(Color.FromArgb(46, 255, 255, 255), 1.6f))
                {
                    g.DrawEllipse(track, cx - radius, cy - radius, radius * 2f, radius * 2f);
                }

                using (Pen arc = new Pen(AppTheme.Gold, 2.2f))
                {
                    arc.StartCap = LineCap.Round;
                    arc.EndCap = LineCap.Round;
                    g.DrawArc(arc, cx - radius, cy - radius, radius * 2f, radius * 2f, spinnerAngle, 100f);
                }
            }
            else
            {
                float arrowX = w - 33f + (hovered && Enabled ? 2f : 0f);
                Color arrowColor = Enabled ? Color.FromArgb(0xE6, 0xF0, 0xEB) : Color.FromArgb(0xE4, 0xEA, 0xE6);
                AppTheme.DrawArrowRight(g, arrowX, h / 2f, arrowColor);
            }
        }

        protected override void OnClick(EventArgs e)
        {
            if (isLoading) return;
            base.OnClick(e);
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            hovered = true;
            Invalidate();
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            hovered = false;
            pressed = false;
            Invalidate();
        }

        protected override void OnMouseDown(MouseEventArgs mevent)
        {
            base.OnMouseDown(mevent);
            if (mevent.Button == MouseButtons.Left && Enabled && !isLoading)
            {
                pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs mevent)
        {
            base.OnMouseUp(mevent);
            if (mevent.Button == MouseButtons.Left)
            {
                pressed = false;
                Invalidate();
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                hovered = false;
                pressed = false;
            }
            Invalidate();
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                spinnerTimer.Stop();
                spinnerTimer.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}
