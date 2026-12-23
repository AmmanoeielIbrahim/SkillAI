using SkillAI.Shared.Dtos.Projects;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IProjectService
    {
        Task<ApiResponse<ProjectResponse>> Get(Guid userId, Guid projectId);

        Task<ApiResponse<PagenatedResult<ProjectResponse>>> GetAll(Guid userId, ProjectFilterRequest request);

        Task<ApiResponse<ProjectSubmitResponse>> Submit(Guid userId, SubmitProjectRequest request);
    }
}