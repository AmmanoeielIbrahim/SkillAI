using Microsoft.Extensions.Caching.Memory;
using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Student;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class StudentServices(
        IUnitOfWork _unitOfWork,
        ProfileMappers _mappers,
        IPointSettingService _pointSettingService,
        IMemoryCache _cache) : IStudentServices
    {
        private static readonly TimeSpan StandingCacheTtl = TimeSpan.FromHours(1);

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

        public async Task<ApiResponse<PagenatedResult<StandingItemResponse>>> GetStandingAsync(StandingFilterRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0) request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10) request.PageSize = 10;

            var cacheKey = BuildStandingCacheKey(request);
            if (_cache.TryGetValue(cacheKey, out ApiResponse<PagenatedResult<StandingItemResponse>>? cached) && cached is not null)
                return cached;

            var repo = _unitOfWork.GetGenericRepo<Profile>();

            var countSpec = new StandingFilterSpecification(request);
            var totalCount = await repo.GetCountAsync(countSpec);

            var dataSpec = new StandingFilterSpecification(request, applyPagination: true);
            var profiles = (await repo.GetAllAsync(dataSpec, withTracking: false)).ToList();

            var startRank = dataSpec.Skip + 1;
            var items = profiles.Select((p, index) => new StandingItemResponse
            {
                Rank = startRank + index,
                UserId = p.UserId,
                FullName = p.User?.FullName ?? string.Empty,
                UserName = p.User?.UserName ?? string.Empty,
                AvatarUrl = p.User?.AvatarUrl,
                XP = p.XP,
                Level = p.Level,
                StreakCount = p.StreakCount,
                MaxStreak = p.MaxStreak,
                CareerId = p.CareerId,
                CareerName = p.Career?.Name,
                TrackId = p.Career?.TrackId,
                TrackTitle = p.Career?.Track?.Title
            }).ToList();

            var result = PagenatedResult<StandingItemResponse>.Success(
                request.PageIndex.Value,
                request.PageSize.Value,
                totalCount,
                items);

            _cache.Set(cacheKey, result, new MemoryCacheEntryOptions
            {
                AbsoluteExpirationRelativeToNow = StandingCacheTtl
            });

            return result;
        }

        private static string BuildStandingCacheKey(StandingFilterRequest request)
            => $"STANDING:{request.TrackId}:{request.CareerId}:{request.Level}:{request.SortBy}:{request.PageIndex}:{request.PageSize}";
    }
}