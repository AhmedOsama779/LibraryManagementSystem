using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.DTOs.Publishers;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class PublisherService : IPublisherService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public PublisherService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<IReadOnlyList<PublisherDto>> GetAllAsync() =>
        _mapper.Map<List<PublisherDto>>(await _context.Publishers.OrderBy(p => p.Name).ToListAsync());

    public async Task<PublisherDto> GetByIdAsync(int id)
    {
        var publisher = await _context.Publishers.FindAsync(id) ?? throw new NotFoundException(nameof(Publisher), id);
        return _mapper.Map<PublisherDto>(publisher);
    }

    public async Task<PublisherDto> CreateAsync(UpsertPublisherDto dto)
    {
        var publisher = new Publisher { Name = dto.Name, Address = dto.Address, ContactEmail = dto.ContactEmail, Website = dto.Website };
        _context.Publishers.Add(publisher);
        await _context.SaveChangesAsync();
        return _mapper.Map<PublisherDto>(publisher);
    }

    public async Task<PublisherDto> UpdateAsync(int id, UpsertPublisherDto dto)
    {
        var publisher = await _context.Publishers.FindAsync(id) ?? throw new NotFoundException(nameof(Publisher), id);
        publisher.Name = dto.Name;
        publisher.Address = dto.Address;
        publisher.ContactEmail = dto.ContactEmail;
        publisher.Website = dto.Website;
        publisher.UpdatedAt = DateTime.UtcNow;
        await _context.SaveChangesAsync();
        return _mapper.Map<PublisherDto>(publisher);
    }

    public async Task DeleteAsync(int id)
    {
        var publisher = await _context.Publishers.FindAsync(id) ?? throw new NotFoundException(nameof(Publisher), id);
        if (await _context.Books.AnyAsync(b => b.PublisherId == id))
            throw new BadRequestException("Cannot delete a publisher that still has books assigned to it.");

        publisher.IsDeleted = true;
        await _context.SaveChangesAsync();
    }
}