using System.ComponentModel;

namespace EmailClient;

/// <summary>
/// Màn hình soạn thư mới &amp; trả lời thư (Reply).
/// Toàn bộ phần vẽ giao diện Cartoon đã được tách riêng vào UI/ComposeMailForm.UI.cs.
/// </summary>
public partial class ComposeMailForm : Form
{
    private readonly List<string> _attachments = new();
    private string? _inlineImagePath;
    private bool _isSending;

    public IReadOnlyList<string> AttachmentPaths => _attachments;
    public string? InlineImagePath => _inlineImagePath;

    public ComposeMailForm()
    {
        InitializeComponent();
        InitializeCartoonUi();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        chkIsHtml.CheckedChanged += (_, _) => UpdateHtmlModeUi(chkIsHtml.Checked, _isSending);
        btnAttachFiles.Click += (_, _) => PickAttachments();
        btnInsertInlineImage.Click += (_, _) => PickInlineImage();
        btnSend.Click += async (_, _) => await HandleSendAsync();

        RefreshSelectedFiles();
    }

    public void ConfigureReply(string toAddress, string originalSubject)
    {
        txtTo.Text = toAddress.Trim();
        string trimmed = originalSubject.Trim();
        txtSubject.Text = trimmed.StartsWith("Re:", StringComparison.OrdinalIgnoreCase)
            ? trimmed
            : $"Re: {trimmed}";
        SetReplyUi();
    }

    private void PickAttachments()
    {
        using OpenFileDialog ofd = new()
        {
            Title = "Chọn tệp đính kèm",
            Multiselect = true,
            Filter = "Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        foreach (string path in ofd.FileNames)
        {
            if (!_attachments.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                _attachments.Add(path);
            }
        }

        RefreshSelectedFiles();
    }

    private void PickInlineImage()
    {
        if (!chkIsHtml.Checked) return;

        using OpenFileDialog ofd = new()
        {
            Title = "Chọn ảnh nhúng nội tuyến (cid:)",
            Multiselect = false,
            Filter = "Tệp hình ảnh (*.png;*.jpg;*.jpeg;*.gif;*.webp)|*.png;*.jpg;*.jpeg;*.gif;*.webp|Tất cả tệp (*.*)|*.*"
        };

        if (ofd.ShowDialog(this) != DialogResult.OK) return;

        _inlineImagePath = ofd.FileName;
        RefreshSelectedFiles();
    }

    private void RefreshSelectedFiles()
    {
        RenderSelectedFilesUi(
            _attachments,
            _inlineImagePath,
            onRemoveAttachment: path =>
            {
                _attachments.Remove(path);
                RefreshSelectedFiles();
            },
            onRemoveInlineImage: () =>
            {
                _inlineImagePath = null;
                RefreshSelectedFiles();
            });
    }

    private async Task HandleSendAsync()
    {
        if (_isSending) return;

        if (string.IsNullOrWhiteSpace(txtTo.Text))
        {
            MessageBox.Show("Vui lòng nhập địa chỉ người nhận (Đến / To).", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtTo.Focus();
            return;
        }

        if (string.IsNullOrWhiteSpace(txtSubject.Text))
        {
            MessageBox.Show("Vui lòng nhập tiêu đề thư.", "Thiếu thông tin", MessageBoxButtons.OK, MessageBoxIcon.Warning);
            txtSubject.Focus();
            return;
        }

        _isSending = true;
        SetSendingUi(true);

        // TODO (Chặng 1 & 3): Gọi MailService.SendEmailAsync(...) dùng BodyBuilder, Attachments, LinkedResources (cid:)
        // và khởi tạo SmtpClient(new ProtocolLogger("smtp.log")) để xuất nhật ký phiên SMTP.
        await Task.Delay(400);

        _isSending = false;
        SetSendingUi(false);

        MessageBox.Show(
            $"Đã kiểm tra gửi thư thành công đến: {txtTo.Text.Trim()}\nTiêu đề: {txtSubject.Text.Trim()}\nChế độ: {(chkIsHtml.Checked ? "HTML" : "Văn bản thuần")}\n\n(Chế độ xem trước giao diện — chưa kết nối SMTP MailKit.)",
            "Gửi thư (Xem trước UI)",
            MessageBoxButtons.OK,
            MessageBoxIcon.Information);

        DialogResult = DialogResult.OK;
        Close();
    }
}
