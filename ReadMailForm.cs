using System.ComponentModel;

namespace EmailClient;

/// <summary>
/// Màn hình đọc chi tiết thư (HTML / văn bản thuần + tải đính kèm + Reply).
/// Toàn bộ phần vẽ giao diện Cartoon đã được tách riêng vào UI/ReadMailForm.UI.cs.
/// </summary>
public partial class ReadMailForm : Form
{
    private string _replyToAddress = string.Empty;
    private string _originalSubject = string.Empty;

    public ReadMailForm()
    {
        InitializeComponent();
        InitializeCartoonUi();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        btnReply.Click += (_, _) => OpenReplyForm();
    }

    public void LoadEmail(
        string subject,
        string from,
        string to,
        string dateText,
        string? htmlBody,
        string? textBody,
        IReadOnlyList<string>? attachmentNames = null,
        string? replyToAddress = null)
    {
        _originalSubject = subject;
        _replyToAddress = string.IsNullOrWhiteSpace(replyToAddress) ? from : replyToAddress;

        SetHeaderUi(subject, from, to, dateText);
        SetAttachmentsUi(attachmentNames, HandleDownloadAttachment);
        SetBodyUi(htmlBody, textBody);
    }

    private void HandleDownloadAttachment(string fileName)
    {
        using SaveFileDialog sfd = new()
        {
            Title = "Lưu tệp đính kèm",
            FileName = fileName,
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (sfd.ShowDialog(this) != DialogResult.OK) return;

        // TODO (Chặng 3): Ghi MimePart / MessagePart từ MimeMessage.Attachments ra sfd.FileName.
        MessageBox.Show(
            $"Đã chọn lưu tệp đính kèm \"{fileName}\" tại:\n{sfd.FileName}\n\n(Chế độ xem trước giao diện — chưa kết nối máy chủ MailKit.)",
            "Tải tệp đính kèm",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);
    }

    private void OpenReplyForm()
    {
        // TODO (Chặng 3): Truyền thêm MessageId & References của thư gốc để gán InReplyTo/References chuẩn RFC 5322.
        using ComposeMailForm composeForm = new();
        composeForm.ConfigureReply(_replyToAddress, _originalSubject);
        composeForm.ShowDialog(this);
    }
}
