using System;
using System.Drawing;
using System.Drawing.Drawing2D;
using System.Windows.Forms;

namespace RatioMaster_source
{
    /// <summary>
    /// Premium Light Theme — blanc, gris, accents bleu ardoise.
    /// Palette : fond #F5F6FA, surface #FFFFFF, accent #2563EB, texte #1E293B
    /// </summary>
    public static class DarkTheme
    {
        // ── Palette ──────────────────────────────────────────────────────────
        public static readonly Color BgDeep      = Color.FromArgb(245, 246, 250); // fond principal
        public static readonly Color BgSurface   = Color.FromArgb(255, 255, 255); // panneaux
        public static readonly Color BgControl   = Color.FromArgb(248, 249, 252); // inputs
        public static readonly Color BgHover     = Color.FromArgb(239, 242, 255); // hover
        public static readonly Color Accent      = Color.FromArgb(37,  99,  235); // bleu premium
        public static readonly Color AccentLight = Color.FromArgb(219, 234, 254); // bleu clair
        public static readonly Color AccentDim   = Color.FromArgb(96,  165, 250); // bleu moyen
        public static readonly Color TextPrimary = Color.FromArgb(30,  41,  59);  // quasi-noir
        public static readonly Color TextSecond  = Color.FromArgb(100, 116, 139); // gris moyen
        public static readonly Color TextDisabled= Color.FromArgb(180, 190, 210);
        public static readonly Color Border      = Color.FromArgb(226, 232, 240); // gris clair
        public static readonly Color BorderFocus = Color.FromArgb(37,  99,  235);
        public static readonly Color Success     = Color.FromArgb(22,  163, 74);
        public static readonly Color SuccessLight= Color.FromArgb(220, 252, 231);
        public static readonly Color Danger      = Color.FromArgb(220, 38,  38);
        public static readonly Color DangerLight = Color.FromArgb(254, 226, 226);
        public static readonly Color Warning     = Color.FromArgb(217, 119, 6);

        public static readonly Font FontMain  = new Font("Segoe UI", 8.5f, FontStyle.Regular);
        public static readonly Font FontBold  = new Font("Segoe UI", 8.5f, FontStyle.Bold);
        public static readonly Font FontSmall = new Font("Segoe UI", 7.5f, FontStyle.Regular);

        // ── Point d'entrée Form ───────────────────────────────────────────────
        public static void Apply(Form form)
        {
            form.BackColor = BgDeep;
            form.ForeColor = TextPrimary;
            form.Font      = FontMain;
            StyleMenuStrip(form);
            StyleStatusStrip(form);
            ApplyRecursive(form);
        }

        // ── Point d'entrée Control (pour les TabPages) ────────────────────────
        public static void Apply(Control root)
        {
            root.BackColor = BgDeep;
            root.ForeColor = TextPrimary;
            root.Font      = FontMain;
            ApplyRecursive(root);
        }

        // ── Parcours récursif ─────────────────────────────────────────────────
        private static void ApplyRecursive(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                ApplyControl(c);
                if (c.Controls.Count > 0)
                    ApplyRecursive(c);
            }
        }

        private static void ApplyControl(Control c)
        {
            c.Font = FontMain;
            switch (c)
            {
                case Button btn:      StyleButton(btn);       break;
                case TextBox tb:      StyleTextBox(tb);       break;
                case RichTextBox rtb: StyleRichTextBox(rtb);  break;
                case ComboBox cb:     StyleComboBox(cb);      break;
                case CheckBox chk:    StyleCheckBox(chk);     break;
                case Label lbl:       StyleLabel(lbl);        break;
                case TabControl tc:   StyleTabControl(tc);    break;
                case StatusStrip ss:  StyleStatusStripControl(ss); break;
                case MenuStrip ms:    StyleMenuStripControl(ms);   break;
                case Panel p:
                    p.BackColor = BgDeep;
                    p.ForeColor = TextPrimary;
                    break;
                case GroupBox gb:
                    gb.BackColor = BgSurface;
                    gb.ForeColor = Accent;
                    gb.Font      = FontBold;
                    break;
                default:
                    c.BackColor = BgDeep;
                    c.ForeColor = TextPrimary;
                    break;
            }
        }

