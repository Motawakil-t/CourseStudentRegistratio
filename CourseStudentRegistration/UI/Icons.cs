using System;
using System.Drawing;
using System.Drawing.Drawing2D;

namespace CourseStudentRegistration.UI
{
    public enum IconKind { Dashboard, Enroll, Students, Courses, Payments, Reports, Settings }

    /// <summary>Simple line icons drawn with GDI+, so no image files are required.</summary>
    public static class Icons
    {
        public static void Draw(Graphics g, IconKind kind, Rectangle r, Color color)
        {
            SmoothingMode old = g.SmoothingMode;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            float x = r.X, y = r.Y, w = r.Width, h = r.Height;
            using (Pen p = new Pen(color, Math.Max(1.5f, r.Width / 11f)) { LineJoin = LineJoin.Round, StartCap = LineCap.Round, EndCap = LineCap.Round })
            {
                switch (kind)
                {
                    case IconKind.Dashboard:
                        float s = w * 0.38f, gap = w * 0.24f;
                        g.DrawRectangle(p, x, y, s, s); g.DrawRectangle(p, x + s + gap, y, s, s);
                        g.DrawRectangle(p, x, y + s + gap, s, s); g.DrawRectangle(p, x + s + gap, y + s + gap, s, s);
                        break;
                    case IconKind.Enroll:
                        g.DrawEllipse(p, x + w * 0.18f, y + h * 0.05f, w * 0.34f, w * 0.34f);
                        g.DrawArc(p, x, y + h * 0.5f, w * 0.7f, h * 0.7f, 200, 140);
                        g.DrawLine(p, x + w * 0.82f, y + h * 0.35f, x + w * 0.82f, y + h * 0.75f);
                        g.DrawLine(p, x + w * 0.62f, y + h * 0.55f, x + w, y + h * 0.55f);
                        break;
                    case IconKind.Students:
                        g.DrawEllipse(p, x + w * 0.12f, y + h * 0.08f, w * 0.34f, w * 0.34f);
                        g.DrawArc(p, x, y + h * 0.5f, w * 0.58f, h * 0.7f, 200, 140);
                        g.DrawEllipse(p, x + w * 0.55f, y + h * 0.2f, w * 0.28f, w * 0.28f);
                        g.DrawArc(p, x + w * 0.45f, y + h * 0.58f, w * 0.55f, h * 0.6f, 205, 130);
                        break;
                    case IconKind.Courses:
                        g.DrawLines(p, new[] { new PointF(x, y + h * 0.15f), new PointF(x + w * 0.48f, y + h * 0.28f), new PointF(x + w * 0.48f, y + h * 0.92f), new PointF(x, y + h * 0.8f), new PointF(x, y + h * 0.15f) });
                        g.DrawLines(p, new[] { new PointF(x + w, y + h * 0.15f), new PointF(x + w * 0.52f, y + h * 0.28f), new PointF(x + w * 0.52f, y + h * 0.92f), new PointF(x + w, y + h * 0.8f), new PointF(x + w, y + h * 0.15f) });
                        break;
                    case IconKind.Payments:
                        g.DrawRectangle(p, x, y + h * 0.15f, w, h * 0.7f);
                        g.DrawLine(p, x, y + h * 0.4f, x + w, y + h * 0.4f);
                        g.DrawLine(p, x + w * 0.12f, y + h * 0.68f, x + w * 0.4f, y + h * 0.68f);
                        break;
                    case IconKind.Reports:
                        g.DrawLine(p, x, y, x, y + h); g.DrawLine(p, x, y + h, x + w, y + h);
                        g.DrawRectangle(p, x + w * 0.2f, y + h * 0.5f, w * 0.18f, h * 0.5f);
                        g.DrawRectangle(p, x + w * 0.5f, y + h * 0.25f, w * 0.18f, h * 0.75f);
                        g.DrawRectangle(p, x + w * 0.8f, y + h * 0.4f, w * 0.18f, h * 0.6f);
                        break;
                    case IconKind.Settings:
                        g.DrawEllipse(p, x + w * 0.28f, y + h * 0.28f, w * 0.44f, h * 0.44f);
                        for (int i = 0; i < 8; i++)
                        {
                            double a = i * Math.PI / 4;
                            float cx = x + w / 2, cy = y + h / 2;
                            g.DrawLine(p, cx + (float)Math.Cos(a) * w * 0.34f, cy + (float)Math.Sin(a) * h * 0.34f,
                                          cx + (float)Math.Cos(a) * w * 0.5f, cy + (float)Math.Sin(a) * h * 0.5f);
                        }
                        break;
                }
            }
            g.SmoothingMode = old;
        }
    }
}
