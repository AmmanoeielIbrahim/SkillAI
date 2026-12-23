using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.RateLimiting;
using SkillAI.Shared.Dtos.User;

namespace SkillAI.Presentation.Controllers
{
    [EnableRateLimiting("LoginPolicy")]
    public class UserController(IUserServices _userServices, IValidator<LoginRequest> _validatorLogin,
       IValidator<RegisterRequest> _validatorRegister, IValidator<RefreshTokenRequest> _validatorRefresh
        , IValidator<VerfiedAccountRequest> _validatorVerfied, IValidator<ResetPasswordRequest> _validatorReset
        , IValidator<ForgetPasswordRequest> _validatorForget, IValidator<ResendOtpRequest> _validatorResendOtp) : ApiController
    {
        [HttpPost("Login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest request)
        {
            CheckValidator(_validatorLogin, request);
            var result = await _userServices.Login(request);
            return Ok(result);
        }

        [HttpPost("Logout")]
        public async Task<ActionResult<ApiResponse<bool>>> Logout(RefreshTokenRequest request)
        {
            CheckValidator(_validatorRefresh, request);
            var result = await _userServices.Logout(request);
            return Ok(result);
        }

        [HttpPost("Register")]
        public async Task<ActionResult<ApiResponse<bool>>> Register(RegisterRequest request)
        {
            CheckValidator(_validatorRegister, request);
            var result = await _userServices.Register(request);
            return Ok(result);
        }

        [HttpPost("RefreshToken")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken(RefreshTokenRequest request)
        {
            CheckValidator(_validatorRefresh, request);
            var result = await _userServices.LoginWithRefreshToken(request);
            return Ok(result);
        }

        [Authorize]
        [HttpPost("ProfileImage")]
        public async Task<ActionResult<ApiResponse<string>>> UploadProfileImage(IFormFile file)
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.UploadProfileImage(userId, file);
            return Ok(result);
        }

        [Authorize]
        [HttpDelete("ProfileImage")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteProfileImage()
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.DeleteProfileImage(userId);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("Profile")]
        public async Task<ActionResult<ApiResponse<ProfileResponse>>> GetProfile()
        {
            var userId = GetCurrentUserId();
            var result = await _userServices.GetProfile(userId);
            return Ok(result);
        }

        [HttpPost("VerfiedAccount")]
        public async Task<ActionResult<ApiResponse<bool>>> VerfiedAccount(VerfiedAccountRequest request)
        {
            CheckValidator(_validatorVerfied, request);
            var result = await _userServices.VerfiedAccount(request);
            return Ok(result);
        }

        [HttpPost("ResendOtp")]
        public async Task<ActionResult<ApiResponse<bool>>> ResendOtp(ResendOtpRequest request)
        {
            CheckValidator(_validatorResendOtp, request);
            var result = await _userServices.ResendOtp(request);
            return Ok(result);
        }

        [HttpPost("ForgetPassword")]
        public async Task<ActionResult<ApiResponse<bool>>> ForgetPassword(ForgetPasswordRequest request)
        {
            CheckValidator(_validatorForget, request);
            var result = await _userServices.ForgetPassword(request);
            return Ok(result);
        }

        [HttpPost("ResetPassword")]
        public async Task<ActionResult<ApiResponse<bool>>> RessetPassword(ResetPasswordRequest request)
        {
            CheckValidator(_validatorReset, request);
            var result = await _userServices.ResetPassword(request);
            return Ok(result);
        }
    }
}