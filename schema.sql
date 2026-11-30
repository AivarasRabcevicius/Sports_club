-- Users of all three roles. Role decides which window they see.
CREATE TABLE Users (
                       Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                       FirstName TEXT NOT NULL,
                       LastName  TEXT NOT NULL,
                       Email     TEXT NOT NULL UNIQUE,
                       Password  TEXT NOT NULL,
                       Role      TEXT NOT NULL CHECK (Role IN ('Administrator', 'Trainer', 'Client'))
);

-- Kinds of membership the club sells (managed by admin)
CREATE TABLE MembershipTypes (
                                 Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                                 Name         TEXT NOT NULL UNIQUE,
                                 DurationDays INTEGER NOT NULL CHECK (DurationDays > 0),
                                 Price        REAL NOT NULL CHECK (Price >= 0)
);

-- A membership a client actually bought
CREATE TABLE Memberships (
                             Id               INTEGER PRIMARY KEY AUTOINCREMENT,
                             ClientId         INTEGER NOT NULL,
                             MembershipTypeId INTEGER NOT NULL,
                             StartDate        TEXT NOT NULL,   -- format yyyy-MM-dd
                             EndDate          TEXT NOT NULL,
                             FOREIGN KEY (ClientId) REFERENCES Users(Id),
                             FOREIGN KEY (MembershipTypeId) REFERENCES MembershipTypes(Id)
);

-- Rooms / facilities (managed by admin)
CREATE TABLE Rooms (
                       Id       INTEGER PRIMARY KEY AUTOINCREMENT,
                       Name     TEXT NOT NULL UNIQUE,
                       Type     TEXT NOT NULL,           -- gym, pool, court...
                       Capacity INTEGER NOT NULL CHECK (Capacity > 0)
);

-- Sessions created by trainers (or admin)
CREATE TABLE TrainingSessions (
                                  Id        INTEGER PRIMARY KEY AUTOINCREMENT,
                                  Name      TEXT NOT NULL,
                                  TrainerId INTEGER NOT NULL,
                                  RoomId    INTEGER NOT NULL,
                                  StartTime TEXT NOT NULL,          -- format yyyy-MM-dd HH:mm
                                  EndTime   TEXT NOT NULL,
                                  Capacity  INTEGER NOT NULL CHECK (Capacity > 0),
                                  Cancelled INTEGER NOT NULL DEFAULT 0,   -- 0 = active, 1 = cancelled
                                  FOREIGN KEY (TrainerId) REFERENCES Users(Id),
                                  FOREIGN KEY (RoomId) REFERENCES Rooms(Id)
);

-- A client booked into a session
CREATE TABLE Bookings (
                          Id         INTEGER PRIMARY KEY AUTOINCREMENT,
                          ClientId   INTEGER NOT NULL,
                          SessionId  INTEGER NOT NULL,
                          BookedAt   TEXT NOT NULL,
                          Attended   INTEGER NOT NULL DEFAULT 0,  -- trainer marks attendance
                          Cancelled  INTEGER NOT NULL DEFAULT 0,
                          UNIQUE (ClientId, SessionId),           -- no double booking
                          FOREIGN KEY (ClientId) REFERENCES Users(Id),
                          FOREIGN KEY (SessionId) REFERENCES TrainingSessions(Id)
);

-- Money paid (used for admin reports)
CREATE TABLE Payments (
                          Id           INTEGER PRIMARY KEY AUTOINCREMENT,
                          ClientId     INTEGER NOT NULL,
                          MembershipId INTEGER,                   -- can be empty for other payments
                          Amount       REAL NOT NULL CHECK (Amount >= 0),
                          PaidAt       TEXT NOT NULL,
                          Method       TEXT NOT NULL,             -- Cash, Card...
                          FOREIGN KEY (ClientId) REFERENCES Users(Id),
                          FOREIGN KEY (MembershipId) REFERENCES Memberships(Id)
);

-- Predefined rooms
INSERT INTO Rooms (Name, Type, Capacity) VALUES
                                             ('Main Gym',          'Gym',   40),
                                             ('Swimming Pool',     'Pool',  20),
                                             ('Basketball Court',  'Court', 12),
                                             ('Yoga Studio',       'Studio', 15);

-- Predefined membership types
INSERT INTO MembershipTypes (Name, DurationDays, Price) VALUES
                                                            ('Day Pass',  1,   5.00),
                                                            ('Monthly',   30,  40.00),
                                                            ('Quarterly', 90,  105.00),
                                                            ('Yearly',    365, 360.00);