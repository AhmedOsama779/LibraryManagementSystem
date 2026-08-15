/* ==========================================================================
   Library Management System - Sample Seed Data
   Run after 01_schema.sql. Roles and the bootstrap Administrator account
   are created automatically by the API on first run (see DbInitializer) -
   this script seeds the library catalog: categories, publishers, authors,
   books, members, and one example transaction.
   ========================================================================== */

USE LibraryManagementSystemDb;
GO

INSERT INTO Categories (Name, Description) VALUES
    (N'Fiction', N'Novels and short story collections'),
    (N'Science & Technology', N'Computing, engineering, and applied science'),
    (N'History', N'Historical accounts and analysis'),
    (N'Business', N'Management, economics, and entrepreneurship'),
    (N'Children', N'Books for younger readers');

INSERT INTO Publishers (Name, Address, ContactEmail, Website) VALUES
    (N'Penguin Random House', N'1745 Broadway, New York, NY', N'contact@penguinrandomhouse.com', N'https://www.penguinrandomhouse.com'),
    (N'O''Reilly Media', N'1005 Gravenstein Hwy North, Sebastopol, CA', N'info@oreilly.com', N'https://www.oreilly.com'),
    (N'HarperCollins', N'195 Broadway, New York, NY', N'contact@harpercollins.com', N'https://www.harpercollins.com');

INSERT INTO Authors (FirstName, LastName, Biography, Nationality) VALUES
    (N'George', N'Orwell', N'English novelist and essayist, author of "1984" and "Animal Farm".', N'British'),
    (N'Robert C.', N'Martin', N'Software engineer, author of "Clean Code" and "Clean Architecture".', N'American'),
    (N'Yuval Noah', N'Harari', N'Historian and author of "Sapiens" and "Homo Deus".', N'Israeli'),
    (N'Agatha', N'Christie', N'English writer known for detective novels.', N'British');

INSERT INTO Books (Title, Isbn, Language, PageCount, PublicationYear, Summary, ShelfLocation, TotalCopies, AvailableCopies, CategoryId, PublisherId) VALUES
    (N'1984', N'9780451524935', N'English', 328, 1949, N'A dystopian social science fiction novel.', N'A1-01', 4, 4,
        (SELECT Id FROM Categories WHERE Name = N'Fiction'), (SELECT Id FROM Publishers WHERE Name = N'Penguin Random House')),
    (N'Clean Code', N'9780132350884', N'English', 464, 2008, N'A handbook of agile software craftsmanship.', N'B2-05', 3, 3,
        (SELECT Id FROM Categories WHERE Name = N'Science & Technology'), (SELECT Id FROM Publishers WHERE Name = N'O''Reilly Media')),
    (N'Sapiens: A Brief History of Humankind', N'9780062316097', N'English', 443, 2011, N'An exploration of how Homo sapiens came to dominate the world.', N'C1-12', 2, 2,
        (SELECT Id FROM Categories WHERE Name = N'History'), (SELECT Id FROM Publishers WHERE Name = N'HarperCollins')),
    (N'Murder on the Orient Express', N'9780062693662', N'English', 256, 1934, N'A classic Hercule Poirot mystery.', N'A1-07', 2, 2,
        (SELECT Id FROM Categories WHERE Name = N'Fiction'), (SELECT Id FROM Publishers WHERE Name = N'HarperCollins'));

INSERT INTO BookAuthors (BookId, AuthorId) VALUES
    ((SELECT Id FROM Books WHERE Isbn = N'9780451524935'), (SELECT Id FROM Authors WHERE LastName = N'Orwell')),
    ((SELECT Id FROM Books WHERE Isbn = N'9780132350884'), (SELECT Id FROM Authors WHERE LastName = N'Martin')),
    ((SELECT Id FROM Books WHERE Isbn = N'9780062316097'), (SELECT Id FROM Authors WHERE LastName = N'Harari')),
    ((SELECT Id FROM Books WHERE Isbn = N'9780062693662'), (SELECT Id FROM Authors WHERE LastName = N'Christie'));

INSERT INTO Members (FullName, Email, Phone, MembershipDate, Status, MaxBooksAllowed) VALUES
    (N'Sara Ahmed', N'sara.ahmed@example.com', N'+20-100-000-0001', SYSUTCDATETIME(), N'Active', 3),
    (N'Omar Khaled', N'omar.khaled@example.com', N'+20-100-000-0002', SYSUTCDATETIME(), N'Active', 5),
    (N'Laila Hassan', N'laila.hassan@example.com', N'+20-100-000-0003', SYSUTCDATETIME(), N'Active', 3);
GO