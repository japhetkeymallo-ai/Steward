-- Only one row is allowed: the church's current mission and vision
CREATE TABLE IF NOT EXISTS MissionVision (
    Id      INTEGER PRIMARY KEY CHECK (Id = 1),
    Mission TEXT NOT NULL,
    Vision  TEXT NOT NULL
);

-- Starting text
INSERT OR IGNORE INTO MissionVision (Id, Mission, Vision) VALUES (
    1,
    '“The Spirit of the Lord is on me, because he has anointed me to proclaim good news to the poor. He has sent me to proclaim freedom for the prisoners and recovery of sight for the blind,
to set the oppressed free, to proclaim the year of the Lord’s favor.”',
    '“The Spirit of the Lord is on me, because he has anointed me to proclaim good news to the poor. He has sent me to proclaim freedom for the prisoners and recovery of sight for the blind,
to set the oppressed free, to proclaim the year of the Lord’s favor.”'
);

CREATE TABLE IF NOT EXISTS Demographics (
    Id   INTEGER PRIMARY KEY,
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Phases (
    Id   INTEGER PRIMARY KEY,   -- also the order of the phases
    Name TEXT NOT NULL UNIQUE
);

CREATE TABLE IF NOT EXISTS Members (
    Id            INTEGER PRIMARY KEY AUTOINCREMENT,
    FirstName     TEXT NOT NULL,
    LastName      TEXT NOT NULL,
    Birthdate     TEXT NOT NULL,          -- YYYY-MM-DD
    DemographicId INTEGER NOT NULL REFERENCES Demographics(Id),
    PhaseId       INTEGER NOT NULL DEFAULT 1 REFERENCES Phases(Id)
);

-- One row each time a member changes phase
CREATE TABLE IF NOT EXISTS PhaseHistory (
    Id        INTEGER PRIMARY KEY AUTOINCREMENT,
    MemberId  INTEGER NOT NULL REFERENCES Members(Id) ON DELETE CASCADE,
    PhaseId   INTEGER NOT NULL REFERENCES Phases(Id),
    ChangedOn TEXT NOT NULL DEFAULT (date('now', 'localtime'))
);

INSERT OR IGNORE INTO Demographics (Id, Name) VALUES
    (1, 'Men'), (2, 'Women'), (3, 'Young Professionals'),
    (4, 'College'), (5, 'High Schoolers'), (6, 'Senior High'),
    (7, 'Teens'), (8, 'Pre Teens'), (9, 'Children');

INSERT OR IGNORE INTO Phases (Id, Name) VALUES
    (1, 'Come & See 1'), (2, 'Come & See 2'), (3, 'Follow Me'),
    (4, 'Be With Me'), (5, 'Remain in Me');