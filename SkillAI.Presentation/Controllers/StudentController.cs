using SkillAI.Shared.Dtos.Student;
using System.Security.Claims;

namespace SkillAI.Presentation.Controllers
{
    [Authorize(Roles = "User")]
    public class StudentController(IStudentServices _services, IValidator<UpdateStudentRequest> _validatorUpdate)
        : ApiController
    {
        [HttpPut]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> UpdateStudentProdile(UpdateStudentRequest request)
        {
            CheckValidator(_validatorUpdate, request);
            var userId = GetCurrentUserId();
            var result = await _services.UpdateProfile(request, userId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<StudentResponse>>> GetStudentProdile()
        {
            var userId = GetCurrentUserId();
            var result = await _services.GetProfile(userId);
            return Ok(result);
        }

        [Authorize]
        [HttpPut("career/{careerId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> AssignCareer(Guid careerId)
        {
            var userIdClaim = User.FindFirstValue(ClaimTypes.NameIdentifier);
            if (!Guid.TryParse(userIdClaim, out var userId))
                return Unauthorized();

            var result = await _services.AssignCareerAsync(userId, careerId);
            return Ok(result);
        }
    }
}