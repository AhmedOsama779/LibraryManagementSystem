using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Publishers;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IPublisherService
{
    Task<IReadOnlyList<PublisherDto>> GetAllAsync();
    Task<PublisherDto> GetByIdAsync(int id);
    Task<PublisherDto> CreateAsync(UpsertPublisherDto dto);
    Task<PublisherDto> UpdateAsync(int id, UpsertPublisherDto dto);
    Task DeleteAsync(int id);
}
