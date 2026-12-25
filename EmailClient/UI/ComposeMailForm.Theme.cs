using System.ComponentModel;
using System.Drawing.Drawing2D;
using EmailClient.UI;

namespace EmailClient;

// Tệp phụ (partial class) chứa mã áp dụng giao diện CartoonTheme và bố cục vùng đính kèm cho ComposeMailForm.
public partial class ComposeMailForm
{
    /// <summary>
    /// Áp dụng phong cách giao diện Cartoon cho cửa sổ soạn thư (banner máy bay giấy, các ô nhập, vùng soạn thảo và thanh chân trang).
    /// </summary>
    private void ApplyTheme()
    {
        // Bỏ qua khi đang mở bằng WinForms Designer.
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner, pnlHeroIcon, pnlMainContainer, pnlRecipientCard, pnlOptionsCard,
            pnlOptionsRow, pnlSelectedFiles, pnlEditorCard, pnlEditorHost, pnlToBox, pnlSubjectBox);
        CartoonTheme.StyleConfettiCanvas(pnlMainContainer, compact: true);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.PaperPlane);
        // Badge chế độ soạn đổi màu vàng khi bật HTML, xám khi gửi văn bản thuần.
        CartoonTheme.StyleHeroPill(lblModeBadge, () => chkIsHtml.Checked
            ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
            : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText),
            glossy: false);
        chkIsHtml.CheckedChanged += (_, _) => lblModeBadge.Text = chkIsHtml.Checked ? "HTML" : "VĂN BẢN THUẦN";
        FormLayout.ArrangeBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, lblModeBadge);

        CartoonTheme.StyleChunkyCard(pnlRecipientCard);
        CartoonTheme.StyleChunkyCard(pnlEditorCard);
        CartoonTheme.StyleInputBox(pnlToBox, txtTo);
        CartoonTheme.StyleInputBox(pnlSubjectBox, txtSubject);
        CartoonTheme.StyleMultilineInputBox(pnlEditorHost, txtBody, lblBodyPlaceholder);
        CartoonTheme.StyleToyButton(btnSend, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnCancel, ToyButtonStyle.Cloud);
        FormLayout.ArrangeOnResize(pnlFooter, () =>
            FormLayout.CenterVertically(pnlFooter.ClientSize.Height - 6, 0, lblComposeStatus, btnCancel, btnSend));

        StyleAttachmentPanel();
    }

    /// <summary>
    /// Trang trí thẻ tùy chọn HTML và dải hiển thị tệp/ảnh đã chọn bên dưới (bo góc trên/dưới khớp với khung thẻ).
    /// </summary>
    private void StyleAttachmentPanel()
    {
        CartoonTheme.StyleChunkyCard(pnlOptionsCard);
        CartoonTheme.StyleToyButton(btnAttachFiles, ToyButtonStyle.Cloud);
        CartoonTheme.StyleToyButton(btnInsertInlineImage, ToyButtonStyle.Orchid);
        FormLayout.ArrangeOnResize(pnlOptionsRow, () =>
            FormLayout.CenterVertically(pnlOptionsRow.ClientSize.Height, 0, chkIsHtml, btnAttachFiles, btnInsertInlineImage));

        pnlOptionsRow.Paint += (_, e) =>
        {
            e.Graphics.Clear(CartoonTheme.CardBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CartoonTheme.CreateTopRoundedPath(pnlOptionsRow.ClientRectangle, 12f);
            using var background = new SolidBrush(CartoonTheme.CardBg);
            e.Graphics.FillPath(background, path);
        };
        pnlSelectedFiles.Paint += (_, e) =>
        {
            e.Graphics.Clear(CartoonTheme.CardBg);
            e.Graphics.SmoothingMode = SmoothingMode.AntiAlias;
            using var path = CartoonTheme.CreateBottomRoundedPath(pnlSelectedFiles.ClientRectangle, 12f);
            using var background = new SolidBrush(CartoonTheme.SoftStripBg);
            e.Graphics.FillPath(background, path);
            using var divider = new Pen(CartoonTheme.SubtleDivider, 1.5f);
            e.Graphics.DrawLine(divider, 0, 0, pnlSelectedFiles.Width, 0);
        };
        pnlOptionsCard.Resize += (_, _) =>
        {
            pnlOptionsRow.Invalidate();
            pnlSelectedFiles.Invalidate();
        };

        // Tự động co giãn chiều cao vùng tùy chọn mỗi khi người dùng thêm hoặc xóa tệp/ảnh.
        flpSelectedFiles.ControlAdded += (_, _) => UpdateAttachmentPanel();
        flpSelectedFiles.ControlRemoved += (_, _) => UpdateAttachmentPanel();
        Shown += (_, _) => UpdateAttachmentPanel();
    }

    /// <summary>
    /// Ẩn hoặc hiện dải chứa chip tệp đính kèm và tính lại chiều cao thẻ <c>pnlOptionsCard</c> theo hệ số DPI.
    /// </summary>
    private void UpdateAttachmentPanel()
    {
        bool hasFiles = flpSelectedFiles.Controls.Count > 0;
        pnlSelectedFiles.Visible = hasFiles;
        int rowHeight = hasFiles ? (int)Math.Ceiling(52 * DeviceDpi / 96f) : 0;
        pnlOptionsCard.Height = pnlOptionsRow.Height + pnlOptionsCard.Padding.Vertical + rowHeight;

        if (hasFiles)
        {
            int verticalPadding = Math.Max(6, (rowHeight - flpSelectedFiles.Controls[0].Height) / 2);
            var padding = pnlSelectedFiles.Padding;
            pnlSelectedFiles.Padding = new Padding(padding.Left, verticalPadding, padding.Right, verticalPadding);
        }
    }
}
