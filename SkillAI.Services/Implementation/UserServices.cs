using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Identity;
using Microsoft.Extensions.Options;
using Microsoft.IdentityModel.Tokens;
using SkillAI.Shared.Dtos.User;
using SkillAI.Shared.Setting;
using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Security.Cryptography;
using System.Text;

namespace SkillAI.Services.Implementation
{
    public class UserServices(UserManager<User> _userManager, IOptions<JWT> jwt, UserMappers _mappers,
        IRefreshTokenRepo _refreshTokenRepo, IFileServices _fileServices, IOtpService _otpService,
        IStudentServices _studentServices, SignInManager<User> _signInManager) : IUserServices
    {
        public async Task<ApiResponse<LoginResponse>> Login(LoginRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new BadRequestException("Email or Password is incorrect.");

            var flag = await _signInManager.CheckPasswordSignInAsync(user, request.Password, true);

            if (flag.IsLockedOut) throw new BadRequestException("Account is locked. Please try again later.");
            if (!flag.Succeeded) throw new BadRequestException("Email or Password is incorrect.");

            if (!user.EmailConfirmed)
                throw new UnauthenticationException("Account isn't Verified");

            if (await _userManager.IsInRoleAsync(user, "User"))
            {
                await _studentServices.UpdateStreak(user.Id);
            }

            var Token = await CreateTokenAsync(user);
            string RefreshToken = await CreateRefreshToken();
            await _refreshTokenRepo.AddRefreshToken(RefreshToken, user.Id);

            return ApiResponse<LoginResponse>.Success(new LoginResponse(Token, RefreshToken), "");
        }

        public async Task<ApiResponse<bool>> Register(RegisterRequest request)
        {
            if (await _userManager.FindByEmailAsync(request.Email) != null)
                throw new BadRequestException("Email is already used.");

            if (await _userManager.FindByNameAsync(request.UserName) != null)
                throw new BadRequestException("Username is already used.");

            User user = _mappers.ToEntity(request);
            var result = await _userManager.CreateAsync(user, request.Password);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to register {user.FirstName} : {errors}");
            }

            try
            {
                var roleResult = await _userManager.AddToRoleAsync(user, "User");
                if (!roleResult.Succeeded)
                {
                    var errors = string.Join(", ", roleResult.Errors.Select(e => e.Description));
                    throw new BadRequestException($"Failed to assign role: {errors}");
                }

                await _studentServices.IntialCreate(user.Id);
                await _otpService.SendOtp(user.Id, user.Email!);
            }
            catch
            {
                await _userManager.DeleteAsync(user);
                throw;
            }
            return ApiResponse<bool>.Success(true, "Sent your otp.");
        }

        private async Task<string> CreateTokenAsync(User user)
        {
            var JwtOptions = jwt.Value;
            var Claims = new List<Claim>
            {
                new Claim(ClaimTypes.NameIdentifier,user.Id.ToString()),
                new Claim(ClaimTypes.Name,user.UserName!),
                new Claim(ClaimTypes.Email,user.Email!),
                new Claim(JwtRegisteredClaimNames.Jti,Guid.NewGuid().ToString()),
            };

            var roles = await _userManager.GetRolesAsync(user);
            Claims.AddRange(roles.Select(e => new Claim(ClaimTypes.Role, e)));

            var key = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(JwtOptions.SecretKey));
            var credentials = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

