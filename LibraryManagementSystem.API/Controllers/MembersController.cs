using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Members;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize]
public class MembersController : ApiControllerBase
{
    private readonly IMemberService _memberService;
    public MembersController(IMemberService memberService) => _memberService = memberService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<MemberDto>>>> GetPaged([FromQuery] PaginationParams query) =>
        Ok200(await _memberService.GetPagedAsync(query));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<MemberDto>>> GetById(int id) =>
        Ok200(await _memberService.GetByIdAsync(id));

    [HttpPost, Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("CREATE", "Member")]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Create(UpsertMemberDto dto)
    {
        var member = await _memberService.CreateAsync(dto);
        return CreatedAtAction(nameof(GetById), new { id = member.Id }, ApiResponse<MemberDto>.Ok(member, "Member registered."));
    }

    [HttpPut("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("UPDATE", "Member")]
    public async Task<ActionResult<ApiResponse<MemberDto>>> Update(int id, UpsertMemberDto dto) =>
        Ok200(await _memberService.UpdateAsync(id, dto), "Member updated.");

    [HttpDelete("{id:int}"), Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian}"), LogActivity("DELETE", "Member")]
    public async Task<ActionResult<ApiResponse<object>>> Delete(int id)
    {
        await _memberService.DeleteAsync(id);
        return Ok200<object>(new { }, "Member deleted.");
    }
}