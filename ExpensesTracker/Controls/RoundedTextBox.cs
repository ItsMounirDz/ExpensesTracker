using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public enum FieldIcon
    {
        None,
        User,
        Lock
    }

    public class RoundedTextBox : Control
    {
        private readonly TextBox inner;
        private readonly IconButton eyeButton;
        private readonly FieldIcon icon;
        private readonly bool isPassword;
        private bool hasError;
        private bool hovered;
        private bool showPassword;
        private string placeholder;

        public RoundedTextBox(FieldIcon icon, bool isPassword)
        {
            this.icon = icon;
            this.isPassword = isPassword;

            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw |
                     ControlStyles.SupportsTransparentBackColor, true);

            BackColor = AppTheme.Ivory;
            Font = new Font(AppTheme.UiFont, 10.5f);
            TabStop = false;

            inner = new TextBox
            {
                BorderStyle = BorderStyle.None,
                BackColor = AppTheme.Surface,
                ForeColor = AppTheme.Ink,
                Font = new Font(AppTheme.UiFont, 10.5f),
                TabIndex = 0,
                TabStop = true,
                MaxLength = isPassword ? 128 : 64,
                ShortcutsEnabled = true,
                UseSystemPasswordChar = isPassword
            };

            inner.Enter += delegate { OnFocusStateChanged(); CapsLockChanged?.Invoke(this, EventArgs.Empty); };
            inner.HandleCreated += delegate { ApplyCueBanner(); };
            inner.Leave += delegate { OnFocusStateChanged(); CapsLockChanged?.Invoke(this, EventArgs.Empty); };
            inner.MouseEnter += delegate { SetHovered(true); };
            inner.MouseLeave += delegate { SetHovered(false); };
            inner.TextChanged += delegate { OnTextChanged(EventArgs.Empty); };
            inner.KeyDown += OnInnerKeyDown;
            inner.KeyUp += delegate { CapsLockChanged?.Invoke(this, EventArgs.Empty); };
            Controls.Add(inner);

            if (isPassword)
            {
                eyeButton = new IconButton(IconGlyph.EyeOff, 32)
                {
                    BackColor = AppTheme.Surface,
                    HoverFill = Color.FromArgb(0xF2, 0xF0, 0xE9),
                    PressedFill = Color.FromArgb(0xE9, 0xE6, 0xDD),
                    TabIndex = 1,
                    AccessibleName = "Show password"
                };
                eyeButton.GotFocus += delegate { Invalidate(); };
                eyeButton.LostFocus += delegate { Invalidate(); };
                eyeButton.Click += delegate { TogglePasswordVisibility(!eyeButton.LastInteractionWasKeyboard); };
                Controls.Add(eyeButton);
            }
        }

        public event EventHandler SubmitRequested;

        public event EventHandler CapsLockChanged;

        public override string Text
        {
            get { return inner == null ? string.Empty : inner.Text; }
            set { if (inner != null) inner.Text = value ?? string.Empty; }
        }

        public string InputAccessibleName
        {
            get { return inner.AccessibleName; }
            set { inner.AccessibleName = value; }
        }

        public string PlaceholderText
        {
            get { return placeholder; }
            set
            {
                placeholder = value ?? string.Empty;
                ApplyCueBanner();
            }
        }

        public bool HasError
        {
            get { return hasError; }
            set
            {
                if (hasError == value) return;
                hasError = value;
                Invalidate();
            }
        }

        public bool IsCapsLockOn
        {
            get { return IsKeyLocked(Keys.CapsLock); }
        }

        public bool ContainsInputFocus
        {
            get { return inner.Focused || (eyeButton != null && eyeButton.Focused); }
        }

        public void FocusInput()
        {
            if (inner.CanFocus) inner.Focus();
        }

        public void SelectAllInput()
        {
            inner.SelectAll();
        }

        protected override void OnHandleCreated(EventArgs e)
        {
            base.OnHandleCreated(e);
            ApplyCueBanner();
        }

        protected override void OnLayout(LayoutEventArgs e)
        {
            base.OnLayout(e);
            LayoutChildren();
        }

        protected override void OnResize(EventArgs e)
        {
            base.OnResize(e);
            LayoutChildren();
        }

        protected override void OnEnabledChanged(EventArgs e)
        {
            base.OnEnabledChanged(e);
            UpdateChildSurfaces();
            Invalidate();
        }

        protected override void OnMouseEnter(EventArgs e)
        {
            base.OnMouseEnter(e);
            SetHovered(true);
        }

        protected override void OnMouseLeave(EventArgs e)
        {
            base.OnMouseLeave(e);
            SetHovered(false);
        }

        protected override void OnMouseDown(MouseEventArgs e)
        {
            base.OnMouseDown(e);
            if (e.Button == MouseButtons.Left && Enabled) inner.Focus();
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
            bool focused = Enabled && ContainsInputFocus;

            if (focused)
            {
                using (Pen halo = new Pen(Color.FromArgb(38, AppTheme.Evergreen), 3f))
                using (GraphicsPath haloPath = AppTheme.RoundedRect(new RectangleF(0.8f, 0.8f, w - 1.6f, h - 1.6f), 11.2f))
                {
                    g.DrawPath(halo, haloPath);
                }
            }

            Color border = !Enabled
                ? Color.FromArgb(0xE4, 0xE0, 0xD7)
                : hasError
                    ? AppTheme.BrickRed
                    : focused
                        ? AppTheme.Evergreen
                        : hovered ? AppTheme.LineHover : AppTheme.Line;
            float borderWidth = (focused || hasError) && Enabled ? 1.6f : 1.1f;

            using (GraphicsPath path = AppTheme.RoundedRect(outer, 10f))
            using (SolidBrush fill = new SolidBrush(Enabled ? AppTheme.Surface : AppTheme.DisabledSurface))
            using (Pen pen = new Pen(border, borderWidth))
            {
                g.FillPath(fill, path);
                g.DrawPath(pen, path);
            }

            Color iconColor = !Enabled
                ? Color.FromArgb(0xB6, 0xBD, 0xB8)
                : hasError
                    ? AppTheme.BrickRed
                    : focused ? AppTheme.Evergreen : AppTheme.IconMuted;

            float iy = (h - 16f) / 2f;
            if (icon == FieldIcon.User)
            {
                AppTheme.DrawUserIcon(g, 17f, iy, iconColor);
            }
            else if (icon == FieldIcon.Lock)
            {
                AppTheme.DrawLockIcon(g, 17f, iy, iconColor);
            }
        }

        private void OnInnerKeyDown(object sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter)
            {
                e.Handled = true;
                e.SuppressKeyPress = true;
                EventHandler handler = SubmitRequested;
                if (handler != null) handler(this, EventArgs.Empty);
            }
        }

        private void OnFocusStateChanged()
        {
            Invalidate();
        }

        private void SetHovered(bool value)
        {
            if (hovered == value) return;
            hovered = value;
            Invalidate();
        }

        private void TogglePasswordVisibility(bool returnFocusToInput)
        {
            if (eyeButton == null || !Enabled) return;

            showPassword = !showPassword;
            int start = inner.SelectionStart;
            int length = inner.SelectionLength;
            inner.UseSystemPasswordChar = !showPassword;
            inner.Select(start, length);

            // Open eye = password is visible; slashed eye = password is hidden.
            eyeButton.Glyph = showPassword ? IconGlyph.Eye : IconGlyph.EyeOff;
            eyeButton.AccessibleName = showPassword ? "Hide password" : "Show password";
            if (returnFocusToInput) inner.Focus();
            Invalidate();
        }

        private void UpdateChildSurfaces()
        {
            Color surface = Enabled ? AppTheme.Surface : AppTheme.DisabledSurface;
            if (inner != null) inner.BackColor = surface;
            if (eyeButton != null) eyeButton.BackColor = surface;
        }

        private void ApplyCueBanner()
        {
            if (inner != null && inner.IsHandleCreated && !string.IsNullOrEmpty(placeholder))
            {
                NativeMethods.SendMessage(inner.Handle, NativeMethods.EM_SETCUEBANNER, (IntPtr)1, placeholder);
            }
        }

        private void LayoutChildren()
        {
            if (inner == null) return;

            float s = AppTheme.Scale(this);
            if (s <= 0f) return;

            float w = ClientSize.Width / s;
            float h = ClientSize.Height / s;

            int prefHeight = inner.PreferredHeight;
            float innerLogicalHeight = prefHeight / s;
            int x = (int)Math.Round(44f * s);
            int y = (int)Math.Round(((h - innerLogicalHeight) / 2f) * s);
            float rightPad = isPassword ? 46f : 14f;
            int width = (int)Math.Round((w - 44f - rightPad) * s);
            inner.SetBounds(x, y, Math.Max(10, width), prefHeight);

            if (eyeButton != null)
            {
                int es = (int)Math.Round(32f * s);
                int ex = (int)Math.Round((w - 6f - 32f) * s);
                int ey = (int)Math.Round(((h - 32f) / 2f) * s);
                eyeButton.SetBounds(ex, ey, es, es);
            }
        }
    }
}
