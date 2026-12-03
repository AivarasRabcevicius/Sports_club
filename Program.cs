namespace Sports_club;
using System.ComponentModel;
using Microsoft.Data.Sqlite;
using System.Globalization;

public static class Database
{
    //demonstration of encapsulation
    
    private static string dbPath = Path.Combine(AppContext.BaseDirectory, "sportsclub.db");
    private static string schemaPath = Path.Combine(AppContext.BaseDirectory, "schema.sql");
    private static string connectionString = "Data Source=" + dbPath;

    //example of abstraction
    public static void Setup()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM sqlite_master WHERE type = 'table' AND name = 'Users'";
        if (Convert.ToInt64(command.ExecuteScalar()) == 0)
        {
            command.CommandText = File.ReadAllText(schemaPath);
            command.ExecuteNonQuery();
        }
    }
    
    //demonstration of encapsulation
    public static SqliteConnection GetConnection()
    {
        var connection = new SqliteConnection(connectionString);
        connection.Open();

        using var command = connection.CreateCommand();
        command.CommandText = "PRAGMA foreign_keys = ON;";
        command.ExecuteNonQuery();

        return connection;
    }

    // Returns true if at least one admin exists
    public static bool AdminExists()
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT COUNT(*) FROM Users WHERE Role = 'Administrator'";
        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }

    public static bool ValidateCredentials(string email, string password)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT EXISTS(SELECT 1 FROM Users WHERE Email = $email AND Password = $password)";
        command.Parameters.AddWithValue("$email", email);
        command.Parameters.AddWithValue("$password", password);
        return Convert.ToInt64(command.ExecuteScalar()) == 1;
    }

    // Adds a new user to the table
    public static void AddUser(User user, string password)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO Users (FirstName, LastName, Email, Password, Role)
        VALUES ($first, $last, $email, $password, $role)";
        command.Parameters.AddWithValue("$first", user.FirstName);
        command.Parameters.AddWithValue("$last", user.LastName);
        command.Parameters.AddWithValue("$email", user.Email);
        command.Parameters.AddWithValue("$password", password);
        command.Parameters.AddWithValue("$role", user.Role);
        command.ExecuteNonQuery();
    }

    // Returns the user if email and password match, otherwise null
    //example of abstraction
    public static User? Login(string email, string password)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT Id, FirstName, LastName, Email, Role
        FROM Users
        WHERE Email = $email AND Password = $password";
        command.Parameters.AddWithValue("$email", email);
        command.Parameters.AddWithValue("$password", password);

        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            return User.Create(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetString(4));
        }

        return null;
    }

    // Returns all users (without passwords)
    public static List<User> GetUsers()
    {
        var users = new List<User>();

        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, FirstName, LastName, Email, Role FROM Users ORDER BY Id";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            users.Add(User.Create(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetString(4)));
        }

        return users;
    }

// Deletes one user by Id
    public static void DeleteUser(int id)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Users WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

    // ---------- Membership types ----------

    public static List<MembershipType> GetMembershipTypes()
    {
        var list = new List<MembershipType>();
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, DurationDays, Price FROM MembershipTypes ORDER BY Id";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new MembershipType
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                DurationDays = reader.GetInt32(2),
                Price = reader.GetDouble(3)
            });
        }

        return list;
    }

    public static void AddMembershipType(string name, int days, double price)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"INSERT INTO MembershipTypes (Name, DurationDays, Price)
                            VALUES ($name, $days, $price)";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$days", days);
        command.Parameters.AddWithValue("$price", price);
        command.ExecuteNonQuery();
    }

    public static void UpdateMembershipType(int id, string name, int days, double price)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE MembershipTypes
                            SET Name = $name, DurationDays = $days, Price = $price
                            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$days", days);
        command.Parameters.AddWithValue("$price", price);
        command.ExecuteNonQuery();
    }

    public static void DeleteMembershipType(int id)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM MembershipTypes WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

