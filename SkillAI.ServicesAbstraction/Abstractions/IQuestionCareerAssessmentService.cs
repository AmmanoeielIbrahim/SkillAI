using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IQuestionCareerAssessmentService
    {
        Task<ApiResponse<bool>> Add(CreateQuestionCareerAssessmentRequest request);

        Task<ApiResponse<bool>> Update(UpdateQuestionCareerAssessmentRequest request);

        Task<ApiResponse<bool>> DeleteOrActive(Guid questionId);

        Task<ApiResponse<PagenatedResult<QuestionCareerAssessmentResponse>>> GetAll(FiltersQuestionCareerAssessmentRequest request);

        Task<ApiResponse<QuestionCareerAssessmentResponse>> Get(Guid questionId);

        Task<ApiResponse<GenerateQuestionsResultResponse>> GenerateByAi(GenerateAssessmentQuestionsRequest request);
    }
}