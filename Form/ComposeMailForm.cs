using EmailClient.Services;


namespace EmailClient;
public partial class ComposeMailForm : Form
{
    public ComposeMailForm()
    {
        InitializeComponent();
        UI.ComposeMailFormUi.Apply(this);
    }

    private void btnSend_Click(object sender, EventArgs e)
    {

    }
}
