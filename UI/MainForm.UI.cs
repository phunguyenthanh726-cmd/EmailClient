using System.ComponentModel;
using EmailClient.UI;

namespace EmailClient;

/// <summary>
/// Phần giao diện Cartoon &amp; dữ liệu mẫu xem trước của MainForm.
/// Sinh viên viết logic kết nối SMTP/IMAP/POP3 trong file MainForm.cs.
/// </summary>
partial class MainForm
{
    private readonly System.Windows.Forms.Timer _progressTimer = new() { Interval = 24 };

    private bool _isMarquee;
    private float _marqueeOffset;
    private int _progressPercent = 100;
    private Color _statusDotColor = CartoonTheme.StatusDisconnected;

    private void InitializeCartoonUi()
    {
        if (LicenseManager.UsageMode == LicenseUsageMode.Designtime)
        {
            return;
        }

        CartoonTheme.EnableDoubleBuffer(
            pnlHeroBanner,
            pnlHeroMascot,
            pnlMainContainer,
            pnlConnectionCard,
            pnlToolbarCard,
            pnlMailListCard,
            pnlListHost,
            pnlStatusBar,
            pnlStatusDot,
            pnlProgressBar,
            lvEmails,
            pnlEmailBox,
            pnlPasswordBox,
            pnlReceiveHostBox,
            pnlReceivePortBox,
            pnlSmtpHostBox,
            pnlSmtpPortBox);

        CartoonTheme.StyleConfettiCanvas(pnlMainContainer);
        CartoonTheme.StyleHeroBanner(pnlHeroBanner, pnlHeroMascot, lblHeroTitle, lblHeroSubtitle, HeroIconKind.EnvelopeBuddy);

        CartoonTheme.StyleHeroPill(lblUnreadBadge, () =>
            _isSignedIn && _allEmails.Any(m => m.IsUnread)
                ? (CartoonTheme.DuoGold, CartoonTheme.DuoGoldLedge, CartoonTheme.DuoGoldText)
                : (CartoonTheme.NeutralPillBg, CartoonTheme.NeutralPillLedge, CartoonTheme.NeutralPillText));

        CartoonTheme.StyleHeroPill(lblProtocolBadge, () =>
            radPop3.Checked
                ? (CartoonTheme.FoxOrange, CartoonTheme.FoxOrangeLedge, Color.White)
                : (CartoonTheme.DuoSky, CartoonTheme.DuoSkyLedge, Color.White));

        CartoonTheme.StyleChunkyCard(pnlConnectionCard);
        CartoonTheme.StyleChunkyCard(pnlToolbarCard);
        CartoonTheme.StyleChunkyCard(pnlMailListCard);

        CartoonTheme.StyleInputBox(pnlEmailBox, txtEmail);
        CartoonTheme.StyleInputBox(pnlPasswordBox, txtAppPassword, reserveRight: 48, trailingControl: btnTogglePassword);
        CartoonTheme.StyleInputBox(pnlReceiveHostBox, txtReceiveHost);
        CartoonTheme.StyleInputBox(pnlReceivePortBox, txtReceivePort);
        CartoonTheme.StyleInputBox(pnlSmtpHostBox, txtSmtpHost);
        CartoonTheme.StyleInputBox(pnlSmtpPortBox, txtSmtpPort);

        CartoonTheme.StyleToyButton(btnSignIn, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnSignOut, ToyButtonStyle.Coral);
        CartoonTheme.StyleToyButton(btnCompose, ToyButtonStyle.Green);
        CartoonTheme.StyleToyButton(btnRefresh, ToyButtonStyle.Sky);

        pnlListHost.Paint += (_, e) =>
        {
            using Pen pen = new(CartoonTheme.CardBorder, 2f);
            e.Graphics.DrawRectangle(pen, 1, 1, pnlListHost.Width - 2, pnlListHost.Height - 2);
        };
        pnlListHint.Paint += (_, e) =>
        {
            using Pen pen = new(CartoonTheme.RowDivider, 1.5f);
            e.Graphics.DrawLine(pen, 0, 0, pnlListHint.Width, 0);
        };

        CartoonTheme.StyleStatusBar(pnlStatusBar, pnlStatusDot, () => _statusDotColor);
        CartoonTheme.StyleGlossyProgressBar(
            pnlProgressBar,
            pnlStatusBar,
            () => _isMarquee,
            () => _marqueeOffset,
            () => _progressPercent);

        CartoonTheme.StyleEmailListView(
            lvEmails,
            item => item.Tag is EmailListItem mail && mail.IsUnread,
            item => item.Tag is EmailListItem mail ? mail.AvatarIndex : item.Index);

        lvEmails.Resize += (_, _) => CartoonTheme.AdjustEmailListColumns(lvEmails, ilRowHeight);

        btnTogglePassword.Click += (_, _) =>
        {
            bool show = txtAppPassword.UseSystemPasswordChar;
            txtAppPassword.UseSystemPasswordChar = !show;
            btnTogglePassword.Text = show ? "Ẩn" : "Hiện";
            txtAppPassword.Focus();
        };

        _progressTimer.Tick += (_, _) =>
        {
            _marqueeOffset += 0.045f;
            if (_marqueeOffset > 1.35f) _marqueeOffset = -0.35f;
            pnlProgressBar.Invalidate();
        };

        ApplyResponsiveLayout();
    }

