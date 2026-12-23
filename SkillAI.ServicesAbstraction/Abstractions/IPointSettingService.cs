using SkillAI.Shared.Dtos.Points;
using SkillAI.Shared.Enums;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IPointSettingService
    {
        Task<ApiResponse<List<PointSettingResponse>>> GetAllAsync();

        Task<ApiResponse<PointSettingResponse>> GetByIdAsync(Guid id);

        Task<ApiResponse<PointSettingResponse>> UpdateAsync(Guid id, UpdatePointSettingRequest request);

        Task<Dictionary<PointRuleKey, decimal>> GetActiveRulesMapAsync();
    }
}