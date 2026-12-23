using EmailClient.Entities;
using EmailClient.Validators;
namespace EmailClient;

public partial class MainForm : Form
{
    private readonly MailConfig mailConfig = new MailConfig();
    public MainForm()
    {
        InitializeComponent();
        UI.MainFormUi.Apply(this);
    }

    private void btnCompose_Click(object sender, EventArgs e)
    {
        ComposeMailForm composeMailForm = new ComposeMailForm(mailConfig);
        composeMailForm.ShowDialog();
    }

    private void btnSignIn_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password =txtAppPassword .Text.Trim();
        ValidationResult result = LoginValidation.ValidationLogin(email, password);
        if(result.IsValid)
        {
            mailConfig.Email = email;
            mailConfig.AppPassword = password;
            AntdUI.Message.success(this,"Đăng nhập thành công");
        }
        else
        {
            AntdUI.Message.error(this, result.ErrorMessage);
            return;
        }

    }
}
