namespace Sports_club;
using System.Globalization;

public partial class ClientForm : Form
{
    private User client;

    public ClientForm(User user)
    {
        InitializeComponent();
        client = user;
        Text = user.GetWindowTitle();

        // Membership types shown as "Monthly - 40.00 EUR (30 days)"
        cmbType.DataSource = Database.GetMembershipTypes();
        cmbType.DisplayMember = "Name";

        cmbMethod.Items.Add("Card");
        cmbMethod.Items.Add("Cash");
        cmbMethod.SelectedIndex = 0;

        LoadAll();
    }

    private void LoadAll()
    {
        LoadMemberships();
        LoadSessions();
        LoadBookings();
    }

    private void LoadMemberships()
    {
        List<MembershipInfo> memberships = Database.GetClientMemberships(client.Id);
        dgvMemberships.DataSource = memberships;
        dgvMemberships.Columns["Id"].Visible = false;

        MembershipInfo? active = memberships.FirstOrDefault(m => m.Status == "Active");
        if (active != null)
            lblMembership.Text = "Active membership: " + active.TypeName + ", valid until " + active.EndDate;
        else
            lblMembership.Text = "You have no active membership.";
    }

    private void LoadSessions()
    {
        dgvSessions.DataSource = Database.GetUpcomingSessions();
        dgvSessions.Columns["Id"].Visible = false;
        dgvSessions.Columns["RoomId"].Visible = false;
        dgvSessions.Columns["Status"].Visible = false;
    }

    private void LoadBookings()
    {
        dgvBookings.DataSource = Database.GetClientBookings(client.Id);
        dgvBookings.Columns["Id"].Visible = false;
    }

    private void btnBuy_Click(object sender, EventArgs e)
    {
        MembershipType? type = cmbType.SelectedItem as MembershipType;
        if (type == null)
        {
            MessageBox.Show("Choose a membership type.");
            return;
        }

        var answer = MessageBox.Show(
            "Buy " + type.Name + " for " + type.Price.ToString("0.00", CultureInfo.InvariantCulture) +
            " (" + type.DurationDays + " days)?",
            "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes)
            return;

        Database.BuyMembership(client.Id, type, cmbMethod.Text);
        LoadMemberships();
    }

    private void btnBook_Click(object sender, EventArgs e)
    {
        TrainingSession? selected = dgvSessions.CurrentRow?.DataBoundItem as TrainingSession;
        if (selected == null)
        {
            MessageBox.Show("Select a session first.");
            return;
        }

        string? error = Database.BookSession(client.Id, selected.Id);
        if (error != null)
        {
            MessageBox.Show(error);
            LoadSessions();     // the list may be out of date (full or cancelled)
            return;
        }

        MessageBox.Show("Booked: " + selected.Name);
        LoadSessions();
        LoadBookings();
    }

    private void btnCancelBooking_Click(object sender, EventArgs e)
    {
        BookingInfo? selected = dgvBookings.CurrentRow?.DataBoundItem as BookingInfo;
        if (selected == null)
        {
            MessageBox.Show("Select a booking first.");
            return;
        }
        if (selected.Status != "Booked")
        {
            MessageBox.Show("Only upcoming bookings can be cancelled.");
            return;
        }

        var answer = MessageBox.Show("Cancel your booking for \"" + selected.SessionName + "\"?",
                                     "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes)
            return;

        Database.CancelBooking(selected.Id);
        LoadSessions();
        LoadBookings();
    }
}