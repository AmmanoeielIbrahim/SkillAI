using SkillAI.Core.Models;

namespace SkillAI.Core.Abstractions
{
    public interface IRefreshTokenRepo
    {
        Task AddRefreshToken(string refreshToken, Guid userId);

        Task<RefreshToken?> GetByTokenAsync(string refreshToken);

        Task DeleteByUserIdAsync(Guid userId);

        Task DeleteExpiredAsync();
    }
}