using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Training sessions and the clash check
public class DatabaseSessionTests : DatabaseTestBase
{
    // ---------- creating, listing, changing ----------

    [Fact]
    public void AddSession_AppearsInTheTrainersSessions_WithRoomName()
    {
        User trainer = CreateTrainer();
        CreateSession("Yoga", trainer.Id, Time(1, 18), Time(1, 19), capacity: 12);

        TrainingSession session = Database.GetTrainerSessions(trainer.Id).Single();

        Assert.Equal("Yoga", session.Name);
        Assert.Equal(Database.GetRooms()[0].Name, session.RoomName);
        Assert.Equal(12, session.Capacity);
        Assert.Equal(0, session.Booked);
        Assert.Equal("Active", session.Status);
    }

    [Fact]
    public void GetTrainerSessions_OnlyReturnsThatTrainersSessions()
    {
        User anna = CreateTrainer("anna@club.local");
        User tom = CreateTrainer("tom@club.local");
        int otherRoom = Database.GetRooms()[1].Id;

        CreateSession("Annas class", anna.Id, Time(1, 18), Time(1, 19));
        CreateSession("Toms class", tom.Id, Time(1, 18), Time(1, 19), roomId: otherRoom);

        TrainingSession only = Database.GetTrainerSessions(anna.Id).Single();
        Assert.Equal("Annas class", only.Name);
    }

    [Fact]
    public void UpdateSession_ChangesTheValues()
    {
        User trainer = CreateTrainer();
        int id = CreateSession("Yoga", trainer.Id, Time(1, 18), Time(1, 19));

        Database.UpdateSession(id, "Power yoga", FirstRoomId(), Time(2, 9), Time(2, 10), 5);

        TrainingSession updated = Database.GetTrainerSessions(trainer.Id).Single();
        Assert.Equal("Power yoga", updated.Name);
        Assert.Equal(Time(2, 9), updated.StartTime);
        Assert.Equal(5, updated.Capacity);
    }

    [Fact]
    public void CancelSession_SetsTheStatusToCancelled()
    {
        User trainer = CreateTrainer();
        int id = CreateSession("Yoga", trainer.Id, Time(1, 18), Time(1, 19));

        Database.CancelSession(id);

        Assert.Equal("Cancelled", Database.GetTrainerSessions(trainer.Id).Single().Status);
    }

    // ---------- HasConflict ----------

    // Existing session: tomorrow 18:00 - 19:00, same room, same trainer
    [Theory]
    [InlineData(18, 19, true)]    // identical time
    [InlineData(17, 19, true)]    // overlaps the start
    [InlineData(18, 20, true)]    // overlaps the end
    [InlineData(17, 20, true)]    // surrounds it
    [InlineData(17, 18, false)]   // ends exactly when the other starts
    [InlineData(19, 20, false)]   // starts exactly when the other ends
    [InlineData(20, 21, false)]   // completely separate
    public void HasConflict_ChecksTimeOverlap(int startHour, int endHour, bool expected)
    {
        User trainer = CreateTrainer();
        int roomId = FirstRoomId();
        CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));

        bool result = Database.HasConflict(roomId, trainer.Id, Time(1, startHour), Time(1, endHour), 0);

        Assert.Equal(expected, result);
    }

    [Fact]
    public void HasConflict_SameTrainerInAnotherRoom_IsAConflict()
    {
        User trainer = CreateTrainer();
        CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));
        int otherRoom = Database.GetRooms()[1].Id;

        Assert.True(Database.HasConflict(otherRoom, trainer.Id, Time(1, 18), Time(1, 19), 0));
    }

    [Fact]
    public void HasConflict_SameRoomWithAnotherTrainer_IsAConflict()
    {
        User trainer = CreateTrainer("one@club.local");
        User other = CreateTrainer("two@club.local");
        CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));

        Assert.True(Database.HasConflict(FirstRoomId(), other.Id, Time(1, 18), Time(1, 19), 0));
    }

    [Fact]
    public void HasConflict_DifferentRoomAndDifferentTrainer_IsNotAConflict()
    {
        User trainer = CreateTrainer("one@club.local");
        User other = CreateTrainer("two@club.local");
        CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));
        int otherRoom = Database.GetRooms()[1].Id;

        Assert.False(Database.HasConflict(otherRoom, other.Id, Time(1, 18), Time(1, 19), 0));
    }

    [Fact]
    public void HasConflict_IgnoresTheSessionBeingEdited()
    {
        User trainer = CreateTrainer();
        int id = CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));

        Assert.False(Database.HasConflict(FirstRoomId(), trainer.Id, Time(1, 18), Time(1, 19), id));
    }

    [Fact]
    public void HasConflict_IgnoresCancelledSessions()
    {
        User trainer = CreateTrainer();
        int id = CreateSession("Existing", trainer.Id, Time(1, 18), Time(1, 19));
        Database.CancelSession(id);

        Assert.False(Database.HasConflict(FirstRoomId(), trainer.Id, Time(1, 18), Time(1, 19), 0));
    }
}
