namespace Sports_club;

using Microsoft.Data.Sqlite;

public partial class AdminForm : Form
{
    private User currentUser;

    public AdminForm(User user)
    {
        InitializeComponent();
        currentUser = user;
        Text = "Administrator - " + user.FirstName + " " + user.LastName;

        cmbRole.Items.Add("Administrator");
        cmbRole.Items.Add("Trainer");
        cmbRole.Items.Add("Client");
        cmbRole.SelectedIndex = 2;   // Client by default

        LoadUsers();
    }

    // Reads users from the database and shows them in the grid
    private void LoadUsers()
    {
        dgvUsers.DataSource = Database.GetUsers();
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (txtFirstName.Text == "" || txtLastName.Text == "" ||
            txtEmail.Text == "" || txtPassword.Text == "")
        {
            MessageBox.Show("Please fill in all fields.");
            return;
        }

        try
        {
            Database.AddUser(txtFirstName.Text, txtLastName.Text, txtEmail.Text,
                             txtPassword.Text, cmbRole.Text);
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A user with this email already exists.");
            return;
        }

        // Clear the inputs and refresh the grid
        txtFirstName.Text = "";
        txtLastName.Text = "";
        txtEmail.Text = "";
        txtPassword.Text = "";
        LoadUsers();
    }

    private void btnDelete_Click_1(object sender, EventArgs e)
    {
        User? selected = dgvUsers.CurrentRow?.DataBoundItem as User;
        if (selected == null)
        {
            MessageBox.Show("Select a user first.");
            return;
        }

        if (selected.Id == currentUser.Id)
        {
            MessageBox.Show("You can't delete your own account.");
            return;
        }

        var answer = MessageBox.Show(
            "Delete " + selected.FirstName + " " + selected.LastName + "?",
            "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes)
            return;

        try
        {
            Database.DeleteUser(selected.Id);
        }
        catch (SqliteException)
        {
            MessageBox.Show("This user can't be deleted because they have bookings or sessions.");
            return;
        }

        LoadUsers();
    }
    
}