using EmailClient.Services;
using EmailClient.Entities;
using EmailClient.Validators;
using MimeKit;
using System.Net.Sockets;
using System.Diagnostics;
namespace EmailClient;

public partial class ComposeMailForm : Form
{
    private readonly MailConfig mailConfig;
    private readonly MailService mailService = new MailService();
    private readonly MailMessageFactory mailMessageFactory = new MailMessageFactory();
    private readonly List<string> attachmentPaths =
        new List<string>();
    public ComposeMailForm(MailConfig mailConfig_)
    {
        InitializeComponent();
        UI.ComposeMailFormUi.Apply(this);
        mailConfig = mailConfig_;
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        MailDraft draft = new MailDraft()
        {
            To = txtTo.Text.Trim(),
            Subject = txtSubject.Text.Trim(),
            Content = txtBody.Text,
            IsHtml = chkIsHtml.Checked,
            AttachmentsPaths = new List<string>(attachmentPaths),
        };
        ServiceResult recResult = ComposeValidation.ValidateDraft(draft);
        if (!recResult.IsSuccess)
        {
            AntdUI.Message.error(this, recResult.ErrorMessage);
            return;
        }

        try
        {
            MimeMessage message = await Task.Run( ()  => mailMessageFactory.Create(mailConfig, draft));
            btnSend.Enabled = false;
            await mailService.SendEmailAsync(message, mailConfig.Email, mailConfig.AppPassword);
            AntdUI.Message.success(this, "Ngon rồi mày");
        }
        catch (SocketException)
        {
            AntdUI.Message.error(this, "Đéo kết nối được máy chủ rồi mày");
        }
        catch (IOException)
        {
            AntdUI.Message.error(this, "Đường truyền có vấn đề , thử lại đi ml");
        }
        catch (Exception ex)
        {
            Debug.WriteLine(ex.GetType().Name);
            AntdUI.Message.error(this, "Lỗi này tao đéo biết");
        }
        finally
        {
            btnSend.Enabled = true;
        }
    }

    private void btnAttachFiles_Click(object sender, EventArgs e)
    {
        if (ofdAttachments.ShowDialog(this) != DialogResult.OK)
            return;
        foreach(string filePath in ofdAttachments.FileNames)
        {
            if (attachmentPaths.Contains(filePath))
                continue;
            attachmentPaths.Add(filePath);
            AddAttachmentChip(filePath);
        }
    }
    private void AddAttachmentChip(string filePath)
    {
        Button chip = new Button();
        chip.Text= Path.GetFileName(filePath);
        chip.Click += (_, _) =>
        {
            attachmentPaths.Remove(filePath);
            flpSelectedFiles.Controls.Remove(chip);
            chip.Dispose();
        };
        flpSelectedFiles.Controls.Add(chip);
    }
}
