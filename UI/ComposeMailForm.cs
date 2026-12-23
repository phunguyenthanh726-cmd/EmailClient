using EmailClient.Services;
using EmailClient.Entities;

namespace EmailClient;
public partial class ComposeMailForm : Form
{
    private readonly MailConfig mailConfig;
    MailService mailService = new MailService();
    public ComposeMailForm(MailConfig mailConfig_) 
    {
        InitializeComponent();
        UI.ComposeMailFormUi.Apply(this);
        mailConfig = mailConfig_;
    }

    private void btnSend_Click(object sender, EventArgs e)
    {
        string recipient = txtTo.Text.Trim();
        string subject = txtSubject.Text.Trim();
        string body = txtBody.Text.Trim();
        //hoàn thiện sau 
    }
}
