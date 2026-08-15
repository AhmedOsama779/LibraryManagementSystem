using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.DTOs.Categories;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class CategoryService : ICategoryService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public CategoryService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<IReadOnlyList<CategoryDto>> GetAllAsync() =>
        _mapper.Map<List<CategoryDto>>(await _context.Categories.OrderBy(c => c.Name).ToListAsync());

    public async Task<CategoryDto> GetByIdAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id) ?? throw new NotFoundException(nameof(Category), id);
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> CreateAsync(UpsertCategoryDto dto)
    {
        if (await _context.Categories.AnyAsync(c => c.Name == dto.Name))
            throw new BadRequestException($"A category named '{dto.Name}' already exists.");

        var category = new Category { Name = dto.Name, Description = dto.Description };
        _context.Categories.Add(category);
        await _context.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task<CategoryDto> UpdateAsync(int id, UpsertCategoryDto dto)
    {
        var category = await _context.Categories.FindAsync(id) ?? throw new NotFoundException(nameof(Category), id);
        category.Name = dto.Name;
        category.Description = dto.Description;
        category.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return _mapper.Map<CategoryDto>(category);
    }

    public async Task DeleteAsync(int id)
    {
        var category = await _context.Categories.FindAsync(id) ?? throw new NotFoundException(nameof(Category), id);
        if (await _context.Books.AnyAsync(b => b.CategoryId == id))
            throw new BadRequestException("Cannot delete a category that still has books assigned to it.");

        category.IsDeleted = true; // soft delete
        await _context.SaveChangesAsync();
    }
}