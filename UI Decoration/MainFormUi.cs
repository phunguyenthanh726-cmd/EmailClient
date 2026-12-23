using System.ComponentModel;

namespace EmailClient.UI;

/// <summary>
/// Áp dụng giao diện Cartoon cho MainForm thông qua static helper
/// để tránh Visual Studio nhận diện nhầm là một Form thứ hai.
/// </summary>
internal static class MainFormUi
{
    public static void Apply(MainForm form)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        Panel? pnlHeroBanner = CartoonTheme.FindControl<Panel>(form, "pnlHeroBanner");
        Panel? pnlHeroMascot = CartoonTheme.FindControl<Panel>(form, "pnlHeroMascot");
        Label? lblHeroTitle = CartoonTheme.FindControl<Label>(form, "lblHeroTitle");
        Label? lblHeroSubtitle = CartoonTheme.FindControl<Label>(form, "lblHeroSubtitle");
        Label? lblUnreadBadge = CartoonTheme.FindControl<Label>(form, "lblUnreadBadge");
        Label? lblProtocolBadge = CartoonTheme.FindControl<Label>(form, "lblProtocolBadge");

        Panel? pnlMainContainer = CartoonTheme.FindControl<Panel>(form, "pnlMainContainer");
        Panel? pnlConnectionCard = CartoonTheme.FindControl<Panel>(form, "pnlConnectionCard");
        Panel? pnlToolbarCard = CartoonTheme.FindControl<Panel>(form, "pnlToolbarCard");
        Panel? pnlMailListCard = CartoonTheme.FindControl<Panel>(form, "pnlMailListCard");
        Panel? pnlListHost = CartoonTheme.FindControl<Panel>(form, "pnlListHost");
        Panel? pnlListHint = CartoonTheme.FindControl<Panel>(form, "pnlListHint");

        Panel? pnlStatusBar = CartoonTheme.FindControl<Panel>(form, "pnlStatusBar");
        Panel? pnlStatusDot = CartoonTheme.FindControl<Panel>(form, "pnlStatusDot");
        Label? lblStatus = CartoonTheme.FindControl<Label>(form, "lblStatus");
        Panel? pnlProgressBar = CartoonTheme.FindControl<Panel>(form, "pnlProgressBar");

        ListView? lvEmails = CartoonTheme.FindControl<ListView>(form, "lvEmails");

        Panel? pnlEmailBox = CartoonTheme.FindControl<Panel>(form, "pnlEmailBox");
        TextBox? txtEmail = CartoonTheme.FindControl<TextBox>(form, "txtEmail");
        Panel? pnlPasswordBox = CartoonTheme.FindControl<Panel>(form, "pnlPasswordBox");
        TextBox? txtAppPassword = CartoonTheme.FindControl<TextBox>(form, "txtAppPassword");
        Button? btnTogglePassword = CartoonTheme.FindControl<Button>(form, "btnTogglePassword");
        Panel? pnlReceiveHostBox = CartoonTheme.FindControl<Panel>(form, "pnlReceiveHostBox");
        TextBox? txtReceiveHost = CartoonTheme.FindControl<TextBox>(form, "txtReceiveHost");
        Panel? pnlReceivePortBox = CartoonTheme.FindControl<Panel>(form, "pnlReceivePortBox");
        TextBox? txtReceivePort = CartoonTheme.FindControl<TextBox>(form, "txtReceivePort");
        Panel? pnlSmtpHostBox = CartoonTheme.FindControl<Panel>(form, "pnlSmtpHostBox");
        TextBox? txtSmtpHost = CartoonTheme.FindControl<TextBox>(form, "txtSmtpHost");
        Panel? pnlSmtpPortBox = CartoonTheme.FindControl<Panel>(form, "pnlSmtpPortBox");
        TextBox? txtSmtpPort = CartoonTheme.FindControl<TextBox>(form, "txtSmtpPort");

        Button? btnSignIn = CartoonTheme.FindControl<Button>(form, "btnSignIn");
        Button? btnSignOut = CartoonTheme.FindControl<Button>(form, "btnSignOut");
        Button? btnCompose = CartoonTheme.FindControl<Button>(form, "btnCompose");
        Button? btnRefresh = CartoonTheme.FindControl<Button>(form, "btnRefresh");
        CheckBox? chkOnlyUnread = CartoonTheme.FindControl<CheckBox>(form, "chkOnlyUnread");
        Panel? pnlMailLimitGroup = CartoonTheme.FindControl<Panel>(form, "pnlMailLimitGroup");
        Label? lblMailLimit = CartoonTheme.FindControl<Label>(form, "lblMailLimit");
        NumericUpDown? nudMailLimit = CartoonTheme.FindControl<NumericUpDown>(form, "nudMailLimit");

