using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Categories;

namespace LibraryManagementSystem.Application.Interfaces.Services;

public interface ICategoryService
{
    Task<IReadOnlyList<CategoryDto>> GetAllAsync();
    Task<CategoryDto> GetByIdAsync(int id);
    Task<CategoryDto> CreateAsync(UpsertCategoryDto dto);
    Task<CategoryDto> UpdateAsync(int id, UpsertCategoryDto dto);
    Task DeleteAsync(int id);
}
