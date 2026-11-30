namespace Sports_club;

public partial class ClientForm : Form
{
    public ClientForm(User user)
    {
        InitializeComponent();
        Text = "Client - " + user.FirstName + " " + user.LastName;
    }
}