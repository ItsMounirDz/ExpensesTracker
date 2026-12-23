using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public enum IconGlyph
    {
        Close,
        Eye,
        EyeOff
    }

    public class IconButton : Control
    {
        private readonly int logicalSize;
        private IconGlyph glyph;
        private bool hovered;
        private bool pressed;
        private Color hoverFill;
        private Color pressedFill;

        public IconButton() : this(IconGlyph.Close, 36)
        {
        }

        public IconButton(IconGlyph glyph, int logicalSize = 36)
        {
            this.glyph = glyph;
            this.logicalSize = logicalSize;

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor | ControlStyles.Selectable |
                     ControlStyles.StandardClick, true);
            SetStyle(ControlStyles.StandardDoubleClick, false);

            TabStop = true;
            Cursor = Cursors.Hand;
            BackColor = AppTheme.Ivory;
            Font = new Font(AppTheme.UiFont, 9f);
            hoverFill = Color.FromArgb(0xEC, 0xE7, 0xDC);
            pressedFill = Color.FromArgb(0xE2, 0xDC, 0xCF);
            AccessibleRole = AccessibleRole.PushButton;
        }

        public IconGlyph Glyph
        {
            get { return glyph; }
            set
            {
                if (glyph == value) return;
                glyph = value;
                Invalidate();
            }
        }

        public Color HoverFill
        {
            get { return hoverFill; }
            set
            {
                hoverFill = value;
                Invalidate();
            }
        }

        public Color PressedFill
        {
            get { return pressedFill; }
            set
            {
                pressedFill = value;
                Invalidate();
            }
        }

        /// <summary>
        /// True when the most recent click was triggered by Space or Enter
        /// rather than by the mouse.
        /// </summary>
        public bool LastInteractionWasKeyboard { get; private set; }

        protected override bool IsInputKey(Keys keyData)
        {
            if (keyData == Keys.Enter || keyData == Keys.Space) return true;
            return base.IsInputKey(keyData);
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(s, s);

            float size = logicalSize;
            RectangleF full = new RectangleF(0.6f, 0.6f, size - 1.2f, size - 1.2f);
            bool active = Enabled && (hovered || pressed || Focused);

            if (active)
            {
                Color fill = pressed ? pressedFill : hoverFill;
                using (GraphicsPath path = AppTheme.RoundedRect(full, full.Width / 2f))
                using (SolidBrush brush = new SolidBrush(fill))
                {
                    g.FillPath(brush, path);
                }
            }

            if (Focused)
            {
                using (Pen ring = new Pen(Color.FromArgb(170, AppTheme.Evergreen), 1.5f))
                using (GraphicsPath path = AppTheme.RoundedRect(new RectangleF(1.2f, 1.2f, size - 2.4f, size - 2.4f), (size - 2.4f) / 2f))
                {
                    g.DrawPath(ring, path);
                }
            }

            Color foreground = !Enabled
                ? Color.FromArgb(0xBC, 0xC2, 0xBD)
                : (hovered || pressed || Focused) ? AppTheme.Ink : AppTheme.IconMuted;

            float ix = (size - 16f) / 2f;
            float iy = (size - 16f) / 2f;

            if (glyph == IconGlyph.Close)
            {
                AppTheme.DrawCloseIcon(g, ix, iy, foreground);
            }
            else
            {
                AppTheme.DrawEyeIcon(g, ix, iy, foreground, glyph == IconGlyph.EyeOff);
            }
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                LastInteractionWasKeyboard = false;
                Focus();
                pressed = true;
                Invalidate();
            }
        }

        protected override void OnMouseUp(MouseEventArgs e)
        {
            base.OnMouseUp(e);
            if (e.Button == MouseButtons.Left)
            {
                pressed = false;
                Invalidate();
            }
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LastInteractionWasKeyboard = true;
                pressed = true;
                Invalidate();
            }
        }

        protected override void OnKeyUp(KeyEventArgs e)
        {
            base.OnKeyUp(e);
            if (pressed && Enabled && (e.KeyCode == Keys.Space || e.KeyCode == Keys.Enter))
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                LastInteractionWasKeyboard = true;
                pressed = false;
                Invalidate();
                OnClick(EventArgs.Empty);
            }
        }

        protected override void OnGotFocus(EventArgs e)
        {
            base.OnGotFocus(e);
            Invalidate();
        }

        protected override void OnLostFocus(EventArgs e)
        {
            base.OnLostFocus(e);
            pressed = false;
            Invalidate();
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
    }
}
