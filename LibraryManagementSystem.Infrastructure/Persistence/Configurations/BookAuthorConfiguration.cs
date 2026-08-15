using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;
public class BookAuthorConfiguration : IEntityTypeConfiguration<BookAuthor>
{
    public void Configure(EntityTypeBuilder<BookAuthor> builder)
    {
        builder.HasKey(ba => new { ba.BookId, ba.AuthorId }); // composite key

        builder.HasOne(ba => ba.Book).WithMany(b => b.BookAuthors)
            .HasForeignKey(ba => ba.BookId).OnDelete(DeleteBehavior.Cascade);
        builder.HasOne(ba => ba.Author).WithMany(a => a.BookAuthors)
            .HasForeignKey(ba => ba.AuthorId).OnDelete(DeleteBehavior.Cascade);
    }
}
