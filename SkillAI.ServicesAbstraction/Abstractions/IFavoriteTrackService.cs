using SkillAI.Shared.Dtos.FavoriteTrack;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IFavoriteTrackService
    {
        Task<ApiResponse<DateTime>> Create(Guid userId);

        Task<ApiResponse<FavoriteTrackTestResponse>> Get(Guid userId);

        Task<ApiResponse<bool>> SubmitAnswers(Guid userId, FavoriteTrackTestRequest request);

        Task<ApiResponse<bool>> Delete(Guid userId);

        Task<ApiResponse<ReComendtionsTracksResponse>> GetReComendtionsTracks(Guid userId);
    }
}