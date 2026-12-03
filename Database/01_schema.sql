/* =====================================================================
   SchoolPortal - Database script (ADO.NET assignment)
   Run this whole file in SSMS (press F5). It is safe to run again.
   ===================================================================== */

IF DB_ID('SchoolPortalDb') IS NULL
    CREATE DATABASE SchoolPortalDb;
GO

USE SchoolPortalDb;
GO

/* ---------------------------------------------------------------------
   TABLES
   Users (1) ----< (many) Courses      one teacher creates many courses
   --------------------------------------------------------------------- */

IF OBJECT_ID('dbo.Users', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Users
    (
        Id            INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Users PRIMARY KEY,
        Name          NVARCHAR(100)     NOT NULL,
        DateOfBirth   DATE              NOT NULL,
        Designation   NVARCHAR(10)      NOT NULL
                      CONSTRAINT CK_Users_Designation CHECK (Designation IN ('Student', 'Teacher')),
        Email         NVARCHAR(256)     NOT NULL CONSTRAINT UQ_Users_Email UNIQUE,
        PasswordHash  NVARCHAR(200)     NOT NULL,   -- BCrypt hash, never the plain password
        CreatedAt     DATETIME2         NOT NULL CONSTRAINT DF_Users_CreatedAt DEFAULT SYSUTCDATETIME()
    );
END
GO

IF OBJECT_ID('dbo.Courses', 'U') IS NULL
BEGIN
    CREATE TABLE dbo.Courses
    (
        Id               INT IDENTITY(1,1) NOT NULL CONSTRAINT PK_Courses PRIMARY KEY,
        Code             NVARCHAR(20)      NOT NULL CONSTRAINT UQ_Courses_Code UNIQUE,
        Title            NVARCHAR(150)     NOT NULL,
        Description      NVARCHAR(1000)    NULL,
        Credits          INT               NOT NULL
                         CONSTRAINT CK_Courses_Credits CHECK (Credits BETWEEN 1 AND 10),
        CreatedByUserId  INT               NOT NULL
                         CONSTRAINT FK_Courses_Users FOREIGN KEY REFERENCES dbo.Users(Id),
        CreatedAt        DATETIME2         NOT NULL CONSTRAINT DF_Courses_CreatedAt DEFAULT SYSUTCDATETIME(),
        UpdatedAt        DATETIME2         NULL
    );
END
GO

/* ---------------------------------------------------------------------
   STORED PROCEDURES (used by CourseRepository)
   UserRepository uses inline parameterized SQL instead, so the project
   shows both styles.
   --------------------------------------------------------------------- */

-- READ ALL: JOIN with Users to show who created each course
CREATE OR ALTER PROCEDURE dbo.sp_Courses_GetAll
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  c.Id, c.Code, c.Title, c.Description, c.Credits,
            c.CreatedByUserId, u.Name AS CreatedByName,
            c.CreatedAt, c.UpdatedAt
    FROM    dbo.Courses c
    INNER JOIN dbo.Users u ON u.Id = c.CreatedByUserId
    ORDER BY c.Code;
END
GO

-- READ ONE
CREATE OR ALTER PROCEDURE dbo.sp_Courses_GetById
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    SELECT  c.Id, c.Code, c.Title, c.Description, c.Credits,
            c.CreatedByUserId, u.Name AS CreatedByName,
            c.CreatedAt, c.UpdatedAt
    FROM    dbo.Courses c
    INNER JOIN dbo.Users u ON u.Id = c.CreatedByUserId
    WHERE   c.Id = @Id;
END
GO

-- CREATE: returns the new Id
CREATE OR ALTER PROCEDURE dbo.sp_Courses_Create
    @Code            NVARCHAR(20),
    @Title           NVARCHAR(150),
    @Description     NVARCHAR(1000),
    @Credits         INT,
    @CreatedByUserId INT
AS
BEGIN
    SET NOCOUNT ON;
    INSERT INTO dbo.Courses (Code, Title, Description, Credits, CreatedByUserId)
    VALUES (@Code, @Title, @Description, @Credits, @CreatedByUserId);

    SELECT CAST(SCOPE_IDENTITY() AS INT) AS NewId;
END
GO

-- UPDATE: returns number of rows changed (0 = not found)
CREATE OR ALTER PROCEDURE dbo.sp_Courses_Update
    @Id          INT,
    @Code        NVARCHAR(20),
    @Title       NVARCHAR(150),
    @Description NVARCHAR(1000),
    @Credits     INT
AS
BEGIN
    SET NOCOUNT ON;
    UPDATE dbo.Courses
    SET    Code = @Code,
           Title = @Title,
           Description = @Description,
           Credits = @Credits,
           UpdatedAt = SYSUTCDATETIME()
    WHERE  Id = @Id;

    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

-- DELETE: returns number of rows deleted (0 = not found)
CREATE OR ALTER PROCEDURE dbo.sp_Courses_Delete
    @Id INT
AS
BEGIN
    SET NOCOUNT ON;
    DELETE FROM dbo.Courses WHERE Id = @Id;
    SELECT @@ROWCOUNT AS RowsAffected;
END
GO

PRINT 'SchoolPortalDb is ready.';
