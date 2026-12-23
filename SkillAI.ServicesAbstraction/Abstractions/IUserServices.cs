using Microsoft.AspNetCore.Http;
using SkillAI.Shared.Dtos.User;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IUserServices
    {
        Task<ApiResponse<LoginResponse>> Login(LoginRequest request);

        Task<ApiResponse<bool>> Logout(RefreshTokenRequest request);

        Task<ApiResponse<bool>> Register(RegisterRequest request);

        Task<ApiResponse<bool>> ForgetPassword(ForgetPasswordRequest request);

        Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request);

        Task<ApiResponse<bool>> VerfiedAccount(VerfiedAccountRequest request);

        Task<ApiResponse<bool>> ResendOtp(ResendOtpRequest request);

        Task<ApiResponse<LoginResponse>> LoginWithRefreshToken(RefreshTokenRequest request);

        Task<ApiResponse<string>> UploadProfileImage(Guid userId, IFormFile file);

        Task<ApiResponse<bool>> DeleteProfileImage(Guid userId);

        Task<ApiResponse<ProfileResponse>> GetProfile(Guid userId);

        Task<ApiResponse<ProfileResponse>> UpdateProfile(Guid userId, UpdateProfileRequest request);
    }
}