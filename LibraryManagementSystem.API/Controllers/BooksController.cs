// BooksController.cs - all roles read, Admin/Librarian manage
using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Books;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize]
public class BooksController : ApiControllerBase
{
    private readonly IBookService _bookService;
    public BooksController(IBookService bookService) => _bookService = bookService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BookDto>>>> GetPaged([FromQuery] BookQueryParams query) =>
        Ok200(await _bookService.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<BookDto>>> GetById(int id) =>
        Ok200(await _bookService.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("CREATE", "Book")]
    public async Task<ActionResult<ApiResponse<BookDto>>> Create(UpsertBookDto dto)
    {
        var book = await _bookService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = book.Id }, ApiResponse<BookDto>.Ok(book, "Book created."));
    }

    [HttpPut("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("UPDATE", "Book")]
    public async Task<ActionResult<ApiResponse<BookDto>>> Update(int id, UpsertBookDto dto) =>
        Ok200(await _bookService.UpdateAsync(id, dto), "Book updated.");

    [HttpDelete("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("DELETE", "Book")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _bookService.DeleteAsync(id);
        return Ok200<object>(new { }, "Book deleted.");
    }
}