// ---------- Rooms ----------

    public static List<Room> GetRooms()
    {
        var list = new List<Room>();
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "SELECT Id, Name, Type, Capacity FROM Rooms ORDER BY Id";

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new Room
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                Type = reader.GetString(2),
                Capacity = reader.GetInt32(3)
            });
        }

        return list;
    }

    public static void AddRoom(string name, string type, int capacity)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "INSERT INTO Rooms (Name, Type, Capacity) VALUES ($name, $type, $capacity)";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$type", type);
        command.Parameters.AddWithValue("$capacity", capacity);
        command.ExecuteNonQuery();
    }

    public static void UpdateRoom(int id, string name, string type, int capacity)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"UPDATE Rooms SET Name = $name, Type = $type, Capacity = $capacity
                            WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$type", type);
        command.Parameters.AddWithValue("$capacity", capacity);
        command.ExecuteNonQuery();
    }

    public static void DeleteRoom(int id)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = "DELETE FROM Rooms WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }
    // ---------- Training sessions ----------

// All sessions of one trainer, with room name and number of active bookings
    public static List<TrainingSession> GetTrainerSessions(int trainerId)
    {
        var list = new List<TrainingSession>();
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT s.Id, s.Name, s.RoomId, r.Name, s.StartTime, s.EndTime, s.Capacity, s.Cancelled,
               (SELECT COUNT(*) FROM Bookings b WHERE b.SessionId = s.Id AND b.Cancelled = 0)
        FROM TrainingSessions s
        JOIN Rooms r ON r.Id = s.RoomId
        WHERE s.TrainerId = $trainerId
        ORDER BY s.StartTime";
        command.Parameters.AddWithValue("$trainerId", trainerId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(new TrainingSession
            {
                Id = reader.GetInt32(0),
                Name = reader.GetString(1),
                RoomId = reader.GetInt32(2),
                RoomName = reader.GetString(3),
                StartTime = reader.GetString(4),
                EndTime = reader.GetString(5),
                Capacity = reader.GetInt32(6),
                Status = reader.GetInt32(7) == 1 ? "Cancelled" : "Active",
                Booked = reader.GetInt32(8)
            });
        }

        return list;
    }

    public static void AddSession(string name, int trainerId, int roomId,
        string start, string end, int capacity)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        INSERT INTO TrainingSessions (Name, TrainerId, RoomId, StartTime, EndTime, Capacity)
        VALUES ($name, $trainerId, $roomId, $start, $end, $capacity)";
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$trainerId", trainerId);
        command.Parameters.AddWithValue("$roomId", roomId);
        command.Parameters.AddWithValue("$start", start);
        command.Parameters.AddWithValue("$end", end);
        command.Parameters.AddWithValue("$capacity", capacity);
        command.ExecuteNonQuery();
    }

    public static void UpdateSession(int id, string name, int roomId,
        string start, string end, int capacity)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        UPDATE TrainingSessions
        SET Name = $name, RoomId = $roomId, StartTime = $start, EndTime = $end, Capacity = $capacity
        WHERE Id = $id";
        command.Parameters.AddWithValue("$id", id);
        command.Parameters.AddWithValue("$name", name);
        command.Parameters.AddWithValue("$roomId", roomId);
        command.Parameters.AddWithValue("$start", start);
        command.Parameters.AddWithValue("$end", end);
        command.Parameters.AddWithValue("$capacity", capacity);
        command.ExecuteNonQuery();
    }

// Marks the session and all its bookings as cancelled
    public static void CancelSession(int id)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        UPDATE TrainingSessions SET Cancelled = 1 WHERE Id = $id;
        UPDATE Bookings SET Cancelled = 1 WHERE SessionId = $id;";
        command.Parameters.AddWithValue("$id", id);
        command.ExecuteNonQuery();
    }

// True if the room or the trainer already has an active session overlapping this time.
// excludeId is the session being edited (use 0 when adding a new one).
    public static bool HasConflict(int roomId, int trainerId, string start, string end, int excludeId)
    {
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT COUNT(*) FROM TrainingSessions
        WHERE Cancelled = 0
          AND Id <> $excludeId
          AND (RoomId = $roomId OR TrainerId = $trainerId)
          AND StartTime < $end
          AND EndTime > $start";
        command.Parameters.AddWithValue("$excludeId", excludeId);
        command.Parameters.AddWithValue("$roomId", roomId);
        command.Parameters.AddWithValue("$trainerId", trainerId);
        command.Parameters.AddWithValue("$start", start);
        command.Parameters.AddWithValue("$end", end);
        return Convert.ToInt64(command.ExecuteScalar()) > 0;
    }

