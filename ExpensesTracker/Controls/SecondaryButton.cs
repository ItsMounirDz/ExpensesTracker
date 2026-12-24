using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public class SecondaryButton : Button
    {
        private bool hovered;
        private bool pressed;

        public SecondaryButton()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            FlatStyle = FlatStyle.Flat;
            FlatAppearance.BorderSize = 0;
            BackColor = AppTheme.Ivory;
            ForeColor = AppTheme.Evergreen;
            Font = new Font(AppTheme.UiSemiboldFont, 10.5f);
            Cursor = Cursors.Hand;
            UseVisualStyleBackColor = false;
            TabStop = true;
            AccessibleRole = AccessibleRole.PushButton;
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
                Color ringColor = BackColor.GetBrightness() < 0.45f
                    ? Color.FromArgb(190, 255, 255, 255)
                    : Color.FromArgb(150, AppTheme.Evergreen);
                using (Pen ring = new Pen(ringColor, 1.4f))
                using (GraphicsPath ringPath = AppTheme.RoundedRect(new RectangleF(0.8f, 0.8f, w - 1.6f, h - 1.6f), 12.4f))
                {
                    g.DrawPath(ring, ringPath);
                }
            }

            RectangleF fillRect = new RectangleF(3.5f, 3.5f, w - 7f, h - 7f);
            Color fillColor = !Enabled
                ? AppTheme.DisabledSurface
                : pressed && hovered
                    ? Color.FromArgb(0xE1, 0xEA, 0xE5)
                    : hovered
                        ? Color.FromArgb(0xF0, 0xF4, 0xF1)
                        : AppTheme.Surface;
            Color borderColor = !Enabled
                ? Color.FromArgb(0xE4, 0xE0, 0xD7)
                : hovered || pressed
                    ? Color.FromArgb(0xB9, 0xC9, 0xC0)
                    : AppTheme.Line;
            Color textColor = Enabled ? ForeColor : Color.FromArgb(0xA9, 0xB0, 0xAA);

            using (GraphicsPath path = AppTheme.RoundedRect(fillRect, 10f))
            using (SolidBrush fill = new SolidBrush(fillColor))
            using (Pen border = new Pen(borderColor, 1f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            SizeF textSize = AppTheme.Measure(g, Text, Font);
            float textX = (w - textSize.Width) / 2f;
            float textY = (h - textSize.Height) / 2f - 0.5f;
            AppTheme.DrawText(g, Text, Font, textColor, textX, textY);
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
            if (mevent.Button == MouseButtons.Left && Enabled)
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
    }
}
