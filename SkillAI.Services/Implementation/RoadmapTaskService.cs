using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.AiDeveloper;
using SkillAI.Shared.Dtos.Projects;
using SkillAI.Shared.Dtos.RoadmapTasks;

namespace SkillAI.Services.Implementation
{
    public class RoadmapTaskService(IUnitOfWork _unitOfWork, IAiDeveloperService _aiDeveloperService)
        : IRoadmapTaskService
    {
        public async Task<ApiResponse<RoadmapTaskResponse>> Create(Guid userId)
        {
            var profileSpec = new ProfileForRoadmapSpecification(userId);
            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(profileSpec)
                ?? throw new NotFoundException("User profile not found.");

            if (!profile.CareerId.HasValue || profile.Career is null)
                throw new BadRequestException("Please select a career first.");

            var activeTaskSpec = new ActiveRoadmapTaskByUserIdSpecification(userId);
            var existingActiveTask = await _unitOfWork.GetGenericRepo<RoadmapTask>().GetByIdAsync(activeTaskSpec);
            if (existingActiveTask is not null)
                throw new BadRequestException("You already have an active roadmap task.");

            var careerSkillsSpec = new CareerSkillsByCareerIdSpecification(profile.CareerId.Value);
            var careerSkills = await _unitOfWork.GetGenericRepo<CareerSkill>().GetAllAsync(careerSkillsSpec);

            var userSkillsSpec = new UserSkillsByUserIdSpecification(userId);
            var userSkills = await _unitOfWork.GetGenericRepo<UserSkill>().GetAllAsync(userSkillsSpec);

            var aiRequest = new AiGenerateRoadmapRequest
            {
                DailyHours = Math.Round(profile.DailyMinutes / 60m, 2),
                UserLevel = profile.Level,
                Career = new AiCareerDto
                {
                    Id = profile.Career.Id,
                    Name = profile.Career.Name
                },
                CareerSkills = careerSkills.Select(e => new AiCareerSkillDto
                {
                    SkillId = e.SkillId,
                    SkillName = e.Skill.Name,
                    RequiredLevel = e.RequiredLevel
                }).ToList(),
                UserSkills = userSkills.Select(x => new AiUserSkillDto
                {
                    SkillId = x.SkillId,
                    SkillName = x.Skill.Name,
                    Status = x.Status
                }).ToList()
            };

            var aiResponse = await _aiDeveloperService.GenerateRoadmapAsync(aiRequest);

            var task = new RoadmapTask
            {
                Id = Guid.CreateVersion7(),
                Title = aiResponse.RoadmapTask.Title,
                TotalWeeks = aiResponse.RoadmapTask.TotalWeeks,
                StartedAt = DateTime.UtcNow,
                UserId = userId
            };

            if (aiResponse.RoadmapTask.SkillIds.Count > 0)
            {
                var skillsSpec = new SkillsByIdsSpecification(aiResponse.RoadmapTask.SkillIds);
                var matchedSkills = (await _unitOfWork.GetGenericRepo<Skill>().GetAllAsync(skillsSpec)).ToList();
                task.Skills = matchedSkills;
            }

            var project = new Project
            {
                Id = Guid.CreateVersion7(),
                Title = aiResponse.Project.Title,
                Description = aiResponse.Project.Description,
                Requirements = aiResponse.Project.Requirements,
                TaskId = task.Id
            };

            await _unitOfWork.GetGenericRepo<RoadmapTask>().AddAsync(task);
            await _unitOfWork.GetGenericRepo<Project>().AddAsync(project);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<RoadmapTaskResponse>.Success(MapToResponse(task, project));
        }

        public async Task<ApiResponse<RoadmapTaskResponse>> Get(Guid userId, Guid taskId)
        {
            var taskSpec = new RoadmapTaskByIdAndUserIdSpecification(taskId, userId);
            var task = await _unitOfWork.GetGenericRepo<RoadmapTask>().GetByIdAsync(taskSpec, false)
                ?? throw new NotFoundException("Not found roadmap task.");

            var projectsSpec = new ProjectsByTaskIdsSpecification([task.Id]);
            var project = await _unitOfWork.GetGenericRepo<Project>().GetByIdAsync(projectsSpec);

            return ApiResponse<RoadmapTaskResponse>.Success(MapToResponse(task, project));
        }

        public async Task<ApiResponse<PagenatedResult<RoadmapTaskResponse>>> GetAll(
            Guid userId, RoadmapTaskFilterRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0) request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10) request.PageSize = 10;

            var countSpec = new RoadmapTasksFilterSpecification(userId, request);
            var totalCount = await _unitOfWork.GetGenericRepo<RoadmapTask>().GetCountAsync(countSpec);

            var dataSpec = new RoadmapTasksFilterSpecification(userId, request, true);
            var tasks = (await _unitOfWork.GetGenericRepo<RoadmapTask>().GetAllAsync(dataSpec)).ToList();

            var taskIds = tasks.Select(t => t.Id).ToList();
            Dictionary<Guid, Project> projectsByTaskId = [];

            if (taskIds.Count > 0)
            {
                var projectsSpec = new ProjectsByTaskIdsSpecification(taskIds);
                var projects = await _unitOfWork.GetGenericRepo<Project>().GetAllAsync(projectsSpec);
                projectsByTaskId = projects.ToDictionary(p => p.TaskId);
            }

            var items = tasks.Select(t =>
                MapToResponse(t, projectsByTaskId.GetValueOrDefault(t.Id))).ToList();

            return PagenatedResult<RoadmapTaskResponse>.Success(request.PageIndex.Value
                , request.PageSize.Value, totalCount, items);
        }

        private static RoadmapTaskResponse MapToResponse(RoadmapTask task, Project? project)
        {
            return new RoadmapTaskResponse
            {
                Id = task.Id,
                Title = task.Title,
                TotalWeeks = task.TotalWeeks,
                StartedAt = task.StartedAt,
                FinishedAt = task.FinishedAt,
                IsFinished = task.FinishedAt.HasValue,
                Skills = task.Skills.Select(s => new RoadmapTaskSkillResponse
                {
                    Id = s.Id,
                    Name = s.Name
                }).ToList(),
                Project = project is null ? null : new ProjectResponse
                {
                    Id = project.Id,
                    Title = project.Title,
                    Description = project.Description,
                    Requirements = project.Requirements,
                    SubmittedRepoUrl = project.SubmittedRepoUrl,
                    SubmittedAt = project.SubmittedAt,
                    CodeQuality = project.CodeQuality,
                    AiComments = project.AiComments,
                    TaskId = task.Id,
                    TaskTitle = task.Title
                }
            };
        }
    }
}