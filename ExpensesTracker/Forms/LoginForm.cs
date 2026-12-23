using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Threading.Tasks;
using System.Windows.Forms;
using ExpensesTracker.Controls;
using ExpensesTracker.UI;

namespace ExpensesTracker
{
    public partial class LoginForm : Form
    {
        private enum BannerKind
        {
            Error,
            Info
        }

        private const float BannerTop = 192f;
        private const float BannerWidth = 360f;
        private const float BannerTextX = 562f;
        private const float BannerTextWidth = 304f;
        private const float BannerLineHeight = 17f;

        private readonly float scale;
        private BrandPanel brandPanel;
        private IconButton closeButton;
        private Label headingLabel;
        private Label subtitleLabel;
        private Label usernameLabel;
        private Label usernameHintLabel;
        private Label passwordLabel;
        private Label passwordHintLabel;
        private RoundedTextBox usernameBox;
        private RoundedTextBox passwordBox;
        private RoundedCheckBox rememberCheck;
        private PrimaryButton signInButton;

        private bool bannerVisible;
        private BannerKind bannerKind;
        private string bannerText = string.Empty;
        private float bannerHeight = 46f;
        private float bannerShift = 54f;
        private bool isBusy;

        public LoginForm()
        {
            InitializeComponent();

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                scale = g.DpiX / 96f;
            }

            ClientSize = new Size(S(980f), S(640f));
            MinimumSize = ClientSize;
            MaximumSize = ClientSize;

            try
            {
                Icon = AppTheme.CreateAppIcon();
            }
            catch
            {
                // The default window icon is fine if GDI+ cannot create one.
            }

            BuildUi();
            ArrangeControls();
            WireEvents();
        }

        /// <summary>
        /// Optional authentication hook. Return null or an empty string on success,
        /// or a short message to show in the error banner.
        /// </summary>
        public Func<string, string, bool, Task<string>> SignInHandler { get; set; }

        protected override CreateParams CreateParams
        {
            get
            {
                CreateParams cp = base.CreateParams;
                cp.ClassStyle |= 0x20000; // CS_DROPSHADOW
                return cp;
            }
        }

        private int S(float logical)
        {
            return (int)Math.Round(logical * scale);
        }

        private void BuildUi()
        {
            brandPanel = new BrandPanel { TabStop = false };

            closeButton = new IconButton(IconGlyph.Close, 36)
            {
                AccessibleName = "Close",
                TabIndex = 4,
                BackColor = AppTheme.Ivory
            };

            headingLabel = MakeLabel("Welcome back.", new Font(AppTheme.DisplayFont, 27f, FontStyle.Bold), AppTheme.Ink);
            subtitleLabel = MakeLabel("Sign in to pick up where you left off.", new Font(AppTheme.UiFont, 10f), AppTheme.Muted);

            Font labelFont = new Font(AppTheme.UiSemiboldFont, 9f);
            usernameLabel = MakeLabel("Username", labelFont, AppTheme.LabelInk);
            passwordLabel = MakeLabel("Password", labelFont, AppTheme.LabelInk);

            Font hintFont = new Font(AppTheme.UiFont, 8.75f);
            usernameHintLabel = MakeHintLabel(hintFont);
            passwordHintLabel = MakeHintLabel(hintFont);

            usernameBox = new RoundedTextBox(FieldIcon.User, false)
            {
                PlaceholderText = "Enter your username",
                TabIndex = 0,
                AccessibleName = "Username",
                InputAccessibleName = "Username"
            };

            passwordBox = new RoundedTextBox(FieldIcon.Lock, true)
            {
                PlaceholderText = "Enter your password",
                TabIndex = 1,
                AccessibleName = "Password",
                InputAccessibleName = "Password"
            };

            rememberCheck = new RoundedCheckBox
            {
                Text = "Keep me signed in",
                TabIndex = 2
            };

            signInButton = new PrimaryButton
            {
                Text = "Sign in",
                AccessibleName = "Sign in",
                TabIndex = 3
            };

            AcceptButton = signInButton;

            Controls.Add(brandPanel);
            Controls.Add(headingLabel);
            Controls.Add(subtitleLabel);
            Controls.Add(usernameLabel);
            Controls.Add(usernameBox);
            Controls.Add(usernameHintLabel);
            Controls.Add(passwordLabel);
            Controls.Add(passwordBox);
            Controls.Add(passwordHintLabel);
            Controls.Add(rememberCheck);
            Controls.Add(signInButton);
            Controls.Add(closeButton);
        }

