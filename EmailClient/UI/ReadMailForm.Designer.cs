#nullable enable

namespace EmailClient;

partial class ReadMailForm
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
        pnlHeroIcon = new Panel();
        lblHeroTitle = new Label();
        lblFormatBadge = new Label();

        pnlContainer = new Panel();

        pnlHeaderCard = new Panel();
        pnlSenderAvatar = new Panel();
        pnlHeaderInfo = new Panel();
        lblSubject = new Label();
        lblFrom = new Label();
        lblTo = new Label();
        lblDate = new Label();
        pnlReplyAction = new Panel();
        btnReply = new Button();

        pnlSpacerAfterHeader = new Panel();

        pnlAttachmentCard = new Panel();
        lblAttachmentsTitle = new Label();
        flpAttachments = new FlowLayoutPanel();

        pnlSpacerAfterAttachments = new Panel();

        pnlBodyCard = new Panel();
        wbHtmlBody = new WebBrowser();
        rtbTextBody = new RichTextBox();

        pnlHeroBanner.SuspendLayout();
        pnlContainer.SuspendLayout();
        pnlHeaderCard.SuspendLayout();
        pnlHeaderInfo.SuspendLayout();
        pnlReplyAction.SuspendLayout();
        pnlAttachmentCard.SuspendLayout();
        pnlBodyCard.SuspendLayout();
        SuspendLayout();

        // 
        // pnlHeroBanner
        // 
        pnlHeroBanner.BackColor = Color.FromArgb(108, 60, 233);
        pnlHeroBanner.Controls.Add(lblFormatBadge);
        pnlHeroBanner.Controls.Add(lblHeroTitle);
        pnlHeroBanner.Controls.Add(pnlHeroIcon);
        pnlHeroBanner.Dock = DockStyle.Top;
        pnlHeroBanner.Location = new Point(0, 0);
        pnlHeroBanner.Name = "pnlHeroBanner";
        pnlHeroBanner.Size = new Size(920, 54);
        pnlHeroBanner.TabIndex = 0;
        // 
        // pnlHeroIcon
        // 
        pnlHeroIcon.BackColor = Color.Transparent;
        pnlHeroIcon.Location = new Point(18, 9);
        pnlHeroIcon.Name = "pnlHeroIcon";
        pnlHeroIcon.Size = new Size(38, 34);
        pnlHeroIcon.TabIndex = 0;
        // 
        // lblHeroTitle
        // 
        lblHeroTitle.AutoSize = true;
        lblHeroTitle.BackColor = Color.Transparent;
        lblHeroTitle.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold, GraphicsUnit.Point);
        lblHeroTitle.ForeColor = Color.White;
        lblHeroTitle.Location = new Point(62, 14);
        lblHeroTitle.Name = "lblHeroTitle";
        lblHeroTitle.Size = new Size(160, 21);
        lblHeroTitle.TabIndex = 1;
        lblHeroTitle.Text = "ĐỌC THƯ CHI TIẾT";
        // 
        // lblFormatBadge
        // 
        lblFormatBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblFormatBadge.BackColor = Color.Transparent;
        lblFormatBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblFormatBadge.ForeColor = Color.White;
        lblFormatBadge.Location = new Point(756, 11);
        lblFormatBadge.Name = "lblFormatBadge";
        lblFormatBadge.Size = new Size(146, 30);
        lblFormatBadge.TabIndex = 2;
        lblFormatBadge.Text = "ĐỊNH DẠNG HTML";
        lblFormatBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // pnlContainer
        // 
        pnlContainer.BackColor = Color.FromArgb(238, 245, 255);
        pnlContainer.Controls.Add(pnlBodyCard);
        pnlContainer.Controls.Add(pnlSpacerAfterAttachments);
        pnlContainer.Controls.Add(pnlAttachmentCard);
        pnlContainer.Controls.Add(pnlSpacerAfterHeader);
        pnlContainer.Controls.Add(pnlHeaderCard);
        pnlContainer.Dock = DockStyle.Fill;
        pnlContainer.Location = new Point(0, 54);
        pnlContainer.Name = "pnlContainer";
        pnlContainer.Padding = new Padding(18, 14, 18, 16);
        pnlContainer.Size = new Size(920, 606);
        pnlContainer.TabIndex = 1;
        // 
        // pnlHeaderCard
        // 
        pnlHeaderCard.BackColor = Color.Transparent;
        pnlHeaderCard.Controls.Add(pnlHeaderInfo);
        pnlHeaderCard.Controls.Add(pnlSenderAvatar);
        pnlHeaderCard.Controls.Add(pnlReplyAction);
        pnlHeaderCard.Dock = DockStyle.Top;
        pnlHeaderCard.Location = new Point(18, 14);
        pnlHeaderCard.Name = "pnlHeaderCard";
        pnlHeaderCard.Padding = new Padding(18, 14, 18, 18);
        pnlHeaderCard.Size = new Size(884, 138);
        pnlHeaderCard.TabIndex = 0;
        // 
        // pnlSenderAvatar
        // 
        pnlSenderAvatar.BackColor = Color.White;
        pnlSenderAvatar.Dock = DockStyle.Left;
        pnlSenderAvatar.Location = new Point(18, 14);
        pnlSenderAvatar.Name = "pnlSenderAvatar";
        pnlSenderAvatar.Size = new Size(60, 106);
        pnlSenderAvatar.TabIndex = 0;
        // 
        // pnlHeaderInfo
        // 
        pnlHeaderInfo.BackColor = Color.White;
        pnlHeaderInfo.Controls.Add(lblDate);
        pnlHeaderInfo.Controls.Add(lblTo);
        pnlHeaderInfo.Controls.Add(lblFrom);
        pnlHeaderInfo.Controls.Add(lblSubject);
        pnlHeaderInfo.Dock = DockStyle.Fill;
        pnlHeaderInfo.Location = new Point(78, 14);
        pnlHeaderInfo.Name = "pnlHeaderInfo";
        pnlHeaderInfo.Padding = new Padding(0, 0, 14, 0);
        pnlHeaderInfo.Size = new Size(626, 106);
        pnlHeaderInfo.TabIndex = 1;
        // 
        // lblSubject
        // 
        lblSubject.AutoEllipsis = true;
        lblSubject.Dock = DockStyle.Top;
        lblSubject.Font = new Font("Segoe UI Black", 13.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblSubject.ForeColor = Color.FromArgb(30, 27, 75);
        lblSubject.Location = new Point(0, 0);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(612, 34);
        lblSubject.TabIndex = 0;
        lblSubject.Text = "Tiêu đề thư";
        lblSubject.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblFrom
        // 
        lblFrom.AutoEllipsis = true;
        lblFrom.Dock = DockStyle.Top;
        lblFrom.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        lblFrom.ForeColor = Color.FromArgb(51, 65, 85);
        lblFrom.Location = new Point(0, 34);
        lblFrom.Name = "lblFrom";
        lblFrom.Size = new Size(612, 24);
        lblFrom.TabIndex = 1;
        lblFrom.Text = "Từ: ...";
        lblFrom.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblTo
        // 
        lblTo.AutoEllipsis = true;
        lblTo.Dock = DockStyle.Top;
        lblTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        lblTo.ForeColor = Color.FromArgb(71, 85, 105);
        lblTo.Location = new Point(0, 58);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(612, 23);
        lblTo.TabIndex = 2;
        lblTo.Text = "Đến: ...";
        lblTo.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // lblDate
        // 
        lblDate.AutoEllipsis = true;
        lblDate.Dock = DockStyle.Top;
        lblDate.Font = new Font("Segoe UI", 9F, FontStyle.Bold, GraphicsUnit.Point);
        lblDate.ForeColor = Color.FromArgb(124, 96, 190);
        lblDate.Location = new Point(0, 81);
        lblDate.Name = "lblDate";
        lblDate.Size = new Size(612, 22);
        lblDate.TabIndex = 3;
        lblDate.Text = "Ngày: ...";
        lblDate.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlReplyAction
        // 
        pnlReplyAction.BackColor = Color.White;
        pnlReplyAction.Controls.Add(btnReply);
        pnlReplyAction.Dock = DockStyle.Right;
        pnlReplyAction.Location = new Point(704, 14);
        pnlReplyAction.Name = "pnlReplyAction";
        pnlReplyAction.Size = new Size(162, 106);
        pnlReplyAction.TabIndex = 2;
        // 
        // btnReply
        // 
        btnReply.BackColor = Color.White;
        btnReply.Cursor = Cursors.Hand;
        btnReply.FlatAppearance.BorderSize = 0;
        btnReply.FlatStyle = FlatStyle.Flat;
        btnReply.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold, GraphicsUnit.Point);
        btnReply.ForeColor = Color.White;
        btnReply.Location = new Point(2, 4);
        btnReply.Name = "btnReply";
        btnReply.Size = new Size(158, 42);
        btnReply.TabIndex = 0;
        btnReply.Text = "↩ Trả lời (Reply)";
        btnReply.UseVisualStyleBackColor = false;
        btnReply.Click += btnReply_Click;
        // 
        // pnlSpacerAfterHeader
        // 
        pnlSpacerAfterHeader.BackColor = Color.Transparent;
        pnlSpacerAfterHeader.Dock = DockStyle.Top;
        pnlSpacerAfterHeader.Location = new Point(18, 152);
        pnlSpacerAfterHeader.Name = "pnlSpacerAfterHeader";
        pnlSpacerAfterHeader.Size = new Size(884, 12);
        pnlSpacerAfterHeader.TabIndex = 1;
        // 
        // pnlAttachmentCard
        // 
        pnlAttachmentCard.BackColor = Color.Transparent;
        pnlAttachmentCard.Controls.Add(flpAttachments);
        pnlAttachmentCard.Controls.Add(lblAttachmentsTitle);
        pnlAttachmentCard.Dock = DockStyle.Top;
        pnlAttachmentCard.Location = new Point(18, 164);
        pnlAttachmentCard.Name = "pnlAttachmentCard";
        pnlAttachmentCard.Padding = new Padding(16, 10, 16, 14);
        pnlAttachmentCard.Size = new Size(884, 64);
        pnlAttachmentCard.TabIndex = 2;
        // 
        // lblAttachmentsTitle
        // 
        lblAttachmentsTitle.BackColor = Color.FromArgb(255, 251, 235);
        lblAttachmentsTitle.Dock = DockStyle.Left;
        lblAttachmentsTitle.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold, GraphicsUnit.Point);
        lblAttachmentsTitle.ForeColor = Color.FromArgb(124, 77, 0);
        lblAttachmentsTitle.Location = new Point(16, 10);
        lblAttachmentsTitle.Name = "lblAttachmentsTitle";
        lblAttachmentsTitle.Size = new Size(112, 40);
        lblAttachmentsTitle.TabIndex = 0;
        lblAttachmentsTitle.Text = "Tệp đính kèm:";
        lblAttachmentsTitle.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // flpAttachments
        // 
        flpAttachments.AutoScroll = true;
        flpAttachments.BackColor = Color.FromArgb(255, 251, 235);
        flpAttachments.Dock = DockStyle.Fill;
        flpAttachments.Location = new Point(128, 10);
        flpAttachments.Name = "flpAttachments";
        flpAttachments.Padding = new Padding(0, 2, 0, 0);
        flpAttachments.Size = new Size(740, 40);
        flpAttachments.TabIndex = 1;
        flpAttachments.WrapContents = false;
        // 
        // pnlSpacerAfterAttachments
        // 
        pnlSpacerAfterAttachments.BackColor = Color.Transparent;
        pnlSpacerAfterAttachments.Dock = DockStyle.Top;
        pnlSpacerAfterAttachments.Location = new Point(18, 228);
        pnlSpacerAfterAttachments.Name = "pnlSpacerAfterAttachments";
        pnlSpacerAfterAttachments.Size = new Size(884, 12);
        pnlSpacerAfterAttachments.TabIndex = 3;
        // 
        // pnlBodyCard
        // 
        pnlBodyCard.BackColor = Color.Transparent;
        pnlBodyCard.Controls.Add(wbHtmlBody);
        pnlBodyCard.Controls.Add(rtbTextBody);
        pnlBodyCard.Dock = DockStyle.Fill;
        pnlBodyCard.Location = new Point(18, 240);
        pnlBodyCard.Name = "pnlBodyCard";
        pnlBodyCard.Padding = new Padding(16, 14, 16, 18);
        pnlBodyCard.Size = new Size(884, 350);
        pnlBodyCard.TabIndex = 4;
        // 
        // wbHtmlBody
        // 
        wbHtmlBody.AllowWebBrowserDrop = false;
        wbHtmlBody.Dock = DockStyle.Fill;
        wbHtmlBody.Location = new Point(16, 14);
        wbHtmlBody.MinimumSize = new Size(20, 20);
        wbHtmlBody.Name = "wbHtmlBody";
        wbHtmlBody.ScriptErrorsSuppressed = true;
        wbHtmlBody.Size = new Size(852, 318);
        wbHtmlBody.TabIndex = 0;
        wbHtmlBody.Navigating += wbHtmlBody_Navigating;
        wbHtmlBody.NewWindow += wbHtmlBody_NewWindow;
        // 
        // rtbTextBody
        // 
        rtbTextBody.BackColor = Color.White;
        rtbTextBody.BorderStyle = BorderStyle.None;
        rtbTextBody.Dock = DockStyle.Fill;
        rtbTextBody.Font = new Font("Segoe UI", 10.5F, FontStyle.Regular, GraphicsUnit.Point);
        rtbTextBody.ForeColor = Color.FromArgb(30, 27, 75);
        rtbTextBody.Location = new Point(16, 14);
        rtbTextBody.Name = "rtbTextBody";
        rtbTextBody.ReadOnly = true;
        rtbTextBody.Size = new Size(852, 318);
        rtbTextBody.TabIndex = 1;
        rtbTextBody.Text = "";
        rtbTextBody.Visible = false;
        // 
        // ReadMailForm
        // 
        AutoScaleDimensions = new SizeF(96F, 96F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(238, 245, 255);
        ClientSize = new Size(920, 660);
        Controls.Add(pnlContainer);
        Controls.Add(pnlHeroBanner);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F, FontStyle.Regular, GraphicsUnit.Point);
        MinimumSize = new Size(720, 500);
        Name = "ReadMailForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Đọc thư";
        pnlHeroBanner.ResumeLayout(false);
        pnlHeroBanner.PerformLayout();
        pnlContainer.ResumeLayout(false);
        pnlHeaderCard.ResumeLayout(false);
        pnlHeaderInfo.ResumeLayout(false);
        pnlReplyAction.ResumeLayout(false);
        pnlAttachmentCard.ResumeLayout(false);
        pnlBodyCard.ResumeLayout(false);
        ResumeLayout(false);
    }

    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeroBanner = null!;
    private Panel pnlHeroIcon = null!;
    private Label lblHeroTitle = null!;
    private Label lblFormatBadge = null!;

    private Panel pnlContainer = null!;

    private Panel pnlHeaderCard = null!;
    private Panel pnlSenderAvatar = null!;
    private Panel pnlHeaderInfo = null!;
    private Label lblSubject = null!;
    private Label lblFrom = null!;
    private Label lblTo = null!;
    private Label lblDate = null!;
    private Panel pnlReplyAction = null!;
    private Button btnReply = null!;

    private Panel pnlSpacerAfterHeader = null!;

    private Panel pnlAttachmentCard = null!;
    private Label lblAttachmentsTitle = null!;
    private FlowLayoutPanel flpAttachments = null!;

    private Panel pnlSpacerAfterAttachments = null!;

    private Panel pnlBodyCard = null!;
    private WebBrowser wbHtmlBody = null!;
    private RichTextBox rtbTextBody = null!;
}
