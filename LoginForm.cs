namespace Sports_club;

public partial class LoginForm : Form
{
    public LoginForm()
    {
        InitializeComponent();
    }


    private void button1_Click(object sender, EventArgs e)
    {
        User? user = Database.Login(txtEmail.Text, txtPassword.Text);

        if (user == null)
        {
            MessageBox.Show("Wrong email or password.");
            return;
        }

        Form next;
        if (user.Role == "Administrator")
            next = new AdminForm(user);
        else if (user.Role == "Trainer")
            next = new TrainerForm(user);
        else
            next = new ClientForm(user);

        // When the role window closes, close the login form too (ends the program)
        next.FormClosed += (s, args) => Close();

        Hide();
        next.Show();
    }
    
}