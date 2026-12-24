using EmailClient.Entities;
using EmailClient.Services;
using EmailClient.UI;

namespace EmailClient;

public partial class MainForm : Form
{
    private readonly EmailService _emailService = new();
    private MailCredentials? _credentials;

    public MainForm()
    {
        InitializeComponent();
        ConfigureGmail();
        ApplyTheme();
        UpdateSessionControls();
    }

    private void ConfigureGmail()
    {
        txtReceiveHost.Text = GmailServer.Imap.Host;
        txtReceivePort.Text = GmailServer.Imap.Port.ToString();
        txtSmtpHost.Text = GmailServer.Smtp.Host;
        txtSmtpPort.Text = GmailServer.Smtp.Port.ToString();
        lblProtocolBadge.Text = $"IMAP · {GmailServer.Imap.Port}";

        txtReceiveHost.ReadOnly = txtReceivePort.ReadOnly = true;
        txtSmtpHost.ReadOnly = txtSmtpPort.ReadOnly = true;

        // Bản hiện tại chỉ xác thực Gmail và gửi thư. Giữ bố cục cho phần đọc thư.
        radPop3.Enabled = false;
        btnRefresh.Enabled = false;
        chkOnlyUnread.Enabled = false;
        nudMailLimit.Enabled = false;
    }

    private async void btnSignIn_Click(object? sender, EventArgs e)
    {
        var credentials = new MailCredentials(txtEmail.Text, txtAppPassword.Text);
        UpdateSessionControls(isSigningIn: true);
        try
        {
            bool signedIn = await MailOperation.RunAsync(this,
                token => _emailService.SignInAsync(credentials, token), "Đăng nhập thành công.");

            if (signedIn && !IsDisposed)
            {
                _credentials = credentials;
                txtEmail.Text = credentials.Email;
                txtAppPassword.Clear();
                SetPasswordVisibility(false);
            }
        }
        finally
        {
            if (!IsDisposed)
            {
                UpdateSessionControls();
            }
        }
    }

    private void btnSignOut_Click(object? sender, EventArgs e)
    {
        _credentials = null;
        txtAppPassword.Clear();
        SetPasswordVisibility(false);
        lvEmails.Items.Clear();
        UpdateSessionControls();
        AntdUI.Message.success(this, "Đã đăng xuất.");
    }

    private void btnCompose_Click(object? sender, EventArgs e)
    {
        if (_credentials is null)
        {
            return;
        }

        using var composeForm = new ComposeMailForm(_credentials, _emailService);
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

    private void UpdateSessionControls(bool isSigningIn = false)
    {
        bool signedIn = _credentials is not null;
        bool canSignIn = !signedIn && !isSigningIn;
        txtEmail.Enabled = canSignIn;
        txtAppPassword.Enabled = canSignIn;
        btnTogglePassword.Enabled = canSignIn;
        btnSignIn.Enabled = canSignIn;
        btnCompose.Enabled = signedIn;
        btnSignOut.Enabled = signedIn;

        (lblStatus.Text, pnlStatusDot.ForeColor) = isSigningIn
            ? ("Đang xác thực…", CartoonTheme.StatusLoading)
            : signedIn
                ? ("Đã đăng nhập", CartoonTheme.StatusConnected)
                : ("Chưa đăng nhập", CartoonTheme.StatusDisconnected);
    }
}
