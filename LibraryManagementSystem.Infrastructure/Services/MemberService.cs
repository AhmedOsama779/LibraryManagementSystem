using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Members;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class MemberService : IMemberService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public MemberService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<PagedResult<MemberDto>> GetPagedAsync(PaginationParams query)
    {
        var members = _context.Members.Include(m => m.BorrowingTransactions).AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            members = members.Where(m => m.FullName.ToLower().Contains(term) || m.Email.ToLower().Contains(term));
        }

        members = query.Descending ? members.OrderByDescending(m => m.FullName) : members.OrderBy(m => m.FullName);

        var totalCount = await members.CountAsync();
        var items = await members.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync();

        return new PagedResult<MemberDto>
        {
            Items = _mapper.Map<List<MemberDto>>(items),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<MemberDto> GetByIdAsync(int id)
    {
        var member = await _context.Members.Include(m => m.BorrowingTransactions).FirstOrDefaultAsync(m => m.Id == id)
            ?? throw new NotFoundException(nameof(Member), id);
        return _mapper.Map<MemberDto>(member);
    }

    public async Task<MemberDto> CreateAsync(UpsertMemberDto dto)
    {
        if (await _context.Members.AnyAsync(m => m.Email == dto.Email))
            throw new BadRequestException($"A member with email '{dto.Email}' already exists.");

        var member = new Member
        {
            FullName = dto.FullName,
            Email = dto.Email,
            Phone = dto.Phone,
            Address = dto.Address,
            MaxBooksAllowed = dto.MaxBooksAllowed,
            Status = dto.Status
        };
        _context.Members.Add(member);
        await _context.SaveChangesAsync();
        return _mapper.Map<MemberDto>(member);
    }

    public async Task<MemberDto> UpdateAsync(int id, UpsertMemberDto dto)
    {
        var member = await _context.Members.FindAsync(id) ?? throw new NotFoundException(nameof(Member), id);
        if (await _context.Members.AnyAsync(m => m.Email == dto.Email && m.Id != id))
            throw new BadRequestException($"A member with email '{dto.Email}' already exists.");

        member.FullName = dto.FullName; member.Email = dto.Email; member.Phone = dto.Phone;
        member.Address = dto.Address; member.MaxBooksAllowed = dto.MaxBooksAllowed; member.Status = dto.Status;
        member.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return _mapper.Map<MemberDto>(member);
    }

    public async Task DeleteAsync(int id)
    {
        var member = await _context.Members.FindAsync(id) ?? throw new NotFoundException(nameof(Member), id);
        if (await _context.BorrowingTransactions.AnyAsync(t => t.MemberId == id && t.ReturnDate == null))
            throw new BadRequestException("Cannot delete a member who currently has books on loan.");

        member.IsDeleted = true;
        await _context.SaveChangesAsync();
    }
}