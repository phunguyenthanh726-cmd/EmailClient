using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

public partial class MainForm : Form
{
    private const string DefaultListHint = "Đăng nhập để tải danh sách thư từ Gmail.";

    private enum SessionUiState
    {
        SignedOut,
        SigningIn,
        SignedInIdle,
        SignedInBusy
    }

    private readonly EmailService _emailService = new();
    private readonly Font _unreadRowFont;
    private MailSession? _session;
    private SessionUiState _uiState = SessionUiState.SignedOut;
    private bool _suppressFilterEvent;
    private string _idleStatusText = "Chưa đăng nhập";

    public MainForm()
    {
        InitializeComponent();
        _unreadRowFont = new Font(lvEmails.Font, FontStyle.Bold);
        Disposed += (_, _) => _unreadRowFont.Dispose();

        ConfigureServerFields();
        WireKeyboardShortcuts();
        ApplyTheme();
        ApplyProtocolConfiguration();
    }

    private void WireKeyboardShortcuts()
    {
        void SubmitSignInOnEnter(object? sender, KeyEventArgs e)
        {
            if (e.KeyCode == Keys.Enter && _uiState == SessionUiState.SignedOut)
            {
                e.SuppressKeyPress = true;
                btnSignIn_Click(sender, EventArgs.Empty);
            }
        }

        txtEmail.KeyDown += SubmitSignInOnEnter;
        txtAppPassword.KeyDown += SubmitSignInOnEnter;
    }

    private ReceiveProtocol SelectedProtocol =>
        radPop3.Checked ? ReceiveProtocol.Pop3 : ReceiveProtocol.Imap;

    private void ConfigureServerFields()
    {
        txtSmtpHost.Text = GmailServer.Smtp.Host;
        txtSmtpPort.Text = GmailServer.Smtp.Port.ToString();
        txtReceiveHost.ReadOnly = txtReceivePort.ReadOnly = true;
        txtSmtpHost.ReadOnly = txtSmtpPort.ReadOnly = true;
    }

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

        if (protocol == ReceiveProtocol.Pop3)
        {
            _suppressFilterEvent = true;
            chkOnlyUnread.Checked = false;
            _suppressFilterEvent = false;
        }

        UpdateSessionControls();
    }

    private void ProtocolRadio_CheckedChanged(object? sender, EventArgs e)
    {
        if (sender is RadioButton { Checked: true })
        {
            ApplyProtocolConfiguration();
        }
    }

    private async void btnSignIn_Click(object? sender, EventArgs e)
    {
        if (_uiState != SessionUiState.SignedOut)
        {
            return;
        }

        var protocol = SelectedProtocol;
        var credentials = new MailCredentials(txtEmail.Text, txtAppPassword.Text);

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

        _session = new MailSession(credentials, protocol);
        txtEmail.Text = credentials.Email;
        txtAppPassword.Clear();
        SetPasswordVisibility(false);

        _uiState = SessionUiState.SignedInIdle;
        _idleStatusText = $"Đã đăng nhập ({credentials.Email})";
        lblListHint.Text = "Đang tải danh sách thư…";
        UpdateSessionControls();

        await LoadInboxAsync();
    }

    private void btnSignOut_Click(object? sender, EventArgs e)
    {
        if (_uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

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

    private async void btnRefresh_Click(object? sender, EventArgs e)
    {
        await LoadInboxAsync();
    }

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
            if (!IsDisposed)
            {
                _uiState = _session is not null ? SessionUiState.SignedInIdle : SessionUiState.SignedOut;
                UpdateSessionControls();
            }
        }
    }

    private void PopulateEmailList(
        IReadOnlyList<MailSummary> summaries,
        ReceiveProtocol protocol,
        bool onlyUnread)
    {
        lvEmails.BeginUpdate();
        try
        {
            lvEmails.Items.Clear();

            for (int i = 0; i < summaries.Count; i++)
            {
                var summary = summaries[i];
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

    private void UpdateUnreadBadge(ReceiveProtocol protocol, int totalCount)
    {
        if (protocol == ReceiveProtocol.Pop3)
        {
            lblUnreadBadge.Text = $"POP3 · {totalCount} thư";
        }
        else
        {
            int unreadCount = lvEmails.Items.Cast<ListViewItem>().Count(item => item.Font.Bold);
            lblUnreadBadge.Text = $"★ {unreadCount} thư mới";
        }

        lblUnreadBadge.Invalidate();
    }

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

        if (session.Protocol == ReceiveProtocol.Imap && detail.MarkedAsRead && selectedItem.ListView == lvEmails)
        {
            selectedItem.Font = lvEmails.Font;
            lvEmails.Invalidate(selectedItem.Bounds);
            UpdateUnreadBadge(session.Protocol, lvEmails.Items.Count);
        }

        using var readForm = new ReadMailForm(detail, session.Credentials, _emailService);
        readForm.ShowDialog(this);

        if (!IsDisposed
            && _session?.Id == session.Id
            && session.Protocol == ReceiveProtocol.Imap
            && detail.MarkedAsRead
            && (summary.IsRead != true || chkOnlyUnread.Checked))
        {
            await LoadInboxAsync();
        }
    }

    private void btnCompose_Click(object? sender, EventArgs e)
    {
        if (_session is null || _uiState != SessionUiState.SignedInIdle)
        {
            return;
        }

        using var composeForm = new ComposeMailForm(_session.Credentials, _emailService);
        composeForm.ShowDialog(this);
    }

    private void btnTogglePassword_Click(object? sender, EventArgs e)
    {
        SetPasswordVisibility(txtAppPassword.UseSystemPasswordChar);
        txtAppPassword.Focus();
    }

    private void SetPasswordVisibility(bool visible)
    {
        txtAppPassword.UseSystemPasswordChar = !visible;
        btnTogglePassword.Text = visible ? "Ẩn" : "Hiện";
    }

    private void UpdateSessionControls(string? busyStatus = null, int progressPercent = 0)
    {
        bool signedOut = _uiState == SessionUiState.SignedOut;
        bool signedInIdle = _uiState == SessionUiState.SignedInIdle;
        bool busy = _uiState is SessionUiState.SigningIn or SessionUiState.SignedInBusy;
        var activeProtocol = _session?.Protocol ?? SelectedProtocol;

        txtEmail.Enabled = signedOut;
        txtAppPassword.Enabled = signedOut;
        btnTogglePassword.Enabled = signedOut;
        btnSignIn.Enabled = signedOut;
        radImap.Enabled = signedOut;
        radPop3.Enabled = signedOut;

        btnSignOut.Enabled = signedInIdle;
        btnCompose.Enabled = signedInIdle;
        btnRefresh.Enabled = signedInIdle;
        nudMailLimit.Enabled = signedOut || signedInIdle;
        chkOnlyUnread.Enabled = activeProtocol == ReceiveProtocol.Imap && (signedOut || signedInIdle);
        lvEmails.Enabled = !busy;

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
