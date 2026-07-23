using Infrastructure.Data;
using Domain.Models;
using Application.Repositories;
using Application.DTOs.User;
using Microsoft.EntityFrameworkCore;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;

namespace Infrastructure.Repositories
{
    public class UserRepository : Repository<User>, IUserRepository
    {
       

        public UserRepository(AppDbContext context) : base(context)
        {
            
        }

        public async Task<User?> GetUserWithFileAsync(int id)
        {
            return await _context.Users
                .Include(x => x.AppFile)
                .Include(x => x.Department)
                .Include(x => x.Organization)
                .FirstOrDefaultAsync(x =>
                    x.UserId == id &&
                    x.Status != EntityStatus.Deleted);
        }

        public async Task<User?> GetByEmailAsync(string email)
        {
            return await _context.Users
                .FirstOrDefaultAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> CheckActiveUserExistsAsync(int userId)
        {
            return await _context.Users.AnyAsync(u => u.UserId == userId && u.Status == EntityStatus.Active);
        }

     
        public async Task<IEnumerable<UserListDto>> GetAllActiveUsersDtoAsync()
        {
            return await _context.Users
                .Where(u => u.Status == EntityStatus.Active)
                .Select(u => new UserListDto
                {
                    UserId = u.UserId,
                    FullName = u.FirstName + " " + u.LastName,
                    Email = u.Email,
                    Username = u.Username,
                    DepartmentName = u.Department != null
    ? u.Department.DepartmentName
    : null,

                    OrganizationName = u.Organization != null
    ? u.Organization.OrganizationName
    : null,
                    ImageId = u.AppFile != null ? u.AppFile.Id : null
                })
                .ToListAsync();
        }

        public IQueryable<UserListDto> GetUsersQueryable()
        {
            return _context.Users
                .Where(u => u.Status == EntityStatus.Active)
                .Select(u => new UserListDto
                {
                    UserId = u.UserId,

                    Username = u.Username,

                    FullName = u.FirstName + " " + u.LastName,

                    Email = u.Email,

                    DepartmentName = u.Department != null
                        ? u.Department.DepartmentName
                        : null,

                    OrganizationName = u.Organization != null
                        ? u.Organization.OrganizationName
                        : null,

                    ImageId = u.AppFile != null
                        ? u.AppFile.Id
                        : null
                });
        }

        public async Task<bool> CheckEmailExistsAsync(string email)
        {
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower());
        }

        public async Task<bool> CheckEmailExistsForUpdateAsync(string email, int excludeUserId)
        {
            return await _context.Users
                .AnyAsync(u => u.Email.ToLower() == email.ToLower() && u.UserId != excludeUserId);
        }

        /// <summary>
        /// Səhv şifrə cəhd sayını 1 artırır.
        /// </summary>
        public async Task IncrementFailedAttemptCountAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.FailedPasswordAttemptCount++;
                user.UpdateDate = DateTime.UtcNow;
                Update(user);
                await SaveChangesAsync();
            }
        }

        /// <summary>
        /// Səhv şifrə cəhd sayını sıfırlayır (uğurlu girişdən sonra).
        /// </summary>
        public async Task ResetFailedAttemptCountAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.FailedPasswordAttemptCount = 0;
                user.LockoutEndDate = null;
                user.UpdateDate = DateTime.UtcNow;
                Update(user);
                await SaveChangesAsync();
            }
        }

        /// <summary>
        /// İstifadəçini müəyyən müddətə bloklayır.
        /// </summary>
        public async Task LockUserAsync(int userId, TimeSpan duration)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.LockoutEndDate = DateTime.UtcNow.Add(duration);
                user.UpdateDate = DateTime.UtcNow;
                Update(user);
                await SaveChangesAsync();
            }
        }

        /// <summary>
        /// İstifadəçinin bloklamasını ləğv edir.
        /// </summary>
        public async Task UnlockUserAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.LockoutEndDate = null;
                user.UpdateDate = DateTime.UtcNow;
                Update(user);
                await SaveChangesAsync();
            }
        }

        /// <summary>
        /// İstifadəçinin şifrəsini dəyişir.
        /// </summary>
        public async Task ChangePasswordAsync(int userId, string newPasswordHash)
        {
            var user = await GetByIdAsync(userId);
            if (user != null)
            {
                user.PasswordHash = newPasswordHash;
                user.LastPasswordChangeDate = DateTime.UtcNow;
                user.UpdateDate = DateTime.UtcNow;
                Update(user);
                await SaveChangesAsync();
            }
        }

        /// <summary>
        /// İstifadəçinin bloklanma vəziyyətini yoxlayır.
        /// </summary>
        public async Task<bool> IsUserLockedOutAsync(int userId)
        {
            var user = await GetByIdAsync(userId);
            if (user == null)
                return false;

            if (user.LockoutEndDate.HasValue && user.LockoutEndDate.Value > DateTime.UtcNow)
                return true;

            // Bloklama vaxtı keçibsə, avtomatik təmizlə (opsional)
            if (user.LockoutEndDate.HasValue && user.LockoutEndDate.Value <= DateTime.UtcNow)
            {
                user.LockoutEndDate = null;
                user.FailedPasswordAttemptCount = 0;
                Update(user);
                await SaveChangesAsync();
            }

            return false;
        }

        /// <summary>
        /// İstifadəçi obyektini şifrə dəyişmə sahələri ilə birlikdə qaytarır.
        /// (LockoutEndDate, FailedAttemptCount üçün)
        /// </summary>
        public async Task<User?> GetUserWithLockoutInfoAsync(int userId)
        {
            return await _context.Users
                .Where(u => u.UserId == userId)
                .Select(u => new User
                {
                    UserId = u.UserId,
                    FirstName = u.FirstName,
                    LastName = u.LastName,
                    Email = u.Email,
                    Username = u.Username,
                    PasswordHash = u.PasswordHash,
                    FailedPasswordAttemptCount = u.FailedPasswordAttemptCount,
                    LockoutEndDate = u.LockoutEndDate,
                    LastPasswordChangeDate = u.LastPasswordChangeDate,
                    Status = u.Status,
                    UpdateDate = u.UpdateDate
                })
                .FirstOrDefaultAsync();
        }
    }
}