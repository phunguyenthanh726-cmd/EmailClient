using System.ComponentModel;
using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

public partial class ReadMailForm : Form
{
    private readonly MailDetail? _mail;
    private readonly MailCredentials? _credentials;
    private readonly EmailService? _emailService;
    private readonly ToolTip _headerToolTip;
    private bool _allowInitialHtmlLoad;

    public ReadMailForm()
    {
        InitializeComponent();
        _headerToolTip = new ToolTip(components!);
        wbHtmlBody.DocumentCompleted += (_, _) => _allowInitialHtmlLoad = false;
        ApplyTheme();
    }

    public ReadMailForm(MailDetail mail, MailCredentials credentials, EmailService emailService)
        : this()
    {
        _mail = mail;
        _credentials = credentials;
        _emailService = emailService;
        RenderMail(mail);
    }

    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (_mail is { HasHtml: true })
        {
            _allowInitialHtmlLoad = true;
            wbHtmlBody.DocumentText = _mail.HtmlBody;
        }
    }

    private void RenderMail(MailDetail mail)
    {
        Text = $"{mail.Subject} — Đọc thư";
        lblSubject.Text = mail.Subject;
        lblFrom.Text = $"Từ: {mail.From}";
        lblTo.Text = string.IsNullOrWhiteSpace(mail.To) ? "Đến: (Không rõ)" : $"Đến: {mail.To}";
        lblDate.Text = $"Ngày: {mail.Date.ToLocalTime():dd/MM/yyyy HH:mm:ss}";

        _headerToolTip.SetToolTip(lblSubject, mail.Subject);
        _headerToolTip.SetToolTip(lblFrom, mail.From);
        if (!string.IsNullOrWhiteSpace(mail.To))
        {
            _headerToolTip.SetToolTip(lblTo, mail.To);
        }

        RenderBodyHeader(mail);
        RenderAttachments(mail.Attachments);
    }

    private void RenderBodyHeader(MailDetail mail)
    {
        if (mail.HasHtml)
        {
            lblFormatBadge.Text = "ĐỊNH DẠNG HTML";
            rtbTextBody.Visible = false;
            wbHtmlBody.Visible = true;
            return;
        }

        lblFormatBadge.Text = "VĂN BẢN THUẦN";
        wbHtmlBody.Visible = false;
        rtbTextBody.Visible = true;
        rtbTextBody.Text = mail.TextBody ?? string.Empty;
    }

    private void RenderAttachments(IReadOnlyList<MailAttachment> attachments)
    {
        while (flpAttachments.Controls.Count > 0)
        {
            var existing = flpAttachments.Controls[0];
            flpAttachments.Controls.RemoveAt(0);
            existing.Dispose();
        }

        bool hasAttachments = attachments.Count > 0;
        pnlAttachmentCard.Visible = hasAttachments;
        pnlSpacerAfterAttachments.Visible = hasAttachments;

        if (!hasAttachments)
        {
            return;
        }

        foreach (var attachment in attachments)
        {
            var chip = new Button
            {
                Text = $"⬇ {attachment.FileName} ({FormatFileSize(attachment.SizeBytes)})",
                AccessibleName = $"Tải tệp {attachment.FileName}"
            };

            chip.Click += async (_, _) => await DownloadAttachmentAsync(attachment, chip);
            flpAttachments.Controls.Add(chip);
        }
    }

    private async Task DownloadAttachmentAsync(MailAttachment attachment, Button chip)
    {
        if (_emailService is null)
        {
            return;
        }

        using var dialog = new SaveFileDialog
        {
            Title = "Lưu tệp đính kèm",
            FileName = SanitizeFileName(attachment.FileName),
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (dialog.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        chip.Enabled = false;
        try
        {
            string savedName = Path.GetFileName(dialog.FileName);
            await MailOperation.RunAsync(
                this,
                token => _emailService.SaveAttachmentAsync(attachment, dialog.FileName, token),
                successMessage: $"Đã lưu tệp “{savedName}”.");
        }
        finally
        {
            if (!IsDisposed && !chip.IsDisposed)
            {
                chip.Enabled = true;
            }
        }
    }

    private void btnReply_Click(object? sender, EventArgs e)
    {
        if (_mail is null || _credentials is null || _emailService is null)
        {
            return;
        }

        var replyContext = _emailService.CreateReplyContext(_mail);
        using var composeForm = new ComposeMailForm(_credentials, _emailService, replyContext);
        composeForm.ShowDialog(this);
    }

    private void wbHtmlBody_Navigating(object? sender, WebBrowserNavigatingEventArgs e)
    {
        bool isInitialAboutBlank = _allowInitialHtmlLoad
            && e.Url is not null
            && e.Url.AbsoluteUri.Equals("about:blank", StringComparison.OrdinalIgnoreCase);

        if (!isInitialAboutBlank)
        {
            e.Cancel = true;
        }
    }

    private void wbHtmlBody_NewWindow(object? sender, CancelEventArgs e)
    {
        e.Cancel = true;
    }

    private static string SanitizeFileName(string fileName)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string cleaned = new string(fileName.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        return cleaned.Length == 0 ? "attachment.bin" : cleaned;
    }

    private static string FormatFileSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024d:0.#} KB",
        _ => $"{bytes / (1024d * 1024d):0.##} MB"
    };
}
