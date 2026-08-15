using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.DTOs.Authors;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class AuthorService : IAuthorService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public AuthorService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<IReadOnlyList<AuthorDto>> GetAllAsync() =>
        _mapper.Map<List<AuthorDto>>(await _context.Authors.OrderBy(a => a.LastName).ToListAsync());

    public async Task<AuthorDto> GetByIdAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id) ?? throw new NotFoundException(nameof(Author), id);
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<AuthorDto> CreateAsync(UpsertAuthorDto dto)
    {
        var author = new Author
        {
            FirstName = dto.FirstName,
            LastName = dto.LastName,
            Biography = dto.Biography,
            DateOfBirth = dto.DateOfBirth,
            Nationality = dto.Nationality
        };
        _context.Authors.Add(author);
        await _context.SaveChangesAsync();
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task<AuthorDto> UpdateAsync(int id, UpsertAuthorDto dto)
    {
        var author = await _context.Authors.FindAsync(id) ?? throw new NotFoundException(nameof(Author), id);
        author.FirstName = dto.FirstName;
        author.LastName = dto.LastName;
        author.Biography = dto.Biography;
        author.DateOfBirth = dto.DateOfBirth;
        author.Nationality = dto.Nationality;
        author.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return _mapper.Map<AuthorDto>(author);
    }

    public async Task DeleteAsync(int id)
    {
        var author = await _context.Authors.FindAsync(id) ?? throw new NotFoundException(nameof(Author), id);
        if (await _context.BookAuthors.AnyAsync(ba => ba.AuthorId == id))
            throw new BadRequestException("Cannot delete an author who still has books assigned to them.");

        author.IsDeleted = true;
        await _context.SaveChangesAsync();
    }
}