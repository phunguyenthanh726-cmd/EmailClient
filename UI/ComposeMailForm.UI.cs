using System.ComponentModel;
using System.Drawing.Drawing2D;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Phần giao diện Cartoon của ComposeMailForm.
/// Sinh viên viết logic gửi SMTP (BodyBuilder, cid:, ProtocolLogger) trong ComposeMailForm.cs.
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

        CartoonTheme.StyleInputBox(pnlToBox, txtTo);
        CartoonTheme.StyleInputBox(pnlSubjectBox, txtSubject);

        CartoonTheme.StyleToyButton(btnSend, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnCancel, ToyButtonStyle.Cloud);
        CartoonTheme.StyleToyButton(btnAttachFiles, ToyButtonStyle.Cloud);
        CartoonTheme.StyleToyButton(btnInsertInlineImage, ToyButtonStyle.Orchid);

        txtBody.TextChanged += (_, _) => UpdatePlaceholderVisibility();
        txtBody.Enter += (_, _) => UpdatePlaceholderVisibility();
        txtBody.Leave += (_, _) => UpdatePlaceholderVisibility();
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

        UpdateHtmlModeUi(chkIsHtml.Checked, isSending: false);
        UpdatePlaceholderVisibility();
    }

    private void SetReplyUi()
    {
        Text = "Trả lời thư (Reply)";
        lblHeroTitle.Text = "TRẢ LỜI THƯ (REPLY)";
        txtBody.SelectionStart = txtBody.TextLength;
        txtBody.SelectionLength = 0;
        ActiveControl = txtBody;
    }

    private void UpdateHtmlModeUi(bool isHtml, bool isSending)
    {
        btnInsertInlineImage.Enabled = isHtml && !isSending;
        btnInsertInlineImage.Invalidate();
        lblModeBadge.Text = isHtml ? "CHẾ ĐỘ HTML" : "VĂN BẢN THUẦN";
        lblModeBadge.Invalidate();
    }

    private void UpdatePlaceholderVisibility()
    {
        lblBodyPlaceholder.Visible = txtBody.TextLength == 0;
    }

    private void SetSendingUi(bool sending)
    {
        btnSend.Enabled = !sending;
        btnCancel.Enabled = !sending;
        btnAttachFiles.Enabled = !sending;
        chkIsHtml.Enabled = !sending;
        btnInsertInlineImage.Enabled = !sending && chkIsHtml.Checked;
        lblComposeStatus.Text = sending
            ? "Đang gửi thư... Vui lòng chờ."
            : "Hỗ trợ tiếng Việt có dấu (UTF-8 / RFC 2047)";
    }

    private void RenderSelectedFilesUi(
        IReadOnlyList<string> attachments,
        string? inlineImagePath,
        Action<string> onRemoveAttachment,
        Action onRemoveInlineImage)
    {
        flpSelectedFiles.SuspendLayout();
        try
        {
            foreach (Control old in flpSelectedFiles.Controls)
            {
                old.Dispose();
            }
            flpSelectedFiles.Controls.Clear();

            foreach (string filePath in attachments)
            {
                string displayName = Path.GetFileName(filePath);
                string capturedPath = filePath;
                flpSelectedFiles.Controls.Add(CartoonTheme.CreateRemovableFileChip(
                    this,
                    displayText: $"{displayName}  ×",
                    isInlineImage: false,
                    onRemove: () => onRemoveAttachment(capturedPath)));
            }

            if (!string.IsNullOrWhiteSpace(inlineImagePath))
            {
                string imgName = Path.GetFileName(inlineImagePath);
                flpSelectedFiles.Controls.Add(CartoonTheme.CreateRemovableFileChip(
                    this,
                    displayText: $"{imgName} (ảnh cid:)  ×",
                    isInlineImage: true,
                    onRemove: onRemoveInlineImage));
            }

            bool hasAny = flpSelectedFiles.Controls.Count > 0;
            pnlSelectedFiles.Visible = hasAny;

            float scale = DeviceDpi / 96f;
            int chipRowHeight = (int)Math.Ceiling(56 * scale);
            pnlOptionsCard.Height = pnlOptionsRow.Height + pnlOptionsCard.Padding.Vertical + (hasAny ? chipRowHeight : 0);

            if (hasAny)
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
        finally
        {
            flpSelectedFiles.ResumeLayout();
        }
    }

    public void LoadPreviewComposeSample(
        string toAddress,
        string subject,
        bool isHtml,
        string bodyText,
        IEnumerable<string>? attachments = null,
        string? inlineImageName = null)
    {
        txtTo.Text = toAddress;
        txtSubject.Text = subject;
        chkIsHtml.Checked = isHtml;
        txtBody.Text = bodyText;
        txtBody.SelectionStart = txtBody.TextLength;
        txtBody.SelectionLength = 0;

        _attachments.Clear();
        if (attachments is not null)
        {
            _attachments.AddRange(attachments);
        }

        _inlineImagePath = inlineImageName;
        UpdateHtmlModeUi(isHtml, _isSending);
        UpdatePlaceholderVisibility();
        RefreshSelectedFiles();
    }
}
