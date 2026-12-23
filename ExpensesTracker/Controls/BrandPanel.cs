using System;
using System.Collections.Generic;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Drawing.Text;
using System.Windows.Forms;
using ExpensesTracker.UI;

namespace ExpensesTracker.Controls
{
    public class BrandPanel : Control
    {
        public BrandPanel()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
            BackColor = AppTheme.Evergreen;
            TabStop = false;
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            g.Clear(AppTheme.EvergreenDeep);

            float s = AppTheme.Scale(this);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.TextRenderingHint = TextRenderingHint.AntiAliasGridFit;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;
            g.InterpolationMode = InterpolationMode.HighQualityBicubic;
            g.ScaleTransform(s, s);

            const float width = 420f;
            const float height = 640f;
            DrawBackground(g, width, height);
            DrawLogo(g);
            DrawCopy(g);
            DrawPreviewCard(g);
            DrawFooter(g);
        }

        private static void DrawBackground(Graphics g, float width, float height)
        {
            using (LinearGradientBrush background = new LinearGradientBrush(
                new PointF(0f, 0f), new PointF(width, height),
                Color.FromArgb(0x18, 0x4C, 0x40), Color.FromArgb(0x0C, 0x2B, 0x24)))
            {
                g.FillRectangle(background, 0f, 0f, width, height);
            }

            using (GraphicsPath glowPath = new GraphicsPath())
            {
                glowPath.AddEllipse(-40f, -80f, 420f, 360f);
                using (PathGradientBrush glow = new PathGradientBrush(glowPath))
                {
                    glow.CenterPoint = new PointF(60f, 20f);
                    glow.CenterColor = Color.FromArgb(66, 0x56, 0x9C, 0x83);
                    glow.SurroundColors = new[] { Color.FromArgb(0, 0x56, 0x9C, 0x83) };
                    g.FillPath(glow, glowPath);
                }
            }

            using (Pen arcPen = new Pen(Color.FromArgb(17, 255, 255, 255), 1f))
            {
                for (int i = 0; i < 6; i++)
                {
                    float radius = 170f + i * 80f;
                    g.DrawEllipse(arcPen, 430f - radius, 24f - radius, radius * 2f, radius * 2f);
                }
            }
        }

        private static void DrawLogo(Graphics g)
        {
            RectangleF tile = new RectangleF(40f, 36f, 34f, 34f);
            using (GraphicsPath tilePath = AppTheme.RoundedRect(tile, 10f))
            using (SolidBrush tileBrush = new SolidBrush(Color.FromArgb(0xF6, 0xF1, 0xE5)))
            {
                g.FillPath(tileBrush, tilePath);
            }

            using (SolidBrush mark = new SolidBrush(AppTheme.Evergreen))
            {
                FillBar(g, mark, 49f, 45.5f, 16f, 3.2f);
                FillBar(g, mark, 49f, 51.5f, 12f, 3.2f);
                FillBar(g, mark, 49f, 57.5f, 8f, 3.2f);
                g.FillEllipse(mark, 64.6f, 57.2f, 5.2f, 5.2f);
            }

            using (Font wordmark = new Font(AppTheme.UiSemiboldFont, 13.5f))
            {
                const float x = 86f;
                const float y = 44f;
                SizeF first = AppTheme.Measure(g, "Expense", wordmark);
                AppTheme.DrawText(g, "Expense", wordmark, Color.FromArgb(0xF7, 0xF4, 0xED), x, y);
                AppTheme.DrawText(g, "Tracker", wordmark, Color.FromArgb(0xB7, 0xD0, 0xC4), x + first.Width, y);
            }
        }

        private static void DrawCopy(Graphics g)
        {
            using (Font eyebrowFont = new Font(AppTheme.UiSemiboldFont, 7.8f))
            using (Pen goldLine = new Pen(AppTheme.Gold, 1.5f))
            {
                g.DrawLine(goldLine, 40f, 172f, 58f, 172f);
                AppTheme.DrawTracked(g, "PERSONAL FINANCE, SIMPLIFIED", eyebrowFont, AppTheme.Gold, 68f, 166f, 1.55f);
            }

            using (Font headline = new Font(AppTheme.DisplayFont, 30f, FontStyle.Bold))
            {
                Color headlineColor = Color.FromArgb(0xF7, 0xF4, 0xED);
                AppTheme.DrawText(g, "Every expense,", headline, headlineColor, 40f, 194f);
                AppTheme.DrawText(g, "clearly", headline, headlineColor, 40f, 238f);
                AppTheme.DrawText(g, "accounted for.", headline, headlineColor, 40f, 282f);
            }

            using (Font body = new Font(AppTheme.UiFont, 10f))
            {
                const string copy = "A calm, focused place to see where your money goes \u2014 and where it can take you.";
                List<string> lines = AppTheme.Wrap(g, copy, body, 304f);
                float y = 344f;
                foreach (string line in lines)
                {
                    AppTheme.DrawText(g, line, body, AppTheme.SageText, 40f, y);
                    y += 22f;
                }
            }
        }

