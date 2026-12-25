using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Cửa sổ chính của ứng dụng: quản lý đăng nhập/đăng xuất, chọn giao thức IMAP hoặc POP3,
/// tải danh sách hộp thư đến, lọc thư chưa đọc và mở các cửa sổ Soạn thư / Đọc thư.
/// </summary>
/// <remarks>
/// Lớp này chỉ điều phối giao diện người dùng (UI) và gọi mọi nghiệp vụ mạng qua <see cref="EmailService"/>.
/// Phần trang trí giao diện nằm riêng ở tệp <c>MainForm.Theme.cs</c> và bố cục control nằm ở <c>MainForm.Designer.cs</c>.
/// </remarks>
public partial class MainForm : Form
{
    /// <summary>Dòng hướng dẫn mặc định hiển thị dưới danh sách thư khi chưa đăng nhập.</summary>
    private const string DefaultListHint = "Đăng nhập để tải danh sách thư từ Gmail.";

    /// <summary>
    /// Máy trạng thái (State Machine) giúp kiểm soát chặt chẽ nút nào được bật/tắt ở từng thời điểm,
    /// tránh người dùng bấm trùng nút khi đang xác thực hoặc đang tải thư.
    /// </summary>
    private enum SessionUiState
    {
        /// <summary>Chưa đăng nhập: cho phép nhập email, mật khẩu và chọn IMAP/POP3.</summary>
        SignedOut,

        /// <summary>Đang kiểm tra đăng nhập với Gmail: tạm khóa các ô nhập và nút bấm.</summary>
        SigningIn,

        /// <summary>Đã đăng nhập và đang rảnh: cho phép làm mới, soạn thư, mở thư hoặc đăng xuất.</summary>
        SignedInIdle,

        /// <summary>Đã đăng nhập nhưng đang tải danh sách hoặc nội dung thư: khóa tạm thao tác chồng chéo.</summary>
        SignedInBusy
    }

    /// <summary>Dịch vụ nghiệp vụ email dùng chung xuyên suốt vòng đời cửa sổ chính.</summary>
    private readonly EmailService _emailService = new();

    /// <summary>Font in đậm dùng riêng để đánh dấu các dòng thư chưa đọc (sẽ giải phóng khi đóng form).</summary>
    private readonly Font _unreadRowFont;

    /// <summary>Phiên đăng nhập hiện tại; bằng <c>null</c> khi chưa đăng nhập hoặc đã đăng xuất.</summary>
    private MailSession? _session;

    /// <summary>Trạng thái hiện tại của giao diện chính.</summary>
    private SessionUiState _uiState = SessionUiState.SignedOut;

    /// <summary>Cờ tạm bỏ qua sự kiện <c>CheckedChanged</c> khi code tự bỏ tích ô "Chỉ chưa đọc" lúc chuyển sang POP3.</summary>
    private bool _suppressFilterEvent;

    /// <summary>Chuỗi trạng thái được nhớ lại để hiển thị trên thanh trạng thái sau khi tác vụ bận kết thúc.</summary>
    private string _idleStatusText = "Chưa đăng nhập";

    /// <summary>
    /// Khởi tạo cửa sổ chính, cấu hình trường máy chủ cố định, phím tắt, giao diện và trạng thái giao thức ban đầu.
    /// </summary>
    public MainForm()
    {
        InitializeComponent();
        _unreadRowFont = new Font(lvEmails.Font, FontStyle.Bold);
        // Giải phóng đối tượng Font (tài nguyên GDI+) khi form bị hủy để tránh rò rỉ bộ nhớ hệ thống.
        Disposed += (_, _) => _unreadRowFont.Dispose();

        ConfigureServerFields();
        WireKeyboardShortcuts();
        ApplyTheme();
        ApplyProtocolConfiguration();
    }

