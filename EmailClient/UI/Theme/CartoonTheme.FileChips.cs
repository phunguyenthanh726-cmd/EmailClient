using System.Drawing.Drawing2D;

namespace EmailClient.UI;

internal static partial class CartoonTheme
{
    private enum FileChipKind { Received, Attachment, InlineImage }

    public static void StyleAttachmentChip(Button chip, Form owner) =>
        StyleFileChip(chip, owner, FileChipKind.Received);

    public static void StyleStickerChip(Button chip, Form owner, bool isInline) =>
        StyleFileChip(chip, owner, isInline ? FileChipKind.InlineImage : FileChipKind.Attachment);

    private static void StyleFileChip(Button chip, Form owner, FileChipKind kind)
    {
        float scale = owner.DeviceDpi / 96f;
        int horizontalPadding = kind == FileChipKind.Received ? 30 : 28;
        var font = new Font("Segoe UI", 8.75F, FontStyle.Bold, GraphicsUnit.Point);
        chip.Font = font;
        chip.Disposed += (_, _) => font.Dispose();
        var measured = TextRenderer.MeasureText(chip.Text, font);
        chip.BackColor = kind == FileChipKind.Received ? CreamGoldBg : SoftStripBg;
        chip.FlatStyle = FlatStyle.Flat;
        chip.FlatAppearance.BorderSize = 0;
        chip.Cursor = Cursors.Hand;
        chip.Size = new Size(
            Math.Min((int)(350 * scale), measured.Width + (int)(horizontalPadding * scale)),
            Math.Max(32, (int)Math.Ceiling(measured.Height + 14 * scale)));
        chip.Margin = new Padding(0, 0, (int)(10 * scale), 0);

        bool hovered = false;
        chip.MouseEnter += (_, _) => { hovered = true; chip.Invalidate(); };
        chip.MouseLeave += (_, _) => { hovered = false; chip.Invalidate(); };
        chip.Paint += (_, e) => PaintFileChip(e.Graphics, chip, kind, hovered);
    }

    private static void PaintFileChip(Graphics graphics, Button chip, FileChipKind kind, bool hovered)
    {
        graphics.Clear(chip.BackColor);
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        graphics.PixelOffsetMode = PixelOffsetMode.HighQuality;
        var (fill, border, ledge, text) = kind switch
        {
            FileChipKind.Received when hovered => (DuoSky, DuoSky, DuoSkyLedge, Color.White),
            FileChipKind.Received => (Color.White, CreamGoldBorder, CreamGoldLedge, TextPrimary),
            FileChipKind.InlineImage => (hovered ? OrchidSoftHover : OrchidSoftBg, OrchidPurple, OrchidLedge, OrchidTextDark),
            _ => (hovered ? CloudHover : Color.White, CloudBorder, CloudLedge, TextPrimary)
        };

        const float depth = 3f;
        float faceHeight = chip.Height - depth - 1f;
        float radius = faceHeight / 2f;
        using var shadowPath = CreateRoundedRectPath(new RectangleF(0.5f, depth + 0.5f, chip.Width - 1.5f, faceHeight), radius);
        using var shadowBrush = new SolidBrush(ledge);
        graphics.FillPath(shadowBrush, shadowPath);

        using var facePath = CreateRoundedRectPath(new RectangleF(0.5f, 0.5f, chip.Width - 1.5f, faceHeight), radius);
        using var faceBrush = new SolidBrush(fill);
        using var borderPen = new Pen(border, 1.8f);
        graphics.FillPath(faceBrush, facePath);
        graphics.DrawPath(borderPen, facePath);

        TextRenderer.DrawText(graphics, chip.Text, chip.Font,
            new Rectangle(0, 0, chip.Width, (int)Math.Round(faceHeight)), text,
            TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
            | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix);
    }
}
