using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Authors;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IAuthorService
{
    Task<IReadOnlyList<AuthorDto>> GetAllAsync();
    Task<AuthorDto> GetByIdAsync(int id);
    Task<AuthorDto> CreateAsync(UpsertAuthorDto dto);
    Task<AuthorDto> UpdateAsync(int id, UpsertAuthorDto dto);
    Task DeleteAsync(int id);
}
