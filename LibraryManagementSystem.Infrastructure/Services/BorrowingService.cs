using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

using AutoMapper;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Borrowing;
using LibraryManagementSystem.Application.Exceptions;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Entities;
using LibraryManagementSystem.Domain.Enums;
using LibraryManagementSystem.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Options;

namespace LibraryManagementSystem.Infrastructure.Services;

public class BorrowingService : IBorrowingService
{
    private readonly AppDbContext _context;
    private readonly IMapper _mapper;
    private readonly LibrarySettings _settings;

    public BorrowingService(AppDbContext context, IMapper mapper, IOptions<LibrarySettings> settings)
    {
        _context = context;
        _mapper = mapper;
        _settings = settings.Value;
    }

    public async Task<BorrowingTransactionDto> BorrowAsync(BorrowRequestDto dto, Guid processedByUserId)
    {
        var book = await _context.Books.FindAsync(dto.BookId) ?? throw new NotFoundException(nameof(Book), dto.BookId);
        var member = await _context.Members.FindAsync(dto.MemberId) ?? throw new NotFoundException(nameof(Member), dto.MemberId);

        if (member.Status != MembershipStatus.Active)
            throw new BadRequestException($"Member '{member.FullName}' is not active (status: {member.Status}).");

        if (book.AvailableCopies <= 0)
            throw new BadRequestException($"'{book.Title}' has no available copies right now.");

        var activeLoans = await _context.BorrowingTransactions
            .Where(t => t.MemberId == dto.MemberId && t.ReturnDate == null)
            .ToListAsync();

        if (activeLoans.Count >= member.MaxBooksAllowed)
            throw new BadRequestException($"'{member.FullName}' has reached their borrowing limit of {member.MaxBooksAllowed} book(s).");

        if (activeLoans.Any(t => t.BookId == dto.BookId))
            throw new BadRequestException($"'{member.FullName}' already has an active loan for this book.");

        var transaction = new BorrowingTransaction
        {
            BookId = dto.BookId,
            MemberId = dto.MemberId,
            ProcessedByUserId = processedByUserId,
            BorrowDate = DateTime.UtcNow,
            DueDate = dto.DueDate ?? DateTime.UtcNow.AddDays(_settings.DefaultLoanPeriodDays),
            Status = BorrowingStatus.Borrowed
        };

        book.AvailableCopies -= 1;

        _context.BorrowingTransactions.Add(transaction);
        await _context.SaveChangesAsync(); 

        return await GetByIdAsync(transaction.Id);
    }

    public async Task<BorrowingTransactionDto> ReturnAsync(int transactionId, ReturnRequestDto dto, Guid processedByUserId)
    {
        var transaction = await _context.BorrowingTransactions
            .Include(t => t.Book)
            .FirstOrDefaultAsync(t => t.Id == transactionId)
            ?? throw new NotFoundException(nameof(BorrowingTransaction), transactionId);

        if (transaction.ReturnDate != null)
            throw new BadRequestException("This book has already been returned.");

        transaction.ReturnDate = DateTime.UtcNow;

        if (dto.MarkAsLost)
        {
            transaction.Status = BorrowingStatus.Lost;
        }
        else
        {
            transaction.Status = BorrowingStatus.Returned;
            transaction.Book.AvailableCopies += 1;
        }

        if (transaction.ReturnDate > transaction.DueDate)
        {
            var overdueDays = (transaction.ReturnDate.Value.Date - transaction.DueDate.Date).Days;
            transaction.FineAmount = overdueDays * _settings.FinePerDayOverdue;
        }

        await _context.SaveChangesAsync();
        return await GetByIdAsync(transaction.Id);
    }

    public async Task<PagedResult<BorrowingTransactionDto>> GetPagedAsync(PaginationParams query, int? memberId, bool? overdueOnly)
    {
        var transactions = _context.BorrowingTransactions.Include(t => t.Book).Include(t => t.Member).AsQueryable();

        if (memberId.HasValue) transactions = transactions.Where(t => t.MemberId == memberId.Value);
        if (overdueOnly == true) transactions = transactions.Where(t => t.ReturnDate == null && t.DueDate < DateTime.UtcNow);

        transactions = transactions.OrderByDescending(t => t.BorrowDate);

        var totalCount = await transactions.CountAsync();
        var items = await transactions.Skip((query.PageNumber - 1) * query.PageSize).Take(query.PageSize).ToListAsync();

        return new PagedResult<BorrowingTransactionDto>
        {
            Items = _mapper.Map<List<BorrowingTransactionDto>>(items),
            PageNumber = query.PageNumber,
            PageSize = query.PageSize,
            TotalCount = totalCount
        };
    }

    public async Task<BorrowingTransactionDto> GetByIdAsync(int id)
    {
        var transaction = await _context.BorrowingTransactions
            .Include(t => t.Book).Include(t => t.Member)
            .FirstOrDefaultAsync(t => t.Id == id) ?? throw new NotFoundException(nameof(BorrowingTransaction), id);
        return _mapper.Map<BorrowingTransactionDto>(transaction);
    }
}
