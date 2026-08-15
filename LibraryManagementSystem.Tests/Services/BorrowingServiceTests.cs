using AutoMapper;
using FluentAssertions;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Borrowing;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Mappings;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using LibraryManagementSystem.Infrastructure.Persistence;
using LibraryManagementSystem.Infrastructure.Services;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;
using Xunit;

namespace LibraryManagementSystem.Tests.Services;

public class BorrowingServiceTests : IDisposable
{
    private readonly AppDbContext _context;
    private readonly BorrowingService _sut; 

    public BorrowingServiceTests()
    {
        var options = new DbContextOptionsBuilder<AppDbContext>()
            .UseInMemoryDatabase(Guid.NewGuid().ToString()) 
            .Options;
        _context = new AppDbContext(options);

        var mapperConfig = new MapperConfiguration(cfg => cfg.AddProfile<MappingProfile>(), NullLoggerFactory.Instance);
        var mapper = mapperConfig.CreateMapper();

        var settings = Options.Create(new LibrarySettings { DefaultLoanPeriodDays = 14, FinePerDayOverdue = 5m });
        _sut = new BorrowingService(_context, mapper, settings);
    }

    private async Task<(Book book, Member member)> SeedAsync(int totalCopies = 1, int maxBooksAllowed = 3)
    {
        var category = new Category { Name = "Fiction" };
        var book = new Book
        {
            Title = "Test Book",
            Isbn = Guid.NewGuid().ToString(),
            TotalCopies = totalCopies,
            AvailableCopies = totalCopies,
            Category = category
        };
        var member = new Member
        {
            FullName = "Test Member",
            Email = $"{Guid.NewGuid()}@test.com",
            MaxBooksAllowed = maxBooksAllowed,
            Status = MembershipStatus.Active
        };

        _context.Categories.Add(category);
        _context.Books.Add(book);
        _context.Members.Add(member);
        await _context.SaveChangesAsync();

        return (book, member);
    }

    [Fact]
    public async Task BorrowAsync_WithAvailableCopy_DecrementsAvailableCopies()
    {
        var (book, member) = await SeedAsync(totalCopies: 2);

        var result = await _sut.BorrowAsync(new BorrowRequestDto { BookId = book.Id, MemberId = member.Id }, Guid.NewGuid());

        result.Status.Should().Be(BorrowingStatus.Borrowed);
        (await _context.Books.FindAsync(book.Id))!.AvailableCopies.Should().Be(1);
    }

    [Fact]
    public async Task BorrowAsync_WhenNoCopiesAvailable_ThrowsBadRequest()
    {
        var (book, member) = await SeedAsync(totalCopies: 1);
        await _sut.BorrowAsync(new BorrowRequestDto { BookId = book.Id, MemberId = member.Id }, Guid.NewGuid());

        var secondMember = new Member { FullName = "Second", Email = "second@test.com", MaxBooksAllowed = 3, Status = MembershipStatus.Active };
        _context.Members.Add(secondMember);
        await _context.SaveChangesAsync();

        var act = async () => await _sut.BorrowAsync(new BorrowRequestDto { BookId = book.Id, MemberId = secondMember.Id }, Guid.NewGuid());

        await act.Should().ThrowAsync<BadRequestException>().WithMessage("*no available copies*");
    }

    [Fact]
    public async Task BorrowAsync_WhenMemberAtBorrowLimit_ThrowsBadRequest()
    {
        var (_, member) = await SeedAsync(totalCopies: 5, maxBooksAllowed: 1);
        var category = await _context.Categories.FirstAsync();

        var firstBook = new Book { Title = "Book 1", Isbn = "isbn-1", TotalCopies = 1, AvailableCopies = 1, CategoryId = category.Id };
        var secondBook = new Book { Title = "Book 2", Isbn = "isbn-2", TotalCopies = 1, AvailableCopies = 1, CategoryId = category.Id };
        _context.Books.AddRange(firstBook, secondBook);
        await _context.SaveChangesAsync();

        await _sut.BorrowAsync(new BorrowRequestDto { BookId = firstBook.Id, MemberId = member.Id }, Guid.NewGuid());

        var act = async () => await _sut.BorrowAsync(new BorrowRequestDto { BookId = secondBook.Id, MemberId = member.Id }, Guid.NewGuid());

        await act.Should().ThrowAsync<BadRequestException>().WithMessage("*borrowing limit*");
    }

    [Fact]
    public async Task BorrowAsync_WhenMemberNotActive_ThrowsBadRequest()
    {
        var (book, member) = await SeedAsync();
        member.Status = MembershipStatus.Suspended;
        await _context.SaveChangesAsync();

        var act = async () => await _sut.BorrowAsync(new BorrowRequestDto { BookId = book.Id, MemberId = member.Id }, Guid.NewGuid());

        await act.Should().ThrowAsync<BadRequestException>().WithMessage("*not active*");
    }

    [Fact]
    public async Task ReturnAsync_OnTime_ChargesNoFine()
    {
        var (book, member) = await SeedAsync();
        var transaction = await _sut.BorrowAsync(new BorrowRequestDto
        {
            BookId = book.Id,
            MemberId = member.Id,
            DueDate = DateTime.UtcNow.AddDays(7)
        }, Guid.NewGuid());

        var result = await _sut.ReturnAsync(transaction.Id, new ReturnRequestDto(), Guid.NewGuid());

        result.Status.Should().Be(BorrowingStatus.Returned);
        result.FineAmount.Should().Be(0);
        (await _context.Books.FindAsync(book.Id))!.AvailableCopies.Should().Be(book.TotalCopies);
    }

    [Fact]
    public async Task ReturnAsync_WhenOverdue_CalculatesFineCorrectly()
    {
        var (book, member) = await SeedAsync();

        var transaction = await _sut.BorrowAsync(new BorrowRequestDto
        {
            BookId = book.Id,
            MemberId = member.Id,
            DueDate = DateTime.UtcNow.AddDays(-3)
        }, Guid.NewGuid());

        var result = await _sut.ReturnAsync(transaction.Id, new ReturnRequestDto(), Guid.NewGuid());

        result.FineAmount.Should().Be(15m);
    }

    [Fact]
    public async Task ReturnAsync_WhenAlreadyReturned_ThrowsBadRequest()
    {
        var (book, member) = await SeedAsync();
        var transaction = await _sut.BorrowAsync(new BorrowRequestDto { BookId = book.Id, MemberId = member.Id }, Guid.NewGuid());
        await _sut.ReturnAsync(transaction.Id, new ReturnRequestDto(), Guid.NewGuid());

        var act = async () => await _sut.ReturnAsync(transaction.Id, new ReturnRequestDto(), Guid.NewGuid());

        await act.Should().ThrowAsync<BadRequestException>().WithMessage("*already been returned*");
    }

    public void Dispose()
    {
        _context.Dispose();
        GC.SuppressFinalize(this);
    }
}