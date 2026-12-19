USE SoccerDB;
GO

CREATE TABLE League (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    Country VARCHAR(50) NOT NULL,
    StartDate DATETIME NOT NULL DEFAULT GETDATE(),
    EndDate DATETIME NOT NULL DEFAULT GETDATE(),
    Enabled BIT NOT NULL DEFAULT 1,
    CHECK (LEN(LTRIM(RTRIM(Name))) >= 2),
    CHECK (LEN(LTRIM(RTRIM(Country))) >= 2),
    CHECK (StartDate <= EndDate)
);

CREATE TABLE Team (
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Name VARCHAR(50) NOT NULL,
    Country VARCHAR(50) NOT NULL,
    PlayersQuantity INT NOT NULL,
    Enabled BIT NOT NULL DEFAULT 1,
    CHECK (LEN(LTRIM(RTRIM(Name))) >= 2),
    CHECK (LEN(LTRIM(RTRIM(Country))) >= 2),
    CHECK (PlayersQuantity >= 11 AND PlayersQuantity <= 22)
);

CREATE TABLE LeagueTeam (
    LeagueId INT NOT NULL,
    TeamId INT NOT NULL,
    PRIMARY KEY (LeagueId, TeamId),
    FOREIGN KEY (LeagueId) REFERENCES League(Id) ON DELETE CASCADE,
    FOREIGN KEY (TeamId) REFERENCES Team(Id) ON DELETE CASCADE
);