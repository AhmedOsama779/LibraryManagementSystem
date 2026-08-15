using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Publishers;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize]
public class PublishersController : ApiControllerBase
{
    private readonly IPublisherService _publisherService;
    public PublishersController(IPublisherService publisherService) => _publisherService = publisherService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<IReadOnlyList<PublisherDto>>>> GetAll() =>
        Ok200(await _publisherService.GetAllAsync());

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<PublisherDto>>> GetById(int id) =>
        Ok200(await _publisherService.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("CREATE", "Publisher")]
    public async Task<ActionResult<ApiResponse<PublisherDto>>> Create(UpsertPublisherDto dto)
    {
        var publisher = await _publisherService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = publisher.Id }, ApiResponse<PublisherDto>.Ok(publisher, "Publisher created."));
    }

    [HttpPut("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("UPDATE", "Publisher")]
    public async Task<ActionResult<ApiResponse<PublisherDto>>> Update(int id, UpsertPublisherDto dto) =>
        Ok200(await _publisherService.UpdateAsync(id, dto), "Publisher updated.");

    [HttpDelete("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("DELETE", "Publisher")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _publisherService.DeleteAsync(id);
        return Ok200<object>(new { }, "Publisher deleted.");
    }
}