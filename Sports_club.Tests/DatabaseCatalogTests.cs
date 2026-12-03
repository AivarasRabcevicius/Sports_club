using Microsoft.Data.Sqlite;
using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Membership types and rooms (the admin's data)
public class DatabaseCatalogTests : DatabaseTestBase
{
    // ---------- membership types ----------

    [Fact]
    public void AddMembershipType_AppearsInTheList()
    {
        Database.AddMembershipType("Student", 30, 25.5);

        MembershipType added = Database.GetMembershipTypes().Single(t => t.Name == "Student");
        Assert.Equal(30, added.DurationDays);
        Assert.Equal(25.5, added.Price);
    }

    [Fact]
    public void AddMembershipType_WithDuplicateName_Throws()
    {
        var ex = Assert.Throws<SqliteException>(() => Database.AddMembershipType("Monthly", 30, 10));

        Assert.Equal(19, ex.SqliteErrorCode);
    }

    [Fact]
    public void AddMembershipType_WithZeroDuration_IsRejectedByTheDatabase()
    {
        Assert.Throws<SqliteException>(() => Database.AddMembershipType("Broken", 0, 10));
    }

    [Fact]
    public void UpdateMembershipType_ChangesTheValues()
    {
        MembershipType monthly = TypeByName("Monthly");

        Database.UpdateMembershipType(monthly.Id, "Monthly", 31, 45);

        MembershipType updated = Database.GetMembershipTypes().Single(t => t.Id == monthly.Id);
        Assert.Equal(31, updated.DurationDays);
        Assert.Equal(45, updated.Price);
    }

    [Fact]
    public void DeleteMembershipType_RemovesUnusedType()
    {
        MembershipType dayPass = TypeByName("Day Pass");

        Database.DeleteMembershipType(dayPass.Id);

        Assert.DoesNotContain(Database.GetMembershipTypes(), t => t.Name == "Day Pass");
    }

    [Fact]
    public void DeleteMembershipType_BoughtByAClient_IsRejectedByForeignKey()
    {
        User client = CreateClient();
        GiveMonthlyMembership(client);

        Assert.Throws<SqliteException>(() => Database.DeleteMembershipType(TypeByName("Monthly").Id));
    }

    // ---------- rooms ----------

    [Fact]
    public void AddRoom_AppearsInTheList()
    {
        Database.AddRoom("Tennis Court", "Court", 4);

        Room room = Database.GetRooms().Single(r => r.Name == "Tennis Court");
        Assert.Equal("Court", room.Type);
        Assert.Equal(4, room.Capacity);
    }

    [Fact]
    public void AddRoom_WithDuplicateName_Throws()
    {
        var ex = Assert.Throws<SqliteException>(() => Database.AddRoom("Main Gym", "Gym", 10));

        Assert.Equal(19, ex.SqliteErrorCode);
    }

    [Fact]
    public void UpdateRoom_ChangesTheValues()
    {
        Room gym = Database.GetRooms().Single(r => r.Name == "Main Gym");

        Database.UpdateRoom(gym.Id, "Big Gym", "Gym", 60);

        Room updated = Database.GetRooms().Single(r => r.Id == gym.Id);
        Assert.Equal("Big Gym", updated.Name);
        Assert.Equal(60, updated.Capacity);
    }

    [Fact]
    public void DeleteRoom_RemovesUnusedRoom()
    {
        Room pool = Database.GetRooms().Single(r => r.Name == "Swimming Pool");

        Database.DeleteRoom(pool.Id);

        Assert.DoesNotContain(Database.GetRooms(), r => r.Name == "Swimming Pool");
    }

    [Fact]
    public void DeleteRoom_UsedBySession_IsRejectedByForeignKey()
    {
        User trainer = CreateTrainer();
        CreateSession("Yoga", trainer.Id, Time(1, 18), Time(1, 19));

        Assert.Throws<SqliteException>(() => Database.DeleteRoom(FirstRoomId()));
    }
}
