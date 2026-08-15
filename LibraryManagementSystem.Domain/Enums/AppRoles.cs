using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Enums
{
    public static class AppRoles
    {
        public const string Administrator = "Administrator";
        public const string Librarian = "Librarian";
        public const string Staff = "Staff";
        public static readonly string[] All = { Administrator, Librarian, Staff };
    }
}
