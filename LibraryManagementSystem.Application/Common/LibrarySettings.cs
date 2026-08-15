using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Application.Common;

public class LibrarySettings
{
    public const string SectionName = "Library";
    public int DefaultLoanPeriodDays { get; set; } = 14;
    public decimal FinePerDayOverdue { get; set; } = 5.0m;
}
