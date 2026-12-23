using SkillAI.Shared.Dtos.Student;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IStudentServices
    {
        Task<ApiResponse<StudentResponse>> UpdateProfile(UpdateStudentRequest request, Guid UserId);

        Task<ApiResponse<StudentResponse>> GetProfile(Guid UserId);

        Task IntialCreate(Guid UserId);

        Task UpdateStreak(Guid UserId);

        Task<ApiResponse<bool>> AssignCareerAsync(Guid userId, Guid careerId);

        Task<ApiResponse<PagenatedResult<StandingItemResponse>>> GetStandingAsync(StandingFilterRequest request);
    }
}