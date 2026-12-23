using System.ComponentModel;
using System.Drawing.Drawing2D;

namespace EmailClient.UI;

/// <summary>
/// Áp dụng giao diện Cartoon cho ComposeMailForm thông qua static helper
/// để tránh Visual Studio nhận diện nhầm là một Form thứ hai.
/// </summary>
internal static class ComposeMailFormUi
{
    public static void Apply(ComposeMailForm form)
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        Panel? pnlHeroBanner = CartoonTheme.FindControl<Panel>(form, "pnlHeroBanner");
        Panel? pnlHeroIcon = CartoonTheme.FindControl<Panel>(form, "pnlHeroIcon");
        Label? lblHeroTitle = CartoonTheme.FindControl<Label>(form, "lblHeroTitle");
        Label? lblModeBadge = CartoonTheme.FindControl<Label>(form, "lblModeBadge");

        Panel? pnlMainContainer = CartoonTheme.FindControl<Panel>(form, "pnlMainContainer");
        Panel? pnlRecipientCard = CartoonTheme.FindControl<Panel>(form, "pnlRecipientCard");
        Panel? pnlOptionsCard = CartoonTheme.FindControl<Panel>(form, "pnlOptionsCard");
        Panel? pnlOptionsRow = CartoonTheme.FindControl<Panel>(form, "pnlOptionsRow");
        Panel? pnlSelectedFiles = CartoonTheme.FindControl<Panel>(form, "pnlSelectedFiles");
        FlowLayoutPanel? flpSelectedFiles = CartoonTheme.FindControl<FlowLayoutPanel>(form, "flpSelectedFiles");
        Panel? pnlEditorCard = CartoonTheme.FindControl<Panel>(form, "pnlEditorCard");
        Panel? pnlEditorHost = CartoonTheme.FindControl<Panel>(form, "pnlEditorHost");
        Panel? pnlFooter = CartoonTheme.FindControl<Panel>(form, "pnlFooter");
        Label? lblComposeStatus = CartoonTheme.FindControl<Label>(form, "lblComposeStatus");

        Panel? pnlToBox = CartoonTheme.FindControl<Panel>(form, "pnlToBox");
        TextBox? txtTo = CartoonTheme.FindControl<TextBox>(form, "txtTo");
        Panel? pnlSubjectBox = CartoonTheme.FindControl<Panel>(form, "pnlSubjectBox");
        TextBox? txtSubject = CartoonTheme.FindControl<TextBox>(form, "txtSubject");
        TextBox? txtBody = CartoonTheme.FindControl<TextBox>(form, "txtBody");
        Label? lblBodyPlaceholder = CartoonTheme.FindControl<Label>(form, "lblBodyPlaceholder");

        CheckBox? chkIsHtml = CartoonTheme.FindControl<CheckBox>(form, "chkIsHtml");
        Button? btnSend = CartoonTheme.FindControl<Button>(form, "btnSend");
        Button? btnCancel = CartoonTheme.FindControl<Button>(form, "btnCancel");
        Button? btnAttachFiles = CartoonTheme.FindControl<Button>(form, "btnAttachFiles");
        Button? btnInsertInlineImage = CartoonTheme.FindControl<Button>(form, "btnInsertInlineImage");

        Control[] doubleBufferTargets = new Control?[]
        {
            pnlHeroBanner,
            pnlHeroIcon,
            pnlMainContainer,
            pnlRecipientCard,
            pnlOptionsCard,
            pnlOptionsRow,
            pnlSelectedFiles,
            pnlEditorCard,
            pnlEditorHost,
            pnlToBox,
            pnlSubjectBox
        }.OfType<Control>().ToArray();
        CartoonTheme.EnableDoubleBuffer(doubleBufferTargets);

        if (pnlMainContainer is not null)
        {
            CartoonTheme.StyleConfettiCanvas(pnlMainContainer, compact: true);
        }