// Clients with an active booking in one session
    public static List<User> GetSessionClients(int sessionId)
    {
        var list = new List<User>();
        using var connection = GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = @"
        SELECT u.Id, u.FirstName, u.LastName, u.Email, u.Role
        FROM Bookings b
        JOIN Users u ON u.Id = b.ClientId
        WHERE b.SessionId = $sessionId AND b.Cancelled = 0
        ORDER BY u.LastName";
        command.Parameters.AddWithValue("$sessionId", sessionId);

        using var reader = command.ExecuteReader();
        while (reader.Read())
        {
            list.Add(User.Create(reader.GetInt32(0), reader.GetString(1), reader.GetString(2),
                reader.GetString(3), reader.GetString(4)));
        }

        return list;
    }
    // ---------- Client features ----------

// Small helper: runs a SELECT that returns one number
private static long ScalarLong(SqliteConnection connection, string sql,
                               params (string name, object value)[] parameters)
{
    using var command = connection.CreateCommand();
    command.CommandText = sql;
    foreach (var p in parameters)
        command.Parameters.AddWithValue(p.name, p.value);
    return Convert.ToInt64(command.ExecuteScalar());
}

public static List<MembershipInfo> GetClientMemberships(int clientId)
{
    string today = DateTime.Today.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    var list = new List<MembershipInfo>();

    using var connection = GetConnection();
    using var command = connection.CreateCommand();
    command.CommandText = @"
        SELECT m.Id, t.Name, m.StartDate, m.EndDate
        FROM Memberships m
        JOIN MembershipTypes t ON t.Id = m.MembershipTypeId
        WHERE m.ClientId = $clientId
        ORDER BY m.StartDate DESC";
    command.Parameters.AddWithValue("$clientId", clientId);

    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        string start = reader.GetString(2);
        string end = reader.GetString(3);
        string status = "Active";
        if (string.CompareOrdinal(end, today) < 0) status = "Expired";
        else if (string.CompareOrdinal(start, today) > 0) status = "Upcoming";

        list.Add(new MembershipInfo
        {
            Id = reader.GetInt32(0),
            TypeName = reader.GetString(1),
            StartDate = start,
            EndDate = end,
            Status = status
        });
    }
    return list;
}

// Buys a membership and records the payment. Both inserts succeed or neither does.
public static void BuyMembership(int clientId, MembershipType type, string method)
{
    DateTime today = DateTime.Today;

    using var connection = GetConnection();
    using var transaction = connection.BeginTransaction();

    // If the client already has a membership running, the new one starts after it
    DateTime start = today;
    using (var find = connection.CreateCommand())
    {
        find.Transaction = transaction;
        find.CommandText = "SELECT MAX(EndDate) FROM Memberships WHERE ClientId = $clientId";
        find.Parameters.AddWithValue("$clientId", clientId);
        object? result = find.ExecuteScalar();
        if (result != null && result != DBNull.Value)
        {
            DateTime lastEnd = DateTime.ParseExact((string)result, "yyyy-MM-dd",
                                                   CultureInfo.InvariantCulture);
            if (lastEnd >= today)
                start = lastEnd.AddDays(1);
        }
    }

    DateTime end = start.AddDays(type.DurationDays - 1);

    long membershipId;
    using (var insert = connection.CreateCommand())
    {
        insert.Transaction = transaction;
        insert.CommandText = @"
            INSERT INTO Memberships (ClientId, MembershipTypeId, StartDate, EndDate)
            VALUES ($clientId, $typeId, $start, $end);
            SELECT last_insert_rowid();";
        insert.Parameters.AddWithValue("$clientId", clientId);
        insert.Parameters.AddWithValue("$typeId", type.Id);
        insert.Parameters.AddWithValue("$start", start.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        insert.Parameters.AddWithValue("$end", end.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture));
        membershipId = Convert.ToInt64(insert.ExecuteScalar());
    }

    using (var pay = connection.CreateCommand())
    {
        pay.Transaction = transaction;
        pay.CommandText = @"
            INSERT INTO Payments (ClientId, MembershipId, Amount, PaidAt, Method)
            VALUES ($clientId, $membershipId, $amount, $paidAt, $method)";
        pay.Parameters.AddWithValue("$clientId", clientId);
        pay.Parameters.AddWithValue("$membershipId", membershipId);
        pay.Parameters.AddWithValue("$amount", type.Price);
        pay.Parameters.AddWithValue("$paidAt", DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture));
        pay.Parameters.AddWithValue("$method", method);
        pay.ExecuteNonQuery();
    }

    transaction.Commit();
}

