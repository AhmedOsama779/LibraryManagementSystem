using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Entities;

public class BorrowingTransaction : Common.BaseEntity
{
    public int BookId { get; set; }
    public Book Book { get; set; } = null!;
    public int MemberId { get; set; }
    public Member Member { get; set; } = null!;

    public Guid ProcessedByUserId { get; set; }
    public string? ProcessedByUserName { get; set; } // denormalized for easy display

    public DateTime BorrowDate { get; set; } = DateTime.UtcNow;
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public Enums.BorrowingStatus Status { get; set; } = Enums.BorrowingStatus.Borrowed;

    public decimal FineAmount { get; set; } = 0m;
    public bool FinePaid { get; set; } = false;
}