    /// <summary>
    /// Gắn phím tắt <c>Enter</c> cho ô email và ô mật khẩu để người dùng có thể bấm Enter đăng nhập nhanh.
    /// </summary>
    private void WireKeyboardShortcuts()
    {
        // Hàm cục bộ dùng chung cho cả hai ô nhập liệu.
        void SubmitSignInOnEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && _uiState == SessionUiState.SignedOut)
            {
                // Chặn tiếng "bíp" mặc định của Windows khi nhấn Enter trong TextBox một dòng.
                e.SuppressKeyPress = true;
                btnSignIn_Click(sender, EventArgs.Empty);
            }
        }

        txtEmail.KeyDown += SubmitSignInOnEnter;
        txtAppPassword.KeyDown += SubmitSignInOnEnter;
    }

    /// <summary>Lấy giao thức nhận thư đang được người dùng chọn qua nút radio.</summary>
    private ReceiveProtocol SelectedProtocol =>
        radPop3.Checked ? ReceiveProtocol.Pop3 : ReceiveProtocol.Imap;

    /// <summary>
    /// Điền sẵn thông số máy chủ gửi SMTP cố định và khóa các ô host/cổng ở chế độ chỉ đọc.
    /// </summary>
    private void ConfigureServerFields()
    {
        txtSmtpHost.Text = GmailServer.Smtp.Host;
        txtSmtpPort.Text = GmailServer.Smtp.Port.ToString();
        txtReceiveHost.ReadOnly = txtReceivePort.ReadOnly = true;
        txtSmtpHost.ReadOnly = txtSmtpPort.ReadOnly = true;
    }

    /// <summary>
    /// Cập nhật host/cổng máy chủ nhận, nhãn badge, màu chữ radio và trạng thái ô lọc chưa đọc
    /// theo giao thức IMAP hoặc POP3 đang chọn.
    /// </summary>
    private void ApplyProtocolConfiguration()
    {
        var protocol = SelectedProtocol;
        var server = GmailServer.ForReceive(protocol);
        string protocolLabel = protocol == ReceiveProtocol.Pop3 ? "POP3" : "IMAP";

        txtReceiveHost.Text = server.Host;
        txtReceivePort.Text = server.Port.ToString();
        lblProtocolBadge.Text = $"{protocolLabel} · {server.Port}";
        lblProtocolBadge.Invalidate();
        lblConnHelper.Text = $"Gmail · {protocolLabel} · SMTP";

        var activeColor = Color.FromArgb(30, 27, 75);
        var inactiveColor = Color.FromArgb(71, 85, 105);
        radImap.ForeColor = protocol == ReceiveProtocol.Imap ? activeColor : inactiveColor;
        radPop3.ForeColor = protocol == ReceiveProtocol.Pop3 ? activeColor : inactiveColor;

        // POP3 không có khái niệm cờ Seen nên tự bỏ chọn ô "Chỉ chưa đọc" mà không kích hoạt sự kiện tải lại.
        if (protocol == ReceiveProtocol.Pop3)
        {
            _suppressFilterEvent = true;
            chkOnlyUnread.Checked = false;
            _suppressFilterEvent = false;
        }

        UpdateSessionControls();
    }

    /// <summary>
    /// Xử lý khi người dùng chuyển đổi giữa radio button IMAP và POP3 trước lúc đăng nhập.
    /// </summary>
    /// <param name="sender">RadioButton vừa thay đổi trạng thái.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void ProtocolRadio_CheckedChanged(object? sender, EventArgs e)
    {
        // Chỉ chạy cho nút vừa được chọn (Checked == true) để không xử lý lặp hai lần mỗi cú nhấp.
        if (sender is RadioButton { Checked: true })
        {
            ApplyProtocolConfiguration();
        }
    }

    /// <summary>
    /// Xử lý nút Đăng nhập: xác thực đồng thời SMTP và giao thức nhận đã chọn,
    /// chỉ tạo phiên <see cref="MailSession"/> và tải hộp thư khi cả hai đều thành công.
    /// </summary>
    /// <param name="sender">Nút Đăng nhập hoặc ô nhập nhấn Enter.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private async void btnSignIn_Click(object? sender, EventArgs e)
    {
        if (_uiState != SessionUiState.SignedOut)
        {
            return;
        }

        var protocol = SelectedProtocol;
        var credentials = new MailCredentials(txtEmail.Text, txtAppPassword.Text);

        // Chuyển sang trạng thái bận để tránh người dùng bấm Đăng nhập nhiều lần.
        _uiState = SessionUiState.SigningIn;
        UpdateSessionControls("Đang xác thực…", progressPercent: 40);

        bool signedIn = await MailOperation.RunAsync(
            this,
            token => _emailService.SignInAsync(credentials, protocol, token),
            successMessage: "Đăng nhập thành công.");

        if (IsDisposed)
        {
            return;
        }

        if (!signedIn)
        {
            _uiState = SessionUiState.SignedOut;
            _idleStatusText = "Chưa đăng nhập";
            UpdateSessionControls();
            return;
        }

        // Xóa ngay ô mật khẩu trên giao diện sau khi đã cất vào _session và đặt lại chế độ ẩn mật khẩu.
        _session = new MailSession(credentials, protocol);
        txtEmail.Text = credentials.Email;
        txtAppPassword.Clear();
        SetPasswordVisibility(false);

        _uiState = SessionUiState.SignedInIdle;
        _idleStatusText = $"Đã đăng nhập ({credentials.Email})";
        lblListHint.Text = "Đang tải danh sách thư…";
        UpdateSessionControls();

        // Tự động tải danh sách thư lần đầu ngay sau khi đăng nhập xong.
        await LoadInboxAsync();
    }

    /// <summary>
    /// Xử lý nút Đăng xuất: xóa phiên hiện tại, dọn sạch danh sách thư và quay về trạng thái chưa đăng nhập.
    /// </summary>
    /// <param name="sender">Nút Đăng xuất.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void btnSignOut_Click(object? sender, EventArgs e)
    {
        if (_uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

        // Yêu cầu đóng hết cửa sổ con trước để không còn form nào dùng phiên cũ.
        if (OwnedForms.Length > 0)
        {
            AntdUI.Message.warn(this, "Vui lòng đóng tất cả cửa sổ con trước khi đăng xuất.");
            return;
        }

        _session = null;
        txtAppPassword.Clear();
        SetPasswordVisibility(false);
        lvEmails.Items.Clear();

        lblUnreadBadge.Text = "★ 0 thư mới";
        lblUnreadBadge.Invalidate();
        lblListHint.Text = DefaultListHint;

        _uiState = SessionUiState.SignedOut;
        _idleStatusText = "Chưa đăng nhập";
        UpdateSessionControls();

        AntdUI.Message.success(this, "Đã đăng xuất.");
    }

    /// <summary>
    /// Xử lý nút Làm mới để tải lại danh sách hộp thư đến theo cấu hình lọc hiện tại.
    /// </summary>
    /// <param name="sender">Nút Làm mới.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadInboxAsync();
    }

    /// <summary>
    /// Xử lý khi người dùng tích hoặc bỏ tích hộp chọn "Chỉ chưa đọc" (chỉ có tác dụng với IMAP).
    /// </summary>
    /// <param name="sender">Hộp kiểm lọc thư chưa đọc.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private async void chkOnlyUnread_CheckedChanged(object? sender, EventArgs e)
    {
        if (_suppressFilterEvent
            || _session is null
            || _session.Protocol != ReceiveProtocol.Imap
            || _uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

        await LoadInboxAsync();
    }

    /// <summary>
    /// Gọi dịch vụ tải danh sách thư tóm tắt từ Gmail và đổ dữ liệu lên bảng <c>lvEmails</c>.
    /// </summary>
    /// <returns>Tác vụ bất đồng bộ đại diện cho quá trình làm mới hộp thư.</returns>
    private async Task LoadInboxAsync()
    {
        if (_session is null || _uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

        var session = _session;
        bool onlyUnread = session.Protocol == ReceiveProtocol.Imap && chkOnlyUnread.Checked;
        int limit = (int)nudMailLimit.Value;

        _uiState = SessionUiState.SignedInBusy;
        UpdateSessionControls("Đang tải hộp thư…", progressPercent: 60);

        try
        {
            var (succeeded, summaries) = await MailOperation.RunAsync(
                this,
                token => _emailService.GetInboxSummariesAsync(session, onlyUnread, limit, token));

            // Kiểm tra lại session.Id để bảo đảm kết quả mạng trả về vẫn thuộc đúng phiên đang mở.
            if (!IsDisposed && _session?.Id == session.Id)
            {
                if (succeeded && summaries is not null)
                {
                    PopulateEmailList(summaries, session.Protocol, onlyUnread);
                    string protocolName = session.Protocol == ReceiveProtocol.Pop3 ? "POP3" : "IMAP";
                    _idleStatusText = $"Đã tải {summaries.Count} thư ({protocolName}) · {session.Credentials.Email}";
                }
                else if (lvEmails.Items.Count == 0)
                {
                    lblListHint.Text = "Không thể tải danh sách thư. Nhấn Làm mới để thử lại.";
                }
            }
        }
        finally
        {
            // Luôn khôi phục trạng thái rảnh dù tải thành công hay gặp lỗi mạng.
            if (!IsDisposed)
            {
                _uiState = _session is not null ? SessionUiState.SignedInIdle : SessionUiState.SignedOut;
                UpdateSessionControls();
            }
        }
    }

    /// <summary>
    /// Điền danh sách <see cref="MailSummary"/> vào <c>ListView</c> và cập nhật nhãn hướng dẫn cùng badge số thư mới.
    /// </summary>
    /// <param name="summaries">Danh sách thư tóm tắt vừa tải về từ máy chủ.</param>
    /// <param name="protocol">Giao thức nhận thư của phiên hiện tại.</param>
    /// <param name="onlyUnread">Cờ cho biết người dùng có đang bật chế độ lọc thư chưa đọc hay không.</param>
    private void PopulateEmailList(
        IReadOnlyList<MailSummary> summaries,
        ReceiveProtocol protocol,
        bool onlyUnread)
    {
        // BeginUpdate / EndUpdate giúp WinForms chỉ vẽ lại danh sách đúng 1 lần, tránh giật màn hình.
        lvEmails.BeginUpdate();
        try
        {
            lvEmails.Items.Clear();

            for (int i = 0; i < summaries.Count; i++)
            {
                var summary = summaries[i];
                // Lưu trực tiếp đối tượng MailSummary vào thuộc tính Tag để khi mở thư có sẵn Reference chuẩn.
                var item = new ListViewItem((i + 1).ToString())
                {
                    Tag = summary,
                    Font = summary.IsRead == false ? _unreadRowFont : lvEmails.Font
                };

                item.SubItems.Add(summary.From);
                item.SubItems.Add(summary.Subject);
                item.SubItems.Add(summary.Date.ToLocalTime().ToString("dd/MM/yyyy HH:mm"));
                lvEmails.Items.Add(item);
            }
        }
        finally
        {
            lvEmails.EndUpdate();
        }

        UpdateUnreadBadge(protocol, summaries.Count);
        lblListHint.Text = summaries.Count == 0
            ? onlyUnread
                ? "Không có thư chưa đọc nào trong hộp thư đến."
                : "Hộp thư đến hiện chưa có thư nào."
            : "Nhấp đúp hoặc nhấn Enter vào một thư để đọc chi tiết, tải tệp đính kèm hoặc trả lời.";

        CartoonTheme.AdjustEmailListColumns(lvEmails);
    }

    /// <summary>
    /// Cập nhật chữ hiển thị trên nhãn góc phải banner (số thư chưa đọc với IMAP hoặc tổng số thư với POP3).
    /// </summary>
    /// <param name="protocol">Giao thức đang dùng.</param>
    /// <param name="totalCount">Tổng số thư đang hiển thị trong danh sách.</param>
    private void UpdateUnreadBadge(ReceiveProtocol protocol, int totalCount)
    {
        if (protocol == ReceiveProtocol.Pop3)
        {
            lblUnreadBadge.Text = $"POP3 · {totalCount} thư";
        }
        else
        {
            // Các dòng thư chưa đọc được nhận diện qua Font.Bold.
            int unreadCount = lvEmails.Items.Cast<ListViewItem>().Count(item => item.Font.Bold);
            lblUnreadBadge.Text = $"★ {unreadCount} thư mới";
        }

        lblUnreadBadge.Invalidate();
    }

    /// <summary>
    /// Xử lý khi người dùng nhấp đúp hoặc nhấn Enter vào một dòng thư: tải nội dung đầy đủ,
    /// cập nhật trạng thái đã đọc (với IMAP) và mở cửa sổ <see cref="ReadMailForm"/>.
    /// </summary>
    /// <param name="sender">Bảng danh sách thư <c>lvEmails</c>.</param>
    /// <param name="e">Dữ liệu sự kiện kích hoạt mục.</param>
    private async void lvEmails_ItemActivate(object? sender, EventArgs e)
    {
        if (_session is null
            || _uiState != SessionUiState.SignedInIdle
            || lvEmails.SelectedItems.Count == 0
            || lvEmails.SelectedItems[0].Tag is not MailSummary summary)
        {
            return;
        }

        var session = _session;
        var selectedItem = lvEmails.SelectedItems[0];

        _uiState = SessionUiState.SignedInBusy;
        UpdateSessionControls("Đang tải nội dung thư…", progressPercent: 75);

        MailDetail? detail = null;
        bool succeeded = false;
        try
        {
            (succeeded, detail) = await MailOperation.RunAsync(
                this,
                token => _emailService.GetMessageDetailAsync(session, summary.Reference, token));
        }
        finally
        {
            if (!IsDisposed)
            {
                _uiState = _session is not null ? SessionUiState.SignedInIdle : SessionUiState.SignedOut;
                UpdateSessionControls();
            }
        }

        if (!succeeded || detail is null || IsDisposed || _session?.Id != session.Id)
        {
            return;
        }

        // Bỏ in đậm ngay trên dòng vừa đọc khi máy chủ IMAP đã xác nhận đánh dấu Seen thành công.
        if (session.Protocol == ReceiveProtocol.Imap && detail.MarkedAsRead && selectedItem.ListView == lvEmails)
        {
            selectedItem.Font = lvEmails.Font;
            lvEmails.Invalidate(selectedItem.Bounds);
            UpdateUnreadBadge(session.Protocol, lvEmails.Items.Count);
        }

        using var readForm = new ReadMailForm(detail, session.Credentials, _emailService);
        readForm.ShowDialog(this);

        // Sau khi đóng cửa sổ đọc thư, tự tải lại danh sách nếu trạng thái đã đọc vừa thay đổi
        // hoặc đang bật bộ lọc "Chỉ chưa đọc" để dòng thư vừa xem được cập nhật đúng với máy chủ.
        if (!IsDisposed
            && _session?.Id == session.Id
            && session.Protocol == ReceiveProtocol.Imap
            && detail.MarkedAsRead
            && (summary.IsRead != true || chkOnlyUnread.Checked))
        {
            await LoadInboxAsync();
        }
    }

    /// <summary>
    /// Mở hộp thoại soạn thư mới (<see cref="ComposeMailForm"/>) ở chế độ modal.
    /// </summary>
    /// <param name="sender">Nút Soạn thư.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void btnCompose_Click(object? sender, EventArgs e)
    {
        if (_session is null || _uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

        using var composeForm = new ComposeMailForm(_session.Credentials, _emailService);
        composeForm.ShowDialog(this);
    }

    /// <summary>
    /// Đảo trạng thái ẩn/hiện ký tự mật khẩu ứng dụng khi người dùng bấm nút Hiện/Ẩn.
    /// </summary>
    /// <param name="sender">Nút Hiện/Ẩn mật khẩu.</param>
    /// <param name="e">Dữ liệu sự kiện.</param>
    private void btnTogglePassword_Click(object? sender, EventArgs e)
    {
        SetPasswordVisibility(txtAppPassword.UseSystemPasswordChar);
        txtAppPassword.Focus();
    }

    /// <summary>
    /// Cập nhật chế độ che ký tự của ô mật khẩu và đổi nhãn nút giữa "Hiện" và "Ẩn".
    /// </summary>
    /// <param name="visible"><c>true</c> để hiển thị mật khẩu rõ; <c>false</c> để che bằng dấu chấm tròn.</param>
    private void SetPasswordVisibility(bool visible)
    {
        txtAppPassword.UseSystemPasswordChar = !visible;
        btnTogglePassword.Text = visible ? "Ẩn" : "Hiện";
    }

    /// <summary>
    /// Đồng bộ trạng thái bật/tắt của toàn bộ control, chấm màu trạng thái và thanh tiến trình
    /// theo giá trị hiện tại của <see cref="_uiState"/>.
    /// </summary>
    /// <param name="busyStatus">Lời nhắn tạm hiển thị khi đang bận (nếu có).</param>
    /// <param name="progressPercent">Phần trăm thanh tiến trình hiển thị khi đang bận (0..100).</param>
    private void UpdateSessionControls(string? busyStatus = null, int progressPercent = 0)
    {
        bool signedOut = _uiState == SessionUiState.SignedOut;
        bool signedInIdle = _uiState == SessionUiState.SignedInIdle;
        bool busy = _uiState is SessionUiState.SigningIn or SessionUiState.SignedInBusy;
        var activeProtocol = _session?.Protocol ?? SelectedProtocol;

        // Khu vực đăng nhập và chọn giao thức chỉ cho sửa khi đang đăng xuất.
        txtEmail.Enabled = signedOut;
        txtAppPassword.Enabled = signedOut;
        btnTogglePassword.Enabled = signedOut;
        btnSignIn.Enabled = signedOut;
        radImap.Enabled = signedOut;
        radPop3.Enabled = signedOut;

        // Khu vực thao tác hộp thư chỉ bật khi đã đăng nhập và không bận.
        btnSignOut.Enabled = signedInIdle;
        btnCompose.Enabled = signedInIdle;
        btnRefresh.Enabled = signedInIdle;
        nudMailLimit.Enabled = signedOut || signedInIdle;
        chkOnlyUnread.Enabled = activeProtocol == ReceiveProtocol.Imap && (signedOut || signedInIdle);
        lvEmails.Enabled = !busy;

        // Dùng switch expression để gán đồng thời cả dòng trạng thái lẫn màu chấm tròn.
        (lblStatus.Text, pnlStatusDot.ForeColor) = _uiState switch
        {
            SessionUiState.SigningIn or SessionUiState.SignedInBusy
                => (busyStatus ?? "Đang xử lý…", CartoonTheme.StatusLoading),
            SessionUiState.SignedInIdle
                => (_idleStatusText, CartoonTheme.StatusConnected),
            _ => ("Chưa đăng nhập", CartoonTheme.StatusDisconnected)
        };

        pnlStatusDot.Invalidate();
        pnlProgressBar.Tag = busy ? progressPercent : 0;
        pnlProgressBar.Invalidate();
    }
}
