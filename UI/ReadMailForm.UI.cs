using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Phần giao diện Cartoon của ReadMailForm.
/// Sinh viên viết logic tải tệp đính kèm và chuyển sang màn hình Reply trong ReadMailForm.cs.
/// </summary>
partial class ReadMailForm
{
    private string _senderInitial = "M";
    private int _avatarIndex;
    private bool _isHtmlMail = true;

    private void InitializeCartoonUi()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner,
            pnlHeroIcon,
            pnlContainer,
            pnlHeaderCard,
            pnlSenderAvatar,
            pnlAttachmentCard,
            pnlBodyCard);

        CartoonTheme.StyleConfettiCanvas(pnlContainer, compact: true);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.OpenLetter);
        CartoonTheme.StyleHeroPill(lblFormatBadge, () =>
            _isHtmlMail
                ? (CartoonTheme.OrchidPurple, CartoonTheme.OrchidLedge, Color.White)
                : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White),
            glossy: false);

        CartoonTheme.StyleSenderAvatar(pnlSenderAvatar, () => _senderInitial, () => _avatarIndex);
        CartoonTheme.StyleChunkyCard(pnlHeaderCard);
        CartoonTheme.StyleChunkyCard(pnlAttachmentCard, CartoonTheme.CreamGoldBg, CartoonTheme.CreamGoldBorder, CartoonTheme.CreamGoldLedge);
        CartoonTheme.StyleChunkyCard(pnlBodyCard);
        CartoonTheme.StyleToyButton(btnReply, ToyButtonStyle.Sky);

        void AlignHero()
        {
            int h = pnlHeroBanner.ClientSize.Height - 4;
            pnlHeroIcon.Top = Math.Max(4, (h - pnlHeroIcon.Height) / 2);
            lblHeroTitle.Top = Math.Max(4, (h - lblHeroTitle.Height) / 2);
            lblFormatBadge.Left = pnlHeroBanner.ClientSize.Width - lblFormatBadge.Width - 18;
            lblFormatBadge.Top = Math.Max(4, (h - lblFormatBadge.Height) / 2);
        }

        pnlHeroBanner.Layout += (_, _) => AlignHero();
        pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        AlignHero();
    }

    private void SetHeaderUi(string subject, string from, string to, string dateText)
    {
        _senderInitial = string.IsNullOrWhiteSpace(from) ? "?" : from.Trim()[0].ToString().ToUpperInvariant();
        _avatarIndex = Math.Abs((from ?? string.Empty).GetHashCode());

        Text = string.IsNullOrWhiteSpace(subject) ? "Đọc thư" : $"Đọc thư — {subject}";
        lblSubject.Text = string.IsNullOrWhiteSpace(subject) ? "(Không có tiêu đề)" : subject;
        lblFrom.Text = $"Từ: {from}";
        lblTo.Text = $"Đến: {to}";
        lblDate.Text = $"Ngày: {dateText}";
        pnlSenderAvatar.Invalidate();
    }

    private void SetBodyUi(string? htmlBody, string? textBody)
    {
        _isHtmlMail = !string.IsNullOrWhiteSpace(htmlBody);
        lblFormatBadge.Text = _isHtmlMail ? "ĐỊNH DẠNG HTML" : "VĂN BẢN THUẦN";
        lblFormatBadge.Invalidate();

        if (_isHtmlMail)
        {
            rtbTextBody.Visible = false;
            wbHtmlBody.Visible = true;
            wbHtmlBody.DocumentText = CartoonTheme.WrapHtmlDocument(htmlBody!);
        }
        else
        {
            wbHtmlBody.Visible = false;
            rtbTextBody.Visible = true;
            rtbTextBody.Text = textBody ?? string.Empty;
        }
    }

    private void SetAttachmentsUi(IReadOnlyList<string>? attachmentNames, Action<string> onDownloadClick)
    {
        flpAttachments.SuspendLayout();
        try
        {
            foreach (Control old in flpAttachments.Controls)
            {
                old.Dispose();
            }
            flpAttachments.Controls.Clear();

            bool hasAttachments = attachmentNames is { Count: > 0 };
            pnlAttachmentCard.Visible = hasAttachments;
            pnlSpacerAfterAttachments.Visible = hasAttachments;

            if (!hasAttachments) return;

            float scale = DeviceDpi / 96f;
            int maxChipHeight = 32;
            foreach (string fileName in attachmentNames!)
            {
                Button chip = CartoonTheme.CreateAttachmentDownloadChip(this, fileName, onDownloadClick);
                maxChipHeight = Math.Max(maxChipHeight, chip.Height);
                flpAttachments.Controls.Add(chip);
            }

            int desiredHeight = maxChipHeight + (int)Math.Ceiling(28 * scale);
            pnlAttachmentCard.Height = desiredHeight;
            int vPad = Math.Max(8, (desiredHeight - 4 - maxChipHeight) / 2);
            pnlAttachmentCard.Padding = new Padding(16, vPad, 16, vPad + 4);
            pnlAttachmentCard.Invalidate();
        }
        finally
        {
            flpAttachments.ResumeLayout();
        }
    }
}
