using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IQuestionFavoriteTrackService
    {
        Task<ApiResponse<bool>> Add(CreateQuestionFavoriteTrackRequest request);

        Task<ApiResponse<bool>> Update(UpdateQuestionFavoriteTrackRequest request);

        Task<ApiResponse<bool>> DeleteOrActive(Guid questionId);

        Task<ApiResponse<PagenatedResult<QuestionFavoriteTrackResponse>>> GetAll(FiltersQuestionFavoriteTrackRequest request);

        Task<ApiResponse<QuestionFavoriteTrackResponse>> Get(Guid questionId);

        Task<ApiResponse<GenerateTrackQuestionsResultResponse>> GenerateByAi(GenerateTrackQuestionsRequest request);

        //Task<ApiResponse<>> AddAll( request);
    }
}