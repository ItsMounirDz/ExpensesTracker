using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public class RoundedComboBox : Control
    {
        private readonly List<object> items = new List<object>();
        private int selectedIndex = -1;
        private bool hovered;
        private bool droppedDown;
        private string placeholderText = string.Empty;
        private DropDownPopup dropDown;

        public RoundedComboBox()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = AppTheme.Surface;
            Font = new Font(AppTheme.UiFont, 10.5f);
            ForeColor = AppTheme.Ink;
            Cursor = Cursors.Hand;
            TabStop = true;
            AccessibleRole = AccessibleRole.ComboBox;
        }

        public event EventHandler SelectedIndexChanged;

        [DesignerSerializationVisibility(DesignerSerializationVisibility.Content)]
        public List<object> Items
        {
            get { return items; }
        }

        public string PlaceholderText
        {
            get { return placeholderText; }
            set
            {
                placeholderText = value ?? string.Empty;
                Invalidate();
            }
        }

        public int SelectedIndex
        {
            get { return selectedIndex; }
            set
            {
                if (value < -1 || value >= items.Count)
                {
                    throw new ArgumentOutOfRangeException("value");
                }

                if (selectedIndex == value) return;
                selectedIndex = value;
                Invalidate();

                EventHandler handler = SelectedIndexChanged;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        public object SelectedItem
        {
            get
            {
                if (selectedIndex < 0 || selectedIndex >= items.Count) return null;
                return items[selectedIndex];
            }
            set
            {
                SelectedIndex = items.IndexOf(value);
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(BackColor);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.ScaleTransform(s, s);

            float w = ClientSize.Width / s;
            float h = ClientSize.Height / s;
            RectangleF outer = new RectangleF(2f, 2f, w - 4f, h - 4f);
            bool active = Enabled && (Focused || droppedDown);

            if (active)
            {
                using (Pen halo = new Pen(Color.FromArgb(38, AppTheme.Evergreen), 3f))
                using (GraphicsPath haloPath = AppTheme.RoundedRect(new RectangleF(0.8f, 0.8f, w - 1.6f, h - 1.6f), 11.2f))
                {
                    g.DrawPath(halo, haloPath);
                }
            }

            Color border = !Enabled
                ? Color.FromArgb(0xE4, 0xE0, 0xD7)
                : active
                    ? AppTheme.Evergreen
                    : hovered ? AppTheme.LineHover : AppTheme.Line;
            float borderWidth = active && Enabled ? 1.6f : 1.1f;

            using (GraphicsPath path = AppTheme.RoundedRect(outer, 10f))
            using (SolidBrush fill = new SolidBrush(Enabled ? AppTheme.Surface : AppTheme.DisabledSurface))
            using (Pen pen = new Pen(border, borderWidth))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            bool hasSelection = selectedIndex >= 0 && selectedIndex < items.Count;
            string label = hasSelection ? Convert.ToString(items[selectedIndex]) : placeholderText;
            Color textColor = !Enabled
                ? Color.FromArgb(0xA9, 0xB0, 0xAA)
                : hasSelection ? ForeColor : AppTheme.Muted;

            SizeF textSize = AppTheme.Measure(g, label, Font);
            float textX = 16f;
            float textY = (h - textSize.Height) / 2f - 0.5f;
            AppTheme.DrawText(g, label, Font, textColor, textX, textY);

            float cx = w - 22f;
            float cy = h / 2f;
            Color chevronColor = !Enabled
                ? Color.FromArgb(0xB6, 0xBD, 0xB8)
                : active ? AppTheme.Evergreen : AppTheme.IconMuted;

            using (Pen chevron = new Pen(chevronColor, 1.6f))
            {
                chevron.StartCap = LineCap.Round;
                chevron.EndCap = LineCap.Round;
                chevron.LineJoin = LineJoin.Round;

                if (droppedDown)
                {
                    g.DrawLines(chevron, new[]
                    {
                        new PointF(cx - 4.2f, cy + 2.1f),
                        new PointF(cx, cy - 2.2f),
                        new PointF(cx + 4.2f, cy + 2.1f)
                    });
                }
                else
                {
                    g.DrawLines(chevron, new[]
                    {
                        new PointF(cx - 4.2f, cy - 2.1f),
                        new PointF(cx, cy + 2.2f),
                        new PointF(cx + 4.2f, cy - 2.1f)
                    });
                }
            }
        }

        protected override bool IsInputKey(Keys keyData)
        {
            Keys code = keyData & Keys.KeyCode;
            if (code == Keys.Up || code == Keys.Down || code == Keys.Enter ||
                code == Keys.Escape || code == Keys.Space)
            {
                return true;
            }

            return base.IsInputKey(keyData);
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

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled)
            {
                Focus();
                if (droppedDown)
                {
                    HideDropDown();
                }
                else
                {
                    ShowDropDown();
                }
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
            Invalidate();
        }

        protected override void OnKeyDown(KeyEventArgs e)
        {
            base.OnKeyDown(e);
            if (!Enabled) return;

            if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up ||
                e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
            {
                ShowDropDown();
                e.Handled = true;
                e.SuppressKeyPress = true;
            }
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            if (!Enabled)
            {
                hovered = false;
                HideDropDown();
            }
            Invalidate();
        }

        protected override void OnFontChanged(EventArgs e)
        {
            base.OnFontChanged(e);
            Invalidate();
        }

        protected override void OnBackColorChanged(EventArgs e)
        {
            base.OnBackColorChanged(e);
            Invalidate();
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing && dropDown != null)
            {
                DropDownPopup popup = dropDown;
                dropDown = null;
                popup.Close();
                popup.Dispose();
            }
            base.Dispose(disposing);
        }

        private void ShowDropDown()
        {
            if (dropDown != null || !Enabled || items.Count == 0) return;

            droppedDown = true;
            Invalidate();

            DropDownPopup popup = new DropDownPopup(this, items, selectedIndex);
            dropDown = popup;
            popup.FormClosed += delegate
            {
                int chosen = popup.ChosenIndex;
                if (ReferenceEquals(dropDown, popup))
                {
                    dropDown = null;
                    droppedDown = false;
                }

                Invalidate();

                if (chosen >= 0 && !IsDisposed)
                {
                    SelectedIndex = chosen;
                    if (CanFocus) Focus();
                }
            };

            popup.ShowPopup();
        }

        private void HideDropDown()
        {
            if (dropDown == null) return;
            dropDown.Close();
        }

        private sealed class DropDownPopup : Form
        {
            private const float RowHeight = 38f;
            private const float PadY = 6f;

            private readonly RoundedComboBox owner;
            private readonly List<object> entries;
            private readonly Font semiboldFont;
            private int hoveredIndex = -1;
            private int selectedIndex;

            public DropDownPopup(RoundedComboBox owner, List<object> items, int selectedIndex)
            {
                this.owner = owner;
                entries = new List<object>(items);
                this.selectedIndex = selectedIndex;
                semiboldFont = new Font(AppTheme.UiSemiboldFont, owner.Font.Size);

                AutoScaleMode = AutoScaleMode.None;
                BackColor = AppTheme.Surface;
                DoubleBuffered = true;
                FormBorderStyle = FormBorderStyle.None;
                KeyPreview = true;
                ShowInTaskbar = false;
                StartPosition = FormStartPosition.Manual;

                float s = AppTheme.Scale(owner);
                int width = owner.Width;
                int height = (int)Math.Ceiling((entries.Count * RowHeight + PadY * 2f) * s);
                ClientSize = new Size(width, height);
            }

            public int ChosenIndex { get; private set; }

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

                ApplyRoundedRegion();
            }

            protected override void OnResize(EventArgs e)
            {
                base.OnResize(e);
                ApplyRoundedRegion();
            }

            protected override void OnPaint(PaintEventArgs e)
            {
                Graphics g = e.Graphics;
                g.Clear(AppTheme.Surface);

                float s = AppTheme.Scale(this);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                g.PixelOffsetMode = PixelOffsetMode.HighQuality;
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                g.ScaleTransform(s, s);

                float w = ClientSize.Width / s;
                float h = ClientSize.Height / s;

                for (int i = 0; i < entries.Count; i++)
                {
                    float rowY = PadY + i * RowHeight;
                    RectangleF row = new RectangleF(6f, rowY, w - 12f, RowHeight);
                    bool isHovered = i == hoveredIndex;
                    bool isSelected = i == selectedIndex;

                    if (isHovered || isSelected)
                    {
                        Color tint = isHovered
                            ? Color.FromArgb(0xE6, 0xEF, 0xE9)
                            : Color.FromArgb(0xF0, 0xF5, 0xF2);

                        using (GraphicsPath rowPath = AppTheme.RoundedRect(row, 8f))
                        using (SolidBrush rowFill = new SolidBrush(tint))
                        {
                            g.FillPath(rowFill, rowPath);
                        }
                    }

                    Font itemFont = isHovered || isSelected ? semiboldFont : Font;
                    Color itemColor = isHovered || isSelected ? AppTheme.Evergreen : AppTheme.Ink;
                    string text = Convert.ToString(entries[i]);
                    SizeF size = AppTheme.Measure(g, text, itemFont);
                    float textY = rowY + (RowHeight - size.Height) / 2f - 0.5f;
                    AppTheme.DrawText(g, text, itemFont, itemColor, 16f, textY);

                    if (isSelected)
                    {
                        float cy = rowY + RowHeight / 2f;
                        float rx = row.Right - 22f;
                        using (Pen check = new Pen(AppTheme.Evergreen, 1.8f))
                        {
                            check.StartCap = LineCap.Round;
                            check.EndCap = LineCap.Round;
                            check.LineJoin = LineJoin.Round;
                            g.DrawLines(check, new[]
                            {
                                new PointF(rx - 5f, cy + 0.5f),
                                new PointF(rx - 1.5f, cy + 3.8f),
                                new PointF(rx + 5f, cy - 3.4f)
                            });
                        }
                    }
                }

                using (GraphicsPath border = AppTheme.RoundedRect(new RectangleF(0.5f, 0.5f, w - 1f, h - 1f), 10f))
                using (Pen borderPen = new Pen(AppTheme.Line, 1f))
                {
                    g.DrawPath(borderPen, border);
                }
            }

            protected override void OnMouseMove(MouseEventArgs e)
            {
                base.OnMouseMove(e);
                int row = RowFromPoint(e.Location);
                if (row != hoveredIndex)
                {
                    hoveredIndex = row;
                    Invalidate();
                }
            }

            protected override void OnMouseLeave(EventArgs e)
            {
                base.OnMouseLeave(e);
                if (hoveredIndex != -1)
                {
                    hoveredIndex = -1;
                    Invalidate();
                }
            }

            protected override void OnMouseDown(MouseEventArgs e)
            {
                base.OnMouseDown(e);
                if (e.Button != MouseButtons.Left) return;

                int row = RowFromPoint(e.Location);
                if (row >= 0) ChooseRow(row);
            }

            protected override void OnKeyDown(KeyEventArgs e)
            {
                base.OnKeyDown(e);
                if (entries.Count == 0) return;

                if (e.KeyCode == Keys.Escape)
                {
                    Close();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (e.KeyCode == Keys.Enter || e.KeyCode == Keys.Space)
                {
                    int row = hoveredIndex >= 0 ? hoveredIndex : selectedIndex;
                    if (row < 0) row = 0;
                    if (row >= 0 && row < entries.Count) ChooseRow(row);
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                    return;
                }

                if (e.KeyCode == Keys.Down || e.KeyCode == Keys.Up)
                {
                    int step = e.KeyCode == Keys.Down ? 1 : -1;
                    int start = hoveredIndex >= 0 ? hoveredIndex : selectedIndex;
                    int next = start < 0 ? (step > 0 ? 0 : entries.Count - 1) : (start + step + entries.Count) % entries.Count;
                    hoveredIndex = next;
                    Invalidate();
                    e.Handled = true;
                    e.SuppressKeyPress = true;
                }
            }

            protected override bool ProcessDialogKey(Keys keyData)
            {
                if (keyData == Keys.Tab || keyData == (Keys.Shift | Keys.Tab))
                {
                    Close();
                    return true;
                }

                return base.ProcessDialogKey(keyData);
            }

            protected override void OnDeactivate(EventArgs e)
            {
                base.OnDeactivate(e);
                if (!IsDisposed) Close();
            }

            protected override void Dispose(bool disposing)
            {
                if (disposing)
                {
                    semiboldFont.Dispose();
                }
                base.Dispose(disposing);
            }

            public void ShowPopup()
            {
                Point ownerTop = owner.PointToScreen(Point.Empty);
                Point below = owner.PointToScreen(new Point(0, owner.Height + 4));
                Rectangle area = Screen.FromControl(owner).WorkingArea;

                int x = below.X;
                if (x + Width > area.Right) x = area.Right - Width;
                if (x < area.Left) x = area.Left;

                int y = below.Y;
                if (y + Height > area.Bottom) y = ownerTop.Y - Height - 4;
                if (y < area.Top) y = area.Top;

                Location = new Point(x, y);
                Show(owner);
                Activate();
            }

            private int RowFromPoint(Point point)
            {
                float s = AppTheme.Scale(this);
                if (s <= 0f) return -1;

                float logicalY = point.Y / s;
                int index = (int)Math.Floor((logicalY - PadY) / RowHeight);
                if (index < 0 || index >= entries.Count) return -1;
                return index;
            }

            private void ChooseRow(int index)
            {
                ChosenIndex = index;
                Close();
            }

            private void ApplyRoundedRegion()
            {
                if (ClientSize.Width <= 0 || ClientSize.Height <= 0) return;

                float s = AppTheme.Scale(this);
                using (GraphicsPath path = AppTheme.RoundedRect(new RectangleF(0f, 0f, ClientSize.Width, ClientSize.Height), 10f * s))
                {
                    Region oldRegion = Region;
                    Region = new Region(path);
                    if (oldRegion != null) oldRegion.Dispose();
                }
            }
        }
    }
}