            var token = new JwtSecurityToken(
               issuer: JwtOptions.Issuer,
               audience: JwtOptions.Audience,
               claims: Claims,
               notBefore: DateTime.UtcNow,
               expires: DateTime.UtcNow.AddMinutes(JwtOptions.ExpirationInMinutes),
               signingCredentials: credentials
               );
            return new JwtSecurityTokenHandler().WriteToken(token);
        }

        private async Task<string> CreateRefreshToken()
            => Convert.ToBase64String(RandomNumberGenerator.GetBytes(64));

        public async Task<ApiResponse<LoginResponse>> LoginWithRefreshToken(RefreshTokenRequest request)
        {
            var storedRefreshToken = await _refreshTokenRepo.GetByTokenAsync(request.RefreshToken);
            if (storedRefreshToken is null || storedRefreshToken.ExpiresAt < DateTime.UtcNow)
                throw new ForbiddenException("This Refresh Token is invalid.");

            var user = await _userManager.FindByIdAsync(storedRefreshToken.UserId.ToString()) ??
                throw new NotFoundException("Not Found This Account user.");

            if (!user.EmailConfirmed)
                throw new UnauthenticationException("Account isn't Verified");

            var Token = await CreateTokenAsync(user);
            string RefreshToken = await CreateRefreshToken();
            await _refreshTokenRepo.AddRefreshToken(RefreshToken, user.Id);

            return ApiResponse<LoginResponse>.Success(new LoginResponse(Token, RefreshToken), "");
        }

        public async Task<ApiResponse<bool>> Logout(RefreshTokenRequest request)
        {
            var storedRefreshToken = await _refreshTokenRepo.GetByTokenAsync(request.RefreshToken);
            if (storedRefreshToken is null || storedRefreshToken.ExpiresAt < DateTime.UtcNow)
                return ApiResponse<bool>.Failure("This Refresh Token is invalid.");
            await _refreshTokenRepo.DeleteByUserIdAsync(storedRefreshToken.UserId);
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<string>> UploadProfileImage(Guid userId, IFormFile file)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");
            var relativePath = await _fileServices.UploadImageAsync(file, "profiles");
            if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
                _fileServices.DeleteFile(user.AvatarUrl);

            user.AvatarUrl = relativePath;
            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                _fileServices.DeleteFile(relativePath);
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update profile image: {errors}");
            }
            return ApiResponse<string>.Success(relativePath, "Profile image updated successfully.");
        }

        public async Task<ApiResponse<bool>> DeleteProfileImage(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString())
                ?? throw new NotFoundException("User not found.");

            if (!string.IsNullOrWhiteSpace(user.AvatarUrl))
            {
                _fileServices.DeleteFile(user.AvatarUrl);
                user.AvatarUrl = null;
                await _userManager.UpdateAsync(user);
            }

            return ApiResponse<bool>.Success(true, "Profile image removed successfully.");
        }

        public async Task<ApiResponse<ProfileResponse>> GetProfile(Guid userId)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString()) ??
                throw new NotFoundException("Not Found this account user.");
            var profile = _mappers.ToDto(user);
            return ApiResponse<ProfileResponse>.Success(profile);
        }

        public async Task<ApiResponse<ProfileResponse>> UpdateProfile(Guid userId, UpdateProfileRequest request)
        {
            var user = await _userManager.FindByIdAsync(userId.ToString()) ??
                throw new NotFoundException("Not Found this account user.");

            user.FirstName = request.FirstName;
            user.LastName = request.LastName;
            user.BirthDate = request.BirthDate;

            var result = await _userManager.UpdateAsync(user);
            if (!result.Succeeded)
            {
                var errors = string.Join(", ", result.Errors.Select(e => e.Description));
                throw new BadRequestException($"Failed to update profile : {errors}");
            }

            var profile = _mappers.ToDto(user);
            return ApiResponse<ProfileResponse>.Success(profile);
        }

        public async Task<ApiResponse<bool>> ForgetPassword(ForgetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new NotFoundException("Not Found Account with this email.");

            await _otpService.SendOtp(user.Id, user.Email!);

            return ApiResponse<bool>.Success(true, "Sent OTP.");
        }

        public async Task<ApiResponse<bool>> ResendOtp(ResendOtpRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new NotFoundException("Not Found Account with this email.");

            if (user.EmailConfirmed)
                throw new BadRequestException("Account is already verified.");

            await _otpService.SendOtp(user.Id, user.Email!);

            return ApiResponse<bool>.Success(true, "Sent your otp.");
        }

        public async Task<ApiResponse<bool>> ResetPassword(ResetPasswordRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
               throw new NotFoundException("Not Found Account with this email.");

            bool flag = await _otpService.VerifyOtp(user.Id, request.OTP, confirmEmail: false);
            if (!flag)
                throw new BadRequestException("OTP is incorrect please try again.");

            var token = await _userManager.GeneratePasswordResetTokenAsync(user);
            var result = await _userManager.ResetPasswordAsync(user, token, request.NewPassword);

            if (!result.Succeeded)
            {
                var errors = string.Join(',', result.Errors.Select(e => e.Description));
                throw new BadRequestException(errors);
            }

            return ApiResponse<bool>.Success(true, "Password changed successfully.");
        }

        public async Task<ApiResponse<bool>> VerfiedAccount(VerfiedAccountRequest request)
        {
            var user = await _userManager.FindByEmailAsync(request.Email) ??
                throw new NotFoundException("Not Found Account with this email.");

            bool flag = await _otpService.VerifyOtp(user.Id, request.OTP, confirmEmail: true);
            string message = (flag ? "Account is Verfied now." : "OTP is incorrect please try again.");
            return ApiResponse<bool>.Success(flag, message);
        }
    }
}