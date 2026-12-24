#nullable enable

namespace EmailClient;

partial class ComposeMailForm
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
        lblModeBadge = new Label();
        lblHeroTitle = new Label();
        pnlHeroIcon = new Panel();
        pnlFooter = new Panel();
        lblComposeStatus = new Label();
        btnCancel = new Button();
        btnSend = new Button();
        pnlMainContainer = new Panel();
        pnlEditorCard = new Panel();
        pnlEditorHost = new Panel();
        lblBodyPlaceholder = new Label();
        txtBody = new TextBox();
        pnlSpacer2 = new Panel();
        pnlOptionsCard = new Panel();
        pnlSelectedFiles = new Panel();
        flpSelectedFiles = new FlowLayoutPanel();
        lblSelectedFiles = new Label();
        pnlOptionsRow = new Panel();
        btnInsertInlineImage = new Button();
        btnAttachFiles = new Button();
        chkIsHtml = new CheckBox();
        pnlSpacer1 = new Panel();
        pnlRecipientCard = new Panel();
        tlpRecipients = new TableLayoutPanel();
        lblTo = new Label();
        pnlToBox = new Panel();
        txtTo = new TextBox();
        lblSubject = new Label();
        pnlSubjectBox = new Panel();
        txtSubject = new TextBox();
        ofdAttachments = new OpenFileDialog();
        ofdInlineImage = new OpenFileDialog();
        components.Add(ofdAttachments);
        components.Add(ofdInlineImage);
        pnlHeroBanner.SuspendLayout();
        pnlFooter.SuspendLayout();
        pnlMainContainer.SuspendLayout();
        pnlEditorCard.SuspendLayout();
        pnlEditorHost.SuspendLayout();
        pnlOptionsCard.SuspendLayout();
        pnlSelectedFiles.SuspendLayout();
        pnlOptionsRow.SuspendLayout();
        pnlRecipientCard.SuspendLayout();
        tlpRecipients.SuspendLayout();
        pnlToBox.SuspendLayout();
        pnlSubjectBox.SuspendLayout();
        SuspendLayout();
        // 
        // pnlHeroBanner
        // 
        pnlHeroBanner.BackColor = Color.FromArgb(108, 60, 233);
        pnlHeroBanner.Controls.Add(lblModeBadge);
        pnlHeroBanner.Controls.Add(lblHeroTitle);
        pnlHeroBanner.Controls.Add(pnlHeroIcon);
        pnlHeroBanner.Dock = DockStyle.Top;
        pnlHeroBanner.Location = new Point(0, 0);
        pnlHeroBanner.Name = "pnlHeroBanner";
        pnlHeroBanner.Size = new Size(860, 54);
        pnlHeroBanner.TabIndex = 0;
        // 
        // lblModeBadge
        // 
        lblModeBadge.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        lblModeBadge.BackColor = Color.Transparent;
        lblModeBadge.Font = new Font("Segoe UI", 8.5F, FontStyle.Bold);
        lblModeBadge.ForeColor = Color.FromArgb(89, 58, 0);
        lblModeBadge.Location = new Point(700, 11);
        lblModeBadge.Name = "lblModeBadge";
        lblModeBadge.Size = new Size(142, 30);
        lblModeBadge.TabIndex = 2;
        lblModeBadge.Text = "VĂN BẢN THUẦN";
        lblModeBadge.TextAlign = ContentAlignment.MiddleCenter;
        // 
        // lblHeroTitle
        // 
        lblHeroTitle.AutoSize = true;
        lblHeroTitle.BackColor = Color.Transparent;
        lblHeroTitle.Font = new Font("Segoe UI Black", 12F, FontStyle.Bold);
        lblHeroTitle.ForeColor = Color.White;
        lblHeroTitle.Location = new Point(62, 14);
        lblHeroTitle.Name = "lblHeroTitle";
        lblHeroTitle.Size = new Size(169, 28);
        lblHeroTitle.TabIndex = 1;
        lblHeroTitle.Text = "SOẠN THƯ MỚI";
        // 
        // pnlHeroIcon
        // 
        pnlHeroIcon.BackColor = Color.Transparent;
        pnlHeroIcon.Location = new Point(18, 9);
        pnlHeroIcon.Name = "pnlHeroIcon";
        pnlHeroIcon.Size = new Size(38, 34);
        pnlHeroIcon.TabIndex = 0;
        // 
        // pnlFooter
        // 
        pnlFooter.BackColor = Color.FromArgb(238, 245, 255);
        pnlFooter.Controls.Add(lblComposeStatus);
        pnlFooter.Controls.Add(btnCancel);
        pnlFooter.Controls.Add(btnSend);
        pnlFooter.Dock = DockStyle.Bottom;
        pnlFooter.Location = new Point(0, 566);
        pnlFooter.Name = "pnlFooter";
        pnlFooter.Padding = new Padding(18, 0, 18, 14);
        pnlFooter.Size = new Size(860, 64);
        pnlFooter.TabIndex = 2;
        // 
        // lblComposeStatus
        // 
        lblComposeStatus.AutoSize = true;
        lblComposeStatus.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblComposeStatus.ForeColor = Color.FromArgb(124, 141, 174);
        lblComposeStatus.Location = new Point(18, 18);
        lblComposeStatus.Name = "lblComposeStatus";
        lblComposeStatus.Size = new Size(317, 20);
        lblComposeStatus.TabIndex = 0;
        lblComposeStatus.Text = "Hỗ trợ tiếng Việt có dấu (UTF-8 / RFC 2047)";
        // 
        // btnCancel
        // 
        btnCancel.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnCancel.BackColor = Color.FromArgb(238, 245, 255);
        btnCancel.Cursor = Cursors.Hand;
        btnCancel.DialogResult = DialogResult.Cancel;
        btnCancel.FlatAppearance.BorderSize = 0;
        btnCancel.FlatStyle = FlatStyle.Flat;
        btnCancel.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnCancel.ForeColor = Color.FromArgb(51, 65, 85);
        btnCancel.Location = new Point(586, 6);
        btnCancel.Name = "btnCancel";
        btnCancel.Size = new Size(112, 42);
        btnCancel.TabIndex = 1;
        btnCancel.Text = "Hủy";
        btnCancel.UseVisualStyleBackColor = false;
        // 
        // btnSend
        // 
        btnSend.Anchor = AnchorStyles.Top | AnchorStyles.Right;
        btnSend.BackColor = Color.FromArgb(238, 245, 255);
        btnSend.Cursor = Cursors.Hand;
        btnSend.FlatAppearance.BorderSize = 0;
        btnSend.FlatStyle = FlatStyle.Flat;
        btnSend.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        btnSend.ForeColor = Color.White;
        btnSend.Location = new Point(708, 6);
        btnSend.Name = "btnSend";
        btnSend.Size = new Size(134, 42);
        btnSend.TabIndex = 2;
        btnSend.Text = "Gửi thư";
        btnSend.UseVisualStyleBackColor = false;
        btnSend.Click += btnSend_Click;
        // 
        // pnlMainContainer
        // 
        pnlMainContainer.BackColor = Color.FromArgb(238, 245, 255);
        pnlMainContainer.Controls.Add(pnlEditorCard);
        pnlMainContainer.Controls.Add(pnlSpacer2);
        pnlMainContainer.Controls.Add(pnlOptionsCard);
        pnlMainContainer.Controls.Add(pnlSpacer1);
        pnlMainContainer.Controls.Add(pnlRecipientCard);
        pnlMainContainer.Dock = DockStyle.Fill;
        pnlMainContainer.Location = new Point(0, 54);
        pnlMainContainer.Name = "pnlMainContainer";
        pnlMainContainer.Padding = new Padding(18, 14, 18, 10);
        pnlMainContainer.Size = new Size(860, 512);
        pnlMainContainer.TabIndex = 1;
        // 
        // pnlEditorCard
        // 
        pnlEditorCard.BackColor = Color.Transparent;
        pnlEditorCard.Controls.Add(pnlEditorHost);
        pnlEditorCard.Dock = DockStyle.Fill;
        pnlEditorCard.Location = new Point(18, 270);
        pnlEditorCard.Name = "pnlEditorCard";
        pnlEditorCard.Padding = new Padding(16, 14, 16, 18);
        pnlEditorCard.Size = new Size(824, 232);
        pnlEditorCard.TabIndex = 4;
        // 
        // pnlEditorHost
        // 
        pnlEditorHost.BackColor = Color.White;
        pnlEditorHost.Controls.Add(lblBodyPlaceholder);
        pnlEditorHost.Controls.Add(txtBody);
        pnlEditorHost.Dock = DockStyle.Fill;
        pnlEditorHost.Location = new Point(16, 14);
        pnlEditorHost.Name = "pnlEditorHost";
        pnlEditorHost.Size = new Size(792, 200);
        pnlEditorHost.TabIndex = 0;
        // 
        // lblBodyPlaceholder
        // 
        lblBodyPlaceholder.AutoSize = true;
        lblBodyPlaceholder.BackColor = Color.White;
        lblBodyPlaceholder.Cursor = Cursors.IBeam;
        lblBodyPlaceholder.Font = new Font("Segoe UI", 10F);
        lblBodyPlaceholder.ForeColor = Color.FromArgb(148, 163, 184);
        lblBodyPlaceholder.Location = new Point(2, 2);
        lblBodyPlaceholder.Name = "lblBodyPlaceholder";
        lblBodyPlaceholder.Size = new Size(590, 23);
        lblBodyPlaceholder.TabIndex = 1;
        lblBodyPlaceholder.Text = "Nhập nội dung thư (hỗ trợ gõ tiếng Việt có dấu hoặc dán đoạn mã HTML)...";
        // 
        // txtBody
        // 
        txtBody.AcceptsReturn = true;
        txtBody.AcceptsTab = true;
        txtBody.BackColor = Color.White;
        txtBody.BorderStyle = BorderStyle.None;
        txtBody.Dock = DockStyle.Fill;
        txtBody.Font = new Font("Segoe UI", 10.5F);
        txtBody.ForeColor = Color.FromArgb(30, 27, 75);
        txtBody.Location = new Point(0, 0);
        txtBody.Multiline = true;
        txtBody.Name = "txtBody";
        txtBody.ScrollBars = ScrollBars.Vertical;
        txtBody.Size = new Size(792, 200);
        txtBody.TabIndex = 0;
        // 
        // pnlSpacer2
        // 
        pnlSpacer2.BackColor = Color.Transparent;
        pnlSpacer2.Dock = DockStyle.Top;
        pnlSpacer2.Location = new Point(18, 258);
        pnlSpacer2.Name = "pnlSpacer2";
        pnlSpacer2.Size = new Size(824, 12);
        pnlSpacer2.TabIndex = 3;
        // 
        // pnlOptionsCard
        // 
        pnlOptionsCard.BackColor = Color.Transparent;
        pnlOptionsCard.Controls.Add(pnlSelectedFiles);
        pnlOptionsCard.Controls.Add(pnlOptionsRow);
        pnlOptionsCard.Dock = DockStyle.Top;
        pnlOptionsCard.Location = new Point(18, 140);
        pnlOptionsCard.Name = "pnlOptionsCard";
        pnlOptionsCard.Padding = new Padding(3, 3, 3, 7);
        pnlOptionsCard.Size = new Size(824, 118);
        pnlOptionsCard.TabIndex = 2;
        // 
        // pnlSelectedFiles
        // 
        pnlSelectedFiles.BackColor = Color.FromArgb(245, 248, 255);
        pnlSelectedFiles.Controls.Add(flpSelectedFiles);
        pnlSelectedFiles.Controls.Add(lblSelectedFiles);
        pnlSelectedFiles.Dock = DockStyle.Fill;
        pnlSelectedFiles.Location = new Point(3, 61);
        pnlSelectedFiles.Name = "pnlSelectedFiles";
        pnlSelectedFiles.Padding = new Padding(16, 8, 16, 8);
        pnlSelectedFiles.Size = new Size(818, 50);
        pnlSelectedFiles.TabIndex = 1;
        // 
        // flpSelectedFiles
        // 
        flpSelectedFiles.AutoScroll = true;
        flpSelectedFiles.BackColor = Color.FromArgb(245, 248, 255);
        flpSelectedFiles.Dock = DockStyle.Fill;
        flpSelectedFiles.Location = new Point(88, 8);
        flpSelectedFiles.Name = "flpSelectedFiles";
        flpSelectedFiles.Size = new Size(714, 34);
        flpSelectedFiles.TabIndex = 1;
        flpSelectedFiles.WrapContents = false;
        // 
        // lblSelectedFiles
        // 
        lblSelectedFiles.BackColor = Color.FromArgb(245, 248, 255);
        lblSelectedFiles.Dock = DockStyle.Left;
        lblSelectedFiles.Font = new Font("Segoe UI", 9F, FontStyle.Bold);
        lblSelectedFiles.ForeColor = Color.FromArgb(100, 116, 139);
        lblSelectedFiles.Location = new Point(16, 8);
        lblSelectedFiles.Name = "lblSelectedFiles";
        lblSelectedFiles.Size = new Size(72, 34);
        lblSelectedFiles.TabIndex = 0;
        lblSelectedFiles.Text = "Đã chọn:";
        lblSelectedFiles.TextAlign = ContentAlignment.MiddleLeft;
        // 
        // pnlOptionsRow
        // 
        pnlOptionsRow.BackColor = Color.White;
        pnlOptionsRow.Controls.Add(btnInsertInlineImage);
        pnlOptionsRow.Controls.Add(btnAttachFiles);
        pnlOptionsRow.Controls.Add(chkIsHtml);
        pnlOptionsRow.Dock = DockStyle.Top;
        pnlOptionsRow.Location = new Point(3, 3);
        pnlOptionsRow.Name = "pnlOptionsRow";
        pnlOptionsRow.Padding = new Padding(14, 8, 14, 8);
        pnlOptionsRow.Size = new Size(818, 58);
        pnlOptionsRow.TabIndex = 0;
        // 
        // btnInsertInlineImage
        // 
        btnInsertInlineImage.BackColor = Color.White;
        btnInsertInlineImage.Cursor = Cursors.Hand;
        btnInsertInlineImage.FlatAppearance.BorderSize = 0;
        btnInsertInlineImage.FlatStyle = FlatStyle.Flat;
        btnInsertInlineImage.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        btnInsertInlineImage.ForeColor = Color.White;
        btnInsertInlineImage.Location = new Point(332, 10);
        btnInsertInlineImage.Name = "btnInsertInlineImage";
        btnInsertInlineImage.Size = new Size(230, 38);
        btnInsertInlineImage.TabIndex = 2;
        btnInsertInlineImage.Text = "+ Chèn ảnh nội tuyến (cid:)";
        btnInsertInlineImage.UseVisualStyleBackColor = false;
        btnInsertInlineImage.Click += btnInsertInlineImage_Click;
        // 
        // btnAttachFiles
        // 
        btnAttachFiles.BackColor = Color.White;
        btnAttachFiles.Cursor = Cursors.Hand;
        btnAttachFiles.FlatAppearance.BorderSize = 0;
        btnAttachFiles.FlatStyle = FlatStyle.Flat;
        btnAttachFiles.Font = new Font("Segoe UI", 9.25F, FontStyle.Bold);
        btnAttachFiles.ForeColor = Color.FromArgb(51, 65, 85);
        btnAttachFiles.Location = new Point(164, 10);
        btnAttachFiles.Name = "btnAttachFiles";
        btnAttachFiles.Size = new Size(154, 38);
        btnAttachFiles.TabIndex = 1;
        btnAttachFiles.Text = "+ Đính kèm tệp";
        btnAttachFiles.UseVisualStyleBackColor = false;
        btnAttachFiles.Click += btnAttachFiles_Click;
        // 
        // chkIsHtml
        // 
        chkIsHtml.AutoSize = true;
        chkIsHtml.BackColor = Color.White;
        chkIsHtml.Cursor = Cursors.Hand;
        chkIsHtml.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        chkIsHtml.ForeColor = Color.FromArgb(30, 27, 75);
        chkIsHtml.Location = new Point(16, 18);
        chkIsHtml.Name = "chkIsHtml";
        chkIsHtml.Size = new Size(150, 25);
        chkIsHtml.TabIndex = 0;
        chkIsHtml.Text = "Gửi dạng HTML";
        chkIsHtml.UseVisualStyleBackColor = false;
        // 
        // pnlSpacer1
        // 
        pnlSpacer1.BackColor = Color.Transparent;
        pnlSpacer1.Dock = DockStyle.Top;
        pnlSpacer1.Location = new Point(18, 128);
        pnlSpacer1.Name = "pnlSpacer1";
        pnlSpacer1.Size = new Size(824, 12);
        pnlSpacer1.TabIndex = 1;
        // 
        // pnlRecipientCard
        // 
        pnlRecipientCard.BackColor = Color.Transparent;
        pnlRecipientCard.Controls.Add(tlpRecipients);
        pnlRecipientCard.Dock = DockStyle.Top;
        pnlRecipientCard.Location = new Point(18, 14);
        pnlRecipientCard.Name = "pnlRecipientCard";
        pnlRecipientCard.Padding = new Padding(16, 12, 16, 16);
        pnlRecipientCard.Size = new Size(824, 114);
        pnlRecipientCard.TabIndex = 0;
        // 
        // tlpRecipients
        // 
        tlpRecipients.BackColor = Color.White;
        tlpRecipients.ColumnCount = 2;
        tlpRecipients.ColumnStyles.Add(new ColumnStyle(SizeType.Absolute, 92F));
        tlpRecipients.ColumnStyles.Add(new ColumnStyle(SizeType.Percent, 100F));
        tlpRecipients.Controls.Add(lblTo, 0, 0);
        tlpRecipients.Controls.Add(pnlToBox, 1, 0);
        tlpRecipients.Controls.Add(lblSubject, 0, 1);
        tlpRecipients.Controls.Add(pnlSubjectBox, 1, 1);
        tlpRecipients.Dock = DockStyle.Fill;
        tlpRecipients.Location = new Point(16, 12);
        tlpRecipients.Name = "tlpRecipients";
        tlpRecipients.RowCount = 2;
        tlpRecipients.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpRecipients.RowStyles.Add(new RowStyle(SizeType.Percent, 50F));
        tlpRecipients.Size = new Size(792, 86);
        tlpRecipients.TabIndex = 0;
        // 
        // lblTo
        // 
        lblTo.Anchor = AnchorStyles.Left;
        lblTo.AutoSize = true;
        lblTo.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblTo.ForeColor = Color.FromArgb(51, 65, 85);
        lblTo.Location = new Point(0, 11);
        lblTo.Margin = new Padding(0);
        lblTo.Name = "lblTo";
        lblTo.Size = new Size(79, 21);
        lblTo.TabIndex = 0;
        lblTo.Text = "Đến (To):";
        // 
        // pnlToBox
        // 
        pnlToBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlToBox.BackColor = Color.White;
        pnlToBox.Controls.Add(txtTo);
        pnlToBox.Location = new Point(92, 3);
        pnlToBox.Margin = new Padding(0, 3, 0, 3);
        pnlToBox.Name = "pnlToBox";
        pnlToBox.Size = new Size(700, 36);
        pnlToBox.TabIndex = 1;
        // 
        // txtTo
        // 
        txtTo.BackColor = Color.FromArgb(248, 251, 255);
        txtTo.BorderStyle = BorderStyle.None;
        txtTo.Font = new Font("Segoe UI", 9.5F);
        txtTo.ForeColor = Color.FromArgb(30, 27, 75);
        txtTo.Location = new Point(12, 9);
        txtTo.Name = "txtTo";
        txtTo.PlaceholderText = "nguoinhan@example.com";
        txtTo.Size = new Size(668, 22);
        txtTo.TabIndex = 0;
        // 
        // lblSubject
        // 
        lblSubject.Anchor = AnchorStyles.Left;
        lblSubject.AutoSize = true;
        lblSubject.Font = new Font("Segoe UI", 9.5F, FontStyle.Bold);
        lblSubject.ForeColor = Color.FromArgb(51, 65, 85);
        lblSubject.Location = new Point(0, 54);
        lblSubject.Margin = new Padding(0);
        lblSubject.Name = "lblSubject";
        lblSubject.Size = new Size(70, 21);
        lblSubject.TabIndex = 2;
        lblSubject.Text = "Tiêu đề:";
        // 
        // pnlSubjectBox
        // 
        pnlSubjectBox.Anchor = AnchorStyles.Left | AnchorStyles.Right;
        pnlSubjectBox.BackColor = Color.White;
        pnlSubjectBox.Controls.Add(txtSubject);
        pnlSubjectBox.Location = new Point(92, 46);
        pnlSubjectBox.Margin = new Padding(0, 3, 0, 3);
        pnlSubjectBox.Name = "pnlSubjectBox";
        pnlSubjectBox.Size = new Size(700, 36);
        pnlSubjectBox.TabIndex = 3;
        // 
        // txtSubject
        // 
        txtSubject.BackColor = Color.FromArgb(248, 251, 255);
        txtSubject.BorderStyle = BorderStyle.None;
        txtSubject.Font = new Font("Segoe UI", 9.5F);
        txtSubject.ForeColor = Color.FromArgb(30, 27, 75);
        txtSubject.Location = new Point(12, 9);
        txtSubject.Name = "txtSubject";
        txtSubject.PlaceholderText = "Nhập tiêu đề thư...";
        txtSubject.Size = new Size(668, 22);
        txtSubject.TabIndex = 0;
        // 
        // ofdAttachments
        // 
        ofdAttachments.Filter = "Tất cả tệp (*.*)|*.*";
        ofdAttachments.Multiselect = true;
        ofdAttachments.Title = "Chọn tệp đính kèm";
        // 
        // ofdInlineImage
        // 
        ofdInlineImage.Filter = "Hình ảnh|*.png;*.jpg;*.jpeg;*.gif;*.webp;*.bmp";
        ofdInlineImage.Title = "Chọn ảnh nội tuyến (cid:)";
        // 
        // ComposeMailForm
        // 
        AutoScaleDimensions = new SizeF(120F, 120F);
        AutoScaleMode = AutoScaleMode.Dpi;
        BackColor = Color.FromArgb(238, 245, 255);
        CancelButton = btnCancel;
        ClientSize = new Size(860, 630);
        Controls.Add(pnlMainContainer);
        Controls.Add(pnlFooter);
        Controls.Add(pnlHeroBanner);
        DoubleBuffered = true;
        Font = new Font("Segoe UI", 9.5F);
        MinimumSize = new Size(680, 500);
        Name = "ComposeMailForm";
        StartPosition = FormStartPosition.CenterParent;
        Text = "Soạn thư mới / Trả lời";
        pnlHeroBanner.ResumeLayout(false);
        pnlHeroBanner.PerformLayout();
        pnlFooter.ResumeLayout(false);
        pnlFooter.PerformLayout();
        pnlMainContainer.ResumeLayout(false);
        pnlEditorCard.ResumeLayout(false);
        pnlEditorHost.ResumeLayout(false);
        pnlEditorHost.PerformLayout();
        pnlOptionsCard.ResumeLayout(false);
        pnlSelectedFiles.ResumeLayout(false);
        pnlOptionsRow.ResumeLayout(false);
        pnlOptionsRow.PerformLayout();
        pnlRecipientCard.ResumeLayout(false);
        tlpRecipients.ResumeLayout(false);
        tlpRecipients.PerformLayout();
        pnlToBox.ResumeLayout(false);
        pnlToBox.PerformLayout();
        pnlSubjectBox.ResumeLayout(false);
        pnlSubjectBox.PerformLayout();
        ResumeLayout(false);
    }

    private System.ComponentModel.IContainer? components = null;

    private Panel pnlHeroBanner = null!;
    private Panel pnlHeroIcon = null!;
    private Label lblHeroTitle = null!;
    private Label lblModeBadge = null!;

    private Panel pnlFooter = null!;
    private Label lblComposeStatus = null!;
    private Button btnCancel = null!;
    private Button btnSend = null!;

    private Panel pnlMainContainer = null!;

    private Panel pnlRecipientCard = null!;
    private TableLayoutPanel tlpRecipients = null!;
    private Label lblTo = null!;
    private Panel pnlToBox = null!;
    private TextBox txtTo = null!;
    private Label lblSubject = null!;
    private Panel pnlSubjectBox = null!;
    private TextBox txtSubject = null!;

    private Panel pnlSpacer1 = null!;

    private Panel pnlOptionsCard = null!;
    private Panel pnlOptionsRow = null!;
    private CheckBox chkIsHtml = null!;
    private Button btnAttachFiles = null!;
    private Button btnInsertInlineImage = null!;
    private Panel pnlSelectedFiles = null!;
    private Label lblSelectedFiles = null!;
    private FlowLayoutPanel flpSelectedFiles = null!;

    private Panel pnlSpacer2 = null!;

    private Panel pnlEditorCard = null!;
    private Panel pnlEditorHost = null!;
    private TextBox txtBody = null!;
    private Label lblBodyPlaceholder = null!;
    private OpenFileDialog ofdAttachments = null!;
    private OpenFileDialog ofdInlineImage = null!;
}
