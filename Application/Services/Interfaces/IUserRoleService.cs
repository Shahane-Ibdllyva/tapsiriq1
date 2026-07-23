using Application.DTOs.UserRole;
using Application.Interfaces;
using System.Collections.Generic;
using System.Threading.Tasks;

namespace Application.Services.Interfaces
{
    public interface IUserRoleService
    {
        Task<IEnumerable<UserRoleListDto>> GetRolesByUserIdAsync(int userId);
        Task<UpdateUserRoleDto> GetUserRoleByIdAsync(int id);
        Task<IEnumerable<UserRoleListDto>> GetAllUserRolesAsync();
        
        Task AssignRoleToUserAsync(CreateUserRoleDto dto);
        Task UpdateUserRoleAsync(UpdateUserRoleDto dto);
        Task RemoveRoleFromUserAsync(int id);
    }
}