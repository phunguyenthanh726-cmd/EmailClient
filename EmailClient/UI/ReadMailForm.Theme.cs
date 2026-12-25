using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

// Tệp phụ (partial class) chứa mã áp dụng giao diện CartoonTheme cho ReadMailForm.
public partial class ReadMailForm
{
    /// <summary>
    /// Áp dụng phong cách giao diện Cartoon cho cửa sổ đọc thư (banner thư mở, avatar người gửi, thẻ đính kèm vàng kem và thẻ nội dung).
    /// </summary>
    private void ApplyTheme()
    {
        // Bỏ qua khi đang mở trong WinForms Designer.
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner, pnlHeroIcon, pnlContainer, pnlHeaderCard, pnlSenderAvatar, pnlAttachmentCard, pnlBodyCard);
        CartoonTheme.StyleConfettiCanvas(pnlContainer, compact: true);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.OpenLetter);
        // Badge đổi màu tím cho thư HTML và màu xanh da trời cho thư văn bản thuần.
        CartoonTheme.StyleHeroPill(lblFormatBadge, () => wbHtmlBody.Visible
            ? (CartoonTheme.OrchidPurple, CartoonTheme.OrchidLedge, Color.White)
            : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White), glossy: false);
        wbHtmlBody.VisibleChanged += (_, _) => lblFormatBadge.Invalidate();
        FormLayout.ArrangeBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, lblFormatBadge);

        CartoonTheme.StyleChunkyCard(pnlHeaderCard);
        CartoonTheme.StyleSenderAvatar(pnlSenderAvatar, GetSenderName);
        lblFrom.TextChanged += (_, _) => pnlSenderAvatar.Invalidate();

        CartoonTheme.StyleChunkyCard(pnlAttachmentCard,
            CartoonTheme.CreamGoldBg, CartoonTheme.CreamGoldBorder, CartoonTheme.CreamGoldLedge);
        flpAttachments.ControlAdded += OnAttachmentAdded;
        CartoonTheme.StyleChunkyCard(pnlBodyCard);
        CartoonTheme.StyleToyButton(btnReply, ToyButtonStyle.Sky);
    }

    /// <summary>
    /// Tách bỏ tiền tố <c>"Từ:"</c> trên nhãn <c>lblFrom</c> để lấy đúng tên người gửi dùng vẽ chữ cái đầu trên avatar.
    /// </summary>
    /// <returns>Tên người gửi (hoặc địa chỉ email nếu không có tên hiển thị).</returns>
    private string GetSenderName()
    {
        const string prefix = "Từ:";
        string sender = lblFrom.Text.Trim();
        return sender.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? sender[prefix.Length..].Trim()
            : sender;
    }

    /// <summary>
    /// Tự động trang trí nút tệp đính kèm mới thêm và tính lại chiều cao thẻ chứa tệp theo hệ số DPI.
    /// </summary>
    /// <param name="sender">Khung chứa các chip tệp đính kèm (<c>flpAttachments</c>).</param>
    /// <param name="e">Thông tin control vừa được thêm vào.</param>
    private void OnAttachmentAdded(object? sender, ControlEventArgs e)
    {
        if (e.Control is not Button chip)
        {
            return;
        }

        CartoonTheme.StyleAttachmentChip(chip, this);
        int height = chip.Height + (int)Math.Ceiling(28 * DeviceDpi / 96f);
        int verticalPadding = Math.Max(8, (height - 4 - chip.Height) / 2);
        pnlAttachmentCard.Height = height;
        pnlAttachmentCard.Padding = new Padding(16, verticalPadding, 16, verticalPadding + 4);
        pnlAttachmentCard.Invalidate();
    }
}
