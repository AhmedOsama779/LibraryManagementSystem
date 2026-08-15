using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;
using LibraryManagementSystem.Domain.Enums;

namespace LibraryManagementSystem.Application.DTOs.Members;

public class UpsertMemberDto
{
    [Required, MaxLength(150)]
    public string FullName { get; set; } = string.Empty;
    [Required, EmailAddress]
    public string Email { get; set; } = string.Empty;
    public string? Phone { get; set; }
    public string? Address { get; set; }
    [Range(1, 20)]
    public int MaxBooksAllowed { get; set; } = 3;
    public MembershipStatus Status { get; set; } = MembershipStatus.Active;
}
