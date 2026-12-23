using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Points;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class PointSettingService(IUnitOfWork _unitOfWork) : IPointSettingService
    {
        public async Task<ApiResponse<List<PointSettingResponse>>> GetAllAsync()
        {
            var spec = new AllPointSettingsOrderedSpecification();
            var settings = await _unitOfWork.GetGenericRepo<PointSetting>()
                .GetAllAsync(spec, withTracking: false);

            var data = settings.Select(MapToResponse).ToList();
            return ApiResponse<List<PointSettingResponse>>.Success(data);
        }

        public async Task<ApiResponse<PointSettingResponse>> GetByIdAsync(Guid id)
        {
            var setting = await _unitOfWork.GetGenericRepo<PointSetting>().GetByIdAsync(id)
                ?? throw new NotFoundException("Point setting not found.");

            return ApiResponse<PointSettingResponse>.Success(MapToResponse(setting));
        }

        public async Task<ApiResponse<PointSettingResponse>> UpdateAsync(Guid id, UpdatePointSettingRequest request)
        {
            var setting = await _unitOfWork.GetGenericRepo<PointSetting>().GetByIdAsync(id)
                ?? throw new NotFoundException("Point setting not found.");

            setting.Points = request.Points;
            setting.Description = string.IsNullOrWhiteSpace(request.Description)
                ? setting.Description
                : request.Description.Trim();
            setting.IsActive = request.IsActive;
            setting.UpdatedAt = DateTime.UtcNow;

            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<PointSettingResponse>.Success(MapToResponse(setting), "Point setting updated successfully.");
        }

        public async Task<Dictionary<PointRuleKey, decimal>> GetActiveRulesMapAsync()
        {
            var spec = new ActivePointSettingsSpecification();
            var settings = await _unitOfWork.GetGenericRepo<PointSetting>()
                .GetAllAsync(spec, withTracking: false);

            return settings.ToDictionary(s => s.Key, s => s.Points);
        }

        public static PointRuleKey GetSkillRuleKey(Difficulty difficulty) => difficulty switch
        {
            Difficulty.Beginner => PointRuleKey.SkillBeginner,
            Difficulty.Intermediate => PointRuleKey.SkillIntermediate,
            Difficulty.Advanced => PointRuleKey.SkillAdvanced,
            Difficulty.Expert => PointRuleKey.SkillExpert,
            _ => PointRuleKey.SkillBeginner
        };

        public static PointRuleKey? GetLevelRuleKey(UserLevel level) => level switch
        {
            UserLevel.Beginner => PointRuleKey.LevelBeginner,
            UserLevel.Elementary => PointRuleKey.LevelElementary,
            UserLevel.PreIntermediate => PointRuleKey.LevelPreIntermediate,
            UserLevel.Intermediate => PointRuleKey.LevelIntermediate,
            UserLevel.UpperIntermediate => PointRuleKey.LevelUpperIntermediate,
            UserLevel.Advanced => PointRuleKey.LevelAdvanced,
            UserLevel.Proficient => PointRuleKey.LevelProficient,
            UserLevel.Expert => PointRuleKey.LevelExpert,
            UserLevel.Master => PointRuleKey.LevelMaster,
            UserLevel.GrandMaster => PointRuleKey.LevelGrandMaster,
            _ => null
        };

        public static int GetRulePointsInt(Dictionary<PointRuleKey, decimal> rules, PointRuleKey key)
            => rules.TryGetValue(key, out var pts) ? (int)Math.Round(pts) : 0;

        public static decimal GetRulePointsDecimal(Dictionary<PointRuleKey, decimal> rules, PointRuleKey key)
            => rules.TryGetValue(key, out var pts) ? pts : 0m;

        private static PointSettingResponse MapToResponse(PointSetting setting) => new()
        {
            Id = setting.Id,
            Key = setting.Key,
            Name = setting.Name,
            Description = setting.Description,
            Points = setting.Points,
            IsActive = setting.IsActive,
            UpdatedAt = setting.UpdatedAt
        };
    }
}