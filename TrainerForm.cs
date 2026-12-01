namespace Sports_club;

using System.Globalization;

public partial class TrainerForm : Form
{
    private User trainer;

    public TrainerForm(User user)
    {
        InitializeComponent();
        trainer = user;
        Text = user.GetWindowTitle();

        // Fill the room drop-down
        cmbRoom.DataSource = Database.GetRooms();
        cmbRoom.DisplayMember = "Name";
        cmbRoom.ValueMember = "Id";

        // Default times so the pickers aren't empty
        dtpStart.Value = DateTime.Today.AddHours(18);
        dtpEnd.Value = DateTime.Today.AddHours(19);

        dgvSessions.SelectionChanged += dgvSessions_SelectionChanged;
        LoadSessions();
    }

    private void LoadSessions()
    {
        dgvSessions.DataSource = Database.GetTrainerSessions(trainer.Id);

        // Hide columns the trainer doesn't need to see
        dgvSessions.Columns["Id"].Visible = false;
        dgvSessions.Columns["RoomId"].Visible = false;
    }

    // When a row is selected: copy it into the inputs and list its clients
    private void dgvSessions_SelectionChanged(object? sender, EventArgs e)
    {
        TrainingSession? selected = dgvSessions.CurrentRow?.DataBoundItem as TrainingSession;
        if (selected == null)
        {
            dgvClients.DataSource = null;
            return;
        }

        txtName.Text = selected.Name;
        cmbRoom.SelectedValue = selected.RoomId;
        txtCapacity.Text = selected.Capacity.ToString();

        DateTime start = DateTime.ParseExact(selected.StartTime, "yyyy-MM-dd HH:mm",
                                             CultureInfo.InvariantCulture);
        DateTime end = DateTime.ParseExact(selected.EndTime, "yyyy-MM-dd HH:mm",
                                           CultureInfo.InvariantCulture);
        dtpDate.Value = start;
        dtpStart.Value = start;
        dtpEnd.Value = end;

        dgvClients.DataSource = Database.GetSessionClients(selected.Id);
    }

    // Reads and checks all inputs. Returns false (with a message) if something is wrong.
    private bool ReadInputs(out string name, out Room room, out string start,
                            out string end, out int capacity)
    {
        name = txtName.Text.Trim();
        room = new Room();
        start = "";
        end = "";
        capacity = 0;

        if (name == "")
        {
            MessageBox.Show("Enter a session name.");
            return false;
        }

        Room? chosen = cmbRoom.SelectedItem as Room;
        if (chosen == null)
        {
            MessageBox.Show("Choose a room. (The admin must create rooms first.)");
            return false;
        }
        room = chosen;

        DateTime startTime = dtpDate.Value.Date + dtpStart.Value.TimeOfDay;
        DateTime endTime = dtpDate.Value.Date + dtpEnd.Value.TimeOfDay;
        if (endTime <= startTime)
        {
            MessageBox.Show("The end time must be after the start time.");
            return false;
        }

        if (!int.TryParse(txtCapacity.Text, out capacity) || capacity <= 0)
        {
            MessageBox.Show("Capacity must be a whole number above 0.");
            return false;
        }
        if (capacity > room.Capacity)
        {
            MessageBox.Show("This room only fits " + room.Capacity + " people.");
            return false;
        }

        start = startTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        end = endTime.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        return true;
    }

    private void btnAdd_Click(object sender, EventArgs e)
    {
        if (!ReadInputs(out string name, out Room room, out string start,
                        out string end, out int capacity))
            return;

        string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
        if (string.CompareOrdinal(start, now) < 0)
        {
            MessageBox.Show("You can't create a session in the past.");
            return;
        }

        if (Database.HasConflict(room.Id, trainer.Id, start, end, 0))
        {
            MessageBox.Show("The room or you already have a session at that time.");
            return;
        }

        Database.AddSession(name, trainer.Id, room.Id, start, end, capacity);
        LoadSessions();
    }

    private void btnUpdate_Click(object sender, EventArgs e)
    {
        TrainingSession? selected = dgvSessions.CurrentRow?.DataBoundItem as TrainingSession;
        if (selected == null)
        {
            MessageBox.Show("Select a session first.");
            return;
        }
        if (selected.Status == "Cancelled")
        {
            MessageBox.Show("A cancelled session can't be edited.");
            return;
        }

        if (!ReadInputs(out string name, out Room room, out string start,
                        out string end, out int capacity))
            return;

        if (capacity < selected.Booked)
        {
            MessageBox.Show("Capacity can't be lower than the " + selected.Booked +
                            " clients already booked.");
            return;
        }

        if (Database.HasConflict(room.Id, trainer.Id, start, end, selected.Id))
        {
            MessageBox.Show("The room or you already have a session at that time.");
            return;
        }

        Database.UpdateSession(selected.Id, name, room.Id, start, end, capacity);
        LoadSessions();
    }

    private void btnCancelSession_Click(object sender, EventArgs e)
    {
        TrainingSession? selected = dgvSessions.CurrentRow?.DataBoundItem as TrainingSession;
        if (selected == null)
        {
            MessageBox.Show("Select a session first.");
            return;
        }
        if (selected.Status == "Cancelled")
        {
            MessageBox.Show("This session is already cancelled.");
            return;
        }

        var answer = MessageBox.Show(
            "Cancel \"" + selected.Name + "\"? Booked clients will lose their booking.",
            "Confirm", MessageBoxButtons.YesNo);
        if (answer != DialogResult.Yes)
            return;

        Database.CancelSession(selected.Id);
        LoadSessions();
    }
}