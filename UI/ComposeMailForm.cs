using EmailClient.Services;
using EmailClient.Entities;
using EmailClient.Validators;
using MimeKit;
using System.Net.Sockets;
namespace EmailClient;
public partial class ComposeMailForm : Form
{
    private readonly MailConfig mailConfig;
    private readonly MailService mailService = new MailService();
    public ComposeMailForm(MailConfig mailConfig_) 
    {
        InitializeComponent();
        UI.ComposeMailFormUi.Apply(this);
        mailConfig = mailConfig_;
    }

    private async void btnSend_Click(object sender, EventArgs e)
    {
        string author = mailConfig.Email;
        string recipient = txtTo.Text.Trim();
        string subject = txtSubject.Text.Trim();
        string body = txtBody.Text.Trim();
        string appPassword = mailConfig.AppPassword;
        ServiceResult recResult = ComposeValidation.ValidateRecipient(recipient);
        if (!recResult.IsSuccess)
        {
            AntdUI.Message.error(this, recResult.ErrorMessage);
            return;
        }

        try
        {
            MimeMessage message=mailService.CreatePlainTextMessage(
                author,
                recipient,
                subject,
                body);
            btnSend.Enabled = false;
            await mailService.SendEmailAsync(message, author, appPassword);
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
        catch (Exception)
        {
            AntdUI.Message.error(this, "Lỗi này tao đéo biết");
        }
        finally
        {
            btnSend.Enabled = true;
        }
    }
}
