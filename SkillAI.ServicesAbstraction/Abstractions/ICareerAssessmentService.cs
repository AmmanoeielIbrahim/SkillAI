using SkillAI.Shared.Dtos.CareerAssessment;
using SkillAI.Shared.Dtos.Result;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface ICareerAssessmentService
    {
        Task<ApiResponse<DateTime>> Create(Guid userId);

        Task<ApiResponse<CareerAssessmentTestResponse>> Get(Guid userId, Guid assessmentId);

        Task<ApiResponse<PagenatedResult<CareerAssessmentSummaryResponse>>> GetAll(
            Guid userId, CareerAssessmentFilterRequest request);

        Task<ApiResponse<CareerAssessmentResultResponse>> SubmitAnswers(Guid userId, CareerAssessmentSubmitRequest request);
    }
}
