using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

// Tệp phụ (partial class) chứa mã áp dụng giao diện CartoonTheme và căn chỉnh bố cục cho MainForm.
public partial class MainForm
{
    /// <summary>
    /// Áp dụng toàn bộ phong cách giao diện Cartoon cho cửa sổ chính khi chạy thực tế.
    /// </summary>
    private void ApplyTheme()
    {
        // Bỏ qua khi đang mở form bằng Visual Studio WinForms Designer để không chạy mã vẽ tùy biến lúc thiết kế.
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        // Bật DoubleBuffer cho các panel và danh sách để giảm hiện tượng nhấp nháy khi vẽ lại.
        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner, pnlHeroMascot, pnlMainContainer, pnlConnectionCard, pnlToolbarCard,
            pnlMailListCard, pnlListHost, pnlStatusBar, pnlStatusDot, pnlProgressBar, lvEmails,
            pnlEmailBox, pnlPasswordBox, pnlReceiveHostBox, pnlReceivePortBox, pnlSmtpHostBox, pnlSmtpPortBox);
        CartoonTheme.StyleConfettiCanvas(pnlMainContainer);
        StyleInboxBanner();
        StyleLoginFields();
        StyleMailList();

        CartoonTheme.StyleChunkyCard(pnlToolbarCard);
        CartoonTheme.StyleToyButton(btnCompose, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnRefresh, ToyButtonStyle.Sky);
        FormLayout.ArrangeOnResize(pnlToolbarCard, ArrangeToolbar);

        CartoonTheme.StyleStatusBar(pnlStatusBar, pnlStatusDot);
        CartoonTheme.StyleProgressBar(pnlProgressBar, pnlStatusBar);
        FormLayout.ArrangeOnResize(pnlStatusBar, () =>
            FormLayout.CenterVertically(pnlStatusBar.ClientSize.Height, 0, pnlStatusDot, lblStatus, pnlProgressBar));
    }

    /// <summary>
    /// Trang trí thanh banner trên cùng của hộp thư đến gồm linh vật phong bì, tiêu đề, badge số thư mới và badge giao thức.
    /// </summary>
    private void StyleInboxBanner()
    {
        CartoonTheme.StyleHeroBanner(
            pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblHeroSubtitle, HeroIconKind.EnvelopeBuddy);
        // Badge số thư mới đổi sang màu vàng khi có thư chưa đọc, ngược lại hiển thị nền xám trung tính.
        CartoonTheme.StyleHeroPill(lblUnreadBadge, () => HasUnreadMessages()
            ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
            : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText));
        CartoonTheme.StyleHeroPill(lblProtocolBadge, () => (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White));
        FormLayout.ArrangeBanner(
            pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblProtocolBadge, lblHeroSubtitle, lblUnreadBadge);
    }

    /// <summary>
    /// Kiểm tra trong danh sách thư hiện tại có ít nhất một dòng thư chưa đọc (chữ in đậm) hay không.
    /// </summary>
    /// <returns><c>true</c> nếu có thư chưa đọc; ngược lại là <c>false</c>.</returns>
    private bool HasUnreadMessages() =>
        lvEmails.Items.Cast<ListViewItem>().Any(item => item.Font.Bold);

    /// <summary>
    /// Trang trí thẻ kết nối/đăng nhập gồm các ô nhập bo góc, ô mật khẩu có nút Hiện/Ẩn và hai nút Đăng nhập/Đăng xuất.
    /// </summary>
    private void StyleLoginFields()
    {
        CartoonTheme.StyleChunkyCard(pnlConnectionCard);
        CartoonTheme.StyleInputBox(pnlEmailBox, txtEmail);
        CartoonTheme.StyleInputBox(pnlPasswordBox, txtAppPassword, reserveRight: 48, trailingControl: btnTogglePassword);
        CartoonTheme.StyleInputBox(pnlReceiveHostBox, txtReceiveHost);
        CartoonTheme.StyleInputBox(pnlReceivePortBox, txtReceivePort);
        CartoonTheme.StyleInputBox(pnlSmtpHostBox, txtSmtpHost);
        CartoonTheme.StyleInputBox(pnlSmtpPortBox, txtSmtpPort);
        CartoonTheme.StyleToyButton(btnSignIn, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnSignOut, ToyButtonStyle.Coral);
    }

    /// <summary>
    /// Trang trí thẻ chứa danh sách email, kẻ viền khung bao ngoài, đường phân cách dòng gợi ý
    /// và tự động điều chỉnh độ rộng cột Tiêu đề khi form thay đổi kích thước.
    /// </summary>
    private void StyleMailList()
    {
        CartoonTheme.StyleChunkyCard(pnlMailListCard);
        pnlListHost.Paint += (_, e) =>
        {
            using var pen = new Pen(CartoonTheme.CardBorder, 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlListHost.Width - 2, pnlListHost.Height - 2);
        };
        pnlListHint.Paint += (_, e) =>
        {
            using var pen = new Pen(CartoonTheme.RowDivider, 1.5f);
            e.Graphics.DrawLine(pen, 0, 0, pnlListHint.Width, 0);
        };

        CartoonTheme.StyleEmailListView(lvEmails);
        lvEmails.Resize += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails);
        Shown += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails);
    }

    /// <summary>
    /// Căn giữa theo chiều dọc các nút và ô chọn giới hạn số thư trên thanh công cụ.
    /// </summary>
    private void ArrangeToolbar()
    {
        FormLayout.CenterVertically(pnlToolbarCard.ClientSize.Height - 4, 4,
            btnCompose, btnRefresh, chkOnlyUnread, pnlMailLimitGroup);
        FormLayout.CenterVertically(pnlMailLimitGroup.ClientSize.Height, 0, nudMailLimit, lblMailLimit);
        lblMailLimit.Left = Math.Max(0, nudMailLimit.Left - lblMailLimit.Width - 8);
    }
}
