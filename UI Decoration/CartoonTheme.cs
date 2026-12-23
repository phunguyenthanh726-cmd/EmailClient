using System.Drawing.Drawing2D;
using System.Reflection;

namespace EmailClient.UI;

internal enum ToyButtonStyle
{
    Green,
    Sky,
    Coral,
    Orchid,
    Cloud
}

internal enum HeroIconKind
{
    EnvelopeBuddy,
    OpenLetter,
    PaperPlane
}

/// <summary>
/// Lớp tiện ích vẽ giao diện Cartoon (phong cách Duolingo / Blooket / Kahoot).
/// Sinh viên không cần chỉnh sửa file này khi làm bài thực hành NT106 Lab 5.
/// </summary>
internal static class CartoonTheme
{
    // Bảng màu Cartoon đồng bộ
    public static readonly Color CanvasBg = Color.FromArgb(238, 245, 255);
    public static readonly Color HeroPurple = Color.FromArgb(108, 60, 233);
    public static readonly Color HeroPurpleLedge = Color.FromArgb(74, 33, 184);
    public static readonly Color CardBg = Color.White;
    public static readonly Color CardBorder = Color.FromArgb(211, 223, 239);
    public static readonly Color CardLedge = Color.FromArgb(195, 212, 235);

    public static readonly Color CreamGoldBg = Color.FromArgb(255, 251, 235);
    public static readonly Color CreamGoldBorder = Color.FromArgb(246, 210, 101);
    public static readonly Color CreamGoldLedge = Color.FromArgb(229, 184, 59);

    public static readonly Color SoftStripBg = Color.FromArgb(245, 248, 255);
    public static readonly Color SubtleDivider = Color.FromArgb(224, 234, 247);

    public static readonly Color InputBg = Color.FromArgb(248, 251, 255);
    public static readonly Color InputBorder = Color.FromArgb(208, 221, 236);
    public static readonly Color InputFocusBorder = Color.FromArgb(28, 176, 246);
    public static readonly Color InputDisabledBg = Color.FromArgb(241, 245, 249);
    public static readonly Color InputCrease = Color.FromArgb(226, 236, 247);

    public static readonly Color DuoGreen = Color.FromArgb(88, 204, 2);
    public static readonly Color DuoGreenHover = Color.FromArgb(101, 221, 12);
    public static readonly Color DuoGreenLedge = Color.FromArgb(70, 163, 2);
    public static readonly Color DuoGreenShine = Color.FromArgb(137, 226, 25);

    public static readonly Color DuoSky = Color.FromArgb(28, 176, 246);
    public static readonly Color DuoSkyHover = Color.FromArgb(55, 188, 250);
    public static readonly Color DuoSkyLedge = Color.FromArgb(20, 140, 201);

    public static readonly Color DuoCoral = Color.FromArgb(255, 75, 75);
    public static readonly Color DuoCoralHover = Color.FromArgb(255, 100, 100);
    public static readonly Color DuoCoralLedge = Color.FromArgb(214, 40, 40);

    public static readonly Color DuoGold = Color.FromArgb(255, 200, 0);
    public static readonly Color DuoGoldLedge = Color.FromArgb(217, 155, 0);
    public static readonly Color DuoGoldText = Color.FromArgb(89, 58, 0);

    public static readonly Color FoxOrange = Color.FromArgb(255, 150, 0);
    public static readonly Color FoxOrangeLedge = Color.FromArgb(204, 119, 0);

    public static readonly Color OrchidPurple = Color.FromArgb(168, 85, 247);
    public static readonly Color OrchidHover = Color.FromArgb(185, 117, 249);
    public static readonly Color OrchidLedge = Color.FromArgb(126, 34, 206);
    public static readonly Color OrchidSoftBg = Color.FromArgb(243, 232, 255);
    public static readonly Color OrchidSoftHover = Color.FromArgb(233, 213, 255);
    public static readonly Color OrchidTextDark = Color.FromArgb(107, 33, 168);

    public static readonly Color CloudBorder = Color.FromArgb(203, 213, 225);
    public static readonly Color CloudLedge = Color.FromArgb(186, 200, 218);
    public static readonly Color CloudHover = Color.FromArgb(241, 245, 249);

    public static readonly Color DisabledTop = Color.FromArgb(229, 231, 235);
    public static readonly Color DisabledLedge = Color.FromArgb(203, 213, 225);
    public static readonly Color DisabledText = Color.FromArgb(156, 163, 175);

    public static readonly Color NeutralPillBg = Color.FromArgb(241, 245, 249);
    public static readonly Color NeutralPillLedge = Color.FromArgb(190, 204, 224);
    public static readonly Color NeutralPillText = Color.FromArgb(71, 85, 105);

    public static readonly Color TableHeaderBg = Color.FromArgb(91, 53, 213);
    public static readonly Color TableHeaderDivider = Color.FromArgb(120, 86, 232);
    public static readonly Color RowDivider = Color.FromArgb(230, 238, 249);
    public static readonly Color RowUnreadBg = Color.FromArgb(255, 252, 235);
    public static readonly Color RowSelectedBg = Color.FromArgb(223, 242, 255);
    public static readonly Color RowHoverBg = Color.FromArgb(245, 249, 255);

    public static readonly Color TextPrimary = Color.FromArgb(30, 27, 75);
    public static readonly Color TextBody = Color.FromArgb(51, 65, 85);
    public static readonly Color TextMuted = Color.FromArgb(148, 163, 184);
    public static readonly Color TextDateUnread = Color.FromArgb(74, 33, 184);
    public static readonly Color TextDateRead = Color.FromArgb(100, 116, 139);

