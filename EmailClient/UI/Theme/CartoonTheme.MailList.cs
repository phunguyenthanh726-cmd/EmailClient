using System.Drawing.Drawing2D;

namespace EmailClient.UI;

internal static partial class CartoonTheme
{
    private const TextFormatFlags CenteredText =
        TextFormatFlags.HorizontalCenter | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine;
    private const TextFormatFlags ColumnText =
        TextFormatFlags.Left | TextFormatFlags.VerticalCenter | TextFormatFlags.SingleLine
        | TextFormatFlags.EndEllipsis | TextFormatFlags.NoPrefix;

    public static void StyleSenderAvatar(Panel panel, Func<string> getSenderName)
    {
        panel.Paint += (_, e) =>
        {
            e.Graphics.Clear(CardBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            DrawAvatar(e.Graphics, new Rectangle(2, 4, 46, 46), getSenderName(), large: true);
        };
    }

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

    public static void StyleEmailListView(ListView listView)
    {
        int hoveredIndex = -1;

        void InvalidateRow(int index)
        {
            if (index >= 0 && index < listView.Items.Count)
            {
                listView.Invalidate(listView.Items[index].Bounds);
            }
        }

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

    private static void DrawUnreadBadge(Graphics graphics, Rectangle bounds, string text, float fontSize, float radius)
    {
        using var path = CreateRoundedRectPath(bounds, radius);
        using var brush = new SolidBrush(DuoGold);
        graphics.FillPath(brush, path);
        using var font = new Font("Segoe UI", fontSize, FontStyle.Bold);
        TextRenderer.DrawText(graphics, text, font, bounds, DuoGoldText, CenteredText);
    }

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
