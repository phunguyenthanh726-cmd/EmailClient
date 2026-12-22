using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Lớp hiển thị thuần giao diện Cartoon cho MainForm (không chứa logic nghiệp vụ hay dữ liệu mẫu).
/// </summary>
partial class MainForm
{
    private void InitializeCartoonUi()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner,
            pnlHeroMascot,
            pnlMainContainer,
            pnlConnectionCard,
            pnlToolbarCard,
            pnlMailListCard,
            pnlListHost,
            pnlStatusBar,
            pnlStatusDot,
            pnlProgressBar,
            lvEmails,
            pnlEmailBox,
            pnlPasswordBox,
            pnlReceiveHostBox,
            pnlReceivePortBox,
            pnlSmtpHostBox,
            pnlSmtpPortBox);

        CartoonTheme.StyleConfettiCanvas(pnlMainContainer);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblHeroSubtitle, HeroIconKind.EnvelopeBuddy);

        CartoonTheme.StyleHeroPill(lblUnreadBadge, () =>
            lblUnreadBadge.Text.StartsWith('★') && !lblUnreadBadge.Text.Contains(" 0 ")
                ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
                : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText));
        lblUnreadBadge.TextChanged += (_, _) => lblUnreadBadge.Invalidate();

        CartoonTheme.StyleHeroPill(lblProtocolBadge, () =>
            lblProtocolBadge.Text.Contains("POP3", StringComparison.OrdinalIgnoreCase)
                ? (CartoonTheme.FoxOrange, CartoonTheme.FoxOrangeLedge, Color.White)
                : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White));
        lblProtocolBadge.TextChanged += (_, _) => lblProtocolBadge.Invalidate();

        CartoonTheme.StyleChunkyCard(pnlConnectionCard);
        CartoonTheme.StyleChunkyCard(pnlToolbarCard);
        CartoonTheme.StyleChunkyCard(pnlMailListCard);

        CartoonTheme.StyleInputBox(pnlEmailBox, txtEmail);
        CartoonTheme.StyleInputBox(pnlPasswordBox, txtAppPassword, reserveRight: 48, trailingControl: btnTogglePassword);
        CartoonTheme.StyleInputBox(pnlReceiveHostBox, txtReceiveHost);
        CartoonTheme.StyleInputBox(pnlReceivePortBox, txtReceivePort);
        CartoonTheme.StyleInputBox(pnlSmtpHostBox, txtSmtpHost);
        CartoonTheme.StyleInputBox(pnlSmtpPortBox, txtSmtpPort);

        CartoonTheme.StyleToyButton(btnSignIn, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnSignOut, ToyButtonStyle.Coral);
        CartoonTheme.StyleToyButton(btnCompose, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnRefresh, ToyButtonStyle.Sky);

        pnlListHost.Paint += (_, e) =>
        {
            using Pen pen = new(CartoonTheme.CardBorder, 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlListHost.Width - 2, pnlListHost.Height - 2);
        };
        pnlListHint.Paint += (_, e) =>
        {
            using Pen pen = new(CartoonTheme.RowDivider, 1.5f);
            e.Graphics.DrawLine(pen, 0, 0, pnlListHint.Width, 0);
        };

        CartoonTheme.StyleStatusBar(pnlStatusBar, pnlStatusDot, () => CartoonTheme.StatusDisconnected);
        CartoonTheme.StyleProgressBar(pnlProgressBar, pnlStatusBar);

        CartoonTheme.StyleEmailListView(
            lvEmails,
            item => item.Font.Bold,
            item => (item.SubItems.Count > 1 ? item.SubItems[1].Text : item.Text).GetHashCode());

        lvEmails.Resize += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails, ilRowHeight);
        Shown += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails, ilRowHeight);

        btnTogglePassword.Click += (_, _) =>
        {
            bool show = txtAppPassword.UseSystemPasswordChar;
            txtAppPassword.UseSystemPasswordChar = !show;
            btnTogglePassword.Text = show ? "Ẩn" : "Hiện";
            txtAppPassword.Focus();
        };

        ApplyResponsiveLayout();
    }

    private void ApplyResponsiveLayout()
    {
        void AlignHero()
        {
            int h = pnlHeroBanner.ClientSize.Height - 4;
            pnlHeroMascot.Top = Math.Max(4, (h - pnlHeroMascot.Height) / 2);
            lblHeroTitle.Top = Math.Max(4, (h - lblHeroTitle.Height) / 2);
            lblHeroSubtitle.Left = lblHeroTitle.Right + 14;
            lblHeroSubtitle.Top = Math.Max(4, (h - lblHeroSubtitle.Height) / 2);

            lblProtocolBadge.Left = pnlHeroBanner.ClientSize.Width - lblProtocolBadge.Width - 18;
            lblProtocolBadge.Top = Math.Max(4, (h - lblProtocolBadge.Height) / 2);
            lblUnreadBadge.Left = lblProtocolBadge.Left - lblUnreadBadge.Width - 10;
            lblUnreadBadge.Top = Math.Max(4, (h - lblUnreadBadge.Height) / 2);
        }

        void AlignToolbar()
        {
            int bodyH = pnlToolbarCard.ClientSize.Height - 4;
            btnCompose.Top = Math.Max(4, (bodyH - btnCompose.Height) / 2);
            btnRefresh.Top = Math.Max(4, (bodyH - btnRefresh.Height) / 2);
            chkOnlyUnread.Top = Math.Max(4, (bodyH - chkOnlyUnread.Height) / 2);
            pnlMailLimitGroup.Top = Math.Max(4, (bodyH - pnlMailLimitGroup.Height) / 2);
            nudMailLimit.Top = Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - nudMailLimit.Height) / 2);
            lblMailLimit.Top = Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - lblMailLimit.Height) / 2);
            lblMailLimit.Left = Math.Max(0, nudMailLimit.Left - lblMailLimit.Width - 8);
        }

        void AlignStatusBar()
        {
            int h = pnlStatusBar.ClientSize.Height;
            pnlStatusDot.Top = Math.Max(0, (h - pnlStatusDot.Height) / 2);
            lblStatus.Top = Math.Max(0, (h - lblStatus.Height) / 2);
            pnlProgressBar.Top = Math.Max(0, (h - pnlProgressBar.Height) / 2);
        }

        pnlHeroBanner.Layout += (_, _) => AlignHero();
        pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        pnlToolbarCard.Layout += (_, _) => AlignToolbar();
        pnlStatusBar.Layout += (_, _) => AlignStatusBar();
        AlignHero();
        AlignToolbar();
        AlignStatusBar();
    }
}
