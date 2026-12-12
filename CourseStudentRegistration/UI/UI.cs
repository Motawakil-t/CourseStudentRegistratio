using System;
using System.Collections.Generic;
using System.Data;
using System.Drawing;
using System.Windows.Forms;
using CourseStudentRegistration.Data;
using CourseStudentRegistration.Services;

namespace CourseStudentRegistration.UI
{
    /// <summary>Title and one line of help text at the top of each page.</summary>
    public class PageHeader : SeeThrough
    {
        public string Title = "", Subtitle = "";
        public PageHeader() { Height = (int)(76 * Math.Max(1f, FontManager.Scale)); Dock = DockStyle.Fill; }
        protected override void OnPaint(PaintEventArgs e)
        {
            TextFormatFlags f = TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix | (Rtl ? TextFormatFlags.Right | TextFormatFlags.RightToLeft : 0);
            using (Font t = FontManager.Bold(20f)) TextRenderer.DrawText(e.Graphics, Title, t, new Rectangle(2, 2, Width - 4, (int)(42 * Math.Max(1f, FontManager.Scale))), Theme.Dark, f | TextFormatFlags.VerticalCenter);
            using (Font s = FontManager.Regular(10f)) TextRenderer.DrawText(e.Graphics, Subtitle, s, new Rectangle(2, (int)(44 * Math.Max(1f, FontManager.Scale)), Width - 4, 26), Theme.Muted, f);
        }
    }

    /// <summary>Factory helpers so every screen looks the same.</summary>
    public static class UIX
    {
        public static Label Label(string text, bool bold, bool muted)
        {
            return new Label
            {
                Text = text, AutoSize = true, ForeColor = muted ? Theme.Muted : Theme.Text,
                Font = bold ? FontManager.Bold(10f) : FontManager.Regular(10f), BackColor = Color.Transparent
            };
        }

        public static PageHeader Header(string title, string subtitle)
        {
            return new PageHeader { Title = title, Subtitle = subtitle };
        }

        public static RoundButton Button(string text, BtnKind kind, EventHandler onClick)
        {
            RoundButton b = new RoundButton { Text = text, Kind = kind, Font = FontManager.Regular(10.5f) };
            using (Graphics g = b.CreateGraphics())
            {
                int w = TextRenderer.MeasureText(g, text, b.Font).Width + 44;
                b.Width = Math.Max(104, w);
            }
            b.Height = (int)(44 * Math.Max(1f, FontManager.Scale));
            if (onClick != null) b.Click += onClick;
            return b;
        }

        public static InputBox Text(int width) { return new InputBox { Width = width }; }
        public static SelectBox Combo(int width) { return new SelectBox { Width = width, Font = FontManager.Regular(10.5f) }; }
        public static DateBox Date(int width) { return new DateBox { Width = width, Font = FontManager.Regular(10.5f) }; }

        /// <summary>A label stacked on top of an input control.</summary>
        public static Panel Field(string caption, Control input, int width)
        {
            Panel p = new Panel { Width = width, Margin = new Padding(0, 0, 18, 8), BackColor = Color.Transparent };
            Label l = new Label { Text = caption, AutoSize = false, Width = width, ForeColor = Theme.Muted, Font = FontManager.Regular(9.5f), BackColor = Color.Transparent, Location = new Point(0, 0) };
            l.Height = (int)(24 * Math.Max(1f, FontManager.Scale));
            l.TextAlign = L.IsRtl ? ContentAlignment.BottomRight : ContentAlignment.BottomLeft;
            p.Controls.Add(l);
            input.Width = width;
            input.Location = new Point(0, l.Height + 2);
            p.Controls.Add(input);
            p.Height = input.Bottom + 2;
            return p;
        }

        /// <summary>Changes the width of a field made by Field() together with its label and input.</summary>
        public static void ResizeField(Control field, int width)
        {
            field.Width = width;
            foreach (Control c in field.Controls) c.Width = width;
        }

        public static FlowLayoutPanel Flow()
        {
            return new FlowLayoutPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, WrapContents = true, BackColor = Color.Transparent, Margin = new Padding(0) };
        }

        /// <summary>Glass bar that holds filters and buttons; grows with its content.</summary>
        public static CardPanel ToolbarCard(params Control[] flows)
        {
            CardPanel c = new CardPanel { AutoSize = true, AutoSizeMode = AutoSizeMode.GrowAndShrink, Dock = DockStyle.Top, Padding = new Padding(18, 12, 18, 14), Margin = new Padding(0, 0, 0, 12) };
            FlowLayoutPanel f = Flow();
            f.Dock = DockStyle.Top;
            f.FlowDirection = FlowDirection.TopDown; f.WrapContents = false;     // filters on one row, buttons on the next
            foreach (Control x in flows) f.Controls.Add(x);
            c.Controls.Add(f);
            return c;
        }

        /// <summary>Glass card holding a grid.</summary>
        public static CardPanel GridCard(DataGridView grid, Control footer)
        {
            CardPanel c = new CardPanel { Dock = DockStyle.Fill, Padding = new Padding(10, 10, 10, 16), Margin = new Padding(0) };
            c.Controls.Add(grid);
            if (footer != null) { footer.Dock = DockStyle.Bottom; c.Controls.Add(footer); }
            return c;
        }

