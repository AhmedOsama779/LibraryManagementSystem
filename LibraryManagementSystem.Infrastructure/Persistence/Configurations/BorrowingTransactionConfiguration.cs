using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;

namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;
public class BorrowingTransactionConfiguration : IEntityTypeConfiguration<BorrowingTransaction>
{
    public void Configure(EntityTypeBuilder<BorrowingTransaction> builder)
    {
        builder.Property(t => t.Status).HasConversion<string>().HasMaxLength(20);
        builder.Property(t => t.FineAmount).HasColumnType("decimal(10,2)");

        builder.HasOne(t => t.Book).WithMany(b => b.BorrowingTransactions)
            .HasForeignKey(t => t.BookId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(t => t.Member).WithMany(m => m.BorrowingTransactions)
            .HasForeignKey(t => t.MemberId).OnDelete(DeleteBehavior.Restrict);

        builder.HasIndex(t => new { t.MemberId, t.ReturnDate }); // speeds up "active loans for member" checks
    }
}
