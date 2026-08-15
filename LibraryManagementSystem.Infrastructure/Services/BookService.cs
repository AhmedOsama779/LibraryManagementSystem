using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Books;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace LibraryManagementSystem.Infrastructure.Services;

public class BookService : IBookService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    public BookService(AppDbContext context, IMapper mapper) { _context = context; _mapper = mapper; }

    public async Task<PagedResult<BookDto>> GetPagedAsync(BookQueryParams query)
    {
        var books = _context.Books
            .Include(b => b.Category)
            .Include(b => b.Publisher)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var term = query.Search.Trim().ToLower();
            books = books.Where(b =>
                b.Title.ToLower().Contains(term) ||
                b.Isbn.ToLower().Contains(term) ||
                b.BookAuthors.Any(ba => (ba.Author.FirstName + " " + ba.Author.LastName).ToLower().Contains(term)));
        }

        if (query.CategoryId.HasValue) books = books.Where(b => b.CategoryId == query.CategoryId.Value);
        if (query.PublisherId.HasValue) books = books.Where(b => b.PublisherId == query.PublisherId.Value);
        if (query.AuthorId.HasValue) books = books.Where(b => b.BookAuthors.Any(ba => ba.AuthorId == query.AuthorId.Value));
        if (query.AvailableOnly == true) books = books.Where(b => b.AvailableCopies > 0);

        books = (query.SortBy?.ToLower(), query.Descending) switch
        {
            ("title", false) => books.OrderBy(b => b.Title),
            ("title", true) => books.OrderByDescending(b => b.Title),
            ("year", false) => books.OrderBy(b => b.PublicationYear),
            ("year", true) => books.OrderByDescending(b => b.PublicationYear),
            _ => books.OrderBy(b => b.Title)
        };

        var totalCount = await books.CountAsync();
        var items = await books.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync();

        return new PagedResult<BookDto>
        {
            Items = _mapper.Map<List<BookDto>>(items),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<BookDto> GetByIdAsync(int id)
    {
        var book = await _context.Books
            .Include(b => b.Category).Include(b => b.Publisher)
            .Include(b => b.BookAuthors).ThenInclude(ba => ba.Author)
            .FirstOrDefaultAsync(b => b.Id == id) ?? throw new NotFoundException(nameof(Book), id);
        return _mapper.Map<BookDto>(book);
    }

    public async Task<BookDto> CreateAsync(UpsertBookDto dto)
    {
        await ValidateReferencesAsync(dto);
        if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn))
            throw new BadRequestException($"A book with ISBN '{dto.Isbn}' already exists.");

        var book = new Book
        {
            Title = dto.Title,
            Isbn = dto.Isbn,
            Edition = dto.Edition,
            Language = dto.Language,
            PageCount = dto.PageCount,
            PublicationYear = dto.PublicationYear,
            CoverImageUrl = dto.CoverImageUrl,
            Summary = dto.Summary,
            ShelfLocation = dto.ShelfLocation,
            TotalCopies = dto.TotalCopies,
            AvailableCopies = dto.TotalCopies, 
            CategoryId = dto.CategoryId,
            PublisherId = dto.PublisherId,
            BookAuthors = dto.AuthorIds.Distinct().Select(aid => new BookAuthor { AuthorId = aid }).ToList()
        };

        _context.Books.Add(book);
        await _context.SaveChangesAsync();
        return await GetByIdAsync(book.Id);
    }

    public async Task<BookDto> UpdateAsync(int id, UpsertBookDto dto)
    {
        var book = await _context.Books.Include(b => b.BookAuthors).FirstOrDefaultAsync(b => b.Id == id)
            ?? throw new NotFoundException(nameof(Book), id);

        await ValidateReferencesAsync(dto);
        if (await _context.Books.AnyAsync(b => b.Isbn == dto.Isbn && b.Id != id))
            throw new BadRequestException($"A book with ISBN '{dto.Isbn}' already exists.");

        var currentlyBorrowed = book.TotalCopies - book.AvailableCopies;
        if (dto.TotalCopies < currentlyBorrowed)
            throw new BadRequestException($"Cannot set total copies to {dto.TotalCopies}: {currentlyBorrowed} are currently borrowed.");

        book.Title = dto.Title; book.Isbn = dto.Isbn; book.Edition = dto.Edition; book.Language = dto.Language;
        book.PageCount = dto.PageCount; book.PublicationYear = dto.PublicationYear; book.CoverImageUrl = dto.CoverImageUrl;
        book.Summary = dto.Summary; book.ShelfLocation = dto.ShelfLocation;
        book.TotalCopies = dto.TotalCopies;
        book.AvailableCopies = dto.TotalCopies - currentlyBorrowed; 
        book.CategoryId = dto.CategoryId; book.PublisherId = dto.PublisherId;
        book.UpdatedAt = DateTime.UtcNow;

        book.BookAuthors.Clear(); 
        foreach (var authorId in dto.AuthorIds.Distinct())
            book.BookAuthors.Add(new BookAuthor { BookId = id, AuthorId = authorId });

        await _context.SaveChangesAsync();
        return await GetByIdAsync(id);
    }

    public async Task DeleteAsync(int id)
    {
        var book = await _context.Books.FindAsync(id) ?? throw new NotFoundException(nameof(Book), id);
        if (await _context.BorrowingTransactions.AnyAsync(t => t.BookId == id && t.ReturnDate == null))
            throw new BadRequestException("Cannot delete a book that currently has copies on loan.");

        book.IsDeleted = true;
        await _context.SaveChangesAsync();
    }

    private async Task ValidateReferencesAsync(UpsertBookDto dto)
    {
        if (!await _context.Categories.AnyAsync(c => c.Id == dto.CategoryId))
            throw new BadRequestException($"Category {dto.CategoryId} does not exist.");
        if (dto.PublisherId.HasValue && !await _context.Publishers.AnyAsync(p => p.Id == dto.PublisherId.Value))
            throw new BadRequestException($"Publisher {dto.PublisherId} does not exist.");
        foreach (var authorId in dto.AuthorIds.Distinct())
            if (!await _context.Authors.AnyAsync(a => a.Id == authorId))
                throw new BadRequestException($"Author {authorId} does not exist.");
    }
}