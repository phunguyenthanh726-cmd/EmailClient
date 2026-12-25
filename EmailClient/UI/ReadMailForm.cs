using System.ComponentModel;
using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Cửa sổ đọc chi tiết một bức thư (văn bản thuần hoặc HTML đã làm sạch an toàn),
/// hỗ trợ tải tệp đính kèm xuống đĩa và mở cửa sổ Trả lời theo chuẩn RFC 5322.
/// </summary>
public partial class ReadMailForm : Form
{
    /// <summary>Nội dung chi tiết của bức thư đang xem.</summary>
    private readonly MailDetail? _mail;

    /// <summary>Thông tin xác thực dùng khi người dùng bấm nút Trả lời.</summary>
    private readonly MailCredentials? _credentials;

    /// <summary>Dịch vụ nghiệp vụ email dùng để lưu tệp đính kèm và dựng ngữ cảnh trả lời.</summary>
    private readonly EmailService? _emailService;

    /// <summary>Chú giải nổi (ToolTip) hiện đầy đủ tiêu đề/địa chỉ khi chuỗi quá dài bị cắt bớt.</summary>
    private readonly ToolTip _headerToolTip;

    /// <summary>
    /// Cờ chỉ cho phép <c>WebBrowser</c> điều hướng đúng một lần tới <c>about:blank</c>
    /// lúc nạp nội dung <c>DocumentText</c> ban đầu; mọi điều hướng sau đó đều bị chặn.
    /// </summary>
    private bool _allowInitialHtmlLoad;

    /// <summary>
    /// Constructor mặc định (cần có để Visual Studio WinForms Designer mở được form này).
    /// </summary>
    public ReadMailForm()
    {
        InitializeComponent();
        _headerToolTip = new ToolTip(components!);
        // Sau khi nạp xong tài liệu HTML ban đầu, khóa lại không cho điều hướng sang bất kỳ trang nào khác.
        wbHtmlBody.DocumentCompleted += (_, _) => _allowInitialHtmlLoad = false;
        ApplyTheme();
    }

    /// <summary>
    /// Khởi tạo cửa sổ đọc thư với đầy đủ dữ liệu bức thư cần hiển thị.
    /// </summary>
    /// <param name="mail">Nội dung thư đã tải xong và làm sạch bảo mật.</param>
    /// <param name="credentials">Thông tin đăng nhập Gmail của phiên hiện tại.</param>
    /// <param name="emailService">Dịch vụ email dùng cho tải tệp đính kèm và trả lời.</param>
    public ReadMailForm(MailDetail mail, MailCredentials credentials, EmailService emailService)
        : this()
    {
        _mail = mail;
        _credentials = credentials;
        _emailService = emailService;
        RenderMail(mail);
    }

    /// <summary>
    /// Nạp chuỗi HTML đã làm sạch vào control <c>WebBrowser</c> khi form vừa tải xong.
    /// </summary>
    /// <remarks>
    /// Đặt ở <see cref="OnLoad"/> thay vì trong constructor để đảm bảo handle cửa sổ Win32
    /// của <c>WebBrowser</c> đã được tạo xong trước khi gán <c>DocumentText</c>.
    /// </remarks>
    /// <param name="e">Dữ liệu sự kiện Load.</param>
    protected override void OnLoad(EventArgs e)
    {
        base.OnLoad(e);

        if (_mail is { HasHtml: true })
        {
            _allowInitialHtmlLoad = true;
            wbHtmlBody.DocumentText = _mail.HtmlBody;
        }
    }

    /// <summary>
    /// Hiển thị thông tin phần đầu thư (tiêu đề, người gửi, người nhận, ngày giờ), ToolTip,
    /// thân thư và danh sách tệp đính kèm.
    /// </summary>
    /// <param name="mail">Dữ liệu chi tiết của bức thư.</param>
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

