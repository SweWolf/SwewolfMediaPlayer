// A TabControl that paints itself, so it follows the dark color mode.
// The native tab control ignores the dark mode of the window: it draws light tab buttons and a light frame
// around the page, which looks like a mix of light and black. This one draws everything itself, with colors
// taken from the control and from the system colors (which follow Application.SetColorMode).
//
// Self-contained: copy the file to another app and change the namespace.
//
// History:
//   2026-12-06  First version (Settings window of SweWolf Media Player).
//   2026-12-06  A tab with a disabled page cannot be chosen and is drawn grey.

using System.ComponentModel;

namespace SwewolfMediaPlayer
{
    internal class DarkTabControl : TabControl
    {
        public DarkTabControl()
        {
            SetStyle(ControlStyles.UserPaint | ControlStyles.AllPaintingInWmPaint |
                     ControlStyles.OptimizedDoubleBuffer | ControlStyles.ResizeRedraw, true);
        }

        // The color of the pages: the tab pages should have the same BackColor.
        [Browsable(false)]
        [DesignerSerializationVisibility(DesignerSerializationVisibility.Hidden)]
        public Color PageColor { get; set; } = SystemColors.Control;

        // A tab whose page is disabled (TabPage.Enabled = false) cannot be chosen, and its name is grey.
        protected override void OnSelecting(TabControlCancelEventArgs e)
        {
            if (e.TabPage is { Enabled: false })
            {
                e.Cancel = true;
            }
            base.OnSelecting(e);
        }

        protected override void OnSelectedIndexChanged(EventArgs e)
        {
            base.OnSelectedIndexChanged(e);
            Invalidate();
        }

        protected override void OnPaint(PaintEventArgs e)
        {
            Graphics g = e.Graphics;
            Color page = PageColor;
            Color border = ControlPaint.Light(page, 0.35f);
            Color idle = ControlPaint.Light(page, 0.08f);
            Color text = SystemColors.ControlText;

            g.Clear(Parent?.BackColor ?? page);
            if (TabCount == 0)
            {
                return;
            }

            // The frame of the page: from the bottom of the tab buttons to the bottom of the control.
            int top = GetTabRect(0).Bottom - 1;
            using var pen = new Pen(border);
            using (var pageBrush = new SolidBrush(page))
            {
                g.FillRectangle(pageBrush, 0, top, Width, Height - top);
            }
            g.DrawRectangle(pen, 0, top, Width - 1, Height - 1 - top);

            for (int i = 0; i < TabCount; i++)
            {
                Rectangle r = GetTabRect(i);
                bool selected = i == SelectedIndex;
                if (selected)
                {
                    r.Inflate(1, 1);   // the selected tab is a little larger than the others
                }
                using (var brush = new SolidBrush(selected ? page : idle))
                {
                    g.FillRectangle(brush, r);
                }
                g.DrawRectangle(pen, r.X, r.Y, r.Width - 1, r.Height - 1);
                if (selected)
                {
                    // Open the bottom edge so the tab joins the page.
                    using var join = new Pen(page);
                    g.DrawLine(join, r.Left + 1, r.Bottom - 1, r.Right - 2, r.Bottom - 1);
                }
                TextRenderer.DrawText(g, TabPages[i].Text, Font, r, TabPages[i].Enabled ? text : SystemColors.GrayText,
                    TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter |
                    TextFormatFlags.SingleLine | TextFormatFlags.NoPrefix | TextFormatFlags.EndEllipsis);
                if (selected && Focused && ShowFocusCues)
                {
                    Rectangle focus = r;
                    focus.Inflate(-4, -4);
                    ControlPaint.DrawFocusRectangle(g, focus, text, page);
                }
            }
        }
    }
}
