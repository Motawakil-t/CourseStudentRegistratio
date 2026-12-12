using System;
using System.Collections.Generic;
using System.Drawing;
using System.Windows.Forms;
using CourseStudentRegistration.Data;
using CourseStudentRegistration.Services;

namespace CourseStudentRegistration.UI
{
    /// <summary>Base class of every page shown in the main window.</summary>
    public abstract class Page : UserControl
    {
        public event Action<int> NavigateRequested;
        public event Action RebuildRequested;

        protected Page()
        {
            DoubleBuffered = true;
            Dock = DockStyle.Fill;
            AutoScroll = true;
            AutoScrollMinSize = new Size(690, 540);
            BackColor = Color.Transparent;
        }

        private SmoothScroller _scroll;

        protected override void OnPaintBackground(PaintEventArgs e) { Backdrop.Paint(e.Graphics, this); }

        protected override void OnMouseWheel(MouseEventArgs e)
        {
            if (_scroll == null)
            {
                _scroll = new SmoothScroller(
                    delegate { return -AutoScrollPosition.Y; },
                    delegate { return Math.Max(0, DisplayRectangle.Height - ClientSize.Height); },
                    delegate (float v) { AutoScrollPosition = new Point(-AutoScrollPosition.X, (int)v); }, 90f);
            }
            HandledMouseEventArgs h = e as HandledMouseEventArgs;
            if (_scroll.Wheel(e.Delta)) { if (h != null) h.Handled = true; return; }
            base.OnMouseWheel(e);
        }

        protected override void OnHandleCreated(EventArgs e) { base.OnHandleCreated(e); Native.ModernScrollbars(this); }
        public abstract void Reload();
        protected void GoTo(int index) { if (NavigateRequested != null) NavigateRequested(index); }
        protected void RebuildAll() { if (RebuildRequested != null) RebuildRequested(); }
        protected IWin32Window Owner { get { return FindForm(); } }
    }

    /// <summary>Shows a finished picture of the new page and fades/slides it in, so the page never builds up piece by piece in front of the user.</summary>
    public class PageTransition : Control
    {
        private Bitmap _bmp;
        private readonly Tween _t = new Tween(0);
        private readonly Action _done;

        public PageTransition(Bitmap bmp, Action done)
        {
            _bmp = bmp; _done = done;
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint | ControlStyles.OptimizedDoubleBuffer, true);
            _t.Changed = delegate { Invalidate(); };
            _t.Completed = delegate { if (_done != null) _done(); };
        }