// Future, non-cancelled sessions, with trainer name, room name and number booked
public static List<TrainingSession> GetUpcomingSessions()
{
    string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    var list = new List<TrainingSession>();

    using var connection = GetConnection();
    using var command = connection.CreateCommand();
    command.CommandText = @"
        SELECT s.Id, s.Name, u.FirstName || ' ' || u.LastName, r.Name,
               s.StartTime, s.EndTime, s.Capacity,
               (SELECT COUNT(*) FROM Bookings b WHERE b.SessionId = s.Id AND b.Cancelled = 0)
        FROM TrainingSessions s
        JOIN Users u ON u.Id = s.TrainerId
        JOIN Rooms r ON r.Id = s.RoomId
        WHERE s.Cancelled = 0 AND s.StartTime > $now
        ORDER BY s.StartTime";
    command.Parameters.AddWithValue("$now", now);

    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        list.Add(new TrainingSession
        {
            Id = reader.GetInt32(0),
            Name = reader.GetString(1),
            TrainerName = reader.GetString(2),
            RoomName = reader.GetString(3),
            StartTime = reader.GetString(4),
            EndTime = reader.GetString(5),
            Capacity = reader.GetInt32(6),
            Booked = reader.GetInt32(7)
        });
    }
    return list;
}

// Tries to book. Returns an error message, or null if the booking worked.
public static string? BookSession(int clientId, int sessionId)
{
    using var connection = GetConnection();

    // 1. Load the session
    string start;
    int capacity;
    bool cancelled;
    using (var command = connection.CreateCommand())
    {
        command.CommandText = "SELECT StartTime, Capacity, Cancelled FROM TrainingSessions WHERE Id = $id";
        command.Parameters.AddWithValue("$id", sessionId);
        using var reader = command.ExecuteReader();
        if (!reader.Read())
            return "This session no longer exists.";
        start = reader.GetString(0);
        capacity = reader.GetInt32(1);
        cancelled = reader.GetInt32(2) == 1;
    }

    if (cancelled)
        return "This session was cancelled.";

    string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    if (string.CompareOrdinal(start, now) <= 0)
        return "This session has already started.";

    // 2. The membership must cover the day of the session
    string sessionDate = start.Substring(0, 10);
    long covering = ScalarLong(connection,
        "SELECT COUNT(*) FROM Memberships WHERE ClientId = $c AND StartDate <= $d AND EndDate >= $d",
        ("$c", clientId), ("$d", sessionDate));
    if (covering == 0)
        return "You need a membership that is valid on " + sessionDate + ".";

    // 3. Is there space?
    long booked = ScalarLong(connection,
        "SELECT COUNT(*) FROM Bookings WHERE SessionId = $s AND Cancelled = 0",
        ("$s", sessionId));
    if (booked >= capacity)
        return "This session is full.";

    // 4. Already booked? (A cancelled booking is reactivated, because of the UNIQUE rule)
    long existingId = 0;
    bool existingCancelled = false;
    using (var command = connection.CreateCommand())
    {
        command.CommandText = "SELECT Id, Cancelled FROM Bookings WHERE ClientId = $c AND SessionId = $s";
        command.Parameters.AddWithValue("$c", clientId);
        command.Parameters.AddWithValue("$s", sessionId);
        using var reader = command.ExecuteReader();
        if (reader.Read())
        {
            existingId = reader.GetInt64(0);
            existingCancelled = reader.GetInt32(1) == 1;
        }
    }

    if (existingId != 0 && !existingCancelled)
        return "You have already booked this session.";

    using (var command = connection.CreateCommand())
    {
        if (existingId != 0)
        {
            command.CommandText = "UPDATE Bookings SET Cancelled = 0, BookedAt = $now WHERE Id = $id";
            command.Parameters.AddWithValue("$id", existingId);
        }
        else
        {
            command.CommandText = @"INSERT INTO Bookings (ClientId, SessionId, BookedAt)
                                    VALUES ($c, $s, $now)";
            command.Parameters.AddWithValue("$c", clientId);
            command.Parameters.AddWithValue("$s", sessionId);
        }
        command.Parameters.AddWithValue("$now", now);
        command.ExecuteNonQuery();
    }

    return null;   // success
}

