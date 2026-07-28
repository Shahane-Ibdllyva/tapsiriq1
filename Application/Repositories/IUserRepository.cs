using System.Collections.Generic;
using System.Threading.Tasks;
using Application.DTOs.User;
using Domain.Models;

namespace Application.Repositories
{
    public interface IUserRepository : IRepository<User>
    {
        Task<User?> GetByEmailAsync(string email);
        Task<bool> CheckActiveUserExistsAsync(int userId);

        Task<User?> GetUserWithFileAsync(int id);
        Task<IEnumerable<UserListDto>> GetAllActiveUsersDtoAsync();
        IQueryable<UserListDto> GetUsersQueryable();
        Task<bool> CheckEmailExistsAsync(string email);
        Task<bool> CheckEmailExistsForUpdateAsync(string email, int excludeUserId);
        /// <summary>
        /// Səhv şifrə cəhd sayını 1 artırır.
        /// </summary>
        Task IncrementFailedAttemptCountAsync(int userId);

        /// <summary>
        /// Səhv şifrə cəhd sayını sıfırlayır (uğurlu girişdən sonra).
        /// </summary>
        Task ResetFailedAttemptCountAsync(int userId);

        /// <summary>
        /// İstifadəçini müəyyən müddətə bloklayır.
        /// </summary>
        Task LockUserAsync(int userId, TimeSpan duration);

        /// <summary>
        /// İstifadəçinin bloklamasını ləğv edir.
        /// </summary>
        Task UnlockUserAsync(int userId);

        /// <summary>
        /// İstifadəçinin şifrəsini dəyişir.
        /// </summary>
        Task ChangePasswordAsync(int userId, string newPasswordHash);

        /// <summary>
        /// İstifadəçinin bloklanma vəziyyətini yoxlayır.
        /// </summary>
        Task<bool> IsUserLockedOutAsync(int userId);
        Task<User?> GetUserWithLockoutInfoAsync(int userId);
    }
}