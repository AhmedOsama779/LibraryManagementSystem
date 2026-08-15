using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using LibraryManagementSystem.Application.DTOs.Users;

namespace LibraryManagementSystem.Application.Interfaces.Services;
public interface IUserService
{
    Task<SystemUserDto> CreateUserAsync(CreateSystemUserDto dto);
    Task<IReadOnlyList<SystemUserDto>> GetAllAsync();
    Task<SystemUserDto> GetByIdAsync(Guid id);
    Task<SystemUserDto> UpdateAsync(Guid id, UpdateSystemUserDto dto);
    Task DeactivateAsync(Guid id);
}
