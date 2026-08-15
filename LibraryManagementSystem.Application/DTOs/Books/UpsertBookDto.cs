using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;


namespace LibraryManagementSystem.Application.DTOs.Books;
public class UpsertBookDto
{
    [Required, MaxLength(300)]
    public string Title { get; set; } = string.Empty;
    [Required, MaxLength(20)]
    public string Isbn { get; set; } = string.Empty;
    public string? Edition { get; set; }
    public string Language { get; set; } = "English";
    public int? PageCount { get; set; }
    public int? PublicationYear { get; set; }
    public string? CoverImageUrl { get; set; }
    public string? Summary { get; set; }
    public string? ShelfLocation { get; set; }
    [Range(1, 10000)]
    public int TotalCopies { get; set; } = 1;
    [Required]
    public int CategoryId { get; set; }
    public int? PublisherId { get; set; }
    [Required, MinLength(1)]
    public List<int> AuthorIds { get; set; } = new();
}