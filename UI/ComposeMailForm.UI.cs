using System.ComponentModel;
using System.Drawing.Drawing2D;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Lớp hiển thị thuần giao diện Cartoon cho ComposeMailForm (không chứa logic nghiệp vụ hay dữ liệu mẫu).
/// </summary>
partial class ComposeMailForm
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
            pnlMainContainer,
            pnlRecipientCard,
            pnlOptionsCard,
            pnlOptionsRow,
            pnlSelectedFiles,
            pnlEditorCard,
            pnlToBox,
            pnlSubjectBox);

        CartoonTheme.StyleConfettiCanvas(pnlMainContainer, compact: true);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroIcon, lblHeroTitle, null, HeroIconKind.PaperPlane);
        CartoonTheme.StyleHeroPill(lblModeBadge, () =>
            chkIsHtml.Checked
                ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
                : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText),
            glossy: false);
        chkIsHtml.CheckedChanged += (_, _) => lblModeBadge.Invalidate();
        lblModeBadge.TextChanged += (_, _) => lblModeBadge.Invalidate();

        CartoonTheme.StyleChunkyCard(pnlRecipientCard);
        CartoonTheme.StyleChunkyCard(pnlOptionsCard);
        CartoonTheme.StyleChunkyCard(pnlEditorCard);

        pnlOptionsRow.Paint += (_, e) =>
        {
            Graphics g = e.Graphics;
            g.Clear(CartoonTheme.CardBg);
            g.SmoothingMode = SmoothingMode.AntiAlias;
            using GraphicsPath topPath = CartoonTheme.CreateTopRoundedPath(new RectangleF(0, 0, pnlOptionsRow.Width, pnlOptionsRow.Height), 12f);
            using SolidBrush bg = new(CartoonTheme.CardBg);
            g.FillPath(bg, topPath);
        };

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

        pnlOptionsCard.Resize += (_, _) =>
        {
            pnlOptionsCard.Invalidate();
            pnlOptionsRow.Invalidate();
            pnlSelectedFiles.Invalidate();
        };

        flpSelectedFiles.ControlAdded += (_, e) =>
        {
            if (e.Control is Button chip)
            {
                bool isInline = chip.Text.Contains("cid", StringComparison.OrdinalIgnoreCase);
                CartoonTheme.StyleStickerChip(chip, this, isInline);
                UpdateOptionsCardHeight();
            }
        };
        flpSelectedFiles.ControlRemoved += (_, _) => UpdateOptionsCardHeight();

        CartoonTheme.StyleInputBox(pnlToBox, txtTo);
        CartoonTheme.StyleInputBox(pnlSubjectBox, txtSubject);

        CartoonTheme.StyleToyButton(btnSend, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnCancel, ToyButtonStyle.Cloud);
        CartoonTheme.StyleToyButton(btnAttachFiles, ToyButtonStyle.Cloud);
        CartoonTheme.StyleToyButton(btnInsertInlineImage, ToyButtonStyle.Orchid);

        void TogglePlaceholder() => lblBodyPlaceholder.Visible = txtBody.TextLength == 0;
        txtBody.TextChanged += (_, _) => TogglePlaceholder();
        txtBody.Enter += (_, _) => TogglePlaceholder();
        txtBody.Leave += (_, _) => TogglePlaceholder();
        lblBodyPlaceholder.Click += (_, _) => txtBody.Focus();

        void AlignHero()
        {
            int h = pnlHeroBanner.ClientSize.Height - 4;
            pnlHeroIcon.Top = Math.Max(4, (h - pnlHeroIcon.Height) / 2);
            lblHeroTitle.Top = Math.Max(4, (h - lblHeroTitle.Height) / 2);
            lblModeBadge.Left = pnlHeroBanner.ClientSize.Width - lblModeBadge.Width - 18;
            lblModeBadge.Top = Math.Max(4, (h - lblModeBadge.Height) / 2);
        }

        void AlignOptionsRow()
        {
            int h = pnlOptionsRow.ClientSize.Height;
            chkIsHtml.Top = Math.Max(0, (h - chkIsHtml.Height) / 2);
            btnAttachFiles.Top = Math.Max(0, (h - btnAttachFiles.Height) / 2);
            btnInsertInlineImage.Top = Math.Max(0, (h - btnInsertInlineImage.Height) / 2);
        }

        void AlignFooter()
        {
            int h = pnlFooter.ClientSize.Height - 6;
            lblComposeStatus.Top = Math.Max(0, (h - lblComposeStatus.Height) / 2);
            btnCancel.Top = Math.Max(0, (h - btnCancel.Height) / 2);
            btnSend.Top = Math.Max(0, (h - btnSend.Height) / 2);
        }

        pnlHeroBanner.Layout += (_, _) => AlignHero();
        pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        pnlOptionsRow.Layout += (_, _) => AlignOptionsRow();
        pnlFooter.Layout += (_, _) => AlignFooter();
        AlignHero();
        AlignOptionsRow();
        AlignFooter();
        TogglePlaceholder();
        Shown += (_, _) => UpdateOptionsCardHeight();
    }

    private void UpdateOptionsCardHeight()
    {
        bool showStrip = IsHandleCreated ? pnlSelectedFiles.Visible : flpSelectedFiles.Controls.Count > 0;
        float scale = DeviceDpi / 96f;
        int chipRowHeight = (int)Math.Ceiling(52 * scale);
        pnlOptionsCard.Height = pnlOptionsRow.Height + pnlOptionsCard.Padding.Vertical + (showStrip ? chipRowHeight : 0);

        if (showStrip && flpSelectedFiles.Controls.Count > 0)
        {
            int chipHeight = flpSelectedFiles.Controls[0].Height;
            int vPad = Math.Max(6, (chipRowHeight - chipHeight) / 2);
            pnlSelectedFiles.Padding = new Padding(
                pnlSelectedFiles.Padding.Left,
                vPad,
                pnlSelectedFiles.Padding.Right,
                Math.Max(6, vPad));
        }

        pnlOptionsCard.Invalidate();
        pnlOptionsRow.Invalidate();
        pnlSelectedFiles.Invalidate();
    }
}
