using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

public partial class ComposeMailForm : Form
{
    private readonly MailCredentials _credentials;
    private readonly EmailService _emailService;
    private readonly List<string> _attachmentPaths = [];
    private string? _inlineImagePath;
    private Button? _inlineImageChip;

    public ComposeMailForm(MailCredentials credentials, EmailService emailService)
    {
        _credentials = credentials;
        _emailService = emailService;
        InitializeComponent();
        ApplyTheme();
    }

    private MailDraft CreateDraft() => new()
    {
        Recipient = txtTo.Text.Trim(),
        Subject = txtSubject.Text.Trim(),
        Body = txtBody.Text,
        IsHtml = chkIsHtml.Checked,
        AttachmentPaths = _attachmentPaths.ToArray(),
        InlineImagePath = _inlineImagePath
    };

    private async void btnSend_Click(object? sender, EventArgs e)
    {
        var draft = CreateDraft();
        btnSend.Enabled = false;
        try
        {
            await MailOperation.RunAsync(this,
                token => _emailService.SendAsync(_credentials, draft, token), "Đã gửi thư.");
        }
        finally
        {
            if (!IsDisposed)
            {
                btnSend.Enabled = true;
            }
        }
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
