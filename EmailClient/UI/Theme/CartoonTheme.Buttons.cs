using System.Drawing.Drawing2D;

namespace EmailClient.UI;

internal static partial class CartoonTheme
{
    public static void StyleToyButton(Button button, ToyButtonStyle style)
    {
        bool hovered = false;
        bool pressed = false;

        button.MouseEnter += (_, _) => { hovered = true; button.Invalidate(); };
        button.MouseLeave += (_, _) => { hovered = false; pressed = false; button.Invalidate(); };
        button.MouseDown += (_, e) => { if (e.Button == MouseButtons.Left) { pressed = true; button.Invalidate(); } };
        button.MouseUp += (_, _) => { pressed = false; button.Invalidate(); };
        button.EnabledChanged += (_, _) => button.Invalidate();

        button.Paint += (_, e) =>
        {
            Graphics graphics = e.Graphics;
            Color clearBg = button.Parent is { BackColor.A: 255 } parent ? parent.BackColor : CardBg;
            graphics.Clear(clearBg);
            graphics.SmoothingMode = SmoothingMode.AntiAlias;
            graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;

            var (topColor, ledgeColor, textColor, borderColor) = GetButtonColors(style, button.Enabled, hovered);

            const float ledgeDepth = 4f;
            float pressOffset = pressed && button.Enabled ? 3f : 0f;
            float faceHeight = button.Height - ledgeDepth - 1f;
            const float radius = 11f;

            using (GraphicsPath ledgePath = CreateRoundedRectPath(new RectangleF(0.5f, ledgeDepth + 0.5f, button.Width - 1.5f, faceHeight), radius))
            using (SolidBrush ledgeBrush = new(ledgeColor))
            {
                graphics.FillPath(ledgeBrush, ledgePath);
            }

            RectangleF faceRect = new(0.5f, pressOffset + 0.5f, button.Width - 1.5f, faceHeight);
            using (GraphicsPath facePath = CreateRoundedRectPath(faceRect, radius))
            using (SolidBrush faceBrush = new(topColor))
            {
                graphics.FillPath(faceBrush, facePath);
                if (borderColor.HasValue)
                {
                    using Pen borderPen = new(borderColor.Value, 1.8f);
                    graphics.DrawPath(borderPen, facePath);
                }
                else if (button.Enabled)
                {
                    using GraphicsPath shinePath = CreateRoundedRectPath(new RectangleF(faceRect.X + 8f, faceRect.Y + 3f, Math.Max(14f, faceRect.Width - 16f), 5.5f), 2.75f);
                    using SolidBrush highlightBrush = new(Color.FromArgb(60, 255, 255, 255));
                    graphics.FillPath(highlightBrush, shinePath);
                }
            }

            TextRenderer.DrawText(
                graphics,
                button.Text,
                button.Font,
                new Rectangle(0, (int)Math.Round(pressOffset), button.Width, (int)Math.Round(faceHeight)),
                textColor,
                TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine | TextFormatFlags.EndEllipsis);
        };
    }

    private static (Color Face, Color Ledge, Color Text, Color? Border) GetButtonColors(
        ToyButtonStyle style, bool enabled, bool hovered)
    {
        if (!enabled)
        {
            return (DisabledTop, DisabledLedge, DisabledText, null);
        }

        return style switch
        {
            ToyButtonStyle.Green => (hovered ? DuoGreenHover : DuoGreen, DuoGreenLedge, Color.White, null),
            ToyButtonStyle.Sky => (hovered ? DuoSkyHover : DuoSky, DuoSkyLedge, Color.White, null),
            ToyButtonStyle.Coral => (hovered ? DuoCoralHover : DuoCoral, DuoCoralLedge, Color.White, null),
            ToyButtonStyle.Orchid => (hovered ? OrchidHover : OrchidPurple, OrchidLedge, Color.White, null),
            _ => (hovered ? CloudHover : Color.White, CloudLedge, TextPrimary, CloudBorder)
        };
    }
}
