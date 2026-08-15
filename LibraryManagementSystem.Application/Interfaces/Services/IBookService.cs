using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Books;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IBookService
{
    Task<PagedResult<BookDto>> GetPagedAsync(BookQueryParams query);
    Task<BookDto> GetByIdAsync(int id);
    Task<BookDto> CreateAsync(UpsertBookDto dto);
    Task<BookDto> UpdateAsync(int id, UpsertBookDto dto);
    Task DeleteAsync(int id);
}