        // ── Boutons ───────────────────────────────────────────────────────────
        private static void StyleButton(Button btn)
        {
            btn.FlatStyle = FlatStyle.Flat;
            btn.Font      = FontBold;
            btn.Cursor    = Cursors.Hand;
            btn.FlatAppearance.BorderSize = 1;
            string n = btn.Name.ToLower();

            if (n.Contains("start"))
            {
                btn.BackColor = Success;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor        = Color.FromArgb(15, 130, 55);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(20, 185, 80);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(15, 130, 55);
            }
            else if (n.Contains("stop"))
            {
                btn.BackColor = Danger;
                btn.ForeColor = Color.White;
                btn.FlatAppearance.BorderColor        = Color.FromArgb(180, 20, 20);
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(240, 50, 50);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(180, 20, 20);
            }
            else if (n.Contains("browse"))
            {
                btn.BackColor = BgControl;
                btn.ForeColor = Accent;
                btn.FlatAppearance.BorderColor        = Border;
                btn.FlatAppearance.MouseOverBackColor = AccentLight;
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(200, 220, 255);
            }
            else if (n.Contains("manual") || n.Contains("update"))
            {
                btn.BackColor = AccentLight;
                btn.ForeColor = Accent;
                btn.FlatAppearance.BorderColor        = AccentDim;
                btn.FlatAppearance.MouseOverBackColor = Color.FromArgb(190, 215, 255);
                btn.FlatAppearance.MouseDownBackColor = Color.FromArgb(170, 200, 255);
            }
            else
            {
                btn.BackColor = BgSurface;
                btn.ForeColor = TextPrimary;
                btn.FlatAppearance.BorderColor        = Border;
                btn.FlatAppearance.MouseOverBackColor = BgHover;
                btn.FlatAppearance.MouseDownBackColor = AccentLight;
            }

            btn.UseVisualStyleBackColor = false;
            btn.Paint -= Button_Paint;
            btn.Paint += Button_Paint;
        }

