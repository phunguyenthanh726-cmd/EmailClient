using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

public partial class MainForm
{
    private void ApplyTheme()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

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

    private void StyleInboxBanner()
    {
        CartoonTheme.StyleHeroBanner(
            pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblHeroSubtitle, HeroIconKind.EnvelopeBuddy);
        CartoonTheme.StyleHeroPill(lblUnreadBadge, () => HasUnreadMessages()
            ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
            : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText));
        CartoonTheme.StyleHeroPill(lblProtocolBadge, () => (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White));
        FormLayout.ArrangeBanner(
            pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblProtocolBadge, lblHeroSubtitle, lblUnreadBadge);
    }

    private bool HasUnreadMessages() =>
        lvEmails.Items.Cast<ListViewItem>().Any(item => item.Font.Bold);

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

    private void ArrangeToolbar()
    {
        FormLayout.CenterVertically(pnlToolbarCard.ClientSize.Height - 4, 4,
            btnCompose, btnRefresh, chkOnlyUnread, pnlMailLimitGroup);
        FormLayout.CenterVertically(pnlMailLimitGroup.ClientSize.Height, 0, nudMailLimit, lblMailLimit);
        lblMailLimit.Left = Math.Max(0, nudMailLimit.Left - lblMailLimit.Width - 8);
    }
}
