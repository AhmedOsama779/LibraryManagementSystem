using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Application.DTOs.Borrowing;
public class BorrowRequestDto
{
    [Required]
    public int BookId { get; set; }
    [Required]
    public int MemberId { get; set; }
    public DateTime? DueDate { get; set; } 
}
