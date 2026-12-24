using System.Drawing.Drawing2D;

namespace EmailClient.UI;

internal static partial class CartoonTheme
{
    public static void StyleInputBox(Panel container, TextBox textBox, int reserveRight = 0, Control? trailingControl = null)
    {
        void SyncColors()
        {
            bool isFocused = textBox.Focused && textBox.Enabled;
            Color background = textBox.Enabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;

            if (textBox.BackColor != background)
            {
                textBox.BackColor = background;
            }
            if (trailingControl is not null && trailingControl.BackColor != background)
            {
                trailingControl.BackColor = background;
            }
        }

        StyleInputBorder(container, textBox, radius: 10f, inset: 4);

        void LayoutInner()
        {
            const int left = 12;
            int rightPadding = reserveRight > 0 ? reserveRight + 8 : 12;
            int width = Math.Max(20, container.ClientSize.Width - left - rightPadding);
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
        void RefreshColors(object? sender, EventArgs e)
        {
            SyncColors();
            container.Invalidate();
        }

        textBox.Enter += RefreshColors;
        textBox.Leave += RefreshColors;
        textBox.EnabledChanged += RefreshColors;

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
            Point targetLocation = new(14, 11);
            if (placeholder.Location != targetLocation)
            {
                placeholder.Location = targetLocation;
            }
        }

        void SyncState(bool repaintBorder)
        {
            bool isEnabled = textBox.Enabled;
            bool isFocused = textBox.Focused && isEnabled;
            Color background = isEnabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;

            if (textBox.BackColor != background)
            {
                textBox.BackColor = background;
            }

            if (placeholder is not null)
            {
                if (placeholder.BackColor != background)
                {
                    placeholder.BackColor = background;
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

        StyleInputBorder(container, textBox, radius: 12f, inset: 6);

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

    private static void StyleInputBorder(Panel container, TextBox textBox, float radius, int inset)
    {
        container.Paint += (_, e) =>
        {
            bool isFocused = textBox.Focused && textBox.Enabled;
            Color background = textBox.Enabled ? (isFocused ? Color.White : InputBg) : InputDisabledBg;
            Color border = isFocused ? InputFocusBorder : InputBorder;
            float borderWidth = isFocused ? 2.4f : 1.8f;

            Graphics graphics = e.Graphics;
            graphics.Clear(CardBg);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            RectangleF rect = new(1.2f, 1.2f, container.Width - 2.6f, container.Height - 2.6f);
            using GraphicsPath path = CreateRoundedRectPath(rect, radius);
            using SolidBrush fill = new(background);
            graphics.FillPath(fill, path);

            if (textBox.Enabled)
            {
                graphics.SetClip(path);
                using Pen crease = new(isFocused ? Color.FromArgb(224, 244, 255) : InputCrease, 2.5f);
                graphics.DrawLine(crease, inset, 2.5f, container.Width - inset, 2.5f);
                graphics.ResetClip();
            }

            using Pen pen = new(border, borderWidth);
            graphics.DrawPath(pen, path);
        };
    }
}