        private static Label MakeLabel(string text, Font font, Color color)
        {
            return new Label
            {
                AutoSize = true,
                Text = text,
                Font = font,
                ForeColor = color,
                BackColor = AppTheme.Ivory,
                UseMnemonic = false,
                TabStop = false
            };
        }

        private static Label MakeHintLabel(Font font)
        {
            return new Label
            {
                AutoSize = false,
                Text = string.Empty,
                Font = font,
                ForeColor = AppTheme.BrickRed,
                BackColor = AppTheme.Ivory,
                TextAlign = ContentAlignment.MiddleLeft,
                UseMnemonic = false,
                TabStop = false
            };
        }

        private void ArrangeControls()
        {
            brandPanel.Bounds = new Rectangle(0, 0, S(420f), S(640f));
            closeButton.Bounds = new Rectangle(S(924f), S(18f), S(36f), S(36f));

            int x = S(520f);
            float shift = bannerVisible ? bannerShift : 0f;

            headingLabel.Location = new Point(x, S(112f));
            subtitleLabel.Location = new Point(x, S(163f));

            usernameLabel.Location = new Point(x, S(214f + shift));
            usernameBox.Bounds = new Rectangle(x, S(236f + shift), S(360f), S(48f));
            usernameHintLabel.Bounds = new Rectangle(x, S(288f + shift), S(360f), S(18f));

            passwordLabel.Location = new Point(x, S(312f + shift));
            passwordBox.Bounds = new Rectangle(x, S(334f + shift), S(360f), S(48f));
            passwordHintLabel.Bounds = new Rectangle(x, S(386f + shift), S(360f), S(18f));

            rememberCheck.Bounds = new Rectangle(x, S(410f + shift), S(230f), S(28f));
            signInButton.Bounds = new Rectangle(x, S(454f + shift), S(360f), S(54f));
        }

        private void WireEvents()
        {
            closeButton.Click += delegate
            {
                if (!isBusy) Close();
            };

            signInButton.Click += async delegate { await SubmitAsync(); };
            usernameBox.SubmitRequested += async delegate { await SubmitAsync(); };
            passwordBox.SubmitRequested += async delegate { await SubmitAsync(); };

            usernameBox.TextChanged += delegate
            {
                if (usernameBox.HasError)
                {
                    usernameBox.HasError = false;
                    usernameHintLabel.Text = string.Empty;
                }
                HideBanner();
            };

            passwordBox.TextChanged += delegate
            {
                if (passwordBox.HasError)
                {
                    passwordBox.HasError = false;
                    passwordHintLabel.Text = string.Empty;
                    UpdatePasswordHint();
                }
                HideBanner();
            };

            passwordBox.CapsLockChanged += delegate { UpdatePasswordHint(); };

            Control[] dragSurfaces =
            {
                brandPanel, headingLabel, subtitleLabel, usernameLabel, passwordLabel,
                usernameHintLabel, passwordHintLabel
            };
            foreach (Control surface in dragSurfaces)
            {
                surface.MouseDown += OnDragAreaMouseDown;
            }
            MouseDown += OnDragAreaMouseDown;

            Shown += delegate { usernameBox.FocusInput(); };
        }

        private void OnDragAreaMouseDown(object sender, MouseEventArgs e)
        {
            if (e.Button != MouseButtons.Left) return;

            NativeMethods.ReleaseCapture();
            NativeMethods.SendMessage(Handle, NativeMethods.WM_NCLBUTTONDOWN, (IntPtr)NativeMethods.HTCAPTION, IntPtr.Zero);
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

        protected override void OnKeyDown(KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Escape && !isBusy)
            {
                e.Handled = true;
                Close();
                return;
            }

            base.OnKeyDown(e);
        }

