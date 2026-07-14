using System;
using System.Linq;
using System.Threading.Tasks;
using Microsoft.EntityFrameworkCore;
using Application.Repositories;
using Domain.Entities;
using Infrastructure.Data;

namespace Infrastructure.Repositories
{
    public class LinkResetTokenRepository : Repository<LinkResetToken>, ILinkResetTokenRepository
    {
        public LinkResetTokenRepository(AppDbContext context) : base(context)
        {
        }

        public async Task<LinkResetToken?> GetByTokenAsync(string token)
        {
            return await _context.LinkResetTokens
                .Include(t => t.User)
                .FirstOrDefaultAsync(t => t.Token == token
                                          && !t.IsUsed
                                          && !t.IsRevoked);
        }

        public async Task<LinkResetToken?> GetLastValidTokenByUserIdAsync(int userId)
        {
            var now = DateTime.UtcNow;
            return await _context.LinkResetTokens
                .Where(t => t.UserId == userId
                            && !t.IsUsed
                            && !t.IsRevoked
                            && t.ExpiryDate > now)
                .OrderByDescending(t => t.CreatedAt)
                .FirstOrDefaultAsync();
        }

        public async Task<int> DeleteExpiredTokensAsync()
        {
            var now = DateTime.UtcNow;
            var expiredTokens = _context.LinkResetTokens
                .Where(t => t.ExpiryDate < now || t.IsUsed || t.IsRevoked);

            _context.LinkResetTokens.RemoveRange(expiredTokens);
            return await _context.SaveChangesAsync();
        }
    }
}