    private void ApplyResponsiveLayout()
    {
        void AlignHero()
        {
            int h = pnlHeroBanner.ClientSize.Height - 4;
            pnlHeroMascot.Top = Math.Max(4, (h - pnlHeroMascot.Height) / 2);
            lblHeroTitle.Top = Math.Max(4, (h - lblHeroTitle.Height) / 2);
            lblHeroSubtitle.Left = lblHeroTitle.Right + 14;
            lblHeroSubtitle.Top = Math.Max(4, (h - lblHeroSubtitle.Height) / 2);

            lblProtocolBadge.Left = pnlHeroBanner.ClientSize.Width - lblProtocolBadge.Width - 18;
            lblProtocolBadge.Top = Math.Max(4, (h - lblProtocolBadge.Height) / 2);
            lblUnreadBadge.Left = lblProtocolBadge.Left - lblUnreadBadge.Width - 10;
            lblUnreadBadge.Top = Math.Max(4, (h - lblUnreadBadge.Height) / 2);
        }

        void AlignToolbar()
        {
            int bodyH = pnlToolbarCard.ClientSize.Height - 4;
            btnCompose.Top = Math.Max(4, (bodyH - btnCompose.Height) / 2);
            btnRefresh.Top = Math.Max(4, (bodyH - btnRefresh.Height) / 2);
            chkOnlyUnread.Top = Math.Max(4, (bodyH - chkOnlyUnread.Height) / 2);
            pnlMailLimitGroup.Top = Math.Max(4, (bodyH - pnlMailLimitGroup.Height) / 2);
            nudMailLimit.Top = Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - nudMailLimit.Height) / 2);
            lblMailLimit.Top = Math.Max(0, (pnlMailLimitGroup.ClientSize.Height - lblMailLimit.Height) / 2);
            lblMailLimit.Left = Math.Max(0, nudMailLimit.Left - lblMailLimit.Width - 8);
        }

        void AlignStatusBar()
        {
            int h = pnlStatusBar.ClientSize.Height;
            pnlStatusDot.Top = Math.Max(0, (h - pnlStatusDot.Height) / 2);
            lblStatus.Top = Math.Max(0, (h - lblStatus.Height) / 2);
            pnlProgressBar.Top = Math.Max(0, (h - pnlProgressBar.Height) / 2);
        }

        pnlHeroBanner.Layout += (_, _) => AlignHero();
        pnlHeroBanner.Resize += (_, _) => { AlignHero(); pnlHeroBanner.Invalidate(); };
        pnlToolbarCard.Layout += (_, _) => AlignToolbar();
        pnlStatusBar.Layout += (_, _) => AlignStatusBar();
        AlignHero();
        AlignToolbar();
        AlignStatusBar();
    }

    private void ApplyProtocolUi(bool usePop3)
    {
        if (usePop3)
        {
            txtReceiveHost.Text = "pop.gmail.com";
            txtReceivePort.Text = "995";
            lblProtocolBadge.Text = "POP3 · 995";
            radPop3.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            radPop3.ForeColor = CartoonTheme.TextPrimary;
            radImap.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            radImap.ForeColor = CartoonTheme.NeutralPillText;
            chkOnlyUnread.Checked = false;
            chkOnlyUnread.Enabled = false;
            chkOnlyUnread.ForeColor = CartoonTheme.TextMuted;
        }
        else
        {
            txtReceiveHost.Text = "imap.gmail.com";
            txtReceivePort.Text = "993";
            lblProtocolBadge.Text = "IMAP · 993";
            radImap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
            radImap.ForeColor = CartoonTheme.TextPrimary;
            radPop3.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
            radPop3.ForeColor = CartoonTheme.NeutralPillText;
            chkOnlyUnread.Enabled = _isSignedIn && !_isBusy;
            chkOnlyUnread.ForeColor = chkOnlyUnread.Enabled ? CartoonTheme.TextBody : CartoonTheme.TextMuted;
        }

        lblProtocolBadge.Invalidate();
    }

    private void ApplySignedInUi(bool signedIn)
    {
        btnSignIn.Enabled = !signedIn && !_isBusy;
        btnSignOut.Enabled = signedIn && !_isBusy;

        txtEmail.Enabled = !signedIn && !_isBusy;
        txtAppPassword.Enabled = !signedIn && !_isBusy;
        btnTogglePassword.Enabled = !signedIn && !_isBusy;
        radImap.Enabled = !signedIn && !_isBusy;
        radPop3.Enabled = !signedIn && !_isBusy;
        txtReceiveHost.Enabled = !signedIn && !_isBusy;
        txtReceivePort.Enabled = !signedIn && !_isBusy;
        txtSmtpHost.Enabled = !signedIn && !_isBusy;
        txtSmtpPort.Enabled = !signedIn && !_isBusy;

        btnCompose.Enabled = signedIn && !_isBusy;
        btnRefresh.Enabled = signedIn && !_isBusy;
        nudMailLimit.Enabled = signedIn && !_isBusy;
        chkOnlyUnread.Enabled = signedIn && !radPop3.Checked && !_isBusy;
        chkOnlyUnread.ForeColor = chkOnlyUnread.Enabled ? CartoonTheme.TextBody : CartoonTheme.TextMuted;

        _progressPercent = signedIn ? 100 : 0;
        pnlProgressBar.Invalidate();

        lblListHint.Text = signedIn
            ? "Nhấp đúp vào bất kỳ thư nào để mở đọc chi tiết nhé!"
            : "Bấm nút \"Đăng nhập\" màu xanh lá ở trên để mở khóa hộp thư nhé!";
    }

    private void ApplyBusyUi(bool busy, string? statusMessage = null)
    {
        _isMarquee = busy;

        btnSignIn.Enabled = !busy && !_isSignedIn;
        btnSignOut.Enabled = !busy && _isSignedIn;
        btnCompose.Enabled = !busy && _isSignedIn;
        btnRefresh.Enabled = !busy && _isSignedIn;
        nudMailLimit.Enabled = !busy && _isSignedIn;
        chkOnlyUnread.Enabled = !busy && _isSignedIn && !radPop3.Checked;

        if (busy)
        {
            _marqueeOffset = -0.35f;
            _progressTimer.Start();
            SetStatus(CartoonTheme.StatusLoading, statusMessage ?? "Đang đồng bộ...");
        }
        else
        {
            _progressTimer.Stop();
            _progressPercent = _isSignedIn ? 100 : 0;
            pnlProgressBar.Invalidate();
        }
    }

    private void UpdateUnreadBadgeUi(int unreadCount, bool signedIn)
    {
        lblUnreadBadge.Text = !signedIn
            ? "☆ Chưa kết nối"
            : unreadCount > 0
                ? $"★ {unreadCount} thư mới"
                : "✓ Đã đọc hết!";
        lblUnreadBadge.Invalidate();
    }

    private void SetStatusConnected(string message) => SetStatus(CartoonTheme.StatusConnected, message);

    private void SetStatusDisconnected(string message) => SetStatus(CartoonTheme.StatusDisconnected, message);

    private void SetStatus(Color dotColor, string message)
    {
        _statusDotColor = dotColor;
        lblStatus.Text = message;
        pnlStatusDot.Invalidate();
    }

    private void DisplayEmailList(IEnumerable<EmailListItem> items)
    {
        lvEmails.BeginUpdate();
        try
        {
            lvEmails.Items.Clear();
            int stt = 1;
            foreach (EmailListItem mail in items)
            {
                ListViewItem item = new(stt.ToString()) { Tag = mail };
                item.SubItems.Add(mail.SenderName);
                item.SubItems.Add(mail.Subject);
                item.SubItems.Add(mail.ShortDate);
                lvEmails.Items.Add(item);
                stt++;
            }

            if (lvEmails.Items.Count > 0)
            {
                lvEmails.Items[0].Selected = true;
            }
        }
        finally
        {
            lvEmails.EndUpdate();
        }

        CartoonTheme.AdjustEmailListColumns(lvEmails, ilRowHeight);
    }

    #region UI Preview Demo Data

    private static List<EmailListItem> SeedPreviewEmails() => new()
    {
        new EmailListItem(
            senderName: "Giảng viên NT106",
            fromDisplay: "Giảng viên NT106 <gv.nt106@uit.edu.vn>",
            replyToAddress: "gv.nt106@uit.edu.vn",
            toDisplay: "sinhvien@gmail.com",
            subject: "Thông báo hạn nộp Lab 5 — Email Client",
            shortDate: "22/12/2026 09:15",
            fullDate: "Thứ Ba, 22/12/2026 09:15",
            isUnread: true,
            avatarIndex: 0,
            htmlBody: """
                <p>Chào các bạn sinh viên,</p>
                <p>Các bạn hoàn thành ứng dụng <strong>Email Client</strong> dùng <code>MailKit</code> &amp; <code>MimeKit</code> và nộp kèm file nhật ký giao thức <code>smtp.log</code> trước hạn nộp trên hệ thống môn học.</p>
                <div style="margin-top:16px;padding:20px;border:2px dashed #A855F7;border-bottom:4px solid #7E22CE;background:#F5F3FF;border-radius:14px;text-align:center;color:#6C3CE9;font-weight:700;">
                    Ảnh nội tuyến hiển thị trong thư HTML (cid:)
                </div>
                <p style="margin-top:16px;color:#475569;">Trân trọng,<br/>Bộ môn Mạng máy tính &amp; Truyền thông — UIT</p>
                """,
            plainTextBody: null,
            attachments: new[] { "Lab5_HuongDan.pdf", "smtp_sample.log" }),

        new EmailListItem(
            senderName: "Nguyễn Văn A",
            fromDisplay: "Nguyễn Văn A <vana.uit@gmail.com>",
            replyToAddress: "vana.uit@gmail.com",
            toDisplay: "sinhvien@gmail.com",
            subject: "Re: Đóng góp món ăn trưa nay",
            shortDate: "22/12/2026 08:40",
            fullDate: "Thứ Ba, 22/12/2026 08:40",
            isUnread: false,
            avatarIndex: 1,
            htmlBody: null,
            plainTextBody:
                "Chào nhóm,\r\n\r\nTrưa nay nhóm mình đặt cơm tấm ở quán gần cổng B nhé.\r\nAi ăn gì thì nhắn lại trước 11h00 để mình tổng hợp luôn.\r\n\r\nCảm ơn mọi người!",
            attachments: Array.Empty<string>()),

        new EmailListItem(
            senderName: "Hệ thống đặt vé",
            fromDisplay: "Hệ thống đặt vé <no-reply@cinema.vn>",
            replyToAddress: "support@cinema.vn",
            toDisplay: "sinhvien@gmail.com",
            subject: "Xác nhận vé xem phim (kèm poster)",
            shortDate: "21/12/2026 20:10",
            fullDate: "Thứ Hai, 21/12/2026 20:10",
            isUnread: false,
            avatarIndex: 2,
            htmlBody: """
                <p>Cảm ơn bạn đã đặt vé thành công!</p>
                <p>Mã đặt chỗ: <strong>#NV-20261221</strong> · Suất chiếu: <strong>19:30 ngày 23/12/2026</strong> · Ghế: <strong>G07, G08</strong>.</p>
                <div style="margin-top:14px;padding:18px;border:2px dashed #1CB0F6;border-bottom:4px solid #148CC9;background:#EFF9FF;border-radius:14px;text-align:center;color:#0284C7;font-weight:700;">
                    Poster phim nhúng nội tuyến (poster.jpg · cid:)
                </div>
                """,
            plainTextBody: null,
            attachments: new[] { "VeDienTu_NV20261221.pdf" }),

        new EmailListItem(
            senderName: "GitHub Notifications",
            fromDisplay: "GitHub Notifications <notifications@github.com>",
            replyToAddress: "notifications@github.com",
            toDisplay: "sinhvien@gmail.com",
            subject: "[NT106-Lab5] Pull request #2 đã được gộp",
            shortDate: "21/12/2026 17:05",
            fullDate: "Thứ Hai, 21/12/2026 17:05",
            isUnread: false,
            avatarIndex: 3,
            htmlBody: """
                <p>Pull request <strong>#2 — Hoàn thiện giao diện Cartoon cho Email Client</strong> đã được gộp vào nhánh <code>main</code>.</p>
                <p style="color:#475569;">Tất cả kiểm tra build <code>.NET 11 Windows Forms</code> đều đạt.</p>
                """,
            plainTextBody: null,
            attachments: Array.Empty<string>())
    };

    private sealed class EmailListItem
    {
        public EmailListItem(
            string senderName,
            string fromDisplay,
            string replyToAddress,
            string toDisplay,
            string subject,
            string shortDate,
            string fullDate,
            bool isUnread,
            int avatarIndex,
            string? htmlBody,
            string? plainTextBody,
            IReadOnlyList<string> attachments)
        {
            SenderName = senderName;
            FromDisplay = fromDisplay;
            ReplyToAddress = replyToAddress;
            ToDisplay = toDisplay;
            Subject = subject;
            ShortDate = shortDate;
            FullDateText = fullDate;
            IsUnread = isUnread;
            AvatarIndex = avatarIndex;
            HtmlBody = htmlBody;
            PlainTextBody = plainTextBody;
            Attachments = attachments;
        }

        public string SenderName { get; }
        public string FromDisplay { get; }
        public string ReplyToAddress { get; }
        public string ToDisplay { get; }
        public string Subject { get; }
        public string ShortDate { get; }
        public string FullDateText { get; }
        public bool IsUnread { get; set; }
        public int AvatarIndex { get; }
        public string? HtmlBody { get; }
        public string? PlainTextBody { get; }
        public IReadOnlyList<string> Attachments { get; }
    }

    #endregion
}
