using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace LibraryManagementSystem.Domain.Entities
{
    public class Publisher : Common.BaseEntity
    {
        public string Name { get; set; } = string.Empty;
        public string? Address { get; set; } 
        public string? ContactEmail { get; set; }
        public string? Website {get; set; }
        public ICollection<Book> Books { get; set; } = new List<Book>();
    }
}