        public static DataGridView Grid()
        {
            DataGridView g = new SmoothGrid();
            g.Dock = DockStyle.Fill;
            g.ReadOnly = true;
            g.AllowUserToAddRows = false;
            g.AllowUserToDeleteRows = false;
            g.AllowUserToResizeRows = false;
            g.MultiSelect = false;
            g.SelectionMode = DataGridViewSelectionMode.FullRowSelect;
            g.RowHeadersVisible = false;
            g.BackgroundColor = Theme.InputFill;
            g.BorderStyle = BorderStyle.None;
            g.CellBorderStyle = DataGridViewCellBorderStyle.SingleHorizontal;
            g.GridColor = Color.FromArgb(226, 235, 246);
            g.EnableHeadersVisualStyles = false;
            g.ColumnHeadersBorderStyle = DataGridViewHeaderBorderStyle.None;
            g.ColumnHeadersDefaultCellStyle.BackColor = Theme.HeaderBack;
            g.ColumnHeadersDefaultCellStyle.ForeColor = Theme.Dark;
            g.ColumnHeadersDefaultCellStyle.Font = FontManager.Bold(10f);
            g.ColumnHeadersDefaultCellStyle.SelectionBackColor = Theme.HeaderBack;
            g.ColumnHeadersDefaultCellStyle.SelectionForeColor = Theme.Dark;
            g.ColumnHeadersDefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.ColumnHeadersHeightSizeMode = DataGridViewColumnHeadersHeightSizeMode.DisableResizing;
            g.ColumnHeadersHeight = (int)(46 * Math.Max(1f, FontManager.Scale));
            g.DefaultCellStyle.Font = FontManager.Regular(10.5f);
            g.DefaultCellStyle.ForeColor = Theme.Text;
            g.DefaultCellStyle.BackColor = Theme.InputFill;
            g.DefaultCellStyle.SelectionBackColor = Theme.Selection;
            g.DefaultCellStyle.SelectionForeColor = Theme.Dark;
            g.DefaultCellStyle.Padding = new Padding(10, 0, 10, 0);
            g.RowTemplate.Height = (int)(46 * Math.Max(1f, FontManager.Scale));
            g.AutoSizeColumnsMode = DataGridViewAutoSizeColumnsMode.Fill;
            g.AutoGenerateColumns = true;
            g.ScrollBars = ScrollBars.Both;
            g.DataBindingComplete += delegate { FinishGrid(g); };      // columns exist only after binding finished, also when the grid is not shown yet
            int hover = -1;
            g.CellMouseEnter += delegate (object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0 && e.RowIndex != hover) { hover = e.RowIndex; g.InvalidateRow(e.RowIndex); } };
            g.CellMouseLeave += delegate (object s, DataGridViewCellEventArgs e) { if (e.RowIndex >= 0) { hover = -1; g.InvalidateRow(e.RowIndex); } };
            g.CellFormatting += delegate (object s, DataGridViewCellFormattingEventArgs e)
            {
                if (e.RowIndex < 0) return;
                if (e.RowIndex == hover && !g.Rows[e.RowIndex].Selected) e.CellStyle.BackColor = Theme.RowHover;
                string name = g.Columns[e.ColumnIndex].Name;
                if (name == "Remaining" && e.Value is decimal)
                {
                    decimal v = (decimal)e.Value;
                    e.CellStyle.ForeColor = v > 0m ? Theme.Danger : Theme.Primary;
                    e.CellStyle.Font = FontManager.Bold(10.5f);
                }
                else if (name == "Active" && e.Value is string) e.CellStyle.ForeColor = (string)e.Value == L.T("yes") ? Theme.Primary : Theme.Muted;
            };
            return g;
        }

        /// <summary>Applies formatting to numeric/date columns and hides the Id column after binding a DataTable.</summary>
        public static void FinishGrid(DataGridView g)
        {
            DataTable src = g.DataSource as DataTable;
            foreach (DataGridViewColumn c in g.Columns)
            {
                if (src != null && src.Columns.Contains(c.Name)) c.HeaderText = src.Columns[c.Name].Caption;
                if (c.Name == "Id" || c.Name.EndsWith("Id")) { c.Visible = false; continue; }
                c.SortMode = DataGridViewColumnSortMode.Automatic;
                c.MinimumWidth = 80;
                if (c.ValueType == typeof(decimal)) { c.DefaultCellStyle.Format = "#,##0.00"; c.DefaultCellStyle.Alignment = L.IsRtl ? DataGridViewContentAlignment.MiddleLeft : DataGridViewContentAlignment.MiddleRight; c.HeaderCell.Style.Alignment = c.DefaultCellStyle.Alignment; }
                else if (c.ValueType == typeof(DateTime)) c.DefaultCellStyle.Format = "yyyy-MM-dd";
                else if (c.ValueType == typeof(int)) { c.DefaultCellStyle.Alignment = DataGridViewContentAlignment.MiddleCenter; c.HeaderCell.Style.Alignment = DataGridViewContentAlignment.MiddleCenter; }
            }
        }

        public static int SelectedId(DataGridView g)
        {
            if (g.CurrentRow == null) return 0;
            DataRowView v = g.CurrentRow.DataBoundItem as DataRowView;
            if (v == null || !v.Row.Table.Columns.Contains("Id")) return 0;
            return Convert.ToInt32(v["Id"]);
        }

        public static DataTable Table(params object[] nameType)
        {
            DataTable t = new DataTable();
            for (int i = 0; i + 1 < nameType.Length; i += 2) t.Columns.Add((string)nameType[i], (Type)nameType[i + 1]);
            return t;
        }

        public static string Phone(string s) { return Money.NormalizeDigits(s ?? "").Trim(); }
    }
}
