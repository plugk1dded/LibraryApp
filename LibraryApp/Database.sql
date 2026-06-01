CREATE DATABASE LibraryDB;
GO

USE LibraryDB;
GO

CREATE TABLE dbo.Books
(
    Id INT IDENTITY(1,1) PRIMARY KEY,
    Title NVARCHAR(200) NOT NULL,
    Author NVARCHAR(200) NOT NULL,
    [Year] INT NOT NULL
);
GO

INSERT INTO dbo.Books (Title, Author, [Year])
VALUES
    (N'Война и мир', N'Толстой', 1869),
    (N'Преступление и наказание', N'Достоевский', 1866);
GO