    public static readonly Color StatusConnected = Color.FromArgb(88, 204, 2);
    public static readonly Color StatusLoading = Color.FromArgb(255, 150, 0);
    public static readonly Color StatusDisconnected = Color.FromArgb(148, 163, 184);
    public static readonly Color StatusBarBorder = Color.FromArgb(203, 216, 234);
    public static readonly Color ProgressTrackBg = Color.FromArgb(207, 221, 240);

    public static readonly (Color Top, Color Shade)[] AvatarPalette =
    {
        (Color.FromArgb(108, 60, 233), Color.FromArgb(74, 33, 184)),   // Kahoot Purple
        (Color.FromArgb(88, 204, 2), Color.FromArgb(70, 163, 2)),     // Duolingo Green
        (Color.FromArgb(255, 150, 0), Color.FromArgb(204, 119, 0)),   // Fox Orange
        (Color.FromArgb(28, 176, 246), Color.FromArgb(20, 140, 201))  // Sky Blue
    };

    public static void EnableDoubleBuffer(params Control[] controls)
    {
        PropertyInfo? prop = typeof(Control).GetProperty("DoubleBuffered", BindingFlags.Instance | BindingFlags.NonPublic);
        if (prop is null) return;

        foreach (Control control in controls)
        {
            prop.SetValue(control, true, null);
        }
    }

    public static void StyleConfettiCanvas(Panel container, bool compact = false)
    {
        container.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(CanvasBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            using SolidBrush skyDot = new(Color.FromArgb(40, 28, 176, 246));
            using SolidBrush purpleDot = new(Color.FromArgb(30, 168, 85, 247));
            using SolidBrush goldDot = new(Color.FromArgb(55, 255, 200, 0));

            int w = container.Width;
            int h = container.Height;
            g.FillEllipse(skyDot, 10, 6, 18, 18);
            g.FillEllipse(purpleDot, w - 28, 10, 20, 20);

            if (compact)
            {
                g.FillEllipse(goldDot, 8, h - 16, 14, 14);
            }
            else
            {
                using SolidBrush greenDot = new(Color.FromArgb(35, 88, 204, 2));
                g.FillEllipse(goldDot, 8, h / 2, 16, 16);
                g.FillEllipse(greenDot, w - 22, h / 2 + 40, 18, 18);
                g.FillEllipse(goldDot, w / 2 - 120, h - 14, 14, 14);
                g.FillEllipse(skyDot, 220, h - 12, 10, 10);
            }
        };
        container.Resize += (_, _) => container.Invalidate();
    }

    public static void StyleHeroBanner(
        Panel banner,
        Panel iconPanel,
        Label titleLabel,
        Label? subtitleLabel,
        HeroIconKind iconKind)
    {
        banner.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            int w = banner.Width;
            int h = banner.Height;

            using (SolidBrush bg = new(HeroPurple))
            {
                g.FillRectangle(bg, 0, 0, w, h - 4);
            }

            g.SmoothingMode = SmoothingMode.AntiAlias;
            using (SolidBrush shapeLight = new(Color.FromArgb(24, 255, 255, 255)))
            {
                if (iconKind == HeroIconKind.EnvelopeBuddy)
                {
                    g.FillEllipse(shapeLight, w - 340, -18, 72, 72);
                    g.FillEllipse(shapeLight, 430, 26, 46, 46);
                    PointF[] diamond = { new(w - 430, 14), new(w - 414, 30), new(w - 430, 46), new(w - 446, 30) };
                    g.FillPolygon(shapeLight, diamond);
                    PointF[] tri = { new(540, 10), new(562, 42), new(518, 42) };
                    g.FillPolygon(shapeLight, tri);
                }
                else if (iconKind == HeroIconKind.OpenLetter)
                {
                    g.FillEllipse(shapeLight, w - 280, -14, 62, 62);
                    PointF[] diamond = { new(360, 10), new(374, 24), new(360, 38), new(346, 24) };
                    g.FillPolygon(shapeLight, diamond);
                }
                else
                {
                    g.FillEllipse(shapeLight, w - 260, -14, 62, 62);
                    PointF[] tri = { new(360, 10), new(380, 38), new(340, 38) };
                    g.FillPolygon(shapeLight, tri);
                }
            }

            using (SolidBrush ledge = new(HeroPurpleLedge))
            {
                g.FillRectangle(ledge, 0, h - 4, w, 4);
            }
        };

        iconPanel.Paint += (_, e) => PaintHeroIcon(e.Graphics, iconKind);