    /// <summary>
    /// Chọn hiển thị <c>WebBrowser</c> (khi thư có HTML) hoặc <c>RichTextBox</c> (khi chỉ có văn bản thuần)
    /// và cập nhật nhãn định dạng trên thanh banner.
    /// </summary>
    /// <param name="mail">Dữ liệu chi tiết của bức thư.</param>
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

    /// <summary>
    /// Vẽ lại danh sách các nút tải tệp đính kèm; tự ẩn cả thẻ tệp đính kèm nếu thư không có tệp nào.
    /// </summary>
    /// <param name="attachments">Danh sách các tệp đính kèm đã giải mã sẵn trong bộ nhớ.</param>
    private void RenderAttachments(IReadOnlyList<MailAttachment> attachments)
    {
        // Giải phóng các nút cũ trước khi dựng danh sách mới để không rò rỉ control.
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

    /// <summary>
    /// Mở hộp thoại chọn nơi lưu tệp (<c>SaveFileDialog</c>) rồi ghi mảng byte của tệp đính kèm xuống đĩa.
    /// </summary>
    /// <param name="attachment">Tệp đính kèm người dùng vừa nhấn.</param>
    /// <param name="chip">Nút chip tương ứng (sẽ tạm khóa trong lúc ghi tệp để tránh bấm đúp).</param>
    /// <returns>Tác vụ bất đồng bộ đại diện cho quá trình lưu tệp.</returns>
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

    /// <summary>
    /// Dựng ngữ cảnh trả lời chuẩn RFC 5322 và mở cửa sổ <see cref="ComposeMailForm"/> ở chế độ trả lời.
    /// </summary>
    /// <param name="sender">Nút Trả lời.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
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

    /// <summary>
    /// Chặn mọi thao tác điều hướng bên trong <c>WebBrowser</c> (liên kết lạ, chuyển hướng tự động),
    /// ngoại trừ lần nạp <c>about:blank</c> đầu tiên do chính ứng dụng kích hoạt.
    /// </summary>
    /// <param name="sender">Control <c>WebBrowser</c>.</param>
    /// <param name="e">Dữ liệu sự kiện điều hướng (đặt <c>e.Cancel = true</c> để chặn).</param>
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

    /// <summary>
    /// Chặn các trang HTML độc hại tự động mở thêm cửa sổ trình duyệt mới (popup).
    /// </summary>
    /// <param name="sender">Control <c>WebBrowser</c>.</param>
    /// <param name="e">Dữ liệu sự kiện mở cửa sổ mới.</param>
    private void wbHtmlBody_NewWindow(object? sender, CancelEventArgs e)
    {
        e.Cancel = true;
    }

    /// <summary>
    /// Thay thế các ký tự không hợp lệ trong tên tệp Windows (như <c>\ / : * ? " &lt; &gt; |</c>) bằng dấu gạch dưới.
    /// </summary>
    /// <param name="fileName">Tên tệp gốc đọc từ header MIME.</param>
    /// <returns>Tên tệp an toàn dùng cho <c>SaveFileDialog</c>.</returns>
    private static string SanitizeFileName(string fileName)
    {
        char[] invalid = Path.GetInvalidFileNameChars();
        string cleaned = new string(fileName.Select(ch => invalid.Contains(ch) ? '_' : ch).ToArray()).Trim();
        return cleaned.Length == 0 ? "attachment.bin" : cleaned;
    }

    /// <summary>
    /// Định dạng dung lượng tệp từ byte sang chuỗi ngắn gọn dễ đọc (B, KB hoặc MB).
    /// </summary>
    /// <param name="bytes">Số byte của tệp đính kèm.</param>
    /// <returns>Chuỗi dung lượng kèm đơn vị.</returns>
    private static string FormatFileSize(long bytes) => bytes switch
    {
        < 1024 => $"{bytes} B",
        < 1024 * 1024 => $"{bytes / 1024d:0.#} KB",
        _ => $"{bytes / (1024d * 1024d):0.##} MB"
    };
}
