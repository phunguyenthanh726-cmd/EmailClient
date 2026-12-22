using System.ComponentModel;

namespace EmailClient;

/// <summary>
/// Màn hình chính (Đăng nhập &amp; Hộp thư đến).
/// Toàn bộ phần vẽ giao diện Cartoon đã được tách riêng vào thư mục UI/.
/// Sinh viên chỉ cần cài đặt logic mạng (MailKit / MimeKit) ngay tại file này.
/// </summary>
public partial class MainForm : Form
{
    private readonly List<EmailListItem> _allEmails = new();
    private bool _isSignedIn;
    private bool _isBusy;

    public MainForm()
    {
        InitializeComponent();
        InitializeCartoonUi();

        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        WireEvents();

        // Nạp dữ liệu mẫu để xem trước giao diện (xóa dòng này khi ghép MailService thật)
        _allEmails.AddRange(SeedPreviewEmails());
        SetSignedInState(signedIn: true);
        OnProtocolChanged(usePop3: false);
    }

    private void WireEvents()
    {
        radImap.CheckedChanged += (_, _) => { if (radImap.Checked) OnProtocolChanged(usePop3: false); };
        radPop3.CheckedChanged += (_, _) => { if (radPop3.Checked) OnProtocolChanged(usePop3: true); };

        btnSignIn.Click += async (_, _) => await HandleSignInAsync();
        btnSignOut.Click += (_, _) => HandleSignOut();
        btnRefresh.Click += async (_, _) => await HandleRefreshAsync();
        btnCompose.Click += (_, _) => OpenComposeForm();

        chkOnlyUnread.CheckedChanged += (_, _) => { if (_isSignedIn) RefreshDisplayedEmails(); };
        nudMailLimit.ValueChanged += (_, _) => { if (_isSignedIn) RefreshDisplayedEmails(); };

        lvEmails.DoubleClick += (_, _) => OpenSelectedEmail();
        lvEmails.KeyDown += (_, e) => { if (e.KeyCode == Keys.Enter) OpenSelectedEmail(); };
    }

    private void OnProtocolChanged(bool usePop3)
    {
        ApplyProtocolUi(usePop3);
        if (_isSignedIn)
        {
            RefreshDisplayedEmails();
        }
    }

    private async Task HandleSignInAsync()
    {
        if (_isBusy) return;

        // TODO (Chặng 2 & 4): Tạo MailConfig từ ô nhập và xác thực qua ImapClient / Pop3Client (async/await).
        // Bắt lỗi sai App Password (mã 535) hoặc mất mạng bằng try/catch để không treo ứng dụng.
        if (string.IsNullOrWhiteSpace(txtEmail.Text))
        {
            txtEmail.Text = "sinhvien@gmail.com";
        }

        _isBusy = true;
        ApplyBusyUi(true, radPop3.Checked ? "Đang kết nối POP3..." : "Đang kết nối IMAP...");
        await Task.Delay(350);
        _isBusy = false;
        ApplyBusyUi(false);

        SetSignedInState(signedIn: true);
    }

    private void HandleSignOut()
    {
        if (_isBusy) return;

        // TODO: Xóa MailConfig / AppPassword khỏi bộ nhớ phiên đăng nhập hiện tại.
        txtAppPassword.Clear();
        lvEmails.Items.Clear();
        SetSignedInState(signedIn: false, "Chưa đăng nhập · Đã xóa phiên và mật khẩu khỏi bộ nhớ");
    }

    private async Task HandleRefreshAsync()
    {
        if (!_isSignedIn || _isBusy) return;

        string protocol = radPop3.Checked ? "POP3" : "IMAP";

        // TODO (Chặng 2 & 4): Gọi MailService tải lại danh sách thư theo chkOnlyUnread.Checked và nudMailLimit.Value.
        _isBusy = true;
        ApplyBusyUi(true, $"Đang làm mới hộp thư ({protocol})...");
        await Task.Delay(320);
        _isBusy = false;
        ApplyBusyUi(false);

        RefreshDisplayedEmails();
    }

    private void SetSignedInState(bool signedIn, string? customStatus = null)
    {
        _isSignedIn = signedIn;
        ApplySignedInUi(signedIn);

        if (!signedIn)
        {
            UpdateUnreadBadgeUi(unreadCount: 0, signedIn: false);
            SetStatusDisconnected(customStatus ?? "Chưa đăng nhập");
        }
        else
        {
            RefreshDisplayedEmails();
        }
    }

    private void RefreshDisplayedEmails()
    {
        IEnumerable<EmailListItem> query = _allEmails;
        if (!radPop3.Checked && chkOnlyUnread.Checked)
        {
            query = query.Where(m => m.IsUnread);
        }

        List<EmailListItem> displayed = query.Take((int)nudMailLimit.Value).ToList();
        DisplayEmailList(displayed);
        UpdateUnreadBadgeUi(_allEmails.Count(m => m.IsUnread), _isSignedIn);

        string protocol = radPop3.Checked ? "POP3" : "IMAP";
        string suffix = chkOnlyUnread.Checked ? " chưa đọc" : " mới nhất";
        SetStatusConnected($"Đã kết nối {protocol} · Hiển thị {displayed.Count} thư{suffix}");
    }

    private void OpenSelectedEmail()
    {
        if (!_isSignedIn || lvEmails.SelectedItems.Count == 0) return;
        if (lvEmails.SelectedItems[0].Tag is not EmailListItem email) return;

        // TODO (Chặng 3): Nếu dùng IMAP, gọi OpenAsync(ReadWrite) + AddFlagsAsync(uid, MessageFlags.Seen, silent: true).
        if (email.IsUnread)
        {
            email.IsUnread = false;
            UpdateUnreadBadgeUi(_allEmails.Count(m => m.IsUnread), _isSignedIn);
            lvEmails.Invalidate();
        }

        using ReadMailForm readForm = new();
        readForm.LoadEmail(
            email.Subject,
            email.FromDisplay,
            email.ToDisplay,
            email.FullDateText,
            email.HtmlBody,
            email.PlainTextBody,
            email.Attachments,
            email.ReplyToAddress);
        readForm.ShowDialog(this);
    }

    private void OpenComposeForm()
    {
        using ComposeMailForm composeForm = new();
        composeForm.ShowDialog(this);
    }
}