        titleLabel.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(HeroPurple);
            Rectangle shadowRect = new(0, 2, titleLabel.Width, titleLabel.Height);
            TextRenderer.DrawText(g, titleLabel.Text, titleLabel.Font, shadowRect, HeroPurpleLedge, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            TextRenderer.DrawText(g, titleLabel.Text, titleLabel.Font, titleLabel.ClientRectangle, Color.White, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        };

        if (subtitleLabel is not null)
        {
            subtitleLabel.Paint += (_, e) =>
            {
                Graphics g = e.Graphics;
                g.Clear(HeroPurple);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                RectangleF rect = new(0.5f, 0.5f, subtitleLabel.Width - 1.5f, subtitleLabel.Height - 1.5f);
                using GraphicsPath path = CreateRoundedRectPath(rect, 11f);
                using SolidBrush bg = new(Color.FromArgb(60, 255, 255, 255));
                g.FillPath(bg, path);
                TextRenderer.DrawText(g, subtitleLabel.Text, subtitleLabel.Font, subtitleLabel.ClientRectangle, Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
            };
        }
    }

    private static void PaintHeroIcon(Graphics g, HeroIconKind kind)
    {
        g.Clear(HeroPurple);
        g.SmoothingMode = SmoothingMode.AntiAlias;
        g.PixelOffsetMode = PixelOffsetMode.HighQuality;

        switch (kind)
        {
            case HeroIconKind.EnvelopeBuddy:
            {
                using (GraphicsPath shadowPath = CreateRoundedRectPath(new RectangleF(4, 10, 38, 28), 7f))
                using (SolidBrush shadowBrush = new(HeroPurpleLedge))
                {
                    g.FillPath(shadowBrush, shadowPath);
                }

                using (GraphicsPath bodyPath = CreateRoundedRectPath(new RectangleF(4, 7, 38, 27), 7f))
                using (SolidBrush whiteBrush = new(Color.White))
                using (Pen outline = new(Color.FromArgb(49, 25, 118), 2f))
                using (Pen flapPen = new(Color.FromArgb(203, 213, 225), 1.8f))
                {
                    g.FillPath(whiteBrush, bodyPath);
                    g.DrawLine(flapPen, 8, 12, 23, 21);
                    g.DrawLine(flapPen, 38, 12, 23, 21);
                    g.DrawPath(outline, bodyPath);
                }

                using SolidBrush eyeBrush = new(TextPrimary);
                using SolidBrush glintBrush = new(Color.White);
                g.FillEllipse(eyeBrush, 13, 18, 5, 5.5f);
                g.FillEllipse(eyeBrush, 28, 18, 5, 5.5f);
                g.FillEllipse(glintBrush, 14.5f, 19, 1.8f, 1.8f);
                g.FillEllipse(glintBrush, 29.5f, 19, 1.8f, 1.8f);

                using SolidBrush cheekBrush = new(Color.FromArgb(140, 255, 128, 171));
                g.FillEllipse(cheekBrush, 9, 23.5f, 5, 3);
                g.FillEllipse(cheekBrush, 32, 23.5f, 5, 3);

                using Pen smilePen = new(TextPrimary, 1.7f) { StartCap = LineCap.Round, EndCap = LineCap.Round };
                g.DrawArc(smilePen, 19.5f, 22.5f, 7, 5, 15, 150);

                using SolidBrush greenDot = new(DuoGreen);
                using Pen greenOutline = new(Color.White, 1.6f);
                g.FillEllipse(greenDot, 33, 2, 11, 11);
                g.DrawEllipse(greenOutline, 33, 2, 11, 11);
                break;
            }
            case HeroIconKind.OpenLetter:
            {
                using (GraphicsPath pp = CreateRoundedRectPath(new RectangleF(8, 3, 22, 18), 4f))
                using (SolidBrush pb = new(DuoGold))
                {
                    g.FillPath(pb, pp);
                }

                using (GraphicsPath ep = CreateRoundedRectPath(new RectangleF(4, 10, 30, 20), 5f))
                using (SolidBrush eb = new(Color.White))
                using (Pen outline = new(HeroPurpleLedge, 2f))
                {
                    g.FillPath(eb, ep);
                    g.DrawLine(outline, 7, 13, 19, 22);
                    g.DrawLine(outline, 31, 13, 19, 22);
                    g.DrawPath(outline, ep);
                }
                break;
            }
            case HeroIconKind.PaperPlane:
            {
                PointF[] shadow = { new(5, 19), new(35, 8), new(24, 31), new(18, 22) };
                using (SolidBrush sb = new(HeroPurpleLedge))
                {
                    g.FillPolygon(sb, shadow);
                }

                PointF[] plane = { new(4, 16), new(34, 5), new(23, 28), new(17, 19) };
                using (SolidBrush wb = new(Color.White))
                using (Pen outline = new(HeroPurpleLedge, 1.8f) { LineJoin = LineJoin.Round })
                {
                    g.FillPolygon(wb, plane);
                    g.DrawPolygon(outline, plane);
                }

                PointF[] fold = { new(17, 19), new(34, 5), new(14, 26) };
                using (SolidBrush fb = new(DuoGold))
                {
                    g.FillPolygon(fb, fold);
                }
                break;
            }
        }
    }

    public static void StyleHeroPill(
        Label pill,
        Func<(Color Top, Color Ledge, Color Text)> colorProvider,
        bool glossy = true)
    {
        pill.Paint += (_, e) =>
        {
            (Color top, Color ledge, Color textColor) = colorProvider();
            Graphics g = e.Graphics;
            g.Clear(HeroPurple);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            float faceH = pill.Height - 4f;
            float radius = glossy ? 12f : 11f;

            using (GraphicsPath lp = CreateRoundedRectPath(new RectangleF(0.5f, 3.5f, pill.Width - 1.5f, faceH), radius))
            using (SolidBrush lb = new(ledge))
            {
                g.FillPath(lb, lp);
            }

            using (GraphicsPath fp = CreateRoundedRectPath(new RectangleF(0.5f, 0.5f, pill.Width - 1.5f, faceH), radius))
            using (SolidBrush fb = new(top))
            {
                g.FillPath(fb, fp);
                if (glossy)
                {
                    using GraphicsPath sp = CreateRoundedRectPath(new RectangleF(8, 3, Math.Max(12, pill.Width - 16), 4.5f), 2.2f);
                    using SolidBrush sb = new(Color.FromArgb(55, 255, 255, 255));
                    g.FillPath(sb, sp);
                }
            }

            TextRenderer.DrawText(
                g,
                pill.Text,
                pill.Font,
                new Rectangle(0, 0, pill.Width, (int)Math.Round(faceH)),
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        };
    }

    public static void StyleChunkyCard(Panel card, Color? fill = null, Color? border = null, Color? ledge = null)
    {
        Color fillColor = fill ?? CardBg;
        Color borderColor = border ?? CardBorder;
        Color ledgeColor = ledge ?? CardLedge;

        card.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(CanvasBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            const float ledgeDepth = 4f;
            const float radius = 15f;

            using (GraphicsPath lp = CreateRoundedRectPath(new RectangleF(1f, ledgeDepth + 1f, card.Width - 2.5f, card.Height - ledgeDepth - 2f), radius))
            using (SolidBrush lb = new(ledgeColor))
            {
                g.FillPath(lb, lp);
            }

            using (GraphicsPath fp = CreateRoundedRectPath(new RectangleF(1f, 1f, card.Width - 2.5f, card.Height - ledgeDepth - 2f), radius))
            using (SolidBrush fb = new(fillColor))
            using (Pen bp = new(borderColor, 2f))
            {
                g.FillPath(fb, fp);
                g.DrawPath(bp, fp);
            }
        };
        card.Resize += (_, _) => card.Invalidate();
    }

    public static void StyleInputBox(Panel container, TextBox textBox, int reserveRight = 0, Control? trailingControl = null)
    {
        void SyncColors()
        {
            bool isFocused = textBox.Focused && textBox.Enabled;
            Color bg = textBox.Enabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;

            if (textBox.BackColor != bg)
            {
                textBox.BackColor = bg;
            }
            if (trailingControl is not null && trailingControl.BackColor != bg)
            {
                trailingControl.BackColor = bg;
            }
        }

        container.Paint += (_, e) =>
        {
            bool isFocused = textBox.Focused && textBox.Enabled;
            Color bg = textBox.Enabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;
            Color border = isFocused ? InputFocusBorder : InputBorder;
            float borderWidth = isFocused ? 2.4f : 1.8f;

            Graphics g = e.Graphics;
            g.Clear(CardBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new(1.2f, 1.2f, container.Width - 2.6f, container.Height - 2.6f);
            using GraphicsPath path = CreateRoundedRectPath(rect, 10f);
            using SolidBrush fill = new(bg);
            g.FillPath(fill, path);

            if (textBox.Enabled)
            {
                g.SetClip(path);
                using Pen crease = new(isFocused ? Color.FromArgb(224, 244, 255) : InputCrease, 2.5f);
                g.DrawLine(crease, 4, 2.5f, container.Width - 4, 2.5f);
                g.ResetClip();
            }

            using Pen pen = new(border, borderWidth);
            g.DrawPath(pen, path);
        };

        void LayoutInner()
        {
            const int left = 12;
            int rightPad = reserveRight > 0 ? reserveRight + 8 : 12;
            int width = Math.Max(20, container.ClientSize.Width - left - rightPad);
            int height = textBox.PreferredHeight;
            int top = Math.Max(4, (container.ClientSize.Height - height) / 2);
            Rectangle target = new(left, top, width, height);
            if (textBox.Bounds != target)
            {
                textBox.Bounds = target;
            }
        }

        container.HandleCreated += (_, _) => { SyncColors(); LayoutInner(); };
        container.DpiChangedAfterParent += (_, _) => LayoutInner();
        container.Resize += (_, _) => { LayoutInner(); container.Invalidate(); };
        container.MouseDown += (_, _) => { if (textBox.Enabled && !textBox.Focused) textBox.Focus(); };
        textBox.Enter += (_, _) => { SyncColors(); container.Invalidate(); };
        textBox.Leave += (_, _) => { SyncColors(); container.Invalidate(); };
        textBox.EnabledChanged += (_, _) => { SyncColors(); container.Invalidate(); };

        SyncColors();
        LayoutInner();
    }

    public static void StyleMultilineInputBox(Panel container, TextBox textBox, Label? placeholder = null)
    {
        bool lastFocused = textBox.Focused && textBox.Enabled;
        bool lastEnabled = textBox.Enabled;

        Padding targetPadding = new(12, 10, 10, 10);
        if (container.Padding != targetPadding)
        {
            container.Padding = targetPadding;
        }

        if (placeholder is not null)
        {
            placeholder.AutoSize = true;
            placeholder.Anchor = AnchorStyles.Top | AnchorStyles.Left;
            placeholder.Cursor = Cursors.IBeam;
            Point targetLoc = new(14, 11);
            if (placeholder.Location != targetLoc)
            {
                placeholder.Location = targetLoc;
            }
        }

        void SyncState(bool repaintBorder)
        {
            bool isEnabled = textBox.Enabled;
            bool isFocused = textBox.Focused && isEnabled;
            Color bg = isEnabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;

            if (textBox.BackColor != bg)
            {
                textBox.BackColor = bg;
            }

            if (placeholder is not null)
            {
                if (placeholder.BackColor != bg)
                {
                    placeholder.BackColor = bg;
                }
                bool shouldShow = !isFocused && textBox.TextLength == 0;
                if (placeholder.Visible != shouldShow)
                {
                    placeholder.Visible = shouldShow;
                }
            }

            if (repaintBorder || isFocused != lastFocused || isEnabled != lastEnabled)
            {
                lastFocused = isFocused;
                lastEnabled = isEnabled;
                container.Invalidate();
            }
        }

        container.Paint += (_, e) =>
        {
            bool isEnabled = textBox.Enabled;
            bool isFocused = textBox.Focused && isEnabled;
            Color bg = isEnabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;
            Color border = isFocused ? InputFocusBorder : InputBorder;
            float borderWidth = isFocused ? 2.4f : 1.8f;

            Graphics g = e.Graphics;
            g.Clear(CardBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new(1.2f, 1.2f, container.Width - 2.6f, container.Height - 2.6f);
            using GraphicsPath path = CreateRoundedRectPath(rect, 12f);
            using SolidBrush fill = new(bg);
            g.FillPath(fill, path);

            if (isEnabled)
            {
                g.SetClip(path);
                using Pen crease = new(isFocused ? Color.FromArgb(224, 244, 255) : InputCrease, 2.5f);
                g.DrawLine(crease, 6, 2.5f, container.Width - 6, 2.5f);
                g.ResetClip();
            }

            using Pen pen = new(border, borderWidth);
            g.DrawPath(pen, path);
        };

        container.HandleCreated += (_, _) => SyncState(repaintBorder: true);
        container.Resize += (_, _) => container.Invalidate();
        container.MouseDown += (_, _) => { if (textBox.Enabled && !textBox.Focused) textBox.Focus(); };
        if (placeholder is not null)
        {
            placeholder.MouseDown += (_, _) => { if (textBox.Enabled && !textBox.Focused) textBox.Focus(); };
        }

        textBox.Enter += (_, _) => SyncState(repaintBorder: true);
        textBox.Leave += (_, _) => SyncState(repaintBorder: true);
        textBox.EnabledChanged += (_, _) => SyncState(repaintBorder: true);
        textBox.TextChanged += (_, _) => SyncState(repaintBorder: false);

        SyncState(repaintBorder: true);
    }

    public static void StyleToyButton(Button btn, ToyButtonStyle style)
    {
        bool hovered = false;
        bool pressed = false;

        btn.MouseEnter += (_, _) => { hovered = true; btn.Invalidate(); };
        btn.MouseLeave += (_, _) => { hovered = false; pressed = false; btn.Invalidate(); };
        btn.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { pressed = true; btn.Invalidate(); } };
        btn.MouseUp += (_, _) => { pressed = false; btn.Invalidate(); };
        btn.EnabledChanged += (_, _) => btn.Invalidate();

        btn.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            Color clearBg = btn.Parent is { BackColor.A: 255 } parent ? parent.BackColor : CardBg;
            g.Clear(clearBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            Color topColor;
            Color ledgeColor;
            Color textColor;
            Color? borderColor = null;

            if (!btn.Enabled)
            {
                topColor = DisabledTop;
                ledgeColor = DisabledLedge;
                textColor = DisabledText;
            }
            else
            {
                switch (style)
                {
                    case ToyButtonStyle.Green:
                        topColor = hovered ? DuoGreenHover : DuoGreen;
                        ledgeColor = DuoGreenLedge;
                        textColor = Color.White;
                        break;
                    case ToyButtonStyle.Sky:
                        topColor = hovered ? DuoSkyHover : DuoSky;
                        ledgeColor = DuoSkyLedge;
                        textColor = Color.White;
                        break;
                    case ToyButtonStyle.Coral:
                        topColor = hovered ? DuoCoralHover : DuoCoral;
                        ledgeColor = DuoCoralLedge;
                        textColor = Color.White;
                        break;
                    case ToyButtonStyle.Orchid:
                        topColor = hovered ? OrchidHover : OrchidPurple;
                        ledgeColor = OrchidLedge;
                        textColor = Color.White;
                        break;
                    default:
                        topColor = hovered ? CloudHover : Color.White;
                        ledgeColor = CloudLedge;
                        textColor = TextPrimary;
                        borderColor = CloudBorder;
                        break;
                }
            }

            const float ledgeDepth = 4f;
            float pressOffset = pressed && btn.Enabled ? 3f : 0f;
            float faceH = btn.Height - ledgeDepth - 1f;
            const float radius = 11f;

            using (GraphicsPath lp = CreateRoundedRectPath(new RectangleF(0.5f, ledgeDepth + 0.5f, btn.Width - 1.5f, faceH), radius))
            using (SolidBrush lb = new(ledgeColor))
            {
                g.FillPath(lb, lp);
            }

            RectangleF faceRect = new(0.5f, pressOffset + 0.5f, btn.Width - 1.5f, faceH);
            using (GraphicsPath fp = CreateRoundedRectPath(faceRect, radius))
            using (SolidBrush fb = new(topColor))
            {
                g.FillPath(fb, fp);
                if (borderColor.HasValue)
                {
                    using Pen bp = new(borderColor.Value, 1.8f);
                    g.DrawPath(bp, fp);
                }
                else if (btn.Enabled)
                {
                    using GraphicsPath sp = CreateRoundedRectPath(new RectangleF(faceRect.X + 8f, faceRect.Y + 3f, Math.Max(14f, faceRect.Width - 16f), 5.5f), 2.75f);
                    using SolidBrush sb = new(Color.FromArgb(60, 255, 255, 255));
                    g.FillPath(sb, sp);
                }
            }

            TextRenderer.DrawText(
                g,
                btn.Text,
                btn.Font,
                new Rectangle(0, (int)Math.Round(pressOffset), btn.Width, (int)Math.Round(faceH)),
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
    }

    public static void StyleAttachmentChip(Button chip, Form owner)
    {
        float scale = owner.DeviceDpi / 96f;
        chip.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
        Size textSize = TextRenderer.MeasureText(chip.Text, chip.Font);
        chip.BackColor = CreamGoldBg;
        chip.FlatStyle = FlatStyle.Flat;
        chip.FlatAppearance.BorderSize = 0;
        chip.Cursor = Cursors.Hand;
        chip.Size = new Size(Math.Min((int)(350 * scale), textSize.Width + (int)(30 * scale)), Math.Max(32, (int)Math.Ceiling(textSize.Height + 14 * scale)));
        chip.Margin = new Padding(0, 0, (int)(10 * scale), 0);

        bool hovered = false;
        chip.MouseEnter += (_, _) => { hovered = true; chip.Invalidate(); };
        chip.MouseLeave += (_, _) => { hovered = false; chip.Invalidate(); };
        chip.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(CreamGoldBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            const float ledge = 3f;
            float faceH = chip.Height - ledge - 1f;
            float radius = faceH / 2f;

            using (GraphicsPath lp = CreateRoundedRectPath(new RectangleF(0.5f, ledge + 0.5f, chip.Width - 1.5f, faceH), radius))
            using (SolidBrush lb = new(hovered ? DuoSkyLedge : CreamGoldLedge))
            {
                g.FillPath(lb, lp);
            }

            using (GraphicsPath fp = CreateRoundedRectPath(new RectangleF(0.5f, 0.5f, chip.Width - 1.5f, faceH), radius))
            using (SolidBrush fb = new(hovered ? DuoSky : Color.White))
            using (Pen border = new(hovered ? DuoSky : CreamGoldBorder, 1.8f))
            {
                g.FillPath(fb, fp);
                g.DrawPath(border, fp);
            }

            TextRenderer.DrawText(
                g,
                chip.Text,
                chip.Font,
                new Rectangle(0, 0, chip.Width, (int)Math.Round(faceH)),
                hovered ? Color.White : TextPrimary,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
    }

    public static void StyleStickerChip(Button chip, Form owner, bool accentOrchid)
    {
        float scale = owner.DeviceDpi / 96f;
        chip.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
        Size measured = TextRenderer.MeasureText(chip.Text, chip.Font);
        chip.BackColor = SoftStripBg;
        chip.FlatStyle = FlatStyle.Flat;
        chip.FlatAppearance.BorderSize = 0;
        chip.Cursor = Cursors.Hand;
        chip.Size = new Size(Math.Min((int)(350 * scale), measured.Width + (int)(28 * scale)), Math.Max(32, (int)Math.Ceiling(measured.Height + 14 * scale)));
        chip.Margin = new Padding(0, 0, (int)(10 * scale), 0);

        bool hovered = false;
        chip.MouseEnter += (_, _) => { hovered = true; chip.Invalidate(); };
        chip.MouseLeave += (_, _) => { hovered = false; chip.Invalidate(); };
        chip.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(SoftStripBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            g.PixelOffsetMode = PixelOffsetMode.HighQuality;

            const float ledge = 3f;
            float faceH = chip.Height - ledge - 1f;
            float radius = faceH / 2f;

            Color bg = accentOrchid
                ? (hovered ? OrchidSoftHover : OrchidSoftBg)
                : (hovered ? CloudHover : Color.White);
            Color border = accentOrchid ? OrchidPurple : CloudBorder;
            Color ledgeColor = accentOrchid ? OrchidLedge : CloudLedge;
            Color fg = accentOrchid ? OrchidTextDark : TextPrimary;

            using (GraphicsPath lp = CreateRoundedRectPath(new RectangleF(0.5f, ledge + 0.5f, chip.Width - 1.5f, faceH), radius))
            using (SolidBrush lb = new(ledgeColor))
            {
                g.FillPath(lb, lp);
            }

            using (GraphicsPath fp = CreateRoundedRectPath(new RectangleF(0.5f, 0.5f, chip.Width - 1.5f, faceH), radius))
            using (SolidBrush fb = new(bg))
            using (Pen bp = new(border, 1.8f))
            {
                g.FillPath(fb, fp);
                g.DrawPath(bp, fp);
            }

            TextRenderer.DrawText(
                g,
                chip.Text,
                chip.Font,
                new Rectangle(0, 0, chip.Width, (int)Math.Round(faceH)),
                fg,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
    }

    public static void StyleSenderAvatar(Panel avatarPanel, Func<string> initialProvider, Func<int> colorIndexProvider)
    {
        avatarPanel.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(CardBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            const int size = 46;
            const int ax = 2;
            const int ay = 4;
            int idx = Math.Abs(colorIndexProvider()) % AvatarPalette.Length;
            (Color top, Color shade) palette = AvatarPalette[idx];

            using (SolidBrush shadeBrush = new(palette.shade))
            {
                g.FillEllipse(shadeBrush, ax, ay + 3, size, size);
            }
            using (SolidBrush topBrush = new(palette.top))
            {
                g.FillEllipse(topBrush, ax, ay, size, size);
            }
            using (SolidBrush shine = new(Color.FromArgb(65, 255, 255, 255)))
            {
                g.FillEllipse(shine, ax + 10, ay + 6, 16, 8);
            }

            using Font initFont = new("Segoe UI Black", 16F, FontStyle.Bold, GraphicsUnit.Point);
            TextRenderer.DrawText(
                g,
                initialProvider(),
                initFont,
                new Rectangle(ax, ay - 1, size, size),
                Color.White,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
        };
    }

    public static void StyleEmailListView(
        ListView listView,
        Func<ListViewItem, bool> isUnreadProvider,
        Func<ListViewItem, int> avatarIndexProvider)
    {
        int hoveredRowIndex = -1;

        void InvalidateRow(int index)
        {
            if (index >= 0 && index < listView.Items.Count)
            {
                listView.Invalidate(listView.Items[index].Bounds);
            }
        }

        listView.MouseMove += (_, e) =>
        {
            ListViewHitTestInfo hit = listView.HitTest(e.Location);
            int idx = hit.Item?.Index ?? -1;
            if (idx != hoveredRowIndex)
            {
                int old = hoveredRowIndex;
                hoveredRowIndex = idx;
                InvalidateRow(old);
                InvalidateRow(idx);
            }
        };

        listView.MouseLeave += (_, _) =>
        {
            if (hoveredRowIndex != -1)
            {
                int old = hoveredRowIndex;
                hoveredRowIndex = -1;
                InvalidateRow(old);
            }
        };

        listView.DrawColumnHeader += (_, e) =>
        {
            Graphics g = e.Graphics;
            using SolidBrush bg = new(TableHeaderBg);
            g.FillRectangle(bg, e.Bounds);

            if (e.ColumnIndex > 0)
            {
                using Pen divider = new(TableHeaderDivider, 1.5f);
                g.DrawLine(divider, e.Bounds.Left, e.Bounds.Top + 7, e.Bounds.Left, e.Bounds.Bottom - 7);
            }

            Rectangle textBounds = new(e.Bounds.X + 12, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 20), e.Bounds.Height);
            TextFormatFlags flags = e.ColumnIndex == 0
                ? TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
                : TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis;

            using Font headerFont = new("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
            TextRenderer.DrawText(g, e.Header?.Text ?? string.Empty, headerFont, textBounds, Color.White, flags);
        };

        listView.DrawItem += (_, _) => { };

        listView.DrawSubItem += (_, e) =>
        {
            if (e.Item is null) return;

            Graphics g = e.Graphics;
            g.SmoothingMode = SmoothingMode.AntiAlias;
            bool isSelected = e.Item.Selected;
            bool isHovered = e.ItemIndex == hoveredRowIndex;
            bool isUnread = isUnreadProvider(e.Item);

            Color rowBg = isSelected
                ? RowSelectedBg
                : isHovered
                    ? RowHoverBg
                    : isUnread
                        ? RowUnreadBg
                        : Color.White;

            using (SolidBrush bgBrush = new(rowBg))
            {
                g.FillRectangle(bgBrush, e.Bounds);
            }

            if (isSelected && e.ColumnIndex == 0)
            {
                using SolidBrush accent = new(DuoSky);
                g.FillRectangle(accent, e.Bounds.Left, e.Bounds.Top, 4, e.Bounds.Height);
            }

            using (Pen divider = new(RowDivider, 1.5f))
            {
                g.DrawLine(divider, e.Bounds.Left, e.Bounds.Bottom - 1, e.Bounds.Right, e.Bounds.Bottom - 1);
            }

            string text = e.SubItem?.Text ?? string.Empty;

            if (e.ColumnIndex == 0)
            {
                if (isUnread)
                {
                    RectangleF pill = new(e.Bounds.X + (e.Bounds.Width - 26) / 2f, e.Bounds.Y + (e.Bounds.Height - 24) / 2f, 26, 24);
                    using GraphicsPath pp = CreateRoundedRectPath(pill, 8f);
                    using SolidBrush pb = new(DuoGold);
                    g.FillPath(pb, pp);
                    using Font numFont = new("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
                    TextRenderer.DrawText(g, text, numFont, Rectangle.Round(pill), DuoGoldText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
                else
                {
                    using Font numFont = new("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
                    TextRenderer.DrawText(g, text, numFont, e.Bounds, TextMuted, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }
                return;
            }

            if (e.ColumnIndex == 1)
            {
                const int avatarSize = 28;
                int ax = e.Bounds.X + 10;
                int ay = e.Bounds.Y + (e.Bounds.Height - avatarSize) / 2;
                int colorIdx = Math.Abs(avatarIndexProvider(e.Item)) % AvatarPalette.Length;
                (Color top, Color shade) palette = AvatarPalette[colorIdx];

                using (SolidBrush shadeBrush = new(palette.shade))
                {
                    g.FillEllipse(shadeBrush, ax, ay + 2, avatarSize, avatarSize);
                }
                using (SolidBrush topBrush = new(palette.top))
                {
                    g.FillEllipse(topBrush, ax, ay, avatarSize, avatarSize);
                }

                string initial = string.IsNullOrWhiteSpace(text) ? "?" : text.Trim()[0].ToString().ToUpperInvariant();
                using (Font initFont = new("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point))
                {
                    TextRenderer.DrawText(g, initial, initFont, new Rectangle(ax, ay - 1, avatarSize, avatarSize), Color.White, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                }

                Rectangle nameRect = new(ax + avatarSize + 10, e.Bounds.Y, Math.Max(0, e.Bounds.Width - avatarSize - 24), e.Bounds.Height);
                using Font nameFont = new("Segoe UI", 9.5F, isUnread ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                TextRenderer.DrawText(g, text, nameFont, nameRect, isUnread ? TextPrimary : TextBody, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                return;
            }

            if (e.ColumnIndex == 2)
            {
                int textX = e.Bounds.X + 12;
                if (isUnread)
                {
                    RectangleF badge = new(textX, e.Bounds.Y + (e.Bounds.Height - 21) / 2f, 42, 21);
                    using GraphicsPath bp = CreateRoundedRectPath(badge, 7f);
                    using SolidBrush bb = new(DuoGold);
                    g.FillPath(bb, bp);
                    using Font badgeFont = new("Segoe UI", 7.75F, FontStyle.Bold, GraphicsUnit.Point);
                    TextRenderer.DrawText(g, "MỚI", badgeFont, Rectangle.Round(badge), DuoGoldText, TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine);
                    textX += 50;
                }

                Rectangle subjRect = new(textX, e.Bounds.Y, Math.Max(0, e.Bounds.Right - textX - 10), e.Bounds.Height);
                using Font subjFont = new("Segoe UI", 9.5F, isUnread ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
                TextRenderer.DrawText(g, text, subjFont, subjRect, isUnread ? TextPrimary : TextBody, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
                return;
            }

            Rectangle dateRect = new(e.Bounds.X + 10, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 20), e.Bounds.Height);
            using Font dateFont = new("Segoe UI", 9.25F, isUnread ? FontStyle.Bold : FontStyle.Regular, GraphicsUnit.Point);
            TextRenderer.DrawText(g, text, dateFont, dateRect, isUnread ? TextDateUnread : TextDateRead, TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
    }

    public static T? FindControl<T>(Control root, string name) where T : Control
    {
        Control[] matches = root.Controls.Find(name, searchAllChildren: true);
        return matches.Length > 0 ? matches[0] as T : null;
    }

    public static void AdjustEmailListColumns(ListView listView, ImageList? rowHeightImageList)
    {
        if (listView.Columns.Count < 4) return;
        int rowHeight = rowHeightImageList?.ImageSize.Height ?? 48;
        int estimatedContentHeight = listView.Items.Count * rowHeight;
        int availableHeight = Math.Max(0, listView.ClientSize.Height - 34);
        int scrollReserve = estimatedContentHeight > availableHeight ? SystemInformation.VerticalScrollBarWidth : 0;
        int reserved = listView.Columns[0].Width + listView.Columns[1].Width + listView.Columns[3].Width + scrollReserve;
        listView.Columns[2].Width = Math.Max(260, listView.ClientSize.Width - reserved);
    }

    public static void StyleStatusBar(Panel bar, Panel dotPanel, Func<Color> dotColorProvider)
    {
        bar.Paint += (_, e) =>
        {
            using Pen pen = new(StatusBarBorder, 2f);
            e.Graphics.DrawLine(pen, 0, 1, bar.Width, 1);
        };

        dotPanel.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(bar.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using SolidBrush brush = new(dotColorProvider());
            g.FillEllipse(brush, 1, 1, 11, 11);
            using SolidBrush shine = new(Color.FromArgb(140, 255, 255, 255));
            g.FillEllipse(shine, 3.5f, 3f, 3.5f, 3.5f);
        };
    }

    public static void StyleProgressBar(Panel progressPanel, Panel parentBar)
    {
        progressPanel.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(parentBar.BackColor);
            g.SmoothingMode = SmoothingMode.AntiAlias;

            float r = (progressPanel.Height - 1f) / 2f;
            RectangleF track = new(0.5f, 0.5f, progressPanel.Width - 1.5f, progressPanel.Height - 1.5f);
            using GraphicsPath trackPath = CreateRoundedRectPath(track, r);
            using SolidBrush trackBrush = new(ProgressTrackBg);
            g.FillPath(trackBrush, trackPath);

            if (progressPanel.Tag is int percent && percent > 0)
            {
                int clamped = Math.Clamp(percent, 0, 100);
                float fillWidth = Math.Max(18f, (progressPanel.Width - 1.5f) * (clamped / 100f));
                PaintGlossySegment(g, new RectangleF(0.5f, 0.5f, fillWidth, progressPanel.Height - 1.5f), r);
            }
        };
    }

    private static void PaintGlossySegment(Graphics g, RectangleF rect, float radius)
    {
        using GraphicsPath fillPath = CreateRoundedRectPath(rect, radius);
        using SolidBrush fillBrush = new(DuoGreen);
        g.FillPath(fillBrush, fillPath);

        RectangleF shine = new(rect.X + 6f, rect.Y + 2.5f, Math.Max(8f, rect.Width - 12f), 4f);
        using GraphicsPath shinePath = CreateRoundedRectPath(shine, 2f);
        using SolidBrush shineBrush = new(DuoGreenShine);
        g.FillPath(shineBrush, shinePath);
    }

    public static GraphicsPath CreateRoundedRectPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath CreateTopRoundedPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddArc(bounds.X, bounds.Y, d, d, 180, 90);
        path.AddArc(bounds.Right - d, bounds.Y, d, d, 270, 90);
        path.AddLine(bounds.Right, bounds.Bottom, bounds.X, bounds.Bottom);
        path.CloseFigure();
        return path;
    }

    public static GraphicsPath CreateBottomRoundedPath(RectangleF bounds, float radius)
    {
        GraphicsPath path = new();
        float d = Math.Min(radius * 2f, Math.Min(bounds.Width, bounds.Height));
        path.AddLine(bounds.X, bounds.Y, bounds.Right, bounds.Y);
        path.AddArc(bounds.Right - d, bounds.Bottom - d, d, d, 0, 90);
        path.AddArc(bounds.X, bounds.Bottom - d, d, d, 90, 90);
        path.CloseFigure();
        return path;
    }
}
