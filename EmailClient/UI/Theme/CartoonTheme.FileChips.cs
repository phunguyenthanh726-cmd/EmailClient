using System.Drawing.Drawing2D;

namespace EmailClient.UI;

// Tệp phụ (partial class) của CartoonTheme chuyên vẽ các nút "thẻ chip" đại diện cho tệp đính kèm và ảnh nội tuyến.
internal static partial class CartoonTheme
{
    /// <summary>Phân loại kiểu chip tệp để chọn đúng màu nền, viền và khoảng đệm.</summary>
    private enum FileChipKind { Received, Attachment, InlineImage }

    /// <summary>
    /// Trang trí nút tải tệp đính kèm trong cửa sổ đọc thư (<c>ReadMailForm</c>).
    /// </summary>
    /// <param name="chip">Nút đại diện cho tệp đính kèm đã nhận.</param>
    /// <param name="owner">Form chứa nút (dùng để đọc hệ số phóng to <c>DeviceDpi</c>).</param>
    public static void StyleAttachmentChip(Button chip, Form owner) =>
        StyleFileChip(chip, owner, FileChipKind.Received);

    /// <summary>
    /// Trang trí nút sticker tệp/ảnh đã chọn trong cửa sổ soạn thư (<c>ComposeMailForm</c>).
    /// </summary>
    /// <param name="chip">Nút đại diện cho tệp vừa chọn (bấm vào để gỡ bỏ).</param>
    /// <param name="owner">Form chứa nút (dùng để đọc <c>DeviceDpi</c>).</param>
    /// <param name="isInline"><c>true</c> nếu là ảnh nội tuyến <c>cid:</c>; <c>false</c> nếu là tệp đính kèm thường.</param>
    public static void StyleStickerChip(Button chip, Form owner, bool isInline) =>
        StyleFileChip(chip, owner, isInline ? FileChipKind.InlineImage : FileChipKind.Attachment);

    /// <summary>
    /// Cấu hình kích thước (tự co theo độ dài tên tệp và DPI), font chữ, sự kiện rê chuột và vẽ nền cho chip tệp.
    /// </summary>
    /// <param name="chip">Nút chip cần trang trí.</param>
    /// <param name="owner">Form cha cung cấp thông tin DPI màn hình.</param>
    /// <param name="kind">Loại chip (đã nhận, đính kèm khi soạn hoặc ảnh nội tuyến).</param>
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

    /// <summary>
    /// Vẽ thân nút chip dạng viên thuốc 3D kèm viền, bóng gờ dưới và chữ cắt gọn bằng dấu ba chấm nếu tên tệp quá dài.
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+.</param>
    /// <param name="chip">Nút chip đang được vẽ.</param>
    /// <param name="kind">Loại chip để quyết định bảng màu.</param>
    /// <param name="hovered">Chuột có đang nằm trên chip hay không.</param>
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
