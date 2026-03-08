-- Library Management System Database Schema
-- SQL Server

-- Drop existing tables if they exist
IF OBJECT_ID('BorrowTransactions', 'U') IS NOT NULL DROP TABLE BorrowTransactions;
IF OBJECT_ID('Books', 'U') IS NOT NULL DROP TABLE Books;
IF OBJECT_ID('Members', 'U') IS NOT NULL DROP TABLE Members;

-- Books Table
CREATE TABLE Books (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200) NOT NULL,
    ISBN NVARCHAR(20) NOT NULL,
    Category NVARCHAR(100) NOT NULL,
    TotalCopies INT NOT NULL,
    AvailableCopies INT NOT NULL,
    IsDeleted BIT NOT NULL DEFAULT 0,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE INDEX IX_Books_ISBN ON Books(ISBN);
CREATE INDEX IX_Books_Title ON Books(Title);
CREATE INDEX IX_Books_Author ON Books(Author);
CREATE INDEX IX_Books_IsDeleted ON Books(IsDeleted);

-- Members Table
CREATE TABLE Members (
    Id INT PRIMARY KEY IDENTITY(1,1),
    Name NVARCHAR(200) NOT NULL,
    Email NVARCHAR(200) NOT NULL,
    Phone NVARCHAR(20) NOT NULL,
    MembershipDate DATETIME2 NOT NULL,
    IsActive BIT NOT NULL DEFAULT 1,
    CreatedAt DATETIME2 NOT NULL DEFAULT GETDATE()
);

CREATE INDEX IX_Members_Email ON Members(Email);
CREATE INDEX IX_Members_IsActive ON Members(IsActive);

-- BorrowTransactions Table
CREATE TABLE BorrowTransactions (
    Id INT PRIMARY KEY IDENTITY(1,1),
    BookId INT NOT NULL FOREIGN KEY REFERENCES Books(Id),
    MemberId INT NOT NULL FOREIGN KEY REFERENCES Members(Id),
    BorrowDate DATETIME2 NOT NULL,
    ExpectedReturnDate DATETIME2 NOT NULL,
    ActualReturnDate DATETIME2 NULL,
    OverdueDays INT NOT NULL DEFAULT 0,
    Fine DECIMAL(10,2) NOT NULL DEFAULT 0,
    Status NVARCHAR(20) NOT NULL DEFAULT 'Active'
);

CREATE INDEX IX_BorrowTransactions_BookId ON BorrowTransactions(BookId);
CREATE INDEX IX_BorrowTransactions_MemberId ON BorrowTransactions(MemberId);
CREATE INDEX IX_BorrowTransactions_BorrowDate ON BorrowTransactions(BorrowDate);
CREATE INDEX IX_BorrowTransactions_Status ON BorrowTransactions(Status);
CREATE INDEX IX_BorrowTransactions_ExpectedReturnDate ON BorrowTransactions(ExpectedReturnDate);

-- Seed Data
-- Books
INSERT INTO Books (Title, Author, ISBN, Category, TotalCopies, AvailableCopies, CreatedAt) VALUES
('Clean Code', 'Robert C. Martin', '978-0132350884', 'Programming', 5, 5, GETDATE()),
('Design Patterns', 'Gang of Four', '978-0201633610', 'Programming', 3, 3, GETDATE()),
('The Pragmatic Programmer', 'Andrew Hunt', '978-0135957059', 'Programming', 4, 4, GETDATE()),
('Domain-Driven Design', 'Eric Evans', '978-0321125217', 'Software Architecture', 2, 2, GETDATE()),
('Refactoring', 'Martin Fowler', '978-0134757599', 'Programming', 3, 3, GETDATE()),
('Introduction to Algorithms', 'Thomas H. Cormen', '978-0262033848', 'Computer Science', 4, 4, GETDATE()),
('The Mythical Man-Month', 'Frederick Brooks', '978-0201835953', 'Software Engineering', 2, 2, GETDATE()),
('Code Complete', 'Steve McConnell', '978-0735619678', 'Programming', 3, 3, GETDATE()),
('Head First Design Patterns', 'Eric Freeman', '978-0596007126', 'Programming', 5, 5, GETDATE()),
('Clean Architecture', 'Robert C. Martin', '978-0134494166', 'Software Architecture', 4, 4, GETDATE());

-- Members
INSERT INTO Members (Name, Email, Phone, MembershipDate, IsActive, CreatedAt) VALUES
('Ahmed Hassan', 'ahmed.hassan@email.com', '+20-123-456-7890', GETDATE(), 1, GETDATE()),
('Fatima Ali', 'fatima.ali@email.com', '+20-123-456-7891', GETDATE(), 1, GETDATE()),
('Mohamed Ibrahim', 'mohamed.ibrahim@email.com', '+20-123-456-7892', GETDATE(), 1, GETDATE()),
('Sara Mahmoud', 'sara.mahmoud@email.com', '+20-123-456-7893', GETDATE(), 1, GETDATE()),
('Omar Khaled', 'omar.khaled@email.com', '+20-123-456-7894', GETDATE(), 1, GETDATE());

-- Sample Transactions (some active, some returned, some overdue)
INSERT INTO BorrowTransactions (BookId, MemberId, BorrowDate, ExpectedReturnDate, ActualReturnDate, Status, OverdueDays, Fine) VALUES
(1, 1, DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, -6, GETDATE()), DATEADD(DAY, -5, GETDATE()), 'Returned', 0, 0),
(2, 2, DATEADD(DAY, -25, GETDATE()), DATEADD(DAY, -11, GETDATE()), DATEADD(DAY, -8, GETDATE()), 'Overdue', 3, 15),
(3, 3, DATEADD(DAY, -10, GETDATE()), DATEADD(DAY, 4, GETDATE()), NULL, 'Active', 0, 0),
(4, 4, DATEADD(DAY, -20, GETDATE()), DATEADD(DAY, -6, GETDATE()), NULL, 'Active', 0, 0),
(5, 5, DATEADD(DAY, -5, GETDATE()), DATEADD(DAY, 9, GETDATE()), NULL, 'Active', 0, 0);

-- Update available copies based on active transactions
UPDATE Books SET AvailableCopies = TotalCopies - (
    SELECT COUNT(*) FROM BorrowTransactions 
    WHERE BorrowTransactions.BookId = Books.Id AND Status = 'Active'
);

PRINT 'Database schema created and seeded successfully';
