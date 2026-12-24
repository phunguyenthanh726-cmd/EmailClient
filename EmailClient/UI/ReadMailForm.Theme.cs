using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

public partial class ReadMailForm
{
    private void ApplyTheme()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner, pnlHeroIcon, pnlContainer, pnlHeaderCard, pnlSenderAvatar, pnlAttachmentCard, pnlBodyCard);
        CartoonTheme.StyleConfettiCanvas(pnlContainer, compact: true);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.OpenLetter);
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

    private string GetSenderName()
    {
        const string prefix = "Từ:";
        string sender = lblFrom.Text.Trim();
        return sender.StartsWith(prefix, StringComparison.OrdinalIgnoreCase)
            ? sender[prefix.Length..].Trim()
            : sender;
    }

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
