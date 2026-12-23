using SkillAI.Shared.Dtos.AiDeveloper;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IAiDeveloperService
    {
        Task<AiGenerateRoadmapResponse> GenerateRoadmapAsync(AiGenerateRoadmapRequest request);

        Task<AiEvaluateProjectResponse> EvaluateProjectAsync(AiEvaluateProjectRequest request);
    }
}