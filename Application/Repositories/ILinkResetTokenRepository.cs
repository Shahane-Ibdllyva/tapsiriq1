using System.Threading.Tasks;
using Domain.Entities;

namespace Application.Repositories
{
    public interface ILinkResetTokenRepository : IRepository<LinkResetToken>
    {
        /// Token mətninə görə istifadə olunmamış token-i tapır
        Task<LinkResetToken?> GetByTokenAsync(string token);

        /// İstifadəçinin son aktiv (vaxtı keçməmiş) tokenini tapır
        Task<LinkResetToken?> GetLastValidTokenByUserIdAsync(int userId);

        /// Vaxtı keçmiş token-ləri silir
        Task<int> DeleteExpiredTokensAsync();
    }
}