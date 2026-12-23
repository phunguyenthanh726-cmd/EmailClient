using EmailClient.Entities;
using EmailClient.Services;
namespace EmailClient;

public partial class MainForm : Form
{
    private MailConfig? mailConfig;
    private readonly AuthService authService = new AuthService();
    public MainForm()
    {
        InitializeComponent();
        UI.MainFormUi.Apply(this);
        UpdateSessionUI();
    }

    private void btnCompose_Click(object sender, EventArgs e)
    {
        if (mailConfig is null)
        {
            AntdUI.Message.error(this, "Mày chưa đăng nhập á thằng ml");
            return;
        }
        using ComposeMailForm composeMailForm = new ComposeMailForm(mailConfig);
        composeMailForm.ShowDialog();
    }

    private async void btnSignIn_Click(object sender, EventArgs e)
    {
        string email = txtEmail.Text.Trim();
        string password = txtAppPassword.Text.Trim();
        try
        {
            UpdateSessionUI(true);
            ServiceResult authResult =
                await authService.SignInAsync(email, password);
            if (!authResult.IsSuccess)
            {
                AntdUI.Message.error(this, authResult.ErrorMessage);
                return;
            }
            mailConfig = new MailConfig()
            {
                Email = email,
                AppPassword = password,
            };
            AntdUI.Message.success(this, "Đăng nhập thành công rồi nè ní");
        }
        catch (Exception ex)
        {
            System.Diagnostics.Debug.WriteLine(ex.Message);
            AntdUI.Message.error(this, "Chết mẹ , lỗi gì rồi ní\nThử lại đi ní");
        }
        finally
        {
            UpdateSessionUI();
        }
    }
    private void UpdateSessionUI(bool isSigningIn = false)
    {
        bool isSignedIn = mailConfig is not null;
        btnSignIn.Enabled = !isSignedIn && !isSigningIn;
        btnCompose.Enabled = isSignedIn && !isSigningIn;
        btnSignOut.Enabled = isSignedIn && !isSigningIn;
    }

    private void btnSignOut_Click(object sender, EventArgs e)
    {
        if(mailConfig is  null)
        {
            AntdUI.Message.error(this, "Không thể đăng xuất");
            return;
        }
        mailConfig.AppPassword = string.Empty;
        mailConfig = null;
        txtAppPassword.Clear();
        lvEmails.Items.Clear();
        UpdateSessionUI();
        AntdUI.Message.success(this,"Đăng xuất thành công");
    }
}
