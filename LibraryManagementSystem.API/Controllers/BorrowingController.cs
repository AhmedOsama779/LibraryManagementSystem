using LibraryManagementSystem.API.Filters;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Borrowing;
using LibraryManagementSystem.Application.Interfaces.Services;
using LibraryManagementSystem.Domain.Enums;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace LibraryManagementSystem.API.Controllers;

[Authorize(Roles = $"{AppRoles.Administrator},{AppRoles.Librarian},{AppRoles.Staff}")]
public class BorrowingController : ApiControllerBase
{
    private readonly IBorrowingService _borrowingService;
    public BorrowingController(IBorrowingService borrowingService) => _borrowingService = borrowingService;

    [HttpGet]
    public async Task<ActionResult<ApiResponse<PagedResult<BorrowingTransactionDto>>>> GetPaged(
        [FromQuery] PaginationParams query, [FromQuery] int? memberId, [FromQuery] bool? overdueOnly) =>
        Ok200(await _borrowingService.GetPagedAsync(query, memberId, overdueOnly));

    [HttpGet("{id:int}")]
    public async Task<ActionResult<ApiResponse<BorrowingTransactionDto>>> GetById(int id) =>
        Ok200(await _borrowingService.GetByIdAsync(id));

    [HttpPost("borrow"), LogActivity("BORROW", "BorrowingTransaction")]
    public async Task<ActionResult<ApiResponse<BorrowingTransactionDto>>> Borrow(BorrowRequestDto dto)
    {
        var transaction = await _borrowingService.BorrowAsync(dto, CurrentUserId);
        return CreatedAtAction(nameof(GetById), new { id = transaction.Id },
            ApiResponse<BorrowingTransactionDto>.Ok(transaction, "Book borrowed successfully."));
    }

    [HttpPost("{id:int}/return"), LogActivity("RETURN", "BorrowingTransaction")]
    public async Task<ActionResult<ApiResponse<BorrowingTransactionDto>>> Return(int id, ReturnRequestDto dto)
    {
        var transaction = await _borrowingService.ReturnAsync(id, dto, CurrentUserId);
        var message = transaction.FineAmount > 0 ? $"Returned. Overdue fine: {transaction.FineAmount:C}." : "Returned successfully.";
        return Ok200(transaction, message);
    }
}