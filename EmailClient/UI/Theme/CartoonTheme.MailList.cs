using System.Drawing.Drawing2D;

namespace EmailClient.UI;

// Tệp phụ (partial class) của CartoonTheme chuyên vẽ avatar người gửi và toàn bộ bảng danh sách email (Owner-Draw ListView).
internal static partial class CartoonTheme
{
    /// <summary>Cờ định dạng chữ căn giữa ngang và dọc trên một dòng.</summary>
    private const TextFormatFlags CenteredText =
        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
    /// <summary>Cờ định dạng chữ trong ô bảng: căn trái, cắt dấu ba chấm nếu tràn và tắt ký tự gạch chân <c>&amp;</c>.</summary>
    private const TextFormatFlags ColumnText =
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
        | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

    /// <summary>
    /// Gắn sự kiện vẽ avatar hình tròn cỡ lớn (hiển thị chữ cái đầu của người gửi) lên panel đầu cửa sổ đọc thư.
    /// </summary>
    /// <param name="panel">Panel chứa avatar.</param>
    /// <param name="getSenderName">Hàm lấy tên người gửi mới nhất mỗi khi cần vẽ lại.</param>
    public static void StyleSenderAvatar(Panel panel, Func<string> getSenderName)
    {
        panel.Paint += (_, e) =>
        {
            e.Graphics.Clear(CardBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DrawAvatar(e.Graphics, new Rectangle(2, 4, 46, 46), getSenderName(), large: true);
        };
    }

    /// <summary>
    /// Vẽ một hình tròn avatar 3D có bóng dưới và chữ cái đầu của <paramref name="name"/> ở chính giữa
    /// (màu sắc chọn cố định dựa theo hash của tên nên cùng một người gửi luôn có cùng màu).
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+.</param>
    /// <param name="bounds">Khung vuông giới hạn vòng tròn avatar.</param>
    /// <param name="name">Tên người gửi dùng để chọn màu và lấy ký tự đầu.</param>
    /// <param name="large"><c>true</c> cho avatar lớn ở cửa sổ đọc thư; <c>false</c> cho avatar nhỏ trong danh sách.</param>
    private static void DrawAvatar(Graphics graphics, Rectangle bounds, string name, bool large)
    {
        var colors = AvatarPalette[Math.Abs(name.GetHashCode() % AvatarPalette.Length)];
        var shadow = bounds;
        shadow.Offset(0, large ? 3 : 2);
        using var shadowBrush = new SolidBrush(colors.Shade);
        using var faceBrush = new SolidBrush(colors.Top);
        graphics.FillEllipse(shadowBrush, shadow);
        graphics.FillEllipse(faceBrush, bounds);
        if (large)
        {
            using var shineBrush = new SolidBrush(Color.FromArgb(65, 255, 255, 255));
            graphics.FillEllipse(shineBrush, bounds.X + 10, bounds.Y + 6, 16, 8);
        }

        string initial = string.IsNullOrWhiteSpace(name) || name == "..."
            ? "?"
            : System.Globalization.StringInfo.GetNextTextElement(name.Trim()).ToUpperInvariant();
        using var font = new Font(large ? "Segoe UI Black" : "Segoe UI", large ? 16f : 9f, FontStyle.Bold);
        bounds.Offset(0, -1);
        TextRenderer.DrawText(graphics, initial, font, bounds, Color.White, CenteredText | TextFormatFlags.NoPrefix);
    }

    /// <summary>
    /// Kích hoạt vẽ tùy biến toàn bộ header và từng ô của <see cref="ListView"/>,
    /// kèm theo dõi dòng đang được rê chuột qua để tô màu nền nhẹ.
    /// </summary>
    /// <param name="listView">Bảng danh sách email cần áp dụng giao diện.</param>
    public static void StyleEmailListView(ListView listView)
    {
        int hoveredIndex = -1;

        // Hàm cục bộ yêu cầu vẽ lại đúng một dòng khi trạng thái hover thay đổi.
        void InvalidateRow(int index)
        {
            if (index >= 0 && index < listView.Items.Count)
            {
                listView.Invalidate(listView.Items[index].Bounds);
            }
        }

        // Hàm cục bộ cập nhật chỉ số dòng đang hover và chỉ vẽ lại dòng cũ cùng dòng mới.
        void UpdateHover(int nextIndex)
        {
            if (nextIndex == hoveredIndex)
            {
                return;
            }

            InvalidateRow(hoveredIndex);
            hoveredIndex = nextIndex;
            InvalidateRow(hoveredIndex);
        }

        listView.MouseMove += (_, e) => UpdateHover(listView.HitTest(e.Location).Item?.Index ?? -1);
        listView.MouseLeave += (_, _) => UpdateHover(-1);
        listView.DrawColumnHeader += DrawColumnHeader;
        listView.DrawSubItem += (_, e) => DrawMailCell(e, e.ItemIndex == hoveredIndex);
    }

    /// <summary>
    /// Vẽ thanh tiêu đề cột màu tím đậm có vạch kẻ mờ phân tách từng cột.
    /// </summary>
    /// <param name="sender">Bảng ListView phát sự kiện.</param>
    /// <param name="e">Thông tin tiêu đề cột cần vẽ.</param>
    private static void DrawColumnHeader(object? sender, DrawListViewColumnHeaderEventArgs e)
    {
        using var background = new SolidBrush(TableHeaderBg);
        e.Graphics.FillRectangle(background, e.Bounds);

        if (e.ColumnIndex > 0)
        {
            using var divider = new Pen(TableHeaderDivider, 1.5f);
            e.Graphics.DrawLine(divider, e.Bounds.Left, e.Bounds.Top + 7, e.Bounds.Left, e.Bounds.Bottom - 7);
        }

        var textBounds = new Rectangle(e.Bounds.X + 12, e.Bounds.Y, Math.Max(0, e.Bounds.Width - 20), e.Bounds.Height);
        using var font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        TextRenderer.DrawText(e.Graphics, e.Header?.Text, font, textBounds, Color.White,
            e.ColumnIndex == 0 ? CenteredText : ColumnText);
    }

    /// <summary>
    /// Vẽ từng ô dữ liệu trong một dòng thư (STT, Người gửi kèm avatar, Tiêu đề kèm badge "MỚI" nếu chưa đọc, Ngày giờ).
    /// </summary>
    /// <param name="e">Thông tin ô và dòng thư đang được vẽ.</param>
    /// <param name="hovered">Dòng này có đang nằm dưới con trỏ chuột hay không.</param>
    private static void DrawMailCell(DrawListViewSubItemEventArgs e, bool hovered)
    {
        if (e.Item is null)
        {
            return;
        }

        var graphics = e.Graphics;
        graphics.SmoothingMode = SmoothingMode.AntiAlias;
        var bounds = e.Bounds;
        bool unread = e.Item.Font.Bold;
        Color background = e.Item.Selected ? RowSelectedBg : hovered ? RowHoverBg : unread ? RowUnreadBg : Color.White;
        using var brush = new SolidBrush(background);
        graphics.FillRectangle(brush, bounds);
        using var divider = new Pen(RowDivider, 1.5f);
        graphics.DrawLine(divider, bounds.Left, bounds.Bottom - 1, bounds.Right, bounds.Bottom - 1);

        string text = e.SubItem?.Text ?? string.Empty;
        int inset = 10;
        switch (e.ColumnIndex)
        {
            case 0:
                DrawRowNumber(graphics, bounds, text, e.Item.Selected, unread);
                return;
            case 1:
                var avatar = new Rectangle(bounds.X + 10, bounds.Y + (bounds.Height - 28) / 2, 28, 28);
                DrawAvatar(graphics, avatar, text, large: false);
                inset = 48;
                break;
            case 2:
                inset = 12;
                if (unread)
                {
                    var badge = new Rectangle(bounds.X + inset, bounds.Y + (bounds.Height - 21) / 2, 42, 21);
                    DrawUnreadBadge(graphics, badge, "MỚI", 7.75f, 7f);
                    inset += 50;
                }
                break;
        }

        bool isDate = e.ColumnIndex == 3;
        Color color = isDate ? (unread ? TextDateUnread : TextDateRead) : (unread ? TextPrimary : TextBody);
        using var font = new Font("Segoe UI", isDate ? 9.25f : 9.5f, unread ? FontStyle.Bold : FontStyle.Regular);
        var textBounds = new Rectangle(bounds.X + inset, bounds.Y, Math.Max(0, bounds.Width - inset - 10), bounds.Height);
        TextRenderer.DrawText(graphics, text, font, textBounds, color, ColumnText);
    }

    /// <summary>
    /// Vẽ cột số thứ tự (STT); tô vạch xanh bên trái nếu dòng đang được chọn và bọc badge vàng nếu thư chưa đọc.
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+.</param>
    /// <param name="bounds">Khung bao của ô STT.</param>
    /// <param name="number">Chuỗi số thứ tự hiển thị.</param>
    /// <param name="selected">Dòng có đang được chọn hay không.</param>
    /// <param name="unread">Thư có đang ở trạng thái chưa đọc hay không.</param>
    private static void DrawRowNumber(Graphics graphics, Rectangle bounds, string number, bool selected, bool unread)
    {
        if (selected)
        {
            using var accent = new SolidBrush(DuoSky);
            graphics.FillRectangle(accent, bounds.Left, bounds.Top, 4, bounds.Height);
        }

        if (unread)
        {
            var badge = new Rectangle(bounds.X + (bounds.Width - 26) / 2, bounds.Y + (bounds.Height - 24) / 2, 26, 24);
            DrawUnreadBadge(graphics, badge, number, 9f, 8f);
            return;
        }

        using var font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        TextRenderer.DrawText(graphics, number, font, bounds, TextMuted, CenteredText);
    }

    /// <summary>
    /// Vẽ một nhãn bo góc màu vàng chữ nâu đậm (dùng cho chữ "MỚI" ở tiêu đề và số thứ tự thư chưa đọc).
    /// </summary>
    /// <param name="graphics">Đối tượng vẽ GDI+.</param>
    /// <param name="bounds">Khung bao của badge.</param>
    /// <param name="text">Nội dung chữ hiển thị bên trong badge.</param>
    /// <param name="fontSize">Cỡ chữ tính bằng point.</param>
    /// <param name="radius">Bán kính bo góc của badge.</param>
    private static void DrawUnreadBadge(Graphics graphics, Rectangle bounds, string text, float fontSize, float radius)
    {
        using var path = CreateRoundedRectPath(bounds, radius);
        using var brush = new SolidBrush(DuoGold);
        graphics.FillPath(brush, path);
        using var font = new Font("Segoe UI", fontSize, FontStyle.Bold);
        TextRenderer.DrawText(graphics, text, font, bounds, DuoGoldText, CenteredText);
    }

    /// <summary>
    /// Tự động tính lại độ rộng cột Tiêu đề (cột chỉ số 2) để lấp đầy phần chiều ngang còn lại của bảng,
    /// có trừ thêm bề rộng thanh cuộn dọc nếu danh sách dài vượt quá chiều cao hiển thị.
    /// </summary>
    /// <param name="listView">Bảng danh sách email gồm 4 cột.</param>
    public static void AdjustEmailListColumns(ListView listView)
    {
        if (listView.Columns.Count < 4)
        {
            return;
        }

        int rowHeight = listView.SmallImageList?.ImageSize.Height ?? 48;
        int contentHeight = listView.Items.Count * rowHeight;
        int availableHeight = Math.Max(0, listView.ClientSize.Height - 34);
        int scrollWidth = contentHeight > availableHeight ? SystemInformation.VerticalScrollBarWidth : 0;
        int reserved = listView.Columns[0].Width + listView.Columns[1].Width + listView.Columns[3].Width + scrollWidth;
        listView.Columns[2].Width = Math.Max(260, listView.ClientSize.Width - reserved);
    }
}
