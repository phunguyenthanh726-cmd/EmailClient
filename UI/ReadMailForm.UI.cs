using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Lớp hiển thị thuần giao diện Cartoon cho ReadMailForm (không chứa logic nghiệp vụ hay dữ liệu mẫu).
/// </summary>
partial class ReadMailForm
{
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
            wbHtmlBody.Visible
                ? (CartoonTheme.OrchidPurple, CartoonTheme.OrchidLedge, Color.White)
                : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White),
            glossy: false);
        wbHtmlBody.VisibleChanged += (_, _) => lblFormatBadge.Invalidate();
        lblFormatBadge.TextChanged += (_, _) => lblFormatBadge.Invalidate();

        string GetSenderText()
        {
            string raw = lblFrom.Text.Trim();
            if (raw.StartsWith("Từ:", StringComparison.OrdinalIgnoreCase))
            {
                raw = raw[3..].Trim();
            }
            return raw;
        }

        CartoonTheme.StyleSenderAvatar(
            pnlSenderAvatar,
            () =>
            {
                string sender = GetSenderText();
                return string.IsNullOrEmpty(sender) || sender == "..." ? "?" : sender[0].ToString().ToUpperInvariant();
            },
            () => GetSenderText().GetHashCode());
        lblFrom.TextChanged += (_, _) => pnlSenderAvatar.Invalidate();

        CartoonTheme.StyleChunkyCard(pnlHeaderCard);
        CartoonTheme.StyleChunkyCard(pnlAttachmentCard, CartoonTheme.CreamGoldBg, CartoonTheme.CreamGoldBorder, CartoonTheme.CreamGoldLedge);
        CartoonTheme.StyleChunkyCard(pnlBodyCard);
        CartoonTheme.StyleToyButton(btnReply, ToyButtonStyle.Sky);

        flpAttachments.ControlAdded += (_, e) =>
        {
            if (e.Control is Button chip)
            {
                CartoonTheme.StyleAttachmentChip(chip, this);
                float scale = DeviceDpi / 96f;
                int desiredHeight = chip.Height + (int)Math.Ceiling(28 * scale);
                pnlAttachmentCard.Height = desiredHeight;
                int vPad = Math.Max(8, (desiredHeight - 4 - chip.Height) / 2);
                pnlAttachmentCard.Padding = new Padding(16, vPad, 16, vPad + 4);
                pnlAttachmentCard.Invalidate();
            }
        };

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
}