        protected override void OnPaintBackground(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(AppTheme.Ivory);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(scale, scale);

            using (Pen arcPen = new Pen(Color.FromArgb(0xEC, 0xE6, 0xDA), 1.2f))
            {
                float[] radii = { 160f, 240f, 320f };
                foreach (float radius in radii)
                {
                    g.DrawEllipse(arcPen, 1100f - radius, -80f - radius, radius * 2f, radius * 2f);
                }
            }
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            base.OnPaint(e);
            if (!bannerVisible) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.ScaleTransform(scale, scale);

            bool error = bannerKind == BannerKind.Error;
            RectangleF rect = new RectangleF(520f, BannerTop, BannerWidth, bannerHeight);
            Color fill = error ? Color.FromArgb(0xFB, 0xEA, 0xE6) : Color.FromArgb(0xF3, 0xEF, 0xE3);
            Color border = error ? Color.FromArgb(0xF0, 0xD2, 0xCB) : Color.FromArgb(0xE6, 0xDD, 0xC7);
            Color accent = error ? AppTheme.BrickRed : Color.FromArgb(0x7A, 0x5E, 0x1B);
            Color iconFill = error ? Color.FromArgb(0xF3, 0xD5, 0xCE) : Color.FromArgb(0xE9, 0xDE, 0xC5);
            Color textColor = error ? Color.FromArgb(0x7E, 0x2A, 0x21) : Color.FromArgb(0x54, 0x43, 0x16);

            using (GraphicsPath path = AppTheme.RoundedRect(rect, 10f))
            using (SolidBrush brush = new SolidBrush(fill))
            using (Pen pen = new Pen(border, 1f))
            {
                g.FillPath(brush, path);
                g.DrawPath(pen, path);
            }

            float cx = 520f + 24f;
            float cy = BannerTop + bannerHeight / 2f;
            using (SolidBrush iconBackground = new SolidBrush(iconFill))
            {
                g.FillEllipse(iconBackground, cx - 9f, cy - 9f, 18f, 18f);
            }

            using (Pen accentPen = new Pen(accent, 1.7f))
            using (SolidBrush accentBrush = new SolidBrush(accent))
            {
                accentPen.StartCap = LineCap.Round;
                accentPen.EndCap = LineCap.Round;

                if (error)
                {
                    g.DrawLine(accentPen, cx, cy - 4.2f, cx, cy + 0.8f);
                    g.FillEllipse(accentBrush, cx - 1.05f, cy + 3.1f, 2.1f, 2.1f);
                }
                else
                {
                    g.FillEllipse(accentBrush, cx - 1.05f, cy - 4.9f, 2.1f, 2.1f);
                    g.DrawLine(accentPen, cx, cy - 1.4f, cx, cy + 4.2f);
                }
            }

            using (Font font = new Font(AppTheme.UiFont, 9f))
            {
                System.Collections.Generic.List<string> lines = AppTheme.Wrap(g, bannerText, font, BannerTextWidth);
                int visibleLines = Math.Min(2, Math.Max(1, lines.Count));
                float blockHeight = visibleLines * BannerLineHeight;
                float textY = BannerTop + (bannerHeight - blockHeight) / 2f;

                for (int i = 0; i < visibleLines; i++)
                {
                    string line = lines[i];
                    if (i == visibleLines - 1 && lines.Count > visibleLines)
                    {
                        string remainder = line;
                        for (int j = i + 1; j < lines.Count; j++) remainder += " " + lines[j];
                        line = FitWithEllipsis(g, remainder, font, BannerTextWidth);
                    }

                    AppTheme.DrawText(g, line, font, textColor, BannerTextX, textY + i * BannerLineHeight);
                }
            }
        }

