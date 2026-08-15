using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Members;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IMemberService
{
    Task<PagedResult<MemberDto>> GetPagedAsync(PaginationParams query);
    Task<MemberDto> GetByIdAsync(int id);
    Task<MemberDto> CreateAsync(UpsertMemberDto dto);
    Task<MemberDto> UpdateAsync(int id, UpsertMemberDto dto);
    Task DeleteAsync(int id);
}
