namespace Sports_club;

public partial class TrainerForm : Form
{
    public TrainerForm( User user)
    {
        InitializeComponent();
        Text = "Trainer - " + user.FirstName + " " + user.LastName;

    }
}