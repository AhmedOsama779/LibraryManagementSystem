using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using AutoMapper;
using LibraryManagementSystem.Application.DTOs.ActivityLogs;
using LibraryManagementSystem.Application.DTOs.Authors;
using LibraryManagementSystem.Application.DTOs.Books;
using LibraryManagementSystem.Application.DTOs.Borrowing;
using LibraryManagementSystem.Application.DTOs.Categories;
using LibraryManagementSystem.Application.DTOs.Members;
using LibraryManagementSystem.Application.DTOs.Publishers;
using LibraryManagementSystem.Domain.Entities;

namespace LibraryManagementSystem.Application.Mappings;

public class MappingProfile : Profile
{
    public MappingProfile()
    {
        CreateMap<Book, BookDto>()
            .ForMember(d => d.CategoryName, o => o.MapFrom(s => s.Category.Name))
            .ForMember(d => d.PublisherName, o => o.MapFrom(s => s.Publisher != null ? s.Publisher.Name : null))
            .ForMember(d => d.Authors, o => o.MapFrom(s => s.BookAuthors.Select(ba =>
                new AuthorSummaryDto { Id = ba.Author.Id, FullName = ba.Author.FirstName + " " + ba.Author.LastName })));

        CreateMap<Author, AuthorDto>().ForMember(d => d.BookCount, o => o.MapFrom(s => s.BookAuthors.Count));
        CreateMap<Category, CategoryDto>().ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count));
        CreateMap<Publisher, PublisherDto>().ForMember(d => d.BookCount, o => o.MapFrom(s => s.Books.Count));

        CreateMap<Member, MemberDto>()
            .ForMember(d => d.CurrentlyBorrowedCount, o => o.MapFrom(s => s.BorrowingTransactions.Count(t => t.ReturnDate == null)));

        CreateMap<BorrowingTransaction, BorrowingTransactionDto>()
            .ForMember(d => d.BookTitle, o => o.MapFrom(s => s.Book.Title))
            .ForMember(d => d.MemberName, o => o.MapFrom(s => s.Member.FullName));

        CreateMap<ActivityLog, ActivityLogDto>();
    }
}