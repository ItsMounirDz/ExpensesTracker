using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Imaging;
using System.Drawing.Text;
using System.Windows.Forms;

namespace ExpensesTracker.UI
{
    internal static class AppTheme
    {
        public static readonly Color Evergreen = Color.FromArgb(0x12, 0x3D, 0x33);
        public static readonly Color EvergreenDeep = Color.FromArgb(0x0C, 0x2B, 0x24);
        public static readonly Color EvergreenHover = Color.FromArgb(0x0E, 0x34, 0x2C);
        public static readonly Color EvergreenPressed = Color.FromArgb(0x09, 0x26, 0x20);
        public static readonly Color Ivory = Color.FromArgb(0xF7, 0xF4, 0xED);
        public static readonly Color Surface = Color.White;
        public static readonly Color DisabledSurface = Color.FromArgb(0xFB, 0xFA, 0xF7);
        public static readonly Color Ink = Color.FromArgb(0x1B, 0x25, 0x20);
        public static readonly Color LabelInk = Color.FromArgb(0x27, 0x34, 0x2E);
        public static readonly Color Muted = Color.FromArgb(0x66, 0x73, 0x6C);
        public static readonly Color SoftMint = Color.FromArgb(0xDC, 0xE7, 0xE0);
        public static readonly Color SageText = Color.FromArgb(0xBC, 0xD1, 0xC7);
        public static readonly Color Gold = Color.FromArgb(0xE9, 0xBC, 0x6A);
        public static readonly Color Line = Color.FromArgb(0xD9, 0xD5, 0xCB);
        public static readonly Color LineHover = Color.FromArgb(0xBD, 0xB8, 0xAC);
        public static readonly Color BrickRed = Color.FromArgb(0xB8, 0x3A, 0x2E);
        public static readonly Color Amber = Color.FromArgb(0x92, 0x64, 0x18);
        public static readonly Color IconMuted = Color.FromArgb(0x7A, 0x87, 0x80);

        public const string UiFont = "Segoe UI";
        public const string UiSemiboldFont = "Segoe UI Semibold";
        public const string DisplayFont = "Georgia";

        public static float Scale(Control control)
        {
            if (control != null && control.IsHandleCreated)
            {
                return control.DeviceDpi / 96f;
            }

            using (Graphics g = Graphics.FromHwnd(IntPtr.Zero))
            {
                return g.DpiX / 96f;
            }
        }

        public static StringFormat Typographic()
        {
            StringFormat format = (StringFormat)StringFormat.GenericTypographic.Clone();
            format.FormatFlags |= StringFormatFlags.NoWrap | StringFormatFlags.MeasureTrailingSpaces;
            return format;
        }

        public static GraphicsPath RoundedRect(RectangleF rect, float radius)
        {
            GraphicsPath path = new GraphicsPath();
            float d = radius * 2f;
            if (d > rect.Width) d = rect.Width;
            if (d > rect.Height) d = rect.Height;

            if (d <= 0.01f)
            {
                path.AddRectangle(rect);
                return path;
            }

            path.AddArc(rect.X, rect.Y, d, d, 180f, 90f);
            path.AddArc(rect.Right - d, rect.Y, d, d, 270f, 90f);
            path.AddArc(rect.Right - d, rect.Bottom - d, d, d, 0f, 90f);
            path.AddArc(rect.X, rect.Bottom - d, d, d, 90f, 90f);
            path.CloseFigure();
            return path;
        }

        public static SizeF Measure(Graphics g, string text, Font font)
        {
            using (StringFormat format = Typographic())
            {
                SizeF size = g.MeasureString(text ?? string.Empty, font, 10000, format);
                return new SizeF(size.Width, size.Height);
            }
        }

        public static void DrawText(Graphics g, string text, Font font, Color color, float x, float y)
        {
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = Typographic())
            {
                g.DrawString(text, font, brush, new PointF(x, y), format);
            }
        }

        public static float MeasureTracked(Graphics g, string text, Font font, float tracking)
        {
            float width = 0f;
            using (StringFormat format = Typographic())
            {
                foreach (char ch in text)
                {
                    width += g.MeasureString(ch.ToString(), font, 1000, format).Width + tracking;
                }
            }

            return text.Length > 0 ? width - tracking : 0f;
        }

        public static void DrawTracked(Graphics g, string text, Font font, Color color, float x, float y, float tracking)
        {
            using (SolidBrush brush = new SolidBrush(color))
            using (StringFormat format = Typographic())
            {
                float cx = x;
                foreach (char ch in text)
                {
                    string part = ch.ToString();
                    g.DrawString(part, font, brush, new PointF(cx, y), format);
                    cx += g.MeasureString(part, font, 1000, format).Width + tracking;
                }
            }
        }

        public static List<string> Wrap(Graphics g, string text, Font font, float maxWidth)
        {
            List<string> lines = new List<string>();
            string[] words = text.Split(' ');
            string line = string.Empty;

            using (StringFormat format = Typographic())
            {
                foreach (string word in words)
                {
                    string candidate = line.Length == 0 ? word : line + " " + word;
                    float width = g.MeasureString(candidate, font, 10000, format).Width;
                    if (width > maxWidth && line.Length > 0)
                    {
                        lines.Add(line);
                        line = word;
                    }
                    else
                    {
                        line = candidate;
                    }
                }
            }

            if (line.Length > 0) lines.Add(line);
            return lines;
        }

