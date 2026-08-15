using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using System.ComponentModel.DataAnnotations;

namespace LibraryManagementSystem.Application.DTOs.Publishers;
public class UpsertPublisherDto
{
    [Required, MaxLength(150)]
    public string Name { get; set; } = string.Empty;
    public string? Address { get; set; }
    [EmailAddress]
    public string? ContactEmail { get; set; }
    public string? Website { get; set; }
}
