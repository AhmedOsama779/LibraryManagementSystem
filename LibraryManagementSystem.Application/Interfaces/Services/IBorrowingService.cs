using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.Common;
using LibraryManagementSystem.Application.DTOs.Borrowing;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IBorrowingService
{
    Task<BorrowingTransactionDto> BorrowAsync(BorrowRequestDto dto, Guid processedByUserId);
    Task<BorrowingTransactionDto> ReturnAsync(int transactionId, ReturnRequestDto dto, Guid processedByUserId);
    Task<PagedResult<BorrowingTransactionDto>> GetPagedAsync(PaginationParams query, int? memberId, bool? overdueOnly);
    Task<BorrowingTransactionDto> GetByIdAsync(int id);
}
