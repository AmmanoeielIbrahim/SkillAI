using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.Skills;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class MySkillService(
        IUnitOfWork _unitOfWork,
        IPointSettingService _pointSettingService) : IMySkillService
    {
        public Task<ApiResponse<List<MySkillItemResponse>>> GetCompletedSkillsAsync(Guid userId)
            => GetSkillsByStatusAsync(userId, SkillStatus.Completed);

        public Task<ApiResponse<List<MySkillItemResponse>>> GetInProgressSkillsAsync(Guid userId)
            => GetSkillsByStatusAsync(userId, SkillStatus.InProgress);

        private async Task<ApiResponse<List<MySkillItemResponse>>> GetSkillsByStatusAsync(
            Guid userId,
            SkillStatus status)
        {
            var userSkills = await _unitOfWork.GetGenericRepo<UserSkill>()
                .GetAllAsync(new UserSkillSpecification(userId, status), withTracking: false);

            var data = userSkills.Select(us => new MySkillItemResponse
            {
                SkillId = us.SkillId,
                Name = us.Skill?.Name ?? string.Empty,
                Description = us.Skill?.Description,
                GainPoints = us.Skill?.GainPoints ?? 0,
                Difficulty = us.Skill?.Difficulty ?? default,
                Status = us.Status
            }).ToList();

            return ApiResponse<List<MySkillItemResponse>>.Success(data);
        }

        public async Task<ApiResponse<MySkillsXpResponse>> AddSkillsAsync(Guid userId, AddMySkillsRequest request)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>()
                .GetByIdAsync(new ProfileByUserIdSpecification(userId));
            if (profile is null)
                throw new NotFoundException($"Profile was not found.");

            var requestedIds = request.Skills.Select(s => s.SkillId).ToList();

            var skills = await _unitOfWork.GetGenericRepo<Skill>()
                .GetAllAsync(new SkillsByIdsSpecification(requestedIds), withTracking: false);
            var skillsById = skills.ToDictionary(s => s.Id);

            var missingIds = requestedIds.Where(id => !skillsById.ContainsKey(id)).ToList();
            if (missingIds.Count > 0)
                throw new NotFoundException($"Skill(s) not found: {string.Join(", ", missingIds)}.");

            var userSkillRepo = _unitOfWork.GetGenericRepo<UserSkill>();
            var existing = (await userSkillRepo
                .GetAllAsync(new UserSkillSpecification(userId, requestedIds), withTracking: false)).ToList();

            if (existing.Count > 0)
            {
                var duplicateNames = existing
                    .Select(us => skillsById.TryGetValue(us.SkillId, out var s) ? s.Name : us.SkillId.ToString());
                throw new ConflictException($"Skill(s) already added: {string.Join(", ", duplicateNames)}.");
            }

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var xpDelta = 0;
            var addedDtos = new List<MySkillItemResponse>();

            foreach (var item in request.Skills)
            {
                var skill = skillsById[item.SkillId];
                var skillPoints = PointSettingService.GetRulePointsInt(
                    rules, PointSettingService.GetSkillRuleKey(skill.Difficulty));

                await userSkillRepo.AddAsync(new UserSkill
                {
                    UserId = userId,
                    SkillId = item.SkillId,
                    Status = item.Status
                });

                if (item.Status == SkillStatus.Completed)
                    xpDelta += skillPoints;

                addedDtos.Add(new MySkillItemResponse
                {
                    SkillId = skill.Id,
                    Name = skill.Name,
                    Description = skill.Description,
                    GainPoints = skillPoints,
                    Difficulty = skill.Difficulty,
                    Status = item.Status
                });
            }

            profile.XP += xpDelta;
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<MySkillsXpResponse>.Success(new MySkillsXpResponse
            {
                Skills = addedDtos,
                XpChange = xpDelta,
                TotalXp = profile.XP
            });
        }

        public async Task<ApiResponse<MySkillsXpResponse>> UpdateSkillStatusAsync(
            Guid userId,
            Guid skillId,
            UpdateMySkillStatusRequest request)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>()
                .GetByIdAsync(new ProfileByUserIdSpecification(userId));
            if (profile is null)
                throw new NotFoundException($"Profile was not found.");

            var userSkill = await _unitOfWork.GetGenericRepo<UserSkill>()
                .GetByIdAsync(new UserSkillSpecification(userId, skillId));
            if (userSkill is null)
                throw new NotFoundException($"Skill is not in your skills.");

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var skillPoints = PointSettingService.GetRulePointsInt(
                rules, PointSettingService.GetSkillRuleKey(userSkill.Skill.Difficulty));

            var xpDelta = 0;
            if (userSkill.Status != request.Status)
            {
                if (request.Status == SkillStatus.Completed)
                    xpDelta = skillPoints;
                else if (userSkill.Status == SkillStatus.Completed)
                    xpDelta = -skillPoints;

                userSkill.Status = request.Status;
                profile.XP = Math.Max(0, profile.XP + xpDelta);
                await _unitOfWork.SaveChangesAsync();
            }

            var dto = new MySkillItemResponse
            {
                SkillId = userSkill.SkillId,
                Name = userSkill.Skill?.Name ?? string.Empty,
                Description = userSkill.Skill?.Description,
                GainPoints = skillPoints,
                Difficulty = userSkill.Skill?.Difficulty ?? default,
                Status = userSkill.Status
            };

            return ApiResponse<MySkillsXpResponse>.Success(new MySkillsXpResponse
            {
                Skills = [dto],
                XpChange = xpDelta,
                TotalXp = profile.XP
            });
        }

        public async Task<ApiResponse<MySkillsXpResponse>> RemoveSkillAsync(Guid userId, Guid skillId)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>()
                .GetByIdAsync(new ProfileByUserIdSpecification(userId));
            if (profile is null)
                throw new NotFoundException($"Profile was not found.");

            var userSkillRepo = _unitOfWork.GetGenericRepo<UserSkill>();
            var userSkill = await userSkillRepo.GetByIdAsync(new UserSkillSpecification(userId, skillId));
            if (userSkill is null)
                throw new NotFoundException($"Skill is not in your skills.");

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var skillPoints = PointSettingService.GetRulePointsInt(
                rules, PointSettingService.GetSkillRuleKey(userSkill.Skill.Difficulty));

            var xpDelta = userSkill.Status == SkillStatus.Completed ? -skillPoints : 0;

            var removedDto = new MySkillItemResponse
            {
                SkillId = userSkill.SkillId,
                Name = userSkill.Skill?.Name ?? string.Empty,
                Description = userSkill.Skill?.Description,
                GainPoints = skillPoints,
                Difficulty = userSkill.Skill?.Difficulty ?? default,
                Status = userSkill.Status
            };

            userSkillRepo.Delete(userSkill);
            profile.XP = Math.Max(0, profile.XP + xpDelta);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<MySkillsXpResponse>.Success(new MySkillsXpResponse
            {
                Skills = [removedDto],
                XpChange = xpDelta,
                TotalXp = profile.XP
            });
        }
    }
}