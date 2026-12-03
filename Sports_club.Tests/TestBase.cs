using System.Globalization;
using Microsoft.Data.Sqlite;
using Sports_club;
namespace Sports_club.Tests;

// Every test class that touches the database inherits from this.
// xUnit creates a NEW instance of the class for every test, so each test
// gets its own empty database file, built from schema.sql.
public abstract class DatabaseTestBase : IDisposable
{
    protected readonly string DbPath;

    protected DatabaseTestBase()
    {
        DbPath = Path.Combine(Path.GetTempPath(), "sportsclub_test_" + Guid.NewGuid() + ".db");
        Database.UseDatabaseFile(DbPath);
        Database.Setup();
    }

    public void Dispose()
    {
        // SQLite keeps connections in a pool, which would block deleting the file
        SqliteConnection.ClearAllPools();
        if (File.Exists(DbPath))
            File.Delete(DbPath);
    }

    // ---------- helpers used by the tests ----------

    // A date and time in the format the database uses.
    // Time(1, 18) = tomorrow 18:00, Time(-1, 18) = yesterday 18:00.
    protected static string Time(int daysFromToday, int hour, int minute = 0)
    {
        return DateTime.Today.AddDays(daysFromToday).AddHours(hour).AddMinutes(minute)
                       .ToString("yyyy-MM-dd HH:mm", CultureInfo.InvariantCulture);
    }

    protected static string Date(DateTime date)
    {
        return date.ToString("yyyy-MM-dd", CultureInfo.InvariantCulture);
    }

    // Adds a user to the database and returns it as read back by Login (so it has its real Id)
    protected User CreateUser(string role, string email)
    {
        User user = User.Create(0, "Test", role, email, role);
        Database.AddUser(user, "password");
        return Database.Login(email, "password")!;
    }

    protected User CreateClient(string email = "client@club.local")
    {
        return CreateUser("Client", email);
    }

    protected User CreateTrainer(string email = "trainer@club.local")
    {
        return CreateUser("Trainer", email);
    }

    protected int FirstRoomId()
    {
        return Database.GetRooms()[0].Id;
    }

    // Creates a session and returns its Id. roomId 0 means "use the first predefined room".
    protected int CreateSession(string name, int trainerId, string start, string end,
                                int capacity = 10, int roomId = 0)
    {
        if (roomId == 0)
            roomId = FirstRoomId();

        Database.AddSession(name, trainerId, roomId, start, end, capacity);
        return Database.GetTrainerSessions(trainerId).First(s => s.Name == name).Id;
    }

    protected MembershipType TypeByName(string name)
    {
        return Database.GetMembershipTypes().First(t => t.Name == name);
    }

    protected void GiveMonthlyMembership(User client)
    {
        Database.BuyMembership(client.Id, TypeByName("Monthly"), "Card");
    }

    // Runs a raw SELECT that returns one value (for checking things the Database class doesn't expose)
    protected object? Scalar(string sql)
    {
        using var connection = Database.GetConnection();
        using var command = connection.CreateCommand();
        command.CommandText = sql;
        return command.ExecuteScalar();
    }
}