        private static void DrawPreviewCard(Graphics g)
        {
            RectangleF card = new RectangleF(40f, 444f, 340f, 132f);
            using (GraphicsPath cardPath = AppTheme.RoundedRect(card, 16f))
            {
                using (LinearGradientBrush fill = new LinearGradientBrush(
                    new PointF(card.Left, card.Top), new PointF(card.Right, card.Bottom),
                    Color.FromArgb(0x1D, 0x53, 0x46), Color.FromArgb(0x16, 0x43, 0x39)))
                {
                    g.FillPath(fill, cardPath);
                }

                using (Pen border = new Pen(Color.FromArgb(38, 255, 255, 255), 1f))
                {
                    g.DrawPath(border, cardPath);
                }
            }

            using (Font eyebrow = new Font(AppTheme.UiSemiboldFont, 7.2f))
            {
                AppTheme.DrawTracked(g, "MONTHLY OVERVIEW", eyebrow, Color.FromArgb(0xA9, 0xC9, 0xBC), 60f, 460f, 1.35f);
            }

            using (Font monthFont = new Font(AppTheme.UiSemiboldFont, 7.5f))
            {
                const string month = "December";
                SizeF monthSize = AppTheme.Measure(g, month, monthFont);
                float pillWidth = monthSize.Width + 18f;
                const float pillHeight = 20f;
                float pillX = card.Right - 20f - pillWidth;
                const float pillY = 456f;

                using (GraphicsPath pill = AppTheme.RoundedRect(new RectangleF(pillX, pillY, pillWidth, pillHeight), 10f))
                using (SolidBrush pillFill = new SolidBrush(Color.FromArgb(30, AppTheme.Gold)))
                using (Pen pillBorder = new Pen(Color.FromArgb(55, AppTheme.Gold), 1f))
                {
                    g.FillPath(pillFill, pill);
                    g.DrawPath(pillBorder, pill);
                }

                AppTheme.DrawText(g, month, monthFont, AppTheme.Gold, pillX + 9f, pillY + (pillHeight - monthSize.Height) / 2f);
            }

            using (Font valueFont = new Font(AppTheme.UiFont, 21f, FontStyle.Bold))
            {
                AppTheme.DrawText(g, "$2,480.00", valueFont, Color.FromArgb(0xF7, 0xF4, 0xED), 59f, 475f);
            }

            float[] xs = { 60f, 110f, 160f, 210f, 260f, 310f, 360f };
            float[] ys = { 548f, 538f, 543f, 526f, 533f, 520f, 513f };

            using (Pen gridPen = new Pen(Color.FromArgb(16, 255, 255, 255), 1f))
            {
                g.DrawLine(gridPen, 60f, 524f, 360f, 524f);
                g.DrawLine(gridPen, 60f, 538f, 360f, 538f);
                g.DrawLine(gridPen, 60f, 552f, 360f, 552f);
            }

            PointF[] points = new PointF[xs.Length];
            for (int i = 0; i < xs.Length; i++) points[i] = new PointF(xs[i], ys[i]);

            using (GraphicsPath areaPath = new GraphicsPath())
            {
                areaPath.AddCurve(points, 0.5f);
                areaPath.AddLine(360f, 557f, 60f, 557f);
                areaPath.CloseFigure();

                using (LinearGradientBrush areaFill = new LinearGradientBrush(
                    new PointF(0f, 512f), new PointF(0f, 558f),
                    Color.FromArgb(64, AppTheme.Gold), Color.FromArgb(0, AppTheme.Gold)))
                {
                    g.FillPath(areaFill, areaPath);
                }
            }

            using (GraphicsPath linePath = new GraphicsPath())
            {
                linePath.AddCurve(points, 0.5f);
                using (Pen linePen = new Pen(AppTheme.Gold, 2.2f))
                {
                    linePen.StartCap = LineCap.Round;
                    linePen.EndCap = LineCap.Round;
                    linePen.LineJoin = LineJoin.Round;
                    g.DrawPath(linePen, linePath);
                }
            }

            using (SolidBrush glow = new SolidBrush(Color.FromArgb(50, AppTheme.Gold)))
            {
                g.FillEllipse(glow, 353f, 506f, 14f, 14f);
            }

            using (SolidBrush dotFill = new SolidBrush(Color.FromArgb(0xF7, 0xF4, 0xED)))
            using (Pen dotPen = new Pen(AppTheme.Gold, 1.8f))
            {
                g.FillEllipse(dotFill, 356.2f, 509.2f, 7.6f, 7.6f);
                g.DrawEllipse(dotPen, 356.2f, 509.2f, 7.6f, 7.6f);
            }
        }

        private static void DrawFooter(Graphics g)
        {
            using (Font footer = new Font(AppTheme.UiFont, 8f))
            {
                AppTheme.DrawText(g, "\u00A9 2026 ExpenseTracker", footer, Color.FromArgb(0x8F, 0xAE, 0xA2), 40f, 602f);
            }
        }

        private static void FillBar(Graphics g, Brush brush, float x, float y, float width, float height)
        {
            using (GraphicsPath path = AppTheme.RoundedRect(new RectangleF(x, y, width, height), height / 2f))
            {
                g.FillPath(brush, path);
            }
        }
    }
}
