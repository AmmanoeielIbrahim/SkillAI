using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Student;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class StudentServices(
        IUnitOfWork _unitOfWork,
        ProfileMappers _mappers,
        IPointSettingService _pointSettingService) : IStudentServices
    {
        public async Task<ApiResponse<StudentResponse>> GetProfile(Guid userId)
        {
            var specification = new ProfileIncludeingCareerAndTrackSpecification(userId);
            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(specification, false) ??
               throw new NotFoundException("Not Found this profile.");

            var dto = _mappers.ToDto(profile);
            return ApiResponse<StudentResponse>.Success(dto);
        }

        public async Task IntialCreate(Guid UserId)
        {
            var profile = new Profile
            {
                DailyMinutes = 60,
                LastLogin = DateOnly.FromDateTime(DateTime.UtcNow),
                StreakCount = 1,
                MaxStreak = 1,
                Level = UserLevel.None,
                UserId = UserId
            };
            await _unitOfWork.GetGenericRepo<Profile>().AddAsync(profile);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ApiResponse<StudentResponse>> UpdateProfile(UpdateStudentRequest request, Guid userId)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(userId) ??
               throw new NotFoundException("Not Found this profile.");

            profile.DailyMinutes = request.DailyMinutes;

            _unitOfWork.GetGenericRepo<Profile>().Update(profile);
            await _unitOfWork.SaveChangesAsync();

            var dto = _mappers.ToDto(profile);
            return ApiResponse<StudentResponse>.Success(dto);
        }

        public async Task UpdateStreak(Guid userId)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(userId) ??
                throw new NotFoundException("Not Found this profile.");

            var today = DateOnly.FromDateTime(DateTime.UtcNow);
            if (profile.LastLogin == today) return;

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var xpEarned = PointSettingService.GetRulePointsInt(rules, PointRuleKey.DailyLogin);

            if (profile.LastLogin == today.AddDays(-1))
            {
                profile.StreakCount++;
                if (profile.StreakCount > profile.MaxStreak)
                {
                    profile.MaxStreak = profile.StreakCount;
                    xpEarned += PointSettingService.GetRulePointsInt(rules, PointRuleKey.CompleteStreak);
                }
            }
            else
            {
                profile.StreakCount = 1;
            }

            profile.XP += xpEarned;
            profile.LastLogin = today;
            _unitOfWork.GetGenericRepo<Profile>().Update(profile);
            await _unitOfWork.SaveChangesAsync();
        }

        public async Task<ApiResponse<bool>> AssignCareerAsync(Guid userId, Guid careerId)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>()
                .GetByIdAsync(new ProfileByUserIdSpecification(userId))
                ?? throw new NotFoundException($"Profile was not found.");

            var career = await _unitOfWork.GetGenericRepo<Career>()
                .GetByIdAsync(new CareerByIdSpecification(careerId))
                ?? throw new NotFoundException($"Career was not found.");

            profile.CareerId = career.Id;
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true, "Career assigned successfully.");
        }
    }
}