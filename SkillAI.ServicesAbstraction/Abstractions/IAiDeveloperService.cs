using SkillAI.Shared.Dtos.AiDeveloper;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IAiDeveloperService
    {
        Task<AiGenerateRoadmapResponse> GenerateRoadmapAsync(AiGenerateRoadmapRequest request);

        Task<AiEvaluateProjectResponse> EvaluateProjectAsync(AiEvaluateProjectRequest request);

        Task<AiGenerateAssessmentQuestionsResponse> GenerateAssessmentQuestionsAsync(AiGenerateAssessmentQuestionsRequest request);

        Task<AiGenerateTrackQuestionsResponse> GenerateTrackQuestionsAsync(AiGenerateTrackQuestionsRequest request);
    }
}