        Control[] doubleBufferTargets = new Control?[]
        {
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
            pnlSmtpPortBox
        }.OfType<Control>().ToArray();
        CartoonTheme.EnableDoubleBuffer(doubleBufferTargets);

        if (pnlMainContainer is not null)
        {
            CartoonTheme.StyleConfettiCanvas(pnlMainContainer);
        }

        if (pnlHeroBanner is not null && pnlHeroMascot is not null && lblHeroTitle is not null)
        {
            CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblHeroSubtitle, HeroIconKind.EnvelopeBuddy);
        }

        if (lblUnreadBadge is not null)
        {
            CartoonTheme.StyleHeroPill(lblUnreadBadge, () =>
                lblUnreadBadge.Text.StartsWith('★') && !lblUnreadBadge.Text.Contains(" 0 ")
                    ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
                    : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText));
            lblUnreadBadge.TextChanged += (_, _) => lblUnreadBadge.Invalidate();
        }

        if (lblProtocolBadge is not null)
        {
            CartoonTheme.StyleHeroPill(lblProtocolBadge, () =>
                lblProtocolBadge.Text.Contains("POP3", StringComparison.OrdinalIgnoreCase)
                    ? (CartoonTheme.FoxOrange, CartoonTheme.FoxOrangeLedge, Color.White)
                    : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White));
            lblProtocolBadge.TextChanged += (_, _) => lblProtocolBadge.Invalidate();
        }

        if (pnlConnectionCard is not null) CartoonTheme.StyleChunkyCard(pnlConnectionCard);
        if (pnlToolbarCard is not null) CartoonTheme.StyleChunkyCard(pnlToolbarCard);
        if (pnlMailListCard is not null) CartoonTheme.StyleChunkyCard(pnlMailListCard);

        if (pnlEmailBox is not null && txtEmail is not null)
        {
            CartoonTheme.StyleInputBox(pnlEmailBox, txtEmail);
        }

        if (pnlPasswordBox is not null && txtAppPassword is not null)
        {
            CartoonTheme.StyleInputBox(pnlPasswordBox, txtAppPassword, reserveRight: 48, trailingControl: btnTogglePassword);
        }

        if (pnlReceiveHostBox is not null && txtReceiveHost is not null)
        {
            CartoonTheme.StyleInputBox(pnlReceiveHostBox, txtReceiveHost);
        }

        if (pnlReceivePortBox is not null && txtReceivePort is not null)
        {
            CartoonTheme.StyleInputBox(pnlReceivePortBox, txtReceivePort);
        }

        if (pnlSmtpHostBox is not null && txtSmtpHost is not null)
        {
            CartoonTheme.StyleInputBox(pnlSmtpHostBox, txtSmtpHost);
        }

        if (pnlSmtpPortBox is not null && txtSmtpPort is not null)
        {
            CartoonTheme.StyleInputBox(pnlSmtpPortBox, txtSmtpPort);
        }

        if (btnSignIn is not null) CartoonTheme.StyleToyButton(btnSignIn, ToyButtonStyle.Green);
        if (btnSignOut is not null) CartoonTheme.StyleToyButton(btnSignOut, ToyButtonStyle.Coral);
        if (btnCompose is not null) CartoonTheme.StyleToyButton(btnCompose, ToyButtonStyle.Green);
        if (btnRefresh is not null) CartoonTheme.StyleToyButton(btnRefresh, ToyButtonStyle.Sky);

        if (pnlListHost is not null)
        {
            pnlListHost.Paint += (_, e) =>
            {
                using Pen pen = new(CartoonTheme.CardBorder, 2f);
                e.Graphics.DrawRectangle(pen, 1, 1, pnlListHost.Width - 2, pnlListHost.Height - 2);
            };
        }

        if (pnlListHint is not null)
        {
            pnlListHint.Paint += (_, e) =>
            {
                using Pen pen = new(CartoonTheme.RowDivider, 1.5f);
                e.Graphics.DrawLine(pen, 0, 0, pnlListHint.Width, 0);
            };
        }

        if (pnlStatusBar is not null && pnlStatusDot is not null)
        {
            CartoonTheme.StyleStatusBar(pnlStatusBar, pnlStatusDot, () => CartoonTheme.StatusDisconnected);
            if (pnlProgressBar is not null)
            {
                CartoonTheme.StyleProgressBar(pnlProgressBar, pnlStatusBar);
            }
        }

        if (lvEmails is not null)
        {
            CartoonTheme.StyleEmailListView(
                lvEmails,
                item => item.Font.Bold,
                item => (item.SubItems.Count > 1 ? item.SubItems[1].Text : item.Text).GetHashCode());

            lvEmails.Resize += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails, lvEmails.SmallImageList);
            form.Shown += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails, lvEmails.SmallImageList);
        }

        if (btnTogglePassword is not null && txtAppPassword is not null)
        {
            btnTogglePassword.Click += (_, _) =>
            {
                bool show = txtAppPassword.UseSystemPasswordChar;
                txtAppPassword.UseSystemPasswordChar = !show;
                btnTogglePassword.Text = show ? "Ẩn" : "Hiện";
                txtAppPassword.Focus();
            };
        }

        static void SetTop(Control? ctrl, int top)
        {
            if (ctrl is not null && ctrl.Top != top) ctrl.Top = top;
        }

        static void SetLeft(Control? ctrl, int left)
        {
            if (ctrl is not null && ctrl.Left != left) ctrl.Left = left;
        }

        void AlignHero()
        {
            if (pnlHeroBanner is null) return;
            int h = pnlHeroBanner.ClientSize.Height - 4;
            if (pnlHeroMascot is not null)
            {
                SetTop(pnlHeroMascot, Math.Max(4, (h - pnlHeroMascot.Height) / 2));
            }
            if (lblHeroTitle is not null)
            {
                SetTop(lblHeroTitle, Math.Max(4, (h - lblHeroTitle.Height) / 2));
                if (lblHeroSubtitle is not null)
                {
                    SetLeft(lblHeroSubtitle, lblHeroTitle.Right + 14);
                    SetTop(lblHeroSubtitle, Math.Max(4, (h - lblHeroSubtitle.Height) / 2));
                }
            }
            if (lblProtocolBadge is not null)
            {
                SetLeft(lblProtocolBadge, pnlHeroBanner.ClientSize.Width - lblProtocolBadge.Width - 18);
                SetTop(lblProtocolBadge, Math.Max(4, (h - lblProtocolBadge.Height) / 2));
                if (lblUnreadBadge is not null)
                {
                    SetLeft(lblUnreadBadge, lblProtocolBadge.Left - lblUnreadBadge.Width - 10);
                    SetTop(lblUnreadBadge, Math.Max(4, (h - lblUnreadBadge.Height) / 2));
                }
            }
        }

        void AlignToolbar()
        {
            if (pnlToolbarCard is null) return;
            int bodyH = pnlToolbarCard.ClientSize.Height - 4;
            if (btnCompose is not null) SetTop(btnCompose, Math.Max(4, (bodyH - btnCompose.Height) / 2));
            if (btnRefresh is not null) SetTop(btnRefresh, Math.Max(4, (bodyH - btnRefresh.Height) / 2));
            if (chkOnlyUnread is not null) SetTop(chkOnlyUnread, Math.Max(4, (bodyH - chkOnlyUnread.Height) / 2));
            if (pnlMailLimitGroup is not null)
            {
                SetTop(pnlMailLimitGroup, Math.Max(4, (bodyH - pnlMailLimitGroup.Height) / 2));
                if (nudMailLimit is not null)
                {
                    SetTop(nudMailLimit, Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - nudMailLimit.Height) / 2));
                    if (lblMailLimit is not null)
                    {
                        SetTop(lblMailLimit, Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - lblMailLimit.Height) / 2));
                        SetLeft(lblMailLimit, Math.Max(0, nudMailLimit.Left - lblMailLimit.Width - 8));
                    }
                }
            }
        }

        void AlignStatusBar()
        {
            if (pnlStatusBar is null) return;
            int h = pnlStatusBar.ClientSize.Height;
            if (pnlStatusDot is not null) SetTop(pnlStatusDot, Math.Max(0, (h - pnlStatusDot.Height) / 2));
            if (lblStatus is not null) SetTop(lblStatus, Math.Max(0, (h - lblStatus.Height) / 2));
            if (pnlProgressBar is not null) SetTop(pnlProgressBar, Math.Max(0, (h - pnlProgressBar.Height) / 2));
        }

        if (pnlHeroBanner is not null)
        {
            pnlHeroBanner.HandleCreated += (_, _) => AlignHero();
            pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        }
        if (pnlToolbarCard is not null)
        {
            pnlToolbarCard.HandleCreated += (_, _) => AlignToolbar();
            pnlToolbarCard.Resize += (_, _) => AlignToolbar();
        }
        if (pnlStatusBar is not null)
        {
            pnlStatusBar.HandleCreated += (_, _) => AlignStatusBar();
            pnlStatusBar.Resize += (_, _) => AlignStatusBar();
        }

        AlignHero();
        AlignToolbar();
        AlignStatusBar();
    }
}
