using System.ComponentModel;

namespace EmailClient.UI;

/// <summary>
/// Áp dụng giao diện Cartoon cho ReadMailForm thông qua static helper
/// để tránh Visual Studio nhận diện nhầm là một Form thứ hai.
/// </summary>
internal static class ReadMailFormUi
{
    public static void Apply(ReadMailForm form)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        Panel? pnlHeroBanner = CartoonTheme.FindControl<Panel>(form, "pnlHeroBanner");
        Panel? pnlHeroIcon = CartoonTheme.FindControl<Panel>(form, "pnlHeroIcon");
        Label? lblHeroTitle = CartoonTheme.FindControl<Label>(form, "lblHeroTitle");
        Label? lblFormatBadge = CartoonTheme.FindControl<Label>(form, "lblFormatBadge");

        Panel? pnlContainer = CartoonTheme.FindControl<Panel>(form, "pnlContainer");
        Panel? pnlHeaderCard = CartoonTheme.FindControl<Panel>(form, "pnlHeaderCard");
        Panel? pnlSenderAvatar = CartoonTheme.FindControl<Panel>(form, "pnlSenderAvatar");
        Label? lblFrom = CartoonTheme.FindControl<Label>(form, "lblFrom");
        Panel? pnlAttachmentCard = CartoonTheme.FindControl<Panel>(form, "pnlAttachmentCard");
        FlowLayoutPanel? flpAttachments = CartoonTheme.FindControl<FlowLayoutPanel>(form, "flpAttachments");
        Panel? pnlBodyCard = CartoonTheme.FindControl<Panel>(form, "pnlBodyCard");
        WebBrowser? wbHtmlBody = CartoonTheme.FindControl<WebBrowser>(form, "wbHtmlBody");
        Button? btnReply = CartoonTheme.FindControl<Button>(form, "btnReply");

        Control[] doubleBufferTargets = new Control?[]
        {
            pnlHeroBanner,
            pnlHeroIcon,
            pnlContainer,
            pnlHeaderCard,
            pnlSenderAvatar,
            pnlAttachmentCard,
            pnlBodyCard
        }.OfType<Control>().ToArray();
        CartoonTheme.EnableDoubleBuffer(doubleBufferTargets);

        if (pnlContainer is not null)
        {
            CartoonTheme.StyleConfettiCanvas(pnlContainer, compact: true);
        }

        if (pnlHeroBanner is not null && pnlHeroIcon is not null && lblHeroTitle is not null)
        {
            CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.OpenLetter);
        }

        if (lblFormatBadge is not null)
        {
            CartoonTheme.StyleHeroPill(lblFormatBadge, () =>
                wbHtmlBody is { Visible: true }
                    ? (CartoonTheme.OrchidPurple, CartoonTheme.OrchidLedge, Color.White)
                    : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White),
                glossy: false);
            lblFormatBadge.TextChanged += (_, _) => lblFormatBadge.Invalidate();
            if (wbHtmlBody is not null)
            {
                wbHtmlBody.VisibleChanged += (_, _) => lblFormatBadge.Invalidate();
            }
        }

        string GetSenderText()
        {
            string raw = lblFrom?.Text.Trim() ?? string.Empty;
            if (raw.StartsWith("Từ:", StringComparison.OrdinalIgnoreCase))
            {
                raw = raw[3..].Trim();
            }
            return raw;
        }

        if (pnlSenderAvatar is not null)
        {
            CartoonTheme.StyleSenderAvatar(
                pnlSenderAvatar,
                () =>
                {
                    string sender = GetSenderText();
                    return string.IsNullOrEmpty(sender) || sender == "..." ? "?" : sender[0].ToString().ToUpperInvariant();
                },
                () => GetSenderText().GetHashCode());

            if (lblFrom is not null)
            {
                lblFrom.TextChanged += (_, _) => pnlSenderAvatar.Invalidate();
            }
        }

        if (pnlHeaderCard is not null) CartoonTheme.StyleChunkyCard(pnlHeaderCard);
        if (pnlAttachmentCard is not null) CartoonTheme.StyleChunkyCard(pnlAttachmentCard, CartoonTheme.CreamGoldBg, CartoonTheme.CreamGoldBorder, CartoonTheme.CreamGoldLedge);
        if (pnlBodyCard is not null) CartoonTheme.StyleChunkyCard(pnlBodyCard);
        if (btnReply is not null) CartoonTheme.StyleToyButton(btnReply, ToyButtonStyle.Sky);

        if (flpAttachments is not null && pnlAttachmentCard is not null)
        {
            flpAttachments.ControlAdded += (_, e) =>
            {
                if (e.Control is Button chip)
                {
                    CartoonTheme.StyleAttachmentChip(chip, form);
                    float scale = form.DeviceDpi / 96f;
                    int desiredHeight = chip.Height + (int)Math.Ceiling(28 * scale);
                    if (pnlAttachmentCard.Height != desiredHeight)
                    {
                        pnlAttachmentCard.Height = desiredHeight;
                    }
                    int vPad = Math.Max(8, (desiredHeight - 4 - chip.Height) / 2);
                    Padding nextPad = new(16, vPad, 16, vPad + 4);
                    if (pnlAttachmentCard.Padding != nextPad)
                    {
                        pnlAttachmentCard.Padding = nextPad;
                    }
                    pnlAttachmentCard.Invalidate();
                }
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
            if (pnlHeroIcon is not null) SetTop(pnlHeroIcon, Math.Max(4, (h - pnlHeroIcon.Height) / 2));
            if (lblHeroTitle is not null) SetTop(lblHeroTitle, Math.Max(4, (h - lblHeroTitle.Height) / 2));
            if (lblFormatBadge is not null)
            {
                SetLeft(lblFormatBadge, pnlHeroBanner.ClientSize.Width - lblFormatBadge.Width - 18);
                SetTop(lblFormatBadge, Math.Max(4, (h - lblFormatBadge.Height) / 2));
            }
        }

        if (pnlHeroBanner is not null)
        {
            pnlHeroBanner.HandleCreated += (_, _) => AlignHero();
            pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        }
        AlignHero();
    }
}
