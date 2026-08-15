using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Categories;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize]
public class CategoriesController : ApiControllerBase
{
    private readonly ICategoryService _categoryService;
    public CategoriesController(ICategoryService categoryService) => _categoryService = categoryService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<CategoryDto>>>> GetAll() =>
        Ok200(await _categoryService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> GetById(int id) =>
        Ok200(await _categoryService.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("CREATE", "Category")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Create(UpsertCategoryDto dto)
    {
        var category = await _categoryService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = category.Id }, ApiResponse<CategoryDto>.Ok(category, "Category created."));
    }

    [HttpPut("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("UPDATE", "Category")]
    public async Task<ActionResult<ApiResponse<CategoryDto>>> Update(int id, UpsertCategoryDto dto) =>
        Ok200(await _categoryService.UpdateAsync(id, dto), "Category updated.");

    [HttpDelete("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("DELETE", "Category")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _categoryService.DeleteAsync(id);
        return Ok200<object>(new { }, "Category deleted.");
    }
}