public static List<BookingInfo> GetClientBookings(int clientId)
{
    string now = DateTime.Now.ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    var list = new List<BookingInfo>();

    using var connection = GetConnection();
    using var command = connection.CreateCommand();
    command.CommandText = @"
        SELECT b.Id, s.Name, u.FirstName || ' ' || u.LastName, r.Name,
               s.StartTime, s.EndTime, b.Cancelled, s.Cancelled
        FROM Bookings b
        JOIN TrainingSessions s ON s.Id = b.SessionId
        JOIN Users u ON u.Id = s.TrainerId
        JOIN Rooms r ON r.Id = s.RoomId
        WHERE b.ClientId = $clientId
        ORDER BY s.StartTime DESC";
    command.Parameters.AddWithValue("$clientId", clientId);

    using var reader = command.ExecuteReader();
    while (reader.Read())
    {
        string start = reader.GetString(4);
        string status = "Booked";
        if (reader.GetInt32(6) == 1 || reader.GetInt32(7) == 1) status = "Cancelled";
        else if (string.CompareOrdinal(start, now) <= 0) status = "Past";

        list.Add(new BookingInfo
        {
            Id = reader.GetInt32(0),
            SessionName = reader.GetString(1),
            TrainerName = reader.GetString(2),
            RoomName = reader.GetString(3),
            StartTime = start,
            EndTime = reader.GetString(5),
            Status = status
        });
    }
    return list;
}

public static void CancelBooking(int bookingId)
{
    using var connection = GetConnection();
    using var command = connection.CreateCommand();
    command.CommandText = "UPDATE Bookings SET Cancelled = 1 WHERE Id = $id";
    command.Parameters.AddWithValue("$id", bookingId);
    command.ExecuteNonQuery();
}
// Used by the unit tests to work on a separate database file
public static void UseDatabaseFile(string path)
{
    dbPath = path;
    connectionString = "Data Source=" + dbPath;
}
}


// ABSTRACTION: you can't write "new User()", only create Administrator, Trainer or Client.
public abstract class User
{
    // ENCAPSULATION: the data is private, and the properties check it
    private string firstName = "";
    private string lastName = "";
    private string email = "";

    public int Id { get; private set; }          // only this class can set the Id

    public string FirstName
    {
        get { return firstName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("First name can't be empty.");
            firstName = value.Trim();
        }
    }

    public string LastName
    {
        get { return lastName; }
        set
        {
            if (string.IsNullOrWhiteSpace(value))
                throw new ArgumentException("Last name can't be empty.");
            lastName = value.Trim();
        }
    }

    public string Email
    {
        get { return email; }
        set
        {
            if (string.IsNullOrWhiteSpace(value) || !value.Contains('@'))
                throw new ArgumentException("Enter a valid email address.");
            email = value.Trim();
        }
    }

    [Browsable(false)]   // hides this property as a column in the DataGridView
    public string FullName { get { return firstName + " " + lastName; } }

    // protected: only subclasses can call this constructor
    protected User(int id, string firstName, string lastName, string email)
    {
        Id = id;
        FirstName = firstName;   // these go through the checks above
        LastName = lastName;
        Email = email;
    }

    // POLYMORPHISM: every subclass must provide its own version of these
    public abstract string Role { get; }
    public abstract Form CreateMainForm();
    public abstract List<string> GetPermissions();

