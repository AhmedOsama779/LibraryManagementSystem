using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.DTOs.Borrowing;
public class BorrowingTransactionDto
{
    public int Id { get; set; }
    public int BookId { get; set; }
    public string BookTitle { get; set; } = string.Empty;
    public int MemberId { get; set; }
    public string MemberName { get; set; } = string.Empty;
    public Guid ProcessedByUserId { get; set; }
    public string? ProcessedByUserName { get; set; }
    public DateTime BorrowDate { get; set; }
    public DateTime DueDate { get; set; }
    public DateTime? ReturnDate { get; set; }
    public BorrowingStatus Status { get; set; }
    public decimal FineAmount { get; set; }
    public bool FinePaid { get; set; }
}
