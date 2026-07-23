using Microsoft.EntityFrameworkCore;
using Infrastructure.Data;
using Domain.Models;
using Application.Repositories;
using Application.DTOs.UserRole;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRoleRepository : Repository<UserRole>, IUserRoleRepository
    {
     

        public UserRoleRepository(AppDbContext context) : base(context)
        {
           
        }

        public async Task<List<Role>> GetRolesByUserIdAsync(int userId)
        {
            return await _context.UserRoles
                .Where(ur => ur.UserId == userId)
                .Include(ur => ur.Role)
                .Select(ur => ur.Role)
                .ToListAsync();
        }

        public async Task<IEnumerable<UserRoleListDto>> GetUserRolesDtoByUserIdAsync(int userId)
        {
            return await _context.UserRoles
                .Include(ur => ur.Role)
                .Where(ur => ur.UserId == userId && ur.Status == EntityStatus.Active)
                .Select(ur => new UserRoleListDto
                {
                    UserRoleId = ur.UserRoleId,
                    UserId = ur.UserId,
                    Username = ur.User.Username,
                    FullName = ur.User.FirstName + " " + ur.User.LastName,
                    RoleId = ur.RoleId,
                    RoleName = ur.Role.Name
                })
                .ToListAsync();
        }


        public async Task<UserRole?> GetUserRoleWithDetailsAsync(int id)
        {
            return await _context.UserRoles
                .Include(x => x.User)
                .Include(x => x.Role)
                .FirstOrDefaultAsync(x =>
                    x.UserRoleId == id &&
                    x.Status != EntityStatus.Deleted);
        }

        public async Task<IEnumerable<UserRoleListDto>> GetAllUserRolesDtoAsync()
        {
            return await _context.UserRoles
                .Include(x => x.User)
                .Include(x => x.Role)
                .Where(x => x.Status == EntityStatus.Active)
                .Select(x => new UserRoleListDto
                {
                    UserRoleId = x.UserRoleId,
                    UserId = x.UserId,
                    Username = x.User.Username,
                    FullName = x.User.FirstName + " " + x.User.LastName,
                    RoleId = x.RoleId,
                    RoleName = x.Role.Name
                })
                .ToListAsync();
        }


        public async Task<UserRole?> GetByUserIdAndRoleIdAsync(int userId, int roleId)
        {
            return await _context.UserRoles
                .FirstOrDefaultAsync(ur => ur.UserId == userId && ur.RoleId == roleId);
        }

        
        public async Task<bool> CheckDuplicateForUpdateAsync(int userId, int roleId, int excludeId)
        {
            return await _context.UserRoles
                .AnyAsync(ur => ur.UserId == userId &&
                               ur.RoleId == roleId &&
                               ur.UserRoleId != excludeId &&
                               ur.Status == EntityStatus.Active);
        }
    }
}