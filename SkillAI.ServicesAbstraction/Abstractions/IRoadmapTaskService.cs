using SkillAI.Shared.Dtos.RoadmapTasks;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IRoadmapTaskService
    {
        Task<ApiResponse<RoadmapTaskResponse>> Create(Guid userId);

        Task<ApiResponse<RoadmapTaskResponse>> Get(Guid userId, Guid taskId);

        Task<ApiResponse<PagenatedResult<RoadmapTaskResponse>>> GetAll(Guid userId, RoadmapTaskFilterRequest request);
    }
}