        public static void DrawUserIcon(Graphics g, float x, float y, Color color)
        {
            using (Pen pen = new Pen(color, 1.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                g.DrawEllipse(pen, x + 5.2f, y + 1.6f, 5.6f, 5.6f);
                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddBezier(x + 2.6f, y + 14.2f, x + 2.6f, y + 10.8f, x + 5.2f, y + 9.4f, x + 8f, y + 9.4f);
                    path.AddBezier(x + 8f, y + 9.4f, x + 10.8f, y + 9.4f, x + 13.4f, y + 10.8f, x + 13.4f, y + 14.2f);
                    g.DrawPath(pen, path);
                }
            }
        }

        public static void DrawLockIcon(Graphics g, float x, float y, Color color)
        {
            using (Pen pen = new Pen(color, 1.5f))
            using (SolidBrush brush = new SolidBrush(color))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                g.DrawArc(pen, x + 4.4f, y + 1.4f, 7.2f, 7.2f, 180f, 180f);
                g.DrawLine(pen, x + 4.4f, y + 5.1f, x + 4.4f, y + 7.2f);
                g.DrawLine(pen, x + 11.6f, y + 5.1f, x + 11.6f, y + 7.2f);

                using (GraphicsPath body = RoundedRect(new RectangleF(x + 2.6f, y + 7.2f, 10.8f, 8f), 2.2f))
                {
                    g.DrawPath(pen, body);
                }

                g.FillEllipse(brush, x + 7.3f, y + 10.2f, 1.4f, 1.4f);
                g.DrawLine(pen, x + 8f, y + 11.3f, x + 8f, y + 12.7f);
            }
        }

        public static void DrawEyeIcon(Graphics g, float x, float y, Color color, bool slashed)
        {
            using (Pen pen = new Pen(color, 1.5f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;

                using (GraphicsPath path = new GraphicsPath())
                {
                    path.AddBezier(x + 1.2f, y + 8f, x + 4.2f, y + 3.2f, x + 11.8f, y + 3.2f, x + 14.8f, y + 8f);
                    path.AddBezier(x + 14.8f, y + 8f, x + 11.8f, y + 12.8f, x + 4.2f, y + 12.8f, x + 1.2f, y + 8f);
                    g.DrawPath(pen, path);
                }

                g.DrawEllipse(pen, x + 5.8f, y + 5.8f, 4.4f, 4.4f);

                if (slashed)
                {
                    g.DrawLine(pen, x + 2.2f, y + 2.2f, x + 13.8f, y + 13.8f);
                }
            }
        }

        public static void DrawCloseIcon(Graphics g, float x, float y, Color color)
        {
            using (Pen pen = new Pen(color, 1.6f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                g.DrawLine(pen, x + 2.5f, y + 2.5f, x + 13.5f, y + 13.5f);
                g.DrawLine(pen, x + 13.5f, y + 2.5f, x + 2.5f, y + 13.5f);
            }
        }

        public static void DrawArrowRight(Graphics g, float x, float centerY, Color color)
        {
            using (Pen pen = new Pen(color, 1.8f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLine(pen, x, centerY, x + 10.5f, centerY);
                g.DrawLines(pen, new[]
                {
                    new PointF(x + 6.2f, centerY - 4.3f),
                    new PointF(x + 10.5f, centerY),
                    new PointF(x + 6.2f, centerY + 4.3f)
                });
            }
        }

        public static void DrawCheck(Graphics g, float x, float y, Color color)
        {
            using (Pen pen = new Pen(color, 2.2f))
            {
                pen.StartCap = LineCap.Round;
                pen.EndCap = LineCap.Round;
                pen.LineJoin = LineJoin.Round;
                g.DrawLines(pen, new[]
                {
                    new PointF(x + 4.8f, y + 10.3f),
                    new PointF(x + 8.3f, y + 13.7f),
                    new PointF(x + 15.2f, y + 6.4f)
                });
            }
        }

        public static Icon CreateAppIcon()
        {
            using (Bitmap bitmap = new Bitmap(64, 64, PixelFormat.Format32bppArgb))
            {
                using (Graphics g = Graphics.FromImage(bitmap))
                {
                    g.SmoothingMode = SmoothingMode.AntiAlias;
                    g.Clear(Evergreen);

                    using (SolidBrush light = new SolidBrush(Color.FromArgb(0xF6, 0xF1, 0xE5)))
                    {
                        FillBar(g, light, 17f, 20f, 27f, 5f);
                        FillBar(g, light, 17f, 29.5f, 21f, 5f);
                        FillBar(g, light, 17f, 39f, 15f, 5f);
                        g.FillEllipse(light, 39.5f, 39f, 8.5f, 8.5f);
                    }
                }

                IntPtr handle = bitmap.GetHicon();
                try
                {
                    using (Icon temp = Icon.FromHandle(handle))
                    {
                        return (Icon)temp.Clone();
                    }
                }
                finally
                {
                    NativeMethods.DestroyIcon(handle);
                }
            }
        }

        private static void FillBar(Graphics g, Brush brush, float x, float y, float width, float height)
        {
            using (GraphicsPath path = RoundedRect(new RectangleF(x, y, width, height), height / 2f))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
