using Sports_club;   // change this to your project's namespace if it is different

namespace Sports_club.Tests;

// Booking rules (BookSession), cancelling, and what each side can see afterwards
public class DatabaseBookingTests : DatabaseTestBase
{
    // A session tomorrow 18:00 - 19:00 (daysAhead can be negative for the past)
    private int NewSession(User trainer, int capacity = 10, int daysAhead = 1, string name = "Yoga")
    {
        return CreateSession(name, trainer.Id, Time(daysAhead, 18), Time(daysAhead, 19), capacity);
    }

    // ---------- the booking rules ----------

    [Fact]
    public void BookSession_WithoutMembership_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        int sessionId = NewSession(trainer);

        string? error = Database.BookSession(client.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("membership", error!, StringComparison.OrdinalIgnoreCase);
        Assert.Empty(Database.GetClientBookings(client.Id));
    }

    [Fact]
    public void BookSession_WithValidMembership_Succeeds()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer);

        string? error = Database.BookSession(client.Id, sessionId);

        Assert.Null(error);
        BookingInfo booking = Database.GetClientBookings(client.Id).Single();
        Assert.Equal("Yoga", booking.SessionName);
        Assert.Equal("Booked", booking.Status);
    }

    [Fact]
    public void BookSession_WhenMembershipDoesNotCoverTheSessionDate_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);                 // valid for 30 days
        int sessionId = NewSession(trainer, daysAhead: 60);

        string? error = Database.BookSession(client.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("valid on", error!);
    }

    [Fact]
    public void BookSession_WhenSessionIsFull_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User first = CreateClient("first@club.local");
        User second = CreateClient("second@club.local");
        GiveMonthlyMembership(first);
        GiveMonthlyMembership(second);
        int sessionId = NewSession(trainer, capacity: 1);

        Assert.Null(Database.BookSession(first.Id, sessionId));
        string? error = Database.BookSession(second.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("full", error!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BookSession_SameSessionTwice_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer);

        Database.BookSession(client.Id, sessionId);
        string? error = Database.BookSession(client.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("already", error!, StringComparison.OrdinalIgnoreCase);
        Assert.Single(Database.GetClientBookings(client.Id));
    }

    [Fact]
    public void BookSession_CancelledSession_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer);
        Database.CancelSession(sessionId);

        string? error = Database.BookSession(client.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("cancelled", error!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BookSession_SessionInThePast_ReturnsAnError()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer, daysAhead: -1);

        string? error = Database.BookSession(client.Id, sessionId);

        Assert.NotNull(error);
        Assert.Contains("started", error!, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public void BookSession_UnknownSession_ReturnsAnError()
    {
        User client = CreateClient();
        GiveMonthlyMembership(client);

        string? error = Database.BookSession(client.Id, 9999);

        Assert.NotNull(error);
    }

    // ---------- cancelling ----------

    [Fact]
    public void CancelBooking_FreesThePlaceForSomeoneElse()
    {
        User trainer = CreateTrainer();
        User first = CreateClient("first@club.local");
        User second = CreateClient("second@club.local");
        GiveMonthlyMembership(first);
        GiveMonthlyMembership(second);
        int sessionId = NewSession(trainer, capacity: 1);

        Database.BookSession(first.Id, sessionId);
        Database.CancelBooking(Database.GetClientBookings(first.Id).Single().Id);

        Assert.Equal("Cancelled", Database.GetClientBookings(first.Id).Single().Status);
        Assert.Null(Database.BookSession(second.Id, sessionId));
    }

    [Fact]
    public void BookSession_AfterCancelling_ReactivatesTheOldBooking()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer);

        Database.BookSession(client.Id, sessionId);
        Database.CancelBooking(Database.GetClientBookings(client.Id).Single().Id);
        string? error = Database.BookSession(client.Id, sessionId);

        Assert.Null(error);
        BookingInfo booking = Database.GetClientBookings(client.Id).Single();   // still only one row
        Assert.Equal("Booked", booking.Status);
    }

    [Fact]
    public void CancelSession_CancelsEveryBookingInIt()
    {
        User trainer = CreateTrainer();
        User first = CreateClient("first@club.local");
        User second = CreateClient("second@club.local");
        GiveMonthlyMembership(first);
        GiveMonthlyMembership(second);
        int sessionId = NewSession(trainer);
        Database.BookSession(first.Id, sessionId);
        Database.BookSession(second.Id, sessionId);

        Database.CancelSession(sessionId);

        Assert.Equal("Cancelled", Database.GetClientBookings(first.Id).Single().Status);
        Assert.Equal("Cancelled", Database.GetClientBookings(second.Id).Single().Status);
        Assert.Empty(Database.GetSessionClients(sessionId));
    }

    // ---------- what the trainer and the other clients see ----------

    [Fact]
    public void GetSessionClients_ListsBookedClients_AndNotCancelledOnes()
    {
        User trainer = CreateTrainer();
        User kept = CreateClient("kept@club.local");
        User left = CreateClient("left@club.local");
        GiveMonthlyMembership(kept);
        GiveMonthlyMembership(left);
        int sessionId = NewSession(trainer);
        Database.BookSession(kept.Id, sessionId);
        Database.BookSession(left.Id, sessionId);

        Database.CancelBooking(Database.GetClientBookings(left.Id).Single().Id);

        User listed = Database.GetSessionClients(sessionId).Single();
        Assert.Equal("kept@club.local", listed.Email);
    }

    [Fact]
    public void GetTrainerSessions_CountsOnlyActiveBookings()
    {
        User trainer = CreateTrainer();
        User first = CreateClient("first@club.local");
        User second = CreateClient("second@club.local");
        GiveMonthlyMembership(first);
        GiveMonthlyMembership(second);
        int sessionId = NewSession(trainer);
        Database.BookSession(first.Id, sessionId);
        Database.BookSession(second.Id, sessionId);

        Database.CancelBooking(Database.GetClientBookings(second.Id).Single().Id);

        Assert.Equal(1, Database.GetTrainerSessions(trainer.Id).Single().Booked);
    }

    [Fact]
    public void GetUpcomingSessions_ExcludesPastAndCancelledSessions()
    {
        User trainer = CreateTrainer();
        int otherRoom = Database.GetRooms()[1].Id;
        int thirdRoom = Database.GetRooms()[2].Id;

        CreateSession("Future", trainer.Id, Time(1, 18), Time(1, 19));
        CreateSession("Past", trainer.Id, Time(-1, 18), Time(-1, 19), roomId: otherRoom);
        int cancelledId = CreateSession("Cancelled", trainer.Id, Time(2, 18), Time(2, 19), roomId: thirdRoom);
        Database.CancelSession(cancelledId);

        List<TrainingSession> upcoming = Database.GetUpcomingSessions();

        Assert.Single(upcoming);
        Assert.Equal("Future", upcoming[0].Name);
        Assert.Equal(trainer.FullName, upcoming[0].TrainerName);
    }

    [Fact]
    public void GetClientBookings_ShowsPastBookingsAsPast()
    {
        User trainer = CreateTrainer();
        User client = CreateClient();
        GiveMonthlyMembership(client);
        int sessionId = NewSession(trainer, daysAhead: 1);

        Database.BookSession(client.Id, sessionId);

        // Move the session into the past directly, as if time had passed
        Database.UpdateSession(sessionId, "Yoga", FirstRoomId(), Time(-1, 18), Time(-1, 19), 10);

        Assert.Equal("Past", Database.GetClientBookings(client.Id).Single().Status);
    }
}
