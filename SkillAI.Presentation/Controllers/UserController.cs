using FluentValidation;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc;
using SkillAI.ServicesAbstraction.Abstractions;
using SkillAI.Shared.Dtos.Result;
using SkillAI.Shared.Dtos.User;

namespace SkillAI.Presentation.Controllers
{
    public class UserController(IUserServices _userServices, IValidator<LoginRequest> _validatorLogin,
       IValidator<RegisterRequest> _validatorRegister) : ApiController
    {
        [HttpPost("Login")]
        public async Task<ActionResult<ApiResponse<LoginResponse>>> Login(LoginRequest request)
        {
            CheckValidator(_validatorLogin, request);
            var result = await _userServices.Login(request);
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
        public async Task<ActionResult<ApiResponse<LoginResponse>>> RefreshToken(RefreshTokenRequest refreshToken)
            => Ok(await _userServices.LoginWithRefreshToken(refreshToken));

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
    }
}