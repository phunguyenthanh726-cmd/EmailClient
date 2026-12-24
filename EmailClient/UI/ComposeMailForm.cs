using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

public partial class ComposeMailForm : Form
{
    private const string DefaultStatusText = "Hỗ trợ tiếng Việt có dấu (UTF-8 / RFC 2047)";

    private readonly MailCredentials _credentials;
    private readonly EmailService _emailService;
    private readonly MailReplyContext? _replyContext;
    private readonly List<string> _attachmentPaths = [];
    private string? _inlineImagePath;
    private Button? _inlineImageChip;
    private bool _isSending;

    public ComposeMailForm(
        MailCredentials credentials,
        EmailService emailService,
        MailReplyContext? replyContext = null)
    {
        _credentials = credentials;
        _emailService = emailService;
        _replyContext = replyContext;

        InitializeComponent();
        ApplyTheme();
        ApplyReplyContext();
    }

    private void ApplyReplyContext()
    {
        if (_replyContext is null)
        {
            return;
        }

        Text = "Trả lời thư";
        lblHeroTitle.Text = "TRẢ LỜI THƯ";
        txtTo.Text = _replyContext.Recipient;
        txtSubject.Text = _replyContext.Subject;
        Shown += (_, _) => txtBody.Focus();
    }

    protected override void OnFormClosing(FormClosingEventArgs e)
    {
        if (_isSending && e.CloseReason == CloseReason.UserClosing)
        {
            e.Cancel = true;
            AntdUI.Message.warn(this, "Đang gửi thư, vui lòng chờ hoàn tất.");
            return;
        }

        base.OnFormClosing(e);
    }

    private MailDraft CreateDraft() => new()
    {
        Recipient = txtTo.Text.Trim(),
        Subject = txtSubject.Text.Trim(),
        Body = txtBody.Text,
        IsHtml = chkIsHtml.Checked,
        AttachmentPaths = _attachmentPaths.ToArray(),
        InlineImagePath = _inlineImagePath,
        InReplyTo = _replyContext?.InReplyTo,
        References = _replyContext?.References ?? []
    };

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        if (_isSending)
        {
            return;
        }

        var draft = CreateDraft();
        SetSendingState(true);
        try
        {
            bool sent = await MailOperation.RunAsync(
                this,
                token => _emailService.SendAsync(_credentials, draft, token),
                successMessage: "Đã gửi thư thành công.",
                successOwner: Owner);

            if (sent && !IsDisposed)
            {
                _isSending = false;
                DialogResult = DialogResult.OK;
                Close();
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                SetSendingState(false);
            }
        }
    }

    private void SetSendingState(bool isSending)
    {
        _isSending = isSending;
        bool editable = !isSending;

        txtTo.Enabled = editable;
        txtSubject.Enabled = editable;
        txtBody.Enabled = editable;
        chkIsHtml.Enabled = editable;
        btnAttachFiles.Enabled = editable;
        btnInsertInlineImage.Enabled = editable;
        flpSelectedFiles.Enabled = editable;
        btnSend.Enabled = editable;
        btnCancel.Enabled = editable;
        lblComposeStatus.Text = isSending ? "Đang gửi thư qua SMTP…" : DefaultStatusText;
    }

    private void btnAttachFiles_Click(object? sender, EventArgs e)
    {
        if (ofdAttachments.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string path in ofdAttachments.FileNames)
        {
            if (_attachmentPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            _attachmentPaths.Add(path);
            AddFileChip(path, isInline: false);
        }
    }

    private void btnInsertInlineImage_Click(object? sender, EventArgs e)
    {
        if (ofdInlineImage.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        _inlineImageChip?.Dispose();
        _inlineImagePath = ofdInlineImage.FileName;
        _inlineImageChip = AddFileChip(_inlineImagePath, isInline: true);
        chkIsHtml.Checked = true;
    }

    private Button AddFileChip(string path, bool isInline)
    {
        string name = Path.GetFileName(path);
        var chip = new Button
        {
            Text = isInline ? $"cid:{name} ×" : $"{name} ×",
            AccessibleName = $"Bỏ {name}"
        };

        CartoonTheme.StyleStickerChip(chip, this, isInline);
        chip.Click += (_, _) =>
        {
            if (_isSending)
            {
                return;
            }

            if (isInline)
            {
                _inlineImagePath = null;
                _inlineImageChip = null;
            }
            else
            {
                _attachmentPaths.Remove(path);
            }

            chip.Dispose();
        };

        flpSelectedFiles.Controls.Add(chip);
        return chip;
    }
}
