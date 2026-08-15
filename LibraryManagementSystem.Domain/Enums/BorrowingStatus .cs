using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Enums
{
    public enum BorrowingStatus
    {
        Borrowed=1,
        Returned=2,
        Overdue=3,
        Lost=4
    }
}
