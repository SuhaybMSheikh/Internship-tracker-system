CREATE DATABASE InternshipDB;

USE InternshipDB;

CREATE TABLE Students (
    StudentID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(100),
    Major NVARCHAR(50),
    PhoneNumber NVARCHAR(20),
    DateRegistered DATE DEFAULT GETDATE(),
    InternshipStatus NVARCHAR(20) DEFAULT 'Not Applied'
);

ALTER TABLE Students ADD SupervisorID INT FOREIGN KEY REFERENCES Supervisors(SupervisorID);

CREATE TABLE Companies (
    CompanyID INT PRIMARY KEY IDENTITY(1,1),
    CompanyName NVARCHAR(100),
    HRName NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(100),
    Industry NVARCHAR(50),
    Location NVARCHAR(100)
);

CREATE TABLE Supervisors (
    SupervisorID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(100),
    Department NVARCHAR(50),
    PhoneNumber NVARCHAR(20)
);

CREATE TABLE Internships (
    InternshipID INT PRIMARY KEY IDENTITY(1,1),
    CompanyID INT FOREIGN KEY REFERENCES Companies(CompanyID),
    SupervisorID INT FOREIGN KEY REFERENCES Supervisors(SupervisorID),
    Title NVARCHAR(100),
    Description NVARCHAR(500),
    Deadline DATE,
    PostedDate DATE DEFAULT GETDATE(),
    SlotsAvailable INT DEFAULT 1
);

CREATE TABLE Applications (
    ApplicationID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    InternshipID INT FOREIGN KEY REFERENCES Internships(InternshipID),
    ApplicationDate DATE DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending',
    DecisionDate DATE NULL
);

CREATE TABLE Reports (
    ReportID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    InternshipID INT FOREIGN KEY REFERENCES Internships(InternshipID),
    FilePath NVARCHAR(255),
    SubmittedDate DATE DEFAULT GETDATE(),
    Status NVARCHAR(20) DEFAULT 'Pending'
);

CREATE TABLE Evaluations (
    EvaluationID INT PRIMARY KEY IDENTITY(1,1),
    SupervisorID INT FOREIGN KEY REFERENCES Supervisors(SupervisorID),
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    Feedback NVARCHAR(500),
    Score INT,
    EvaluationDate DATE DEFAULT GETDATE()
);

CREATE TABLE Admins (
    AdminID INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(100),
    Email NVARCHAR(100) UNIQUE,
    Password NVARCHAR(100),
    RoleLevel NVARCHAR(50) DEFAULT 'Career Center Staff',
    LastLoginDate DATE NULL
);

CREATE TABLE Logbooks (
    LogbookID INT PRIMARY KEY IDENTITY(1,1),
    StudentID INT FOREIGN KEY REFERENCES Students(StudentID),
    InternshipID INT FOREIGN KEY REFERENCES Internships(InternshipID),
    WeekNumber INT,
    Notes NVARCHAR(500),
    FilePath NVARCHAR(255),
    SubmittedDate DATE DEFAULT GETDATE()
);