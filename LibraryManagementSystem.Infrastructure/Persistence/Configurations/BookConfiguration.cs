using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Domain.Entities;
using Microsoft.EntityFrameworkCore;
using Microsoft.EntityFrameworkCore.Metadata.Builders;


namespace LibraryManagementSystem.Infrastructure.Persistence.Configurations;
public class BookConfiguration : IEntityTypeConfiguration<Book>
{
    public void Configure(EntityTypeBuilder<Book> builder)
    {
        builder.Property(b => b.Title).IsRequired().HasMaxLength(300);
        builder.Property(b => b.Isbn).IsRequired().HasMaxLength(20);
        builder.HasIndex(b => b.Isbn).IsUnique();
        builder.Property(b => b.Language).HasMaxLength(50);

        builder.HasOne(b => b.Category).WithMany(c => c.Books)
            .HasForeignKey(b => b.CategoryId).OnDelete(DeleteBehavior.Restrict);
        builder.HasOne(b => b.Publisher).WithMany(p => p.Books)
            .HasForeignKey(b => b.PublisherId).OnDelete(DeleteBehavior.SetNull);

        builder.Ignore(b => b.IsAvailable);
    }
}