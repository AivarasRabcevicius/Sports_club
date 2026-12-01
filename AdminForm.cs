namespace Sports_club;

using Microsoft.Data.Sqlite;

//demonstration of inheritance
public partial class AdminForm : Form
{
    private User currentUser;

    public AdminForm(User user)
    {
        InitializeComponent();
        currentUser = user;
        Text = user.GetWindowTitle();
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
        if (txtPassword.Text == "")
        {
            MessageBox.Show("Enter a password.");
            return;
        }

        try
        {
            User newUser = User.Create(0, txtFirstName.Text, txtLastName.Text,
                txtEmail.Text, cmbRole.Text);
            Database.AddUser(newUser, txtPassword.Text);
        }
        catch (ArgumentException ex)
        {
            MessageBox.Show(ex.Message);
            return;
        }
        catch (SqliteException ex) when (ex.SqliteErrorCode == 19)
        {
            MessageBox.Show("A user with this email already exists.");
            return;
        }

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

    private void btnTypes_Click(object sender, EventArgs e)
    {
        new MembershipTypesForm().ShowDialog();
    }

    private void btnRooms_Click(object sender, EventArgs e)
    {
        new RoomsForm().ShowDialog();
    }
}