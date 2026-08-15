using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Application.DTOs.Borrowing;

public class ReturnRequestDto
{
    public bool MarkAsLost { get; set; } = false;
}
