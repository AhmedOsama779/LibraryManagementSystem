using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Entities;

public class Book : Common.BaseEntity
{
    public string Title { get; set; } = string.Empty;
    public string Isbn { get; set; } = string.Empty;
    public string? Edition { get; set; }
    public string Language { get; set; } = "English";
    public int? PageCount { get; set; }
    public int? PublicationYear { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Summary { get; set; }
    public string? ShelfLocation { get; set; }

    public int TotalCopies { get; set; } = 1;
    public int AvailableCopies { get; set; } = 1;

    public bool IsAvailable => AvailableCopies > 0;

    public int CategoryId { get; set; }
    public Category Category { get; set; } = null!;

    public int? PublisherId { get; set; }
    public Publisher? Publisher { get; set; }

    public ICollection<BookAuthor> BookAuthors { get; set; } = new List<BookAuthor>();
    public ICollection<BorrowingTransaction> BorrowingTransactions { get; set; } = new List<BorrowingTransaction>();
}