        public void Run() { _t.To(1f, 260); }
        protected override void OnPaintBackground(PaintEventArgs e) { Backdrop.Paint(e.Graphics, this); }
        protected override void OnPaint(PaintEventArgs e)
        {
            if (_bmp == null) return;
            float p = Math.Max(0f, Math.Min(1f, _t.Value));
            int dy = (int)((1f - p) * 22);
            using (System.Drawing.Imaging.ImageAttributes ia = new System.Drawing.Imaging.ImageAttributes())
            {
                System.Drawing.Imaging.ColorMatrix cm = new System.Drawing.Imaging.ColorMatrix();
                cm.Matrix33 = p;
                ia.SetColorMatrix(cm);
                e.Graphics.DrawImage(_bmp, new Rectangle(0, dy, Width, Height), 0, 0, _bmp.Width, _bmp.Height, GraphicsUnit.Pixel, ia);
            }
        }
        protected override void Dispose(bool disposing) { if (disposing && _bmp != null) { _bmp.Dispose(); _bmp = null; } base.Dispose(disposing); }
    }

    public class MainForm : Form
    {
        public const int PageDashboard = 0, PageEnroll = 1, PageStudents = 2, PageCourses = 3, PagePayments = 4, PageReports = 5, PageSettings = 6;

        private SidebarPanel _side;
        private BackdropPanel _content;
        private SideFooter _footer;
        private readonly List<NavItem> _items = new List<NavItem>();
        private readonly List<Page> _pages = new List<Page>();
        private int _current = -1;

        public MainForm()
        {
            Text = L.T("app_name");
            MinimumSize = new Size(1060, 680);
            Size = new Size(1360, 820);
            StartPosition = FormStartPosition.CenterScreen;
            KeyPreview = true;
            DoubleBuffered = true;
            Icon ic = Logo.WindowIcon(); if (ic != null) Icon = ic;
            Build(PageDashboard);
            KeyDown += OnShortcut;
            Resize += delegate { FitSidebar(); Invalidate(true); };
            FormClosing += delegate { try { BackupService.AutoBackup(); } catch { /* never block closing */ } };
        }

        /// <summary>Narrower menu on small windows, so the page keeps enough room.</summary>
        private void FitSidebar()
        {
            if (_side == null) return;
            int w = (int)((ClientSize.Width < 1200 ? 244 : 268) * Math.Min(1.12f, FontManager.Scale));
            if (_side.Width != w) _side.Width = w;
        }

        private void OnShortcut(object sender, KeyEventArgs e)
        {
            if (e.Control && e.KeyCode >= Keys.D1 && e.KeyCode <= Keys.D7) { Navigate(e.KeyCode - Keys.D1); e.Handled = true; }
        }

        private void Build(int pageIndex)
        {
            SuspendLayout();
            Control[] old = new Control[Controls.Count]; Controls.CopyTo(old, 0);
            foreach (Control c in old) { Controls.Remove(c); c.Dispose(); }
            _items.Clear(); _pages.Clear(); _current = -1;

            bool rtl = L.IsRtl;
            RightToLeft = rtl ? RightToLeft.Yes : RightToLeft.No;
            RightToLeftLayout = false;
            Font = FontManager.Regular(10.5f);
            Text = L.T("app_name");
            BackColor = Theme.Background;

            _content = new BackdropPanel { Dock = DockStyle.Fill, Padding = new Padding(28, 20, 28, 12) };
            _side = new SidebarPanel { Dock = rtl ? DockStyle.Right : DockStyle.Left, Width = (int)(268 * Math.Min(1.12f, FontManager.Scale)) };
            Controls.Add(_content);
            Controls.Add(_side);

            BrandHeader brand = new BrandHeader { Title = L.T("app_name"), Tagline = L.T("tagline"), Dock = DockStyle.Top };
            _footer = new SideFooter { Caption = L.T("dash_rate"), Value = "", Version = L.T("version") + " " + AppConfig.Version, Dock = DockStyle.Bottom };

            string[] names = { "nav_dashboard", "nav_enroll", "nav_students", "nav_courses", "nav_payments", "nav_reports", "nav_settings" };
            IconKind[] icons = { IconKind.Dashboard, IconKind.Enroll, IconKind.Students, IconKind.Courses, IconKind.Payments, IconKind.Reports, IconKind.Settings };
            Page[] pages = { new DashboardPage(), new EnrollPage(), new StudentsPage(), new CoursesPage(), new PaymentsPage(), new ReportsPage(), new SettingsPage() };

            for (int i = names.Length - 1; i >= 0; i--)
            {
                int idx = i;
                NavItem it = new NavItem { Text = L.T(names[i]), Icon = icons[i], Dock = DockStyle.Top, Height = (int)(54 * Math.Max(1f, FontManager.Scale)), RightToLeft = RightToLeft };
                it.Click += delegate { Navigate(idx); };
                _side.Controls.Add(it);
                _items.Insert(0, it);
            }
            _side.Controls.Add(_footer);
            _side.Controls.Add(brand);

            for (int i = 0; i < pages.Length; i++)
            {
                pages[i].Visible = false;
                pages[i].NavigateRequested += Navigate;
                pages[i].RebuildRequested += OnRebuild;
                _content.Controls.Add(pages[i]);
                _pages.Add(pages[i]);
            }
            FitSidebar();
            ResumeLayout(true);
            Navigate(pageIndex, false);
        }

        private void OnRebuild()
        {
            int keep = _current;
            BeginInvoke(new Action(delegate { Build(keep < 0 ? PageDashboard : keep); }));
        }

        private PageTransition _overlay;

        public void Navigate(int index) { Navigate(index, true); }

        public void Navigate(int index, bool animate)
        {
            if (index < 0 || index >= _pages.Count) return;
            if (_overlay != null) { _content.Controls.Remove(_overlay); _overlay.Dispose(); _overlay = null; }
            bool same = index == _current;
            Page page = _pages[index];
            _content.SuspendLayout();
            for (int i = 0; i < _pages.Count; i++)
            {
                _pages[i].Visible = i == index;
                _items[i].Active = i == index;
            }
            _current = index;
            page.SuspendLayout();
            Anim.StartDelay = animate ? 250 : 0;       // the page's own animations start after the slide-in
            try { _footer.Value = Money.RateText(Database.GetRate()); _footer.Invalidate(); page.Reload(); }
            catch (Exception ex) { Anim.StartDelay = 0; Msg.Error(this, ex.Message); }
            finally { Anim.StartDelay = 0; }
            page.ResumeLayout(true);
            _content.ResumeLayout(true);
            if (animate && !same && page.Width > 0 && page.Height > 0 && IsHandleCreated && Visible)
            {
                try
                {
                    Bitmap bmp = new Bitmap(page.Width, page.Height);
                    page.DrawToBitmap(bmp, new Rectangle(Point.Empty, page.Size));
                    PageTransition ov = null;
                    ov = new PageTransition(bmp, delegate { if (_overlay == ov) { _content.Controls.Remove(ov); ov.Dispose(); _overlay = null; } }) { Bounds = page.Bounds };
                    _overlay = ov;
                    _content.Controls.Add(ov);
                    ov.BringToFront();
                    ov.Run();
                }
                catch { /* if the picture cannot be made, the page is simply shown */ }
            }
            page.Focus();
        }
    }
}
