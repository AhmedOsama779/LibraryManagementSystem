using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.DTOs.Members;
public class MemberDto
{
    public int Id { get; set; }
    public string FullName { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    public DateTime MembershipDate { get; set; }
    public MembershipStatus Status { get; set; }
    public int MaxBooksAllowed { get; set; }
    public int CurrentlyBorrowedCount { get; set; }
}
