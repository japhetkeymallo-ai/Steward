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