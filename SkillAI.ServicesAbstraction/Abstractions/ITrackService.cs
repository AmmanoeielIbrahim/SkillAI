using SkillAI.Shared.Dtos.Tracks;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface ITrackService
    {
        Task<ApiResponse<PagenatedResult<TrackResponse>>> GetAllTracksAsync(string? search = null, int? pageNumber = 1,
           int? pageSize = 10);

        Task<ApiResponse<TrackResponse>> GetTrackByIdAsync(Guid id);

        Task<ApiResponse<TrackResponse>> CreateTrackAsync(CreateTrackRequest request);

        Task<ApiResponse<TrackResponse>> UpdateTrackAsync(Guid id, UpdateTrackRequest request);

        Task<ApiResponse<bool>> DeleteTrackAsync(Guid id);
    }
}