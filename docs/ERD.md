# Entity Relationship Diagram

```mermaid
erDiagram
    CATEGORY ||--o{ BOOK : "classifies"
    PUBLISHER ||--o{ BOOK : "publishes"
    BOOK ||--o{ BOOK_AUTHOR : "has"
    AUTHOR ||--o{ BOOK_AUTHOR : "writes"
    BOOK ||--o{ BORROWING_TRANSACTION : "is borrowed in"
    MEMBER ||--o{ BORROWING_TRANSACTION : "makes"
    USER ||--o{ BORROWING_TRANSACTION : "processes"
    USER ||--o{ ACTIVITY_LOG : "generates"
    USER ||--o{ REFRESH_TOKEN : "owns"
    USER }o--o{ ROLE : "has"

    CATEGORY {
        int Id PK
        string Name
        string Description
    }
    PUBLISHER {
        int Id PK
        string Name
        string Address
        string ContactEmail
    }
    AUTHOR {
        int Id PK
        string FirstName
        string LastName
        string Biography
        string Nationality
    }
    BOOK {
        int Id PK
        string Title
        string Isbn
        string Language
        int PageCount
        int PublicationYear
        int TotalCopies
        int AvailableCopies
        int CategoryId FK
        int PublisherId FK
    }
    BOOK_AUTHOR {
        int BookId FK
        int AuthorId FK
    }
    MEMBER {
        int Id PK
        string FullName
        string Email
        string Status
        int MaxBooksAllowed
    }
    USER {
        guid Id PK
        string FullName
        string Email
        bool IsActive
    }
    ROLE {
        guid Id PK
        string Name
    }
    BORROWING_TRANSACTION {
        int Id PK
        int BookId FK
        int MemberId FK
        guid ProcessedByUserId FK
        datetime BorrowDate
        datetime DueDate
        datetime ReturnDate
        string Status
        decimal FineAmount
    }
    ACTIVITY_LOG {
        long Id PK
        guid UserId FK
        string Action
        string EntityName
        string EntityId
        datetime Timestamp
    }
    REFRESH_TOKEN {
        int Id PK
        guid UserId FK
        string Token
        datetime ExpiresAt
    }
```

**Design notes**

- **Book ↔ Author** is many-to-many via `BookAuthor`, satisfying "multiple authors per book" while also letting one author link to several books.
- **Category** and **Publisher** are lookup tables rather than free-text fields on `Book`, keeping the catalog normalized and filterable.
- **Book.AvailableCopies** is the source of truth for "in/out" status - `IsAvailable` is a computed C# property, not a stored column, so the two can never drift out of sync.
- **ActivityLog** and **RefreshToken** reference `User.Id` but aren't EF navigation properties on `ApplicationUser` - the audit trail stays append-only and independent of user lifecycle, so a deactivated user's history is still readable.