        private static void Button_Paint(object sender, PaintEventArgs e)
        {
            var btn = (Button)sender;
            var g   = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using (var path  = RoundRect(btn.ClientRectangle, 5))
            using (var brush = new SolidBrush(btn.BackColor))
                g.FillPath(brush, path);

            using (var path = RoundRect(btn.ClientRectangle, 5))
            using (var pen  = new Pen(btn.FlatAppearance.BorderColor, 1))
                g.DrawPath(pen, path);

            TextRenderer.DrawText(g, btn.Text, btn.Font, btn.ClientRectangle,
                btn.Enabled ? btn.ForeColor : TextDisabled,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        }

        // ── TextBox ───────────────────────────────────────────────────────────
        private static void StyleTextBox(TextBox tb)
        {
            tb.BackColor   = BgSurface;
            tb.ForeColor   = TextPrimary;
            tb.BorderStyle = BorderStyle.FixedSingle;
        }

        // ── RichTextBox ───────────────────────────────────────────────────────
        private static void StyleRichTextBox(RichTextBox rtb)
        {
            rtb.BackColor   = Color.FromArgb(252, 253, 255);
            rtb.ForeColor   = Color.FromArgb(30, 41, 59);
            rtb.BorderStyle = BorderStyle.None;
            rtb.Font        = new Font("Consolas", 8.5f);
        }

        // ── ComboBox ──────────────────────────────────────────────────────────
        private static void StyleComboBox(ComboBox cb)
        {
            cb.BackColor = BgSurface;
            cb.ForeColor = TextPrimary;
            cb.FlatStyle = FlatStyle.Flat;
            cb.DrawMode  = DrawMode.OwnerDrawFixed;
            cb.DrawItem -= ComboBox_DrawItem;
            cb.DrawItem += ComboBox_DrawItem;
        }

        private static void ComboBox_DrawItem(object sender, DrawItemEventArgs e)
        {
            if (e.Index < 0) return;
            var cb  = (ComboBox)sender;
            bool sel = (e.State & DrawItemState.Selected) != 0;
            e.Graphics.FillRectangle(new SolidBrush(sel ? AccentLight : BgSurface), e.Bounds);
            e.Graphics.DrawString(cb.Items[e.Index].ToString(), cb.Font,
                new SolidBrush(sel ? Accent : TextPrimary), e.Bounds.X + 4, e.Bounds.Y + 2);
        }

        // ── CheckBox ──────────────────────────────────────────────────────────
        private static void StyleCheckBox(CheckBox chk)
        {
            chk.BackColor = Color.Transparent;
            chk.ForeColor = TextSecond;
            chk.FlatStyle = FlatStyle.Flat;
            chk.FlatAppearance.BorderColor     = Border;
            chk.FlatAppearance.CheckedBackColor = AccentLight;
        }

        // ── Label ─────────────────────────────────────────────────────────────
        private static void StyleLabel(Label lbl)
        {
            lbl.BackColor = Color.Transparent;
            lbl.ForeColor = TextSecond;
        }

        // ── TabControl ────────────────────────────────────────────────────────
        private static void StyleTabControl(TabControl tc)
        {
            tc.DrawMode   = TabDrawMode.OwnerDrawFixed;
            tc.Appearance = TabAppearance.Normal;
            tc.SizeMode   = TabSizeMode.Normal;
            tc.BackColor  = BgDeep;
            tc.DrawItem  -= TabControl_DrawItem;
            tc.DrawItem  += TabControl_DrawItem;
        }

        private static void TabControl_DrawItem(object sender, DrawItemEventArgs e)
        {
            var tc  = (TabControl)sender;
            var tab = tc.TabPages[e.Index];
            bool sel = tc.SelectedIndex == e.Index;
            var g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;

            Color bg = sel ? BgSurface : BgDeep;
            g.FillRectangle(new SolidBrush(bg), e.Bounds);

            if (sel)
            {
                // Barre accent bleu en bas
                var bar = new Rectangle(e.Bounds.X, e.Bounds.Bottom - 2, e.Bounds.Width, 2);
                g.FillRectangle(new SolidBrush(Accent), bar);
            }

            Color fg = sel ? Accent : TextSecond;
            TextRenderer.DrawText(g, tab.Text,
                sel ? FontBold : FontMain, e.Bounds, fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter);
        }

        // ── MenuStrip ─────────────────────────────────────────────────────────
        private static void StyleMenuStrip(Form form)
        {
            foreach (Control c in form.Controls)
                if (c is MenuStrip ms) StyleMenuStripControl(ms);
        }

        private static void StyleMenuStripControl(MenuStrip ms)
        {
            ms.BackColor = BgSurface;
            ms.ForeColor = TextPrimary;
            ms.Renderer  = new LightMenuRenderer();
            foreach (ToolStripMenuItem item in ms.Items)
                StyleMenuItem(item);
        }

        private static void StyleMenuItem(ToolStripMenuItem item)
        {
            item.BackColor = BgSurface;
            item.ForeColor = TextPrimary;
            foreach (ToolStripItem sub in item.DropDownItems)
            {
                sub.BackColor = BgSurface;
                sub.ForeColor = TextPrimary;
                if (sub is ToolStripMenuItem tsm) StyleMenuItem(tsm);
            }
        }

        // ── StatusStrip ───────────────────────────────────────────────────────
        private static void StyleStatusStrip(Form form)
        {
            foreach (Control c in form.Controls)
                if (c is StatusStrip ss) StyleStatusStripControl(ss);
        }

        private static void StyleStatusStripControl(StatusStrip ss)
        {
            ss.BackColor  = BgSurface;
            ss.ForeColor  = TextSecond;
            ss.SizingGrip = false;
            ss.Renderer   = new LightStatusRenderer();
            foreach (ToolStripItem item in ss.Items)
            {
                item.BackColor = BgSurface;
                item.ForeColor = TextSecond;
            }
        }

        // ── MagneticPanels ────────────────────────────────────────────────────
        public static void ApplyMagneticPanels(Control parent)
        {
            foreach (Control c in parent.Controls)
            {
                if (c is MagneticPanel mp)
                {
                    mp.CaptionStartColor = Color.FromArgb(37, 99, 235);  // bleu accent
                    mp.CaptionEndColor   = Color.FromArgb(29, 78, 216);  // bleu foncé
                    mp.ForeColor         = Color.White;
                    mp.BackColor         = BgSurface;
                }
                if (c.Controls.Count > 0)
                    ApplyMagneticPanels(c);
            }
        }

        // ── Helper arrondi ────────────────────────────────────────────────────
        private static GraphicsPath RoundRect(Rectangle r, int radius)
        {
            var path = new GraphicsPath();
            int d = radius * 2;
            path.AddArc(r.X,         r.Y,         d, d, 180, 90);
            path.AddArc(r.Right - d, r.Y,         d, d, 270, 90);
            path.AddArc(r.Right - d, r.Bottom - d, d, d, 0,   90);
            path.AddArc(r.X,         r.Bottom - d, d, d, 90,  90);
            path.CloseFigure();
            return path;
        }

        // ── Renderers custom ──────────────────────────────────────────────────
        private class LightMenuRenderer : ToolStripProfessionalRenderer
        {
            public LightMenuRenderer() : base(new LightColorTable()) { }

            protected override void OnRenderMenuItemBackground(ToolStripItemRenderEventArgs e)
            {
                var g = e.Graphics;
                var r = new Rectangle(Point.Empty, e.Item.Size);
                Color bg = e.Item.Selected ? AccentLight : BgSurface;
                g.FillRectangle(new SolidBrush(bg), r);
                if (e.Item.Selected)
                    using (var pen = new Pen(AccentDim, 1))
                        g.DrawRectangle(pen, 0, 0, r.Width - 1, r.Height - 1);
            }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.FillRectangle(new SolidBrush(BgSurface), e.AffectedBounds);
            }

            protected override void OnRenderSeparator(ToolStripSeparatorRenderEventArgs e)
            {
                int y = e.Item.Height / 2;
                e.Graphics.DrawLine(new Pen(Border, 1), 4, y, e.Item.Width - 4, y);
            }

            protected override void OnRenderItemText(ToolStripItemTextRenderEventArgs e)
            {
                e.TextColor = e.Item.Selected ? Accent : TextPrimary;
                base.OnRenderItemText(e);
            }
        }

        private class LightStatusRenderer : ToolStripProfessionalRenderer
        {
            public LightStatusRenderer() : base(new LightColorTable()) { }

            protected override void OnRenderToolStripBackground(ToolStripRenderEventArgs e)
            {
                e.Graphics.FillRectangle(new SolidBrush(BgSurface), e.AffectedBounds);
            }

            protected override void OnRenderToolStripBorder(ToolStripRenderEventArgs e)
            {
                e.Graphics.DrawLine(new Pen(Border, 1), 0, 0, e.ToolStrip.Width, 0);
            }
        }

        private class LightColorTable : ProfessionalColorTable
        {
            public override Color MenuItemSelected                  => AccentLight;
            public override Color MenuItemBorder                    => AccentDim;
            public override Color MenuBorder                        => Border;
            public override Color MenuItemSelectedGradientBegin     => AccentLight;
            public override Color MenuItemSelectedGradientEnd       => AccentLight;
            public override Color ToolStripDropDownBackground       => BgSurface;
            public override Color ImageMarginGradientBegin          => BgSurface;
            public override Color ImageMarginGradientMiddle         => BgSurface;
            public override Color ImageMarginGradientEnd            => BgSurface;
        }
    }
}
