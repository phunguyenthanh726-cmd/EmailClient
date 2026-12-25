using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Cửa sổ soạn thư mới hoặc trả lời thư theo chuẩn RFC 5322: hỗ trợ văn bản thuần, HTML,
/// tiếng Việt có dấu (UTF-8 / RFC 2047), nhiều tệp đính kèm và một ảnh nhúng nội tuyến (<c>cid:</c>).
/// </summary>
public partial class ComposeMailForm : Form
{
    /// <summary>Chuỗi trạng thái mặc định ở góc trái chân cửa sổ khi chưa gửi thư.</summary>
    private const string DefaultStatusText = "Hỗ trợ tiếng Việt có dấu (UTF-8 / RFC 2047)";

    /// <summary>Thông tin tài khoản Gmail dùng để xác thực gửi thư qua SMTP.</summary>
    private readonly MailCredentials _credentials;

    /// <summary>Dịch vụ gửi thư được truyền từ form cha.</summary>
    private readonly EmailService _emailService;

    /// <summary>Ngữ cảnh trả lời thư gốc; bằng <c>null</c> nếu đang soạn một thư mới hoàn toàn.</summary>
    private readonly MailReplyContext? _replyContext;

    /// <summary>Danh sách đường dẫn đầy đủ của các tệp đính kèm người dùng đã chọn.</summary>
    private readonly List<string> _attachmentPaths = [];

    /// <summary>Đường dẫn ảnh nội tuyến (<c>cid:</c>) đang được chọn (tối đa 1 ảnh).</summary>
    private string? _inlineImagePath;

    /// <summary>Tham chiếu tới nút "thẻ chip" đại diện cho ảnh nội tuyến để có thể xóa/thay thế dễ dàng.</summary>
    private Button? _inlineImageChip;

    /// <summary>Cờ đánh dấu đang gửi thư để khóa form và chặn người dùng vô tình đóng cửa sổ giữa chừng.</summary>
    private bool _isSending;

    /// <summary>
    /// Khởi tạo cửa sổ soạn thư hoặc trả lời thư.
    /// </summary>
    /// <param name="credentials">Thông tin đăng nhập Gmail của người gửi.</param>
    /// <param name="emailService">Dịch vụ nghiệp vụ email.</param>
    /// <param name="replyContext">Thông tin trả lời thư chuẩn RFC 5322 (để <c>null</c> khi soạn thư mới).</param>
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

    /// <summary>
    /// Nếu đang ở chế độ Trả lời, đổi tiêu đề form và điền sẵn người nhận cùng tiêu đề <c>Re:</c>,
    /// sau đó tự động đặt con trỏ vào ô nội dung thư để người dùng gõ ngay.
    /// </summary>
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

    /// <summary>
    /// Chặn người dùng tự bấm dấu × đóng form khi thư đang được gửi qua SMTP.
    /// </summary>
    /// <param name="e">Thông tin sự kiện đóng form (có thể đặt <c>e.Cancel = true</c> để giữ form mở).</param>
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

    /// <summary>
    /// Đóng gói toàn bộ nội dung hiện có trên giao diện thành một bản chụp <see cref="MailDraft"/> bất biến
    /// tại đúng thời điểm người dùng bấm Gửi.
    /// </summary>
    /// <returns>Đối tượng <see cref="MailDraft"/> sẵn sàng truyền sang <see cref="EmailService.SendAsync"/>.</returns>
    private MailDraft CreateDraft() => new()
    {
        Recipient = txtTo.Text.Trim(),
        Subject = txtSubject.Text.Trim(),
        Body = txtBody.Text,
        IsHtml = chkIsHtml.Checked,
        // Sao chép sang mảng mới để danh sách tệp không đổi nếu trạng thái UI biến động sau đó.
        AttachmentPaths = _attachmentPaths.ToArray(),
        InlineImagePath = _inlineImagePath,
        InReplyTo = _replyContext?.InReplyTo,
        References = _replyContext?.References ?? []
    };

    /// <summary>
    /// Xử lý nút Gửi: khóa tạm giao diện, gửi thư qua SMTP và tự động đóng cửa sổ khi thành công.
    /// </summary>
    /// <param name="sender">Nút Gửi.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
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
            // Truyền successOwner: Owner để thông báo "Đã gửi thư thành công." vẫn hiện trên cửa sổ cha sau khi form này đóng.
            bool sent = await MailOperation.RunAsync(
                this,
                token => _emailService.SendAsync(_credentials, draft, token),
                successMessage: "Đã gửi thư thành công.",
                successOwner: Owner);

            if (sent && !IsDisposed)
            {
                // Phải tắt cờ _isSending trước khi gọi Close() để OnFormClosing không chặn đóng form.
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

    /// <summary>
    /// Bật/tắt chế độ chỉnh sửa cho toàn bộ control trên form trong lúc đang gửi thư qua mạng.
    /// </summary>
    /// <param name="isSending"><c>true</c> để khóa form và báo đang gửi; <c>false</c> để mở lại.</param>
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

    /// <summary>
    /// Mở hộp thoại chọn một hoặc nhiều tệp đính kèm, lọc bỏ tệp trùng lặp và tạo "thẻ chip" hiển thị trên form.
    /// </summary>
    /// <param name="sender">Nút Đính kèm tệp.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void btnAttachFiles_Click(object? sender, EventArgs e)
    {
        if (ofdAttachments.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        foreach (string path in ofdAttachments.FileNames)
        {
            // Bỏ qua nếu người dùng chọn lại đúng tệp đã có trong danh sách.
            if (_attachmentPaths.Contains(path, StringComparer.OrdinalIgnoreCase))
            {
                continue;
            }

            _attachmentPaths.Add(path);
            AddFileChip(path, isInline: false);
        }
    }

    /// <summary>
    /// Mở hộp thoại chọn ảnh nội tuyến (<c>cid:</c>), thay thế ảnh cũ (nếu có) và tự động bật chế độ HTML.
    /// </summary>
    /// <param name="sender">Nút Chèn ảnh nội tuyến.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void btnInsertInlineImage_Click(object? sender, EventArgs e)
    {
        if (ofdInlineImage.ShowDialog(this) != DialogResult.OK)
        {
            return;
        }

        // Gỡ bỏ thẻ chip của ảnh nội tuyến cũ trước khi tạo chip mới.
        _inlineImageChip?.Dispose();
        _inlineImagePath = ofdInlineImage.FileName;
        _inlineImageChip = AddFileChip(_inlineImagePath, isInline: true);
        chkIsHtml.Checked = true;
    }

    /// <summary>
    /// Tạo một nút dạng "thẻ sticker/chip" có dấu × để người dùng xem tên tệp và bấm gỡ bỏ nếu chọn nhầm.
    /// </summary>
    /// <param name="path">Đường dẫn tệp trên máy tính.</param>
    /// <param name="isInline"><c>true</c> nếu là ảnh nhúng nội tuyến <c>cid:</c>; <c>false</c> nếu là tệp đính kèm thường.</param>
    /// <returns>Nút chip vừa được tạo và thêm vào <c>flpSelectedFiles</c>.</returns>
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
