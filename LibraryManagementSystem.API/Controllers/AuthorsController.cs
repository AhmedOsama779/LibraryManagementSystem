using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Authors;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize]
public class AuthorsController : ApiControllerBase
{
    private readonly IAuthorService _authorService;
    public AuthorsController(IAuthorService authorService) => _authorService = authorService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<AuthorDto>>>> GetAll() =>
        Ok200(await _authorService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<AuthorDto>>> GetById(int id) =>
        Ok200(await _authorService.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("CREATE", "Author")]
    public async Task<ActionResult<ApiResponse<AuthorDto>>> Create(UpsertAuthorDto dto)
    {
        var author = await _authorService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = author.Id }, ApiResponse<AuthorDto>.Ok(author, "Author created."));
    }

    [HttpPut("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("UPDATE", "Author")]
    public async Task<ActionResult<ApiResponse<AuthorDto>>> Update(int id, UpsertAuthorDto dto) =>
        Ok200(await _authorService.UpdateAsync(id, dto), "Author updated.");

    [HttpDelete("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("DELETE", "Author")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _authorService.DeleteAsync(id);
        return Ok200<object>(new { }, "Author deleted.");
    }
}