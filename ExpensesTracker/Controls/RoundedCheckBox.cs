using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public class RoundedCheckBox : CheckBox
    {
        private bool hovered;

        public RoundedCheckBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            AutoSize = false;
            BackColor = AppTheme.Ivory;
            ForeColor = AppTheme.LabelInk;
            Font = new Font(AppTheme.UiFont, 9.5f);
            Cursor = Cursors.Hand;

            CheckedChanged += delegate { Invalidate(); };
        }

        protected override void OnPaint(PaintEventArgs pevent)
        {
            Graphics g = pevent.Graphics;
            g.Clear(BackColor);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = System.Drawing.Text.TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(s, s);

            float width = ClientSize.Width / s;
            float height = ClientSize.Height / s;
            float boxSize = 20f;
            float boxX = 3f;
            float boxY = (height - boxSize) / 2f;
            RectangleF box = new RectangleF(boxX, boxY, boxSize, boxSize);

            if (Focused)
            {
                using (Pen ring = new Pen(Color.FromArgb(120, AppTheme.Evergreen), 1.5f))
                using (GraphicsPath ringPath = AppTheme.RoundedRect(new RectangleF(boxX - 2.6f, boxY - 2.6f, boxSize + 5.2f, boxSize + 5.2f), 8.6f))
                {
                    g.DrawPath(ring, ringPath);
                }
            }

            Color fillColor;
            Color borderColor;
            if (Checked)
            {
                fillColor = Enabled ? (hovered ? AppTheme.EvergreenHover : AppTheme.Evergreen) : Color.FromArgb(0xA9, 0xB7, 0xB1);
                borderColor = fillColor;
            }
            else
            {
                fillColor = Enabled ? AppTheme.Surface : AppTheme.DisabledSurface;
                borderColor = !Enabled ? AppTheme.Line : hovered ? Color.FromArgb(0xA8, 0xA2, 0x96) : Color.FromArgb(0xC9, 0xC4, 0xB8);
            }

            using (GraphicsPath path = AppTheme.RoundedRect(box, 6f))
            using (SolidBrush fill = new SolidBrush(fillColor))
            using (Pen border = new Pen(borderColor, 1.2f))
            {
                g.FillPath(fill, path);
                g.DrawPath(border, path);
            }

            if (Checked)
            {
                AppTheme.DrawCheck(g, boxX, boxY, Color.FromArgb(0xF7, 0xF4, 0xED));
            }

            Color textColor = Enabled ? ForeColor : Color.FromArgb(0x9A, 0xA4, 0x9E);
            SizeF textSize = AppTheme.Measure(g, Text, Font);
            float textX = 33f;
            float textY = (height - textSize.Height) / 2f;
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

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            Invalidate();
        }
    }
}