        private static string FitWithEllipsis(Graphics g, string text, Font font, float maxWidth)
        {
            const string ellipsis = "\u2026";
            string fitted = text;
            while (fitted.Length > 0 && AppTheme.Measure(g, fitted + ellipsis, font).Width > maxWidth)
            {
                fitted = fitted.Substring(0, fitted.Length - 1);
            }
            return fitted.TrimEnd() + ellipsis;
        }

        private static int CountBannerLines(string message)
        {
            if (string.IsNullOrEmpty(message)) return 1;

            using (Bitmap bitmap = new Bitmap(1, 1))
            using (Graphics g = Graphics.FromImage(bitmap))
            using (Font font = new Font(AppTheme.UiFont, 9f))
            {
                g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
                return AppTheme.Wrap(g, message, font, BannerTextWidth).Count;
            }
        }

        private async Task SubmitAsync()
        {
            if (isBusy) return;

            HideBanner();
            if (!ValidateInputs()) return;

            string username = usernameBox.Text.Trim();
            string password = passwordBox.Text;
            bool remember = rememberCheck.Checked;
            Func<string, string, bool, Task<string>> handler = SignInHandler;

            SetBusy(true);
            try
            {
                if (handler == null)
                {
                    await Task.Delay(650);
                    if (IsDisposed || Disposing) return;
                    SetBusy(false);
                    ShowBanner("Account sign-in isn't connected yet.", BannerKind.Info);
                    return;
                }

                string error = await handler(username, password, remember);
                if (IsDisposed || Disposing) return;

                SetBusy(false);
                if (!string.IsNullOrEmpty(error))
                {
                    ShowBanner(error, BannerKind.Error);
                    passwordBox.SelectAllInput();
                    passwordBox.FocusInput();
                    return;
                }

                DialogResult = DialogResult.OK;
                Close();
            }
            catch (Exception)
            {
                if (IsDisposed || Disposing) return;
                SetBusy(false);
                ShowBanner("Something went wrong while signing in. Please try again.", BannerKind.Error);
            }
        }

        private bool ValidateInputs()
        {
            bool valid = true;

            if (string.IsNullOrWhiteSpace(usernameBox.Text))
            {
                usernameBox.HasError = true;
                usernameHintLabel.ForeColor = AppTheme.BrickRed;
                usernameHintLabel.Text = "Enter your username.";
                valid = false;
            }

            if (string.IsNullOrEmpty(passwordBox.Text))
            {
                passwordBox.HasError = true;
                passwordHintLabel.ForeColor = AppTheme.BrickRed;
                passwordHintLabel.Text = "Enter your password.";
                valid = false;
            }

            if (!valid)
            {
                if (usernameBox.HasError) usernameBox.FocusInput();
                else passwordBox.FocusInput();
            }

            return valid;
        }

        private void UpdatePasswordHint()
        {
            if (passwordBox == null || passwordBox.HasError) return;

            if (passwordBox.Enabled && passwordBox.ContainsInputFocus && passwordBox.IsCapsLockOn)
            {
                passwordHintLabel.ForeColor = AppTheme.Amber;
                passwordHintLabel.Text = "Caps Lock is on.";
            }
            else
            {
                passwordHintLabel.Text = string.Empty;
            }
        }

        private void SetBusy(bool busy)
        {
            isBusy = busy;
            signInButton.IsLoading = busy;
            usernameBox.Enabled = !busy;
            passwordBox.Enabled = !busy;
            rememberCheck.Enabled = !busy;
            closeButton.Enabled = !busy;

            if (busy)
            {
                passwordHintLabel.Text = string.Empty;
            }
            else
            {
                UpdatePasswordHint();
            }
        }

        private void ShowBanner(string message, BannerKind kind)
        {
            bannerVisible = true;
            bannerText = message ?? string.Empty;
            bannerKind = kind;
            int lineCount = CountBannerLines(bannerText);
            bannerHeight = lineCount <= 1 ? 46f : 62f;
            bannerShift = bannerHeight + 8f;
            ArrangeControls();
            Invalidate();
        }

        private void HideBanner()
        {
            if (!bannerVisible) return;
            bannerVisible = false;
            bannerText = string.Empty;
            ArrangeControls();
            Invalidate();
        }
    }
}