    // A normal method that subclasses MAY override
    public virtual string GetWindowTitle()
    {
        return Role + " - " + FullName;
    }

    public override string ToString()
    {
        return FullName;
    }

    // The one place that turns a role text from the database into the right class
    public static User Create(int id, string firstName, string lastName, string email, string role)
    {
        switch (role)
        {
            case "Administrator": return new Administrator(id, firstName, lastName, email);
            case "Trainer": return new Trainer(id, firstName, lastName, email);
            case "Client": return new Client(id, firstName, lastName, email);
            default: throw new ArgumentException("Unknown role: " + role);
        }
    }
}

public class Administrator : User
{
    public Administrator(int id, string firstName, string lastName, string email)
        : base(id, firstName, lastName, email) { }

    public override string Role { get { return "Administrator"; } }

    public override Form CreateMainForm()
    {
        return new AdminForm(this);
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "Create, edit and delete users",
            "Manage membership types and rooms"
        };
    }

    // Overrides the base version and adds to it
    public override string GetWindowTitle()
    {
        return base.GetWindowTitle() + " (full access)";
    }
}

public class Trainer : User
{
    public Trainer(int id, string firstName, string lastName, string email)
        : base(id, firstName, lastName, email) { }

    public override string Role { get { return "Trainer"; } }

    public override Form CreateMainForm()
    {
        return new TrainerForm(this);
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "Create, edit and cancel your own sessions",
            "See who booked your sessions"
        };
    }
}

public class Client : User
{
    public Client(int id, string firstName, string lastName, string email)
        : base(id, firstName, lastName, email) { }

    public override string Role { get { return "Client"; } }

    public override Form CreateMainForm()
    {
        return new ClientForm(this);
    }

    public override List<string> GetPermissions()
    {
        return new List<string>
        {
            "Buy or renew a membership",
            "Book and cancel sessions",
            "View your own bookings"
        };
    }
}

public class MembershipType
{
    private int durationDays;
    private double price;

    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int DurationDays
    {
        get { return durationDays; }
        set
        {
            if (value <= 0)
                throw new ArgumentException("Duration must be greater than zero.");
            durationDays = value;
        }
    }
    public double Price
    {
        get { return price; }
        set
        {
            if (value < 0)
                throw new ArgumentException("Price cannot be negative.");
            price = value;
        }
    }
}

public class Room
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public string Type { get; set; } = "";
    public int Capacity { get; set; }
}

public class TrainingSession
{
    public int Id { get; set; }
    public string Name { get; set; } = "";
    public int RoomId { get; set; }
    public string RoomName { get; set; } = "";
    public string StartTime { get; set; } = ""; // yyyy-MM-dd HH:mm
    public string EndTime { get; set; } = "";
    public int Capacity { get; set; }
    public int Booked { get; set; }
    public string Status { get; set; } = ""; // Active or Cancelled
    public string TrainerName { get; set; } = "";
    public int FreePlaces { get { return Capacity - Booked; } }
}

public class MembershipInfo
{
    public int Id { get; set; }
    public string TypeName { get; set; } = "";
    public string StartDate { get; set; } = "";   // yyyy-MM-dd
    public string EndDate { get; set; } = "";
    public string Status { get; set; } = "";      // Active, Expired or Upcoming
}

public class BookingInfo
{
    public int Id { get; set; }
    public string SessionName { get; set; } = "";
    public string TrainerName { get; set; } = "";
    public string RoomName { get; set; } = "";
    public string StartTime { get; set; } = "";
    public string EndTime { get; set; } = "";
    public string Status { get; set; } = "";      // Booked, Cancelled or Past
}

static class Program
{
    [STAThread]
    static void Main()
    {
        ApplicationConfiguration.Initialize();
        Database.Setup();

        if (!Database.AdminExists())
        {
            // First launch: make the user create an admin
            var setup = new CreateAdminForm();
            setup.ShowDialog();

            // If they closed the form without creating one, quit
            if (!Database.AdminExists())
                return;
        }

        Application.Run(new LoginForm());
    }
}

