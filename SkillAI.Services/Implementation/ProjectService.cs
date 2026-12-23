using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.AiDeveloper;
using SkillAI.Shared.Dtos.Projects;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class ProjectService(
        IUnitOfWork _unitOfWork,
        IAiDeveloperService _aiDeveloperService,
        IPointSettingService _pointSettingService) : IProjectService
    {
        public async Task<ApiResponse<ProjectResponse>> Get(Guid userId, Guid projectId)
        {
            var spec = new ProjectByIdAndUserIdSpecification(projectId, userId);
            var project = await _unitOfWork.GetGenericRepo<Project>().GetByIdAsync(spec, false)
                ?? throw new NotFoundException("Not found project.");

            return ApiResponse<ProjectResponse>.Success(MapToResponse(project));
        }

        public async Task<ApiResponse<PagenatedResult<ProjectResponse>>> GetAll(
            Guid userId, ProjectFilterRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0) request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10) request.PageSize = 10;

            var countSpec = new ProjectsFilterSpecification(userId, request);
            var totalCount = await _unitOfWork.GetGenericRepo<Project>().GetCountAsync(countSpec);

            var dataSpec = new ProjectsFilterSpecification(userId, request, applyPagination: true);
            var projects = await _unitOfWork.GetGenericRepo<Project>().GetAllAsync(dataSpec);

            var items = projects.Select(MapToResponse).ToList();

            return PagenatedResult<ProjectResponse>.Success(
                request.PageIndex.Value,
                request.PageSize.Value,
                totalCount,
                items);
        }

        public async Task<ApiResponse<ProjectSubmitResponse>> Submit(
            Guid userId, SubmitProjectRequest request)
        {
            var projectSpec = new ProjectByIdAndUserIdSpecification(request.ProjectId, userId);
            var project = await _unitOfWork.GetGenericRepo<Project>().GetByIdAsync(projectSpec)
                ?? throw new NotFoundException("Not found project.");

            if (project.SubmittedAt.HasValue)
                throw new BadRequestException("Project has already been submitted.");

            var taskSpec = new RoadmapTaskByIdAndUserIdSpecification(project.TaskId, userId);
            var task = await _unitOfWork.GetGenericRepo<RoadmapTask>().GetByIdAsync(taskSpec)
                ?? throw new NotFoundException("Not found roadmap task.");

            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(userId)
                ?? throw new NotFoundException("User profile not found.");

            var aiRequest = new AiEvaluateProjectRequest
            {
                RepoUrl = request.RepoUrl,
                UserLevel = profile.Level,
                UserDailyHours = Math.Round(profile.DailyMinutes / 60m, 2),
                RoadmapTask = new AiEvaluateRoadmapTaskDto
                {
                    Id = task.Id,
                    Title = task.Title,
                    TotalWeeks = task.TotalWeeks,
                    SkillIds = task.Skills.Select(s => s.Id).ToList()
                },
                Project = new AiEvaluateProjectDto
                {
                    Id = project.Id,
                    Title = project.Title,
                    Description = project.Description,
                    Requirements = project.Requirements
                }
            };

            var aiResponse = await _aiDeveloperService.EvaluateProjectAsync(aiRequest);

            var submittedAt = DateTime.UtcNow;
            project.SubmittedRepoUrl = request.RepoUrl;
            project.SubmittedAt = submittedAt;
            project.CodeQuality = aiResponse.CodeQuality;
            project.AiComments = aiResponse.AiComments;

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var projectPerPercent = PointSettingService.GetRulePointsDecimal(rules, PointRuleKey.ProjectCodeQualityPerPercent);
            var projectXp = (int)Math.Round(aiResponse.CodeQuality * projectPerPercent);
            var skillsXp = 0;

            var completedSkillIds = aiResponse.SkillIds.Distinct().ToList();
            if (completedSkillIds.Count > 0)
            {
                var userSkillsSpec = new UserSkillsByUserIdAndSkillIdsSpecification(userId, completedSkillIds);
                var userSkillRepo = _unitOfWork.GetGenericRepo<UserSkill>();
                var existingUserSkills = (await userSkillRepo.GetAllAsync(userSkillsSpec, withTracking: true))
                    .ToDictionary(us => us.SkillId);

                var validSkillsSpec = new SkillsByIdsSpecification(completedSkillIds);
                var validSkills = (await _unitOfWork.GetGenericRepo<Skill>().GetAllAsync(validSkillsSpec)).ToList();

                List<UserSkill> newUserSkills = [];
                foreach (var skill in validSkills)
                {
                    if (existingUserSkills.TryGetValue(skill.Id, out var existing))
                    {
                        if (existing.Status != SkillStatus.Completed)
                        {
                            existing.Status = SkillStatus.Completed;
                            var ruleKey = PointSettingService.GetSkillRuleKey(skill.Difficulty);
                            skillsXp += PointSettingService.GetRulePointsInt(rules, ruleKey);
                        }
                    }
                    else
                    {
                        newUserSkills.Add(new UserSkill
                        {
                            UserId = userId,
                            SkillId = skill.Id,
                            Status = SkillStatus.Completed
                        });
                        var ruleKey = PointSettingService.GetSkillRuleKey(skill.Difficulty);
                        skillsXp += PointSettingService.GetRulePointsInt(rules, ruleKey);
                    }
                }

                if (newUserSkills.Count > 0)
                    await userSkillRepo.AddRangeAsync(newUserSkills);

                completedSkillIds = validSkills.Select(s => s.Id).ToList();
            }

            var xpEarned = projectXp + skillsXp;
            profile.XP += xpEarned;

            await _unitOfWork.SaveChangesAsync();

            var result = new ProjectSubmitResponse
            {
                ProjectId = project.Id,
                SubmittedRepoUrl = project.SubmittedRepoUrl,
                SubmittedAt = submittedAt,
                CodeQuality = aiResponse.CodeQuality,
                AiComments = aiResponse.AiComments,
                XpEarned = xpEarned,
                TotalXp = profile.XP,
                CompletedSkillIds = completedSkillIds
            };

            return ApiResponse<ProjectSubmitResponse>.Success(result);
        }

        private static ProjectResponse MapToResponse(Project project)
        {
            return new ProjectResponse
            {
                Id = project.Id,
                Title = project.Title,
                Description = project.Description,
                Requirements = project.Requirements,
                SubmittedRepoUrl = project.SubmittedRepoUrl,
                SubmittedAt = project.SubmittedAt,
                CodeQuality = project.CodeQuality,
                AiComments = project.AiComments,
                TaskId = project.TaskId,
                TaskTitle = project.RoadmapTask?.Title ?? string.Empty
            };
        }
    }
}