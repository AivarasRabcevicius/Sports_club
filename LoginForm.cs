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

        // The login form doesn't know or care which role this is.
        // Each subclass decides which window to open.
        Form next = user.CreateMainForm();

        next.FormClosed += (s, args) => Close();
        Hide();
        next.Show();
    }
    
}