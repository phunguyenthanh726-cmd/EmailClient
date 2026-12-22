namespace EmailClient;

public partial class ReadMailForm : Form
{
    public ReadMailForm()
    {
        InitializeComponent();
        UI.ReadMailFormUi.Apply(this);
    }
}