        if (pnlHeroBanner is not null && pnlHeroIcon is not null && lblHeroTitle is not null)
        {
            CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.PaperPlane);
        }

        if (lblModeBadge is not null)
        {
            CartoonTheme.StyleHeroPill(lblModeBadge, () =>
                chkIsHtml is { Checked: true }
                    ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
                    : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText),
                glossy: false);
            lblModeBadge.TextChanged += (_, _) => lblModeBadge.Invalidate();
            if (chkIsHtml is not null)
            {
                chkIsHtml.CheckedChanged += (_, _) => lblModeBadge.Invalidate();
            }
        }

        if (pnlRecipientCard is not null) CartoonTheme.StyleChunkyCard(pnlRecipientCard);
        if (pnlOptionsCard is not null) CartoonTheme.StyleChunkyCard(pnlOptionsCard);
        if (pnlEditorCard is not null) CartoonTheme.StyleChunkyCard(pnlEditorCard);

        if (pnlOptionsRow is not null)
        {
            pnlOptionsRow.Paint += (_, e) =>
            {
                Graphics g = e.Graphics;
                g.Clear(CartoonTheme.CardBg);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath topPath = CartoonTheme.CreateTopRoundedPath(new RectangleF(0, 0, pnlOptionsRow.Width, pnlOptionsRow.Height), 12f);
                using SolidBrush bg = new(CartoonTheme.CardBg);
                g.FillPath(bg, topPath);
            };
        }

        if (pnlSelectedFiles is not null)
        {
            pnlSelectedFiles.Paint += (_, e) =>
            {
                Graphics g = e.Graphics;
                g.Clear(CartoonTheme.CardBg);
                g.SmoothingMode = SmoothingMode.AntiAlias;
                using GraphicsPath bottomPath = CartoonTheme.CreateBottomRoundedPath(new RectangleF(0, 0, pnlSelectedFiles.Width, pnlSelectedFiles.Height), 12f);
                using SolidBrush fill = new(CartoonTheme.SoftStripBg);
                g.FillPath(fill, bottomPath);
                using Pen divider = new(CartoonTheme.SubtleDivider, 1.5f);
                g.DrawLine(divider, 0, 0, pnlSelectedFiles.Width, 0);
            };
        }

        if (pnlOptionsCard is not null)
        {
            pnlOptionsCard.Resize += (_, _) =>
            {
                pnlOptionsCard.Invalidate();
                pnlOptionsRow?.Invalidate();
                pnlSelectedFiles?.Invalidate();
            };
        }

        void UpdateOptionsCardHeight()
        {
            if (pnlOptionsCard is null || pnlOptionsRow is null || pnlSelectedFiles is null || flpSelectedFiles is null)
            {
                return;
            }

            bool showStrip = flpSelectedFiles.Controls.Count > 0;
            pnlSelectedFiles.Visible = showStrip;
            float scale = form.DeviceDpi / 96f;
            int chipRowHeight = (int)Math.Ceiling(52 * scale);
            int targetHeight = pnlOptionsRow.Height + pnlOptionsCard.Padding.Vertical + (showStrip ? chipRowHeight : 0);
            if (pnlOptionsCard.Height != targetHeight)
            {
                pnlOptionsCard.Height = targetHeight;
            }

            if (showStrip && flpSelectedFiles.Controls.Count > 0)
            {
                int chipHeight = flpSelectedFiles.Controls[0].Height;
                int vPad = Math.Max(6, (chipRowHeight - chipHeight) / 2);
                Padding nextPad = new(
                    pnlSelectedFiles.Padding.Left,
                    vPad,
                    pnlSelectedFiles.Padding.Right,
                    Math.Max(6, vPad));
                if (pnlSelectedFiles.Padding != nextPad)
                {
                    pnlSelectedFiles.Padding = nextPad;
                }
            }

            pnlOptionsCard.Invalidate();
            pnlOptionsRow.Invalidate();
            pnlSelectedFiles.Invalidate();
        }

        if (flpSelectedFiles is not null)
        {
            flpSelectedFiles.ControlAdded += (_, e) =>
            {
                if (e.Control is Button chip)
                {
                    bool isInline = chip.Text.Contains("cid", StringComparison.OrdinalIgnoreCase);
                    CartoonTheme.StyleStickerChip(chip, form, isInline);
                    UpdateOptionsCardHeight();
                }
            };
            flpSelectedFiles.ControlRemoved += (_, _) => UpdateOptionsCardHeight();
        }

        if (pnlToBox is not null && txtTo is not null) CartoonTheme.StyleInputBox(pnlToBox, txtTo);
        if (pnlSubjectBox is not null && txtSubject is not null) CartoonTheme.StyleInputBox(pnlSubjectBox, txtSubject);
        if (pnlEditorHost is not null && txtBody is not null) CartoonTheme.StyleMultilineInputBox(pnlEditorHost, txtBody, lblBodyPlaceholder);

        if (btnSend is not null) CartoonTheme.StyleToyButton(btnSend, ToyButtonStyle.Green);
        if (btnCancel is not null) CartoonTheme.StyleToyButton(btnCancel, ToyButtonStyle.Cloud);
        if (btnAttachFiles is not null) CartoonTheme.StyleToyButton(btnAttachFiles, ToyButtonStyle.Cloud);
        if (btnInsertInlineImage is not null) CartoonTheme.StyleToyButton(btnInsertInlineImage, ToyButtonStyle.Orchid);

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
            if (lblModeBadge is not null)
            {
                SetLeft(lblModeBadge, pnlHeroBanner.ClientSize.Width - lblModeBadge.Width - 18);
                SetTop(lblModeBadge, Math.Max(4, (h - lblModeBadge.Height) / 2));
            }
        }

        void AlignOptionsRow()
        {
            if (pnlOptionsRow is null) return;
            int h = pnlOptionsRow.ClientSize.Height;
            if (chkIsHtml is not null) SetTop(chkIsHtml, Math.Max(0, (h - chkIsHtml.Height) / 2));
            if (btnAttachFiles is not null) SetTop(btnAttachFiles, Math.Max(0, (h - btnAttachFiles.Height) / 2));
            if (btnInsertInlineImage is not null) SetTop(btnInsertInlineImage, Math.Max(0, (h - btnInsertInlineImage.Height) / 2));
        }

        void AlignFooter()
        {
            if (pnlFooter is null) return;
            int h = pnlFooter.ClientSize.Height - 6;
            if (lblComposeStatus is not null) SetTop(lblComposeStatus, Math.Max(0, (h - lblComposeStatus.Height) / 2));
            if (btnCancel is not null) SetTop(btnCancel, Math.Max(0, (h - btnCancel.Height) / 2));
            if (btnSend is not null) SetTop(btnSend, Math.Max(0, (h - btnSend.Height) / 2));
        }

        if (pnlHeroBanner is not null)
        {
            pnlHeroBanner.HandleCreated += (_, _) => AlignHero();
            pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        }
        if (pnlOptionsRow is not null)
        {
            pnlOptionsRow.HandleCreated += (_, _) => AlignOptionsRow();
            pnlOptionsRow.Resize += (_, _) => AlignOptionsRow();
        }
        if (pnlFooter is not null)
        {
            pnlFooter.HandleCreated += (_, _) => AlignFooter();
            pnlFooter.Resize += (_, _) => AlignFooter();
        }

        AlignHero();
        AlignOptionsRow();
        AlignFooter();
        form.Shown += (_, _) => UpdateOptionsCardHeight();
    }
}
