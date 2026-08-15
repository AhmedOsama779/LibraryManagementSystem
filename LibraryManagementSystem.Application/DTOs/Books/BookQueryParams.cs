using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.Common;

namespace LibraryManagementSystem.Application.DTOs.Books;
public class BookQueryParams : PaginationParams
{
    public int? CategoryId { get; set; }
    public int? AuthorId { get; set; }
    public int? PublisherId { get; set; }
    public bool? AvailableOnly { get; set; }
}
