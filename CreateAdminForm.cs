namespace Sports_club;

public partial class CreateAdminForm : Form
{
    public CreateAdminForm()
    {
        InitializeComponent();
    }
    private void button1_Click(object sender, EventArgs e)
    {
        if (txtFirstName.Text == "" || txtLastName.Text == "" ||
            txtEmail.Text == "" || txtPassword.Text == "")
        {
            MessageBox.Show("Please fill in all fields.");
            return;
        }

        if (txtPassword.Text != txtConfirm.Text)
        {
            MessageBox.Show("Passwords do not match.");
            return;
        }

        try
        {
            var admin = new Administrator(0, txtFirstName.Text, txtLastName.Text, txtEmail.Text);
            Database.AddUser(admin, txtPassword.Text);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message);   // from the checks in the properties
            return;
        }

        MessageBox.Show("Admin account created.");
        Close();

    }
}