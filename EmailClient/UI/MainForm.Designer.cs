#nullable enable

namespace EmailClient;

partial class MainForm
{
    protected override void Dispose(bool disposing)
    {
        if (disposing)
        {
            components?.Dispose();
        }
        base.Dispose(disposing);
    }

    private void InitializeComponent()
    {
        components = new System.ComponentModel.Container();
        pnlHeroBanner = new Panel();
        lblUnreadBadge = new Label();
        lblProtocolBadge = new Label();
        lblHeroSubtitle = new Label();
        lblHeroTitle = new Label();
        pnlHeroMascot = new Panel();
        pnlStatusBar = new Panel();
        pnlProgressBar = new Panel();
        lblStatus = new Label();
        pnlStatusDot = new Panel();
        pnlMainContainer = new Panel();
        pnlMailListCard = new Panel();
        pnlListHost = new Panel();
        lvEmails = new ListView();
        colStt = new ColumnHeader();
        colFrom = new ColumnHeader();
        colSubject = new ColumnHeader();
        colDate = new ColumnHeader();
        ilRowHeight = new ImageList(components);
        pnlListHint = new Panel();
        lblListHint = new Label();
        pnlSpacer2 = new Panel();
        pnlToolbarCard = new Panel();
        pnlMailLimitGroup = new Panel();
        lblMailLimit = new Label();
        nudMailLimit = new NumericUpDown();
        chkOnlyUnread = new CheckBox();
        btnRefresh = new Button();
        btnCompose = new Button();
        pnlSpacer1 = new Panel();
        pnlConnectionCard = new Panel();
        tlpConnRow2 = new TableLayoutPanel();
        lblProtocol = new Label();
        flpProtocol = new FlowLayoutPanel();
        radImap = new RadioButton();
        radPop3 = new RadioButton();
        lblReceiveHost = new Label();
        pnlReceiveHostBox = new Panel();
        txtReceiveHost = new TextBox();
        pnlReceivePortBox = new Panel();
        txtReceivePort = new TextBox();
        lblSmtpHost = new Label();
        pnlSmtpHostBox = new Panel();
        txtSmtpHost = new TextBox();
        pnlSmtpPortBox = new Panel();
        txtSmtpPort = new TextBox();
        tlpConnRow1 = new TableLayoutPanel();
        lblEmail = new Label();
        pnlEmailBox = new Panel();
        txtEmail = new TextBox();
        lblAppPassword = new Label();
        pnlPasswordBox = new Panel();
        txtAppPassword = new TextBox();
        btnTogglePassword = new Button();
        btnSignIn = new Button();
        btnSignOut = new Button();
        pnlConnHeader = new Panel();
        lblConnHelper = new Label();
        lblConnTitle = new Label();
        pnlHeroBanner.SuspendLayout();
        pnlStatusBar.SuspendLayout();
        pnlMainContainer.SuspendLayout();
        pnlMailListCard.SuspendLayout();
        pnlListHost.SuspendLayout();
        pnlListHint.SuspendLayout();
        pnlToolbarCard.SuspendLayout();
        pnlMailLimitGroup.SuspendLayout();
        ((System.ComponentModel.ISupportInitialize)nudMailLimit).BeginInit();
        pnlConnectionCard.SuspendLayout();
        tlpConnRow2.SuspendLayout();
        flpProtocol.SuspendLayout();
        pnlReceiveHostBox.SuspendLayout();
        pnlReceivePortBox.SuspendLayout();
        pnlSmtpHostBox.SuspendLayout();
        pnlSmtpPortBox.SuspendLayout();
        tlpConnRow1.SuspendLayout();
        pnlEmailBox.SuspendLayout();
        pnlPasswordBox.SuspendLayout();
        pnlConnHeader.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeroBanner
        // 
        pnlHeroBanner.BackColor = Color.FromArgb(108, 60, 233);
        pnlHeroBanner.Controls.Add(lblUnreadBadge);
        pnlHeroBanner.Controls.Add(lblProtocolBadge);
        pnlHeroBanner.Controls.Add(lblHeroSubtitle);
        pnlHeroBanner.Controls.Add(lblHeroTitle);
        pnlHeroBanner.Controls.Add(pnlHeroMascot);
        pnlHeroBanner.Dock = DockStyle.Top;
        pnlHeroBanner.Location = new Point(0, 0);
        pnlHeroBanner.Name = "pnlHeroBanner";
        pnlHeroBanner.Size = new Size(1120, 62);
        pnlHeroBanner.TabIndex = 0;
        // 
        // lblUnreadBadge
        // 
        lblUnreadBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblUnreadBadge.BackColor = Color.Transparent;
        lblUnreadBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblUnreadBadge.ForeColor = Color.FromArgb(89, 58, 0);
        lblUnreadBadge.Location = new Point(840, 14);
        lblUnreadBadge.Name = "lblUnreadBadge";
        lblUnreadBadge.Size = new Size(124, 32);
        lblUnreadBadge.TabIndex = 3;
        lblUnreadBadge.Text = "★ 0 thư mới";
        lblUnreadBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblProtocolBadge
        // 
        lblProtocolBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblProtocolBadge.BackColor = Color.Transparent;
        lblProtocolBadge.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblProtocolBadge.ForeColor = Color.White;
        lblProtocolBadge.Location = new Point(976, 14);
        lblProtocolBadge.Name = "lblProtocolBadge";
        lblProtocolBadge.Size = new Size(124, 32);
        lblProtocolBadge.TabIndex = 4;
        lblProtocolBadge.Text = "IMAP · 993";
        lblProtocolBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHeroSubtitle
        // 
        lblHeroSubtitle.BackColor = Color.Transparent;
        lblHeroSubtitle.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblHeroSubtitle.ForeColor = Color.White;
        lblHeroSubtitle.Location = new Point(304, 17);
        lblHeroSubtitle.Name = "lblHeroSubtitle";
        lblHeroSubtitle.Size = new Size(106, 26);
        lblHeroSubtitle.TabIndex = 2;
        lblHeroSubtitle.Text = "Hộp thư đến";
        lblHeroSubtitle.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHeroTitle
        // 
        lblHeroTitle.AutoSize = true;
        lblHeroTitle.BackColor = Color.Transparent;
        lblHeroTitle.Font = new Font("Segoe UI Black", 14.5F, FontStyle.Bold);
        lblHeroTitle.ForeColor = Color.White;
        lblHeroTitle.Location = new Point(72, 15);
        lblHeroTitle.Name = "lblHeroTitle";
        lblHeroTitle.Size = new Size(256, 35);
        lblHeroTitle.TabIndex = 1;
        lblHeroTitle.Text = "NT106 MAIL QUEST";
        // 
        // pnlHeroMascot
        // 
        pnlHeroMascot.BackColor = Color.Transparent;
        pnlHeroMascot.Location = new Point(18, 9);
        pnlHeroMascot.Name = "pnlHeroMascot";
        pnlHeroMascot.Size = new Size(46, 42);
        pnlHeroMascot.TabIndex = 0;
        // 
        // pnlStatusBar
        // 
        pnlStatusBar.BackColor = Color.FromArgb(230, 239, 252);
        pnlStatusBar.Controls.Add(pnlProgressBar);
        pnlStatusBar.Controls.Add(lblStatus);
        pnlStatusBar.Controls.Add(pnlStatusDot);
        pnlStatusBar.Dock = DockStyle.Bottom;
        pnlStatusBar.Location = new Point(0, 674);
        pnlStatusBar.Name = "pnlStatusBar";
        pnlStatusBar.Padding = new Padding(20, 0, 20, 0);
        pnlStatusBar.Size = new Size(1120, 46);
        pnlStatusBar.TabIndex = 2;
        // 
        // pnlProgressBar
        // 
        pnlProgressBar.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlProgressBar.BackColor = Color.Transparent;
        pnlProgressBar.Location = new Point(900, 16);
        pnlProgressBar.Name = "pnlProgressBar";
        pnlProgressBar.Size = new Size(200, 14);
        pnlProgressBar.TabIndex = 2;
        // 
        // lblStatus
        // 
        lblStatus.AutoSize = true;
        lblStatus.BackColor = Color.Transparent;
        lblStatus.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        lblStatus.ForeColor = Color.FromArgb(51, 65, 85);
        lblStatus.Location = new Point(42, 14);
        lblStatus.Name = "lblStatus";
        lblStatus.Size = new Size(163, 21);
        lblStatus.TabIndex = 1;
        lblStatus.Text = "Trạng thái: Sẵn sàng";
        // 
        // pnlStatusDot
        // 
        pnlStatusDot.BackColor = Color.Transparent;
        pnlStatusDot.Location = new Point(20, 16);
        pnlStatusDot.Name = "pnlStatusDot";
        pnlStatusDot.Size = new Size(14, 14);
        pnlStatusDot.TabIndex = 0;
        // 
        // pnlMainContainer
        // 
        pnlMainContainer.BackColor = Color.FromArgb(238, 245, 255);
        pnlMainContainer.Controls.Add(pnlMailListCard);
        pnlMainContainer.Controls.Add(pnlSpacer2);
        pnlMainContainer.Controls.Add(pnlToolbarCard);
        pnlMainContainer.Controls.Add(pnlSpacer1);
        pnlMainContainer.Controls.Add(pnlConnectionCard);
        pnlMainContainer.Dock = DockStyle.Fill;
        pnlMainContainer.Location = new Point(0, 62);
        pnlMainContainer.Name = "pnlMainContainer";
        pnlMainContainer.Padding = new Padding(18, 14, 18, 14);
        pnlMainContainer.Size = new Size(1120, 612);
        pnlMainContainer.TabIndex = 1;
        // 
        // pnlMailListCard
        // 
        pnlMailListCard.BackColor = Color.Transparent;
        pnlMailListCard.Controls.Add(pnlListHost);
        pnlMailListCard.Controls.Add(pnlListHint);
        pnlMailListCard.Dock = DockStyle.Fill;
        pnlMailListCard.Location = new Point(18, 254);
        pnlMailListCard.Name = "pnlMailListCard";
        pnlMailListCard.Padding = new Padding(14, 14, 14, 12);
        pnlMailListCard.Size = new Size(1084, 344);
        pnlMailListCard.TabIndex = 4;
        // 
        // pnlListHost
        // 
        pnlListHost.BackColor = Color.White;
        pnlListHost.Controls.Add(lvEmails);
        pnlListHost.Dock = DockStyle.Fill;
        pnlListHost.Location = new Point(14, 14);
        pnlListHost.Name = "pnlListHost";
        pnlListHost.Padding = new Padding(2);
        pnlListHost.Size = new Size(1056, 282);
        pnlListHost.TabIndex = 0;
        // 
        // lvEmails
        // 
        lvEmails.BackColor = Color.White;
        lvEmails.BorderStyle = BorderStyle.None;
        lvEmails.Columns.AddRange(new ColumnHeader[] { colStt, colFrom, colSubject, colDate });
        lvEmails.Dock = DockStyle.Fill;
        lvEmails.Font = new Font("Segoe UI", 9.5F);
        lvEmails.FullRowSelect = true;
        lvEmails.HeaderStyle = ColumnHeaderStyle.Nonclickable;
        lvEmails.Location = new Point(2, 2);
        lvEmails.MultiSelect = false;
        lvEmails.Name = "lvEmails";
        lvEmails.OwnerDraw = true;
        lvEmails.Size = new Size(1052, 278);
        lvEmails.SmallImageList = ilRowHeight;
        lvEmails.TabIndex = 0;
        lvEmails.UseCompatibleStateImageBehavior = false;
        lvEmails.View = View.Details;
        lvEmails.ItemActivate += lvEmails_ItemActivate;
        // 
        // colStt
        // 
        colStt.Text = "#";
        colStt.TextAlign = HorizontalAlignment.Center;
        colStt.Width = 58;
        // 
        // colFrom
        // 
        colFrom.Text = "Người gửi (From)";
        colFrom.Width = 250;
        // 
        // colSubject
        // 
        colSubject.Text = "Tiêu đề (Subject)";
        colSubject.Width = 564;
        // 
        // colDate
        // 
        colDate.Text = "Thời gian (Date)";
        colDate.Width = 178;
        // 
        // ilRowHeight
        // 
        ilRowHeight.ColorDepth = ColorDepth.Depth32Bit;
        ilRowHeight.ImageSize = new Size(1, 48);
        ilRowHeight.TransparentColor = Color.Transparent;
        // 
        // pnlListHint
        // 
        pnlListHint.BackColor = Color.White;
        pnlListHint.Controls.Add(lblListHint);
        pnlListHint.Dock = DockStyle.Bottom;
        pnlListHint.Location = new Point(14, 296);
        pnlListHint.Name = "pnlListHint";
        pnlListHint.Size = new Size(1056, 36);
        pnlListHint.TabIndex = 1;
        // 
        // lblListHint
        // 
        lblListHint.Dock = DockStyle.Fill;
        lblListHint.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblListHint.ForeColor = Color.FromArgb(124, 141, 174);
        lblListHint.Location = new Point(0, 0);
        lblListHint.Name = "lblListHint";
        lblListHint.Size = new Size(1056, 36);
        lblListHint.TabIndex = 0;
        lblListHint.Text = "Đăng nhập để tải danh sách thư từ Gmail.";
        lblListHint.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlSpacer2
        // 
        pnlSpacer2.BackColor = Color.Transparent;
        pnlSpacer2.Dock = DockStyle.Top;
        pnlSpacer2.Location = new Point(18, 242);
        pnlSpacer2.Name = "pnlSpacer2";
        pnlSpacer2.Size = new Size(1084, 12);
        pnlSpacer2.TabIndex = 3;
        // 
        // pnlToolbarCard
        // 
        pnlToolbarCard.BackColor = Color.Transparent;
        pnlToolbarCard.Controls.Add(pnlMailLimitGroup);
        pnlToolbarCard.Controls.Add(chkOnlyUnread);
        pnlToolbarCard.Controls.Add(btnRefresh);
        pnlToolbarCard.Controls.Add(btnCompose);
        pnlToolbarCard.Dock = DockStyle.Top;
        pnlToolbarCard.Location = new Point(18, 174);
        pnlToolbarCard.Name = "pnlToolbarCard";
        pnlToolbarCard.Padding = new Padding(16, 10, 16, 14);
        pnlToolbarCard.Size = new Size(1084, 68);
        pnlToolbarCard.TabIndex = 2;
        // 
        // pnlMailLimitGroup
        // 
        pnlMailLimitGroup.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        pnlMailLimitGroup.BackColor = Color.White;
        pnlMailLimitGroup.Controls.Add(lblMailLimit);
        pnlMailLimitGroup.Controls.Add(nudMailLimit);
        pnlMailLimitGroup.Location = new Point(892, 15);
        pnlMailLimitGroup.Name = "pnlMailLimitGroup";
        pnlMailLimitGroup.Size = new Size(174, 34);
        pnlMailLimitGroup.TabIndex = 3;
        // 
        // lblMailLimit
        // 
        lblMailLimit.AutoSize = true;
        lblMailLimit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblMailLimit.ForeColor = Color.FromArgb(71, 85, 105);
        lblMailLimit.Location = new Point(14, 8);
        lblMailLimit.Name = "lblMailLimit";
        lblMailLimit.Size = new Size(88, 21);
        lblMailLimit.TabIndex = 0;
        lblMailLimit.Text = "Số thư tải:";
        // 
        // nudMailLimit
        // 
        nudMailLimit.BackColor = Color.FromArgb(248, 251, 255);
        nudMailLimit.BorderStyle = BorderStyle.FixedSingle;
        nudMailLimit.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        nudMailLimit.ForeColor = Color.FromArgb(59, 32, 122);
        nudMailLimit.Location = new Point(98, 5);
        nudMailLimit.Maximum = new decimal(new int[] { 200, 0, 0, 0 });
        nudMailLimit.Minimum = new decimal(new int[] { 1, 0, 0, 0 });
        nudMailLimit.Name = "nudMailLimit";
        nudMailLimit.Size = new Size(72, 29);
        nudMailLimit.TabIndex = 1;
        nudMailLimit.TextAlign = HorizontalAlignment.Center;
        nudMailLimit.Value = new decimal(new int[] { 20, 0, 0, 0 });
        // 
        // chkOnlyUnread
        // 
        chkOnlyUnread.AutoSize = true;
        chkOnlyUnread.BackColor = Color.White;
        chkOnlyUnread.Cursor = Cursors.Hand;
        chkOnlyUnread.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkOnlyUnread.ForeColor = Color.FromArgb(51, 65, 85);
        chkOnlyUnread.Location = new Point(334, 21);
        chkOnlyUnread.Name = "chkOnlyUnread";
        chkOnlyUnread.Size = new Size(257, 25);
        chkOnlyUnread.TabIndex = 2;
        chkOnlyUnread.Text = "Chỉ hiện thư chưa đọc (IMAP)";
        chkOnlyUnread.UseVisualStyleBackColor = false;
        chkOnlyUnread.CheckedChanged += chkOnlyUnread_CheckedChanged;
        // 
        // btnRefresh
        // 
        btnRefresh.BackColor = Color.White;
        btnRefresh.Cursor = Cursors.Hand;
        btnRefresh.FlatAppearance.BorderSize = 0;
        btnRefresh.FlatStyle = FlatStyle.Flat;
        btnRefresh.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnRefresh.ForeColor = Color.White;
        btnRefresh.Location = new Point(188, 12);
        btnRefresh.Name = "btnRefresh";
        btnRefresh.Size = new Size(124, 40);
        btnRefresh.TabIndex = 1;
        btnRefresh.Text = "↻ Làm mới";
        btnRefresh.UseVisualStyleBackColor = false;
        btnRefresh.Click += btnRefresh_Click;
        // 
        // btnCompose
        // 
        btnCompose.BackColor = Color.White;
        btnCompose.Cursor = Cursors.Hand;
        btnCompose.FlatAppearance.BorderSize = 0;
        btnCompose.FlatStyle = FlatStyle.Flat;
        btnCompose.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCompose.ForeColor = Color.White;
        btnCompose.Location = new Point(16, 12);
        btnCompose.Name = "btnCompose";
        btnCompose.Size = new Size(160, 40);
        btnCompose.TabIndex = 0;
        btnCompose.Text = "+ Soạn thư mới";
        btnCompose.UseVisualStyleBackColor = false;
        btnCompose.Click += btnCompose_Click;
        // 
        // pnlSpacer1
        // 
        pnlSpacer1.BackColor = Color.Transparent;
        pnlSpacer1.Dock = DockStyle.Top;
        pnlSpacer1.Location = new Point(18, 162);
        pnlSpacer1.Name = "pnlSpacer1";
        pnlSpacer1.Size = new Size(1084, 12);
        pnlSpacer1.TabIndex = 1;
        // 
        // pnlConnectionCard
        // 
        pnlConnectionCard.BackColor = Color.Transparent;
        pnlConnectionCard.Controls.Add(tlpConnRow2);
        pnlConnectionCard.Controls.Add(tlpConnRow1);
        pnlConnectionCard.Controls.Add(pnlConnHeader);
        pnlConnectionCard.Dock = DockStyle.Top;
        pnlConnectionCard.Location = new Point(18, 14);
        pnlConnectionCard.Name = "pnlConnectionCard";
        pnlConnectionCard.Padding = new Padding(18, 12, 18, 16);
        pnlConnectionCard.Size = new Size(1084, 148);
        pnlConnectionCard.TabIndex = 0;
        // 
        // tlpConnRow2
        // 
        tlpConnRow2.BackColor = Color.White;
        tlpConnRow2.ColumnCount = 11;
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle());
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 152F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle());
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 6F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 70F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 18F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle());
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 50F));
        tlpConnRow2.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 76F));
        tlpConnRow2.Controls.Add(lblProtocol, 0, 0);
        tlpConnRow2.Controls.Add(flpProtocol, 1, 0);
        tlpConnRow2.Controls.Add(lblReceiveHost, 3, 0);
        tlpConnRow2.Controls.Add(pnlReceiveHostBox, 4, 0);
        tlpConnRow2.Controls.Add(pnlReceivePortBox, 6, 0);
        tlpConnRow2.Controls.Add(lblSmtpHost, 8, 0);
        tlpConnRow2.Controls.Add(pnlSmtpHostBox, 9, 0);
        tlpConnRow2.Controls.Add(pnlSmtpPortBox, 10, 0);
        tlpConnRow2.Dock = DockStyle.Top;
        tlpConnRow2.Location = new Point(18, 86);
        tlpConnRow2.Name = "tlpConnRow2";
        tlpConnRow2.RowCount = 1;
        tlpConnRow2.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpConnRow2.Size = new Size(1048, 46);
        tlpConnRow2.TabIndex = 2;
        // 
        // lblProtocol
        // 
        lblProtocol.Anchor = AnchorStyles.Left;
        lblProtocol.AutoSize = true;
        lblProtocol.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblProtocol.ForeColor = Color.FromArgb(51, 65, 85);
        lblProtocol.Location = new Point(0, 12);
        lblProtocol.Margin = new Padding(0, 0, 8, 0);
        lblProtocol.Name = "lblProtocol";
        lblProtocol.Size = new Size(88, 21);
        lblProtocol.TabIndex = 0;
        lblProtocol.Text = "Giao thức:";
        // 
        // flpProtocol
        // 
        flpProtocol.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        flpProtocol.BackColor = Color.White;
        flpProtocol.Controls.Add(radImap);
        flpProtocol.Controls.Add(radPop3);
        flpProtocol.Location = new Point(96, 9);
        flpProtocol.Margin = new Padding(0, 7, 0, 6);
        flpProtocol.Name = "flpProtocol";
        flpProtocol.Size = new Size(152, 28);
        flpProtocol.TabIndex = 1;
        flpProtocol.WrapContents = false;
        // 
        // radImap
        // 
        radImap.AutoSize = true;
        radImap.Checked = true;
        radImap.Cursor = Cursors.Hand;
        radImap.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        radImap.ForeColor = Color.FromArgb(30, 27, 75);
        radImap.Location = new Point(0, 3);
        radImap.Margin = new Padding(0, 3, 14, 0);
        radImap.Name = "radImap";
        radImap.Size = new Size(72, 25);
        radImap.TabIndex = 0;
        radImap.TabStop = true;
        radImap.Text = "IMAP";
        radImap.UseVisualStyleBackColor = true;
        radImap.CheckedChanged += ProtocolRadio_CheckedChanged;
        // 
        // radPop3
        // 
        radPop3.AutoSize = true;
        radPop3.Cursor = Cursors.Hand;
        radPop3.Font = new Font("Segoe UI", 9.5F);
        radPop3.ForeColor = Color.FromArgb(71, 85, 105);
        radPop3.Location = new Point(86, 3);
        radPop3.Margin = new Padding(0, 3, 0, 0);
        radPop3.Name = "radPop3";
        radPop3.Size = new Size(70, 25);
        radPop3.TabIndex = 1;
        radPop3.Text = "POP3";
        radPop3.UseVisualStyleBackColor = true;
        radPop3.CheckedChanged += ProtocolRadio_CheckedChanged;
        // 
        // lblReceiveHost
        // 
        lblReceiveHost.Anchor = AnchorStyles.Left;
        lblReceiveHost.AutoSize = true;
        lblReceiveHost.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblReceiveHost.ForeColor = Color.FromArgb(51, 65, 85);
        lblReceiveHost.Location = new Point(262, 12);
        lblReceiveHost.Margin = new Padding(0, 0, 8, 0);
        lblReceiveHost.Name = "lblReceiveHost";
        lblReceiveHost.Size = new Size(56, 21);
        lblReceiveHost.TabIndex = 2;
        lblReceiveHost.Text = "Nhận:";
        // 
        // pnlReceiveHostBox
        // 
        pnlReceiveHostBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlReceiveHostBox.BackColor = Color.White;
        pnlReceiveHostBox.Controls.Add(txtReceiveHost);
        pnlReceiveHostBox.Location = new Point(326, 5);
        pnlReceiveHostBox.Margin = new Padding(0, 4, 0, 4);
        pnlReceiveHostBox.Name = "pnlReceiveHostBox";
        pnlReceiveHostBox.Padding = new Padding(12, 7, 12, 6);
        pnlReceiveHostBox.Size = new Size(243, 36);
        pnlReceiveHostBox.TabIndex = 3;
        // 
        // txtReceiveHost
        // 
        txtReceiveHost.BackColor = Color.FromArgb(248, 251, 255);
        txtReceiveHost.BorderStyle = BorderStyle.None;
        txtReceiveHost.Font = new Font("Segoe UI", 9.5F);
        txtReceiveHost.ForeColor = Color.FromArgb(30, 27, 75);
        txtReceiveHost.Location = new Point(12, 9);
        txtReceiveHost.Name = "txtReceiveHost";
        txtReceiveHost.Size = new Size(200, 22);
        txtReceiveHost.TabIndex = 0;
        txtReceiveHost.Text = "imap.gmail.com";
        // 
        // pnlReceivePortBox
        // 
        pnlReceivePortBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlReceivePortBox.BackColor = Color.White;
        pnlReceivePortBox.Controls.Add(txtReceivePort);
        pnlReceivePortBox.Location = new Point(575, 5);
        pnlReceivePortBox.Margin = new Padding(0, 4, 0, 4);
        pnlReceivePortBox.Name = "pnlReceivePortBox";
        pnlReceivePortBox.Padding = new Padding(8, 7, 8, 6);
        pnlReceivePortBox.Size = new Size(70, 36);
        pnlReceivePortBox.TabIndex = 4;
        // 
        // txtReceivePort
        // 
        txtReceivePort.BackColor = Color.FromArgb(248, 251, 255);
        txtReceivePort.BorderStyle = BorderStyle.None;
        txtReceivePort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        txtReceivePort.ForeColor = Color.FromArgb(30, 27, 75);
        txtReceivePort.Location = new Point(8, 9);
        txtReceivePort.Name = "txtReceivePort";
        txtReceivePort.Size = new Size(52, 22);
        txtReceivePort.TabIndex = 0;
        txtReceivePort.Text = "993";
        txtReceivePort.TextAlign = HorizontalAlignment.Center;
        // 
        // lblSmtpHost
        // 
        lblSmtpHost.Anchor = AnchorStyles.Left;
        lblSmtpHost.AutoSize = true;
        lblSmtpHost.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSmtpHost.ForeColor = Color.FromArgb(51, 65, 85);
        lblSmtpHost.Location = new Point(663, 12);
        lblSmtpHost.Margin = new Padding(0, 0, 8, 0);
        lblSmtpHost.Name = "lblSmtpHost";
        lblSmtpHost.Size = new Size(57, 21);
        lblSmtpHost.TabIndex = 5;
        lblSmtpHost.Text = "SMTP:";
        // 
        // pnlSmtpHostBox
        // 
        pnlSmtpHostBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlSmtpHostBox.BackColor = Color.White;
        pnlSmtpHostBox.Controls.Add(txtSmtpHost);
        pnlSmtpHostBox.Location = new Point(728, 5);
        pnlSmtpHostBox.Margin = new Padding(0, 4, 0, 4);
        pnlSmtpHostBox.Name = "pnlSmtpHostBox";
        pnlSmtpHostBox.Padding = new Padding(12, 7, 12, 6);
        pnlSmtpHostBox.Size = new Size(243, 36);
        pnlSmtpHostBox.TabIndex = 6;
        // 
        // txtSmtpHost
        // 
        txtSmtpHost.BackColor = Color.FromArgb(248, 251, 255);
        txtSmtpHost.BorderStyle = BorderStyle.None;
        txtSmtpHost.Font = new Font("Segoe UI", 9.5F);
        txtSmtpHost.ForeColor = Color.FromArgb(30, 27, 75);
        txtSmtpHost.Location = new Point(12, 9);
        txtSmtpHost.Name = "txtSmtpHost";
        txtSmtpHost.Size = new Size(200, 22);
        txtSmtpHost.TabIndex = 0;
        txtSmtpHost.Text = "smtp.gmail.com";
        // 
        // pnlSmtpPortBox
        // 
        pnlSmtpPortBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlSmtpPortBox.BackColor = Color.White;
        pnlSmtpPortBox.Controls.Add(txtSmtpPort);
        pnlSmtpPortBox.Location = new Point(977, 5);
        pnlSmtpPortBox.Margin = new Padding(6, 4, 0, 4);
        pnlSmtpPortBox.Name = "pnlSmtpPortBox";
        pnlSmtpPortBox.Padding = new Padding(8, 7, 8, 6);
        pnlSmtpPortBox.Size = new Size(71, 36);
        pnlSmtpPortBox.TabIndex = 7;
        // 
        // txtSmtpPort
        // 
        txtSmtpPort.BackColor = Color.FromArgb(248, 251, 255);
        txtSmtpPort.BorderStyle = BorderStyle.None;
        txtSmtpPort.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        txtSmtpPort.ForeColor = Color.FromArgb(30, 27, 75);
        txtSmtpPort.Location = new Point(8, 9);
        txtSmtpPort.Name = "txtSmtpPort";
        txtSmtpPort.Size = new Size(52, 22);
        txtSmtpPort.TabIndex = 0;
        txtSmtpPort.Text = "587";
        txtSmtpPort.TextAlign = HorizontalAlignment.Center;
        // 
        // tlpConnRow1
        // 
        tlpConnRow1.BackColor = Color.White;
        tlpConnRow1.ColumnCount = 8;
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle());
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 46F));
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14F));
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle());
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 54F));
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 14F));
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 124F));
        tlpConnRow1.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 114F));
        tlpConnRow1.Controls.Add(lblEmail, 0, 0);
        tlpConnRow1.Controls.Add(pnlEmailBox, 1, 0);
        tlpConnRow1.Controls.Add(lblAppPassword, 3, 0);
        tlpConnRow1.Controls.Add(pnlPasswordBox, 4, 0);
        tlpConnRow1.Controls.Add(btnSignIn, 6, 0);
        tlpConnRow1.Controls.Add(btnSignOut, 7, 0);
        tlpConnRow1.Dock = DockStyle.Top;
        tlpConnRow1.Location = new Point(18, 40);
        tlpConnRow1.Name = "tlpConnRow1";
        tlpConnRow1.RowCount = 1;
        tlpConnRow1.RowStyles.Add(new RowStyle(SizeType.Percent, 100F));
        tlpConnRow1.Size = new Size(1048, 46);
        tlpConnRow1.TabIndex = 1;
        // 
        // lblEmail
        // 
        lblEmail.Anchor = AnchorStyles.Left;
        lblEmail.AutoSize = true;
        lblEmail.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblEmail.ForeColor = Color.FromArgb(51, 65, 85);
        lblEmail.Location = new Point(0, 12);
        lblEmail.Margin = new Padding(0, 0, 8, 0);
        lblEmail.Name = "lblEmail";
        lblEmail.Size = new Size(57, 21);
        lblEmail.TabIndex = 0;
        lblEmail.Text = "Email:";
        // 
        // pnlEmailBox
        // 
        pnlEmailBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlEmailBox.BackColor = Color.White;
        pnlEmailBox.Controls.Add(txtEmail);
        pnlEmailBox.Location = new Point(65, 5);
        pnlEmailBox.Margin = new Padding(0, 4, 0, 4);
        pnlEmailBox.Name = "pnlEmailBox";
        pnlEmailBox.Padding = new Padding(12, 7, 12, 6);
        pnlEmailBox.Size = new Size(270, 36);
        pnlEmailBox.TabIndex = 1;
        // 
        // txtEmail
        // 
        txtEmail.BackColor = Color.FromArgb(248, 251, 255);
        txtEmail.BorderStyle = BorderStyle.None;
        txtEmail.Font = new Font("Segoe UI", 9.5F);
        txtEmail.ForeColor = Color.FromArgb(30, 27, 75);
        txtEmail.Location = new Point(12, 9);
        txtEmail.Name = "txtEmail";
        txtEmail.PlaceholderText = "sinhvien@gmail.com";
        txtEmail.Size = new Size(260, 22);
        txtEmail.TabIndex = 0;
        // 
        // lblAppPassword
        // 
        lblAppPassword.Anchor = AnchorStyles.Left;
        lblAppPassword.AutoSize = true;
        lblAppPassword.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblAppPassword.ForeColor = Color.FromArgb(51, 65, 85);
        lblAppPassword.Location = new Point(349, 12);
        lblAppPassword.Margin = new Padding(0, 0, 8, 0);
        lblAppPassword.Name = "lblAppPassword";
        lblAppPassword.Size = new Size(121, 21);
        lblAppPassword.TabIndex = 2;
        lblAppPassword.Text = "App Password:";
        // 
        // pnlPasswordBox
        // 
        pnlPasswordBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlPasswordBox.BackColor = Color.White;
        pnlPasswordBox.Controls.Add(txtAppPassword);
        pnlPasswordBox.Controls.Add(btnTogglePassword);
        pnlPasswordBox.Location = new Point(478, 5);
        pnlPasswordBox.Margin = new Padding(0, 4, 0, 4);
        pnlPasswordBox.Name = "pnlPasswordBox";
        pnlPasswordBox.Padding = new Padding(12, 6, 8, 6);
        pnlPasswordBox.Size = new Size(317, 36);
        pnlPasswordBox.TabIndex = 3;
        // 
        // txtAppPassword
        // 
        txtAppPassword.BackColor = Color.FromArgb(248, 251, 255);
        txtAppPassword.BorderStyle = BorderStyle.None;
        txtAppPassword.Font = new Font("Segoe UI", 9.5F);
        txtAppPassword.ForeColor = Color.FromArgb(30, 27, 75);
        txtAppPassword.Location = new Point(12, 9);
        txtAppPassword.Name = "txtAppPassword";
        txtAppPassword.PlaceholderText = "App Password (16 ký tự)";
        txtAppPassword.Size = new Size(260, 22);
        txtAppPassword.TabIndex = 0;
        txtAppPassword.UseSystemPasswordChar = true;
        // 
        // btnTogglePassword
        // 
        btnTogglePassword.AutoSize = true;
        btnTogglePassword.BackColor = Color.FromArgb(248, 251, 255);
        btnTogglePassword.Cursor = Cursors.Hand;
        btnTogglePassword.Dock = DockStyle.Right;
        btnTogglePassword.FlatAppearance.BorderSize = 0;
        btnTogglePassword.FlatAppearance.MouseDownBackColor = Color.Transparent;
        btnTogglePassword.FlatAppearance.MouseOverBackColor = Color.Transparent;
        btnTogglePassword.FlatStyle = FlatStyle.Flat;
        btnTogglePassword.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        btnTogglePassword.ForeColor = Color.FromArgb(108, 60, 233);
        btnTogglePassword.Location = new Point(258, 6);
        btnTogglePassword.Name = "btnTogglePassword";
        btnTogglePassword.Size = new Size(51, 24);
        btnTogglePassword.TabIndex = 1;
        btnTogglePassword.TabStop = false;
        btnTogglePassword.Text = "Hiện";
        btnTogglePassword.Click += btnTogglePassword_Click;
        btnTogglePassword.UseVisualStyleBackColor = false;
        // 
        // btnSignIn
        // 
        btnSignIn.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnSignIn.BackColor = Color.White;
        btnSignIn.Cursor = Cursors.Hand;
        btnSignIn.FlatAppearance.BorderSize = 0;
        btnSignIn.FlatStyle = FlatStyle.Flat;
        btnSignIn.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        btnSignIn.ForeColor = Color.White;
        btnSignIn.Location = new Point(809, 4);
        btnSignIn.Margin = new Padding(0, 3, 10, 3);
        btnSignIn.Name = "btnSignIn";
        btnSignIn.Size = new Size(114, 38);
        btnSignIn.TabIndex = 4;
        btnSignIn.Text = "Đăng nhập";
        btnSignIn.UseVisualStyleBackColor = false;
        btnSignIn.Click += btnSignIn_Click;
        // 
        // btnSignOut
        // 
        btnSignOut.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        btnSignOut.BackColor = Color.White;
        btnSignOut.Cursor = Cursors.Hand;
        btnSignOut.FlatAppearance.BorderSize = 0;
        btnSignOut.FlatStyle = FlatStyle.Flat;
        btnSignOut.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        btnSignOut.ForeColor = Color.White;
        btnSignOut.Location = new Point(933, 4);
        btnSignOut.Margin = new Padding(0, 3, 0, 3);
        btnSignOut.Name = "btnSignOut";
        btnSignOut.Size = new Size(115, 38);
        btnSignOut.TabIndex = 5;
        btnSignOut.Text = "Đăng xuất";
        btnSignOut.UseVisualStyleBackColor = false;
        btnSignOut.Click += btnSignOut_Click;
        // 
        // pnlConnHeader
        // 
        pnlConnHeader.BackColor = Color.White;
        pnlConnHeader.Controls.Add(lblConnHelper);
        pnlConnHeader.Controls.Add(lblConnTitle);
        pnlConnHeader.Dock = DockStyle.Top;
        pnlConnHeader.Location = new Point(18, 12);
        pnlConnHeader.Name = "pnlConnHeader";
        pnlConnHeader.Size = new Size(1048, 28);
        pnlConnHeader.TabIndex = 0;
        // 
        // lblConnHelper
        // 
        lblConnHelper.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblConnHelper.AutoSize = true;
        lblConnHelper.Font = new Font("Segoe UI", 8.75F, FontStyle.Bold);
        lblConnHelper.ForeColor = Color.FromArgb(124, 96, 190);
        lblConnHelper.Location = new Point(880, 5);
        lblConnHelper.Name = "lblConnHelper";
        lblConnHelper.Size = new Size(199, 20);
        lblConnHelper.TabIndex = 1;
        lblConnHelper.Text = "Gmail · IMAP · SMTP";
        // 
        // lblConnTitle
        // 
        lblConnTitle.AutoSize = true;
        lblConnTitle.Font = new Font("Segoe UI Black", 10.5F, FontStyle.Bold);
        lblConnTitle.ForeColor = Color.FromArgb(59, 32, 122);
        lblConnTitle.Location = new Point(0, 2);
        lblConnTitle.Name = "lblConnTitle";
        lblConnTitle.Size = new Size(182, 25);
        lblConnTitle.TabIndex = 0;
        lblConnTitle.Text = "Kết nối Mail Server";
        // 
        // MainForm
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(238, 245, 255);
        ClientSize = new Size(1120, 720);
        Controls.Add(pnlMainContainer);
        Controls.Add(pnlStatusBar);
        Controls.Add(pnlHeroBanner);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(960, 620);
        Name = "MainForm";
        StartPosition = FormStartPosition.CenterScreen;
        Text = "NT106 Mail Quest — Hộp thư đến";
        pnlHeroBanner.ResumeLayout(false);
        pnlHeroBanner.PerformLayout();
        pnlStatusBar.ResumeLayout(false);
        pnlStatusBar.PerformLayout();
        pnlMainContainer.ResumeLayout(false);
        pnlMailListCard.ResumeLayout(false);
        pnlListHost.ResumeLayout(false);
        pnlListHint.ResumeLayout(false);
        pnlToolbarCard.ResumeLayout(false);
        pnlToolbarCard.PerformLayout();
        pnlMailLimitGroup.ResumeLayout(false);
        pnlMailLimitGroup.PerformLayout();
        ((System.ComponentModel.ISupportInitialize)nudMailLimit).EndInit();
        pnlConnectionCard.ResumeLayout(false);
        tlpConnRow2.ResumeLayout(false);
        tlpConnRow2.PerformLayout();
        flpProtocol.ResumeLayout(false);
        flpProtocol.PerformLayout();
        pnlReceiveHostBox.ResumeLayout(false);
        pnlReceiveHostBox.PerformLayout();
        pnlReceivePortBox.ResumeLayout(false);
        pnlReceivePortBox.PerformLayout();
        pnlSmtpHostBox.ResumeLayout(false);
        pnlSmtpHostBox.PerformLayout();
        pnlSmtpPortBox.ResumeLayout(false);
        pnlSmtpPortBox.PerformLayout();
        tlpConnRow1.ResumeLayout(false);
        tlpConnRow1.PerformLayout();
        pnlEmailBox.ResumeLayout(false);
        pnlEmailBox.PerformLayout();
        pnlPasswordBox.ResumeLayout(false);
        pnlPasswordBox.PerformLayout();
        pnlConnHeader.ResumeLayout(false);
        pnlConnHeader.PerformLayout();
        ResumeLayout(false);
    }

    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeroBanner = null!;
    private Panel pnlHeroMascot = null!;
    private Label lblHeroTitle = null!;
    private Label lblHeroSubtitle = null!;
    private Label lblUnreadBadge = null!;
    private Label lblProtocolBadge = null!;

    private Panel pnlStatusBar = null!;
    private Panel pnlStatusDot = null!;
    private Label lblStatus = null!;
    private Panel pnlProgressBar = null!;

    private Panel pnlMainContainer = null!;

    private Panel pnlConnectionCard = null!;
    private Panel pnlConnHeader = null!;
    private Label lblConnTitle = null!;
    private Label lblConnHelper = null!;

    private TableLayoutPanel tlpConnRow1 = null!;
    private Label lblEmail = null!;
    private Panel pnlEmailBox = null!;
    private TextBox txtEmail = null!;
    private Label lblAppPassword = null!;
    private Panel pnlPasswordBox = null!;
    private TextBox txtAppPassword = null!;
    private Button btnTogglePassword = null!;
    private Button btnSignIn = null!;
    private Button btnSignOut = null!;

    private TableLayoutPanel tlpConnRow2 = null!;
    private Label lblProtocol = null!;
    private FlowLayoutPanel flpProtocol = null!;
    private RadioButton radImap = null!;
    private RadioButton radPop3 = null!;
    private Label lblReceiveHost = null!;
    private Panel pnlReceiveHostBox = null!;
    private TextBox txtReceiveHost = null!;
    private Panel pnlReceivePortBox = null!;
    private TextBox txtReceivePort = null!;
    private Label lblSmtpHost = null!;
    private Panel pnlSmtpHostBox = null!;
    private TextBox txtSmtpHost = null!;
    private Panel pnlSmtpPortBox = null!;
    private TextBox txtSmtpPort = null!;

    private Panel pnlSpacer1 = null!;

    private Panel pnlToolbarCard = null!;
    private Button btnCompose = null!;
    private Button btnRefresh = null!;
    private CheckBox chkOnlyUnread = null!;
    private Panel pnlMailLimitGroup = null!;
    private Label lblMailLimit = null!;
    private NumericUpDown nudMailLimit = null!;

    private Panel pnlSpacer2 = null!;

    private Panel pnlMailListCard = null!;
    private Panel pnlListHost = null!;
    private ListView lvEmails = null!;
    private ColumnHeader colStt = null!;
    private ColumnHeader colFrom = null!;
    private ColumnHeader colSubject = null!;
    private ColumnHeader colDate = null!;
    private ImageList ilRowHeight = null!;
    private Panel pnlListHint = null!;
    private Label lblListHint = null!;
}
