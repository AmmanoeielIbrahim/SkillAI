using SkillAI.Shared.Dtos.Student;

namespace SkillAI.Presentation.Controllers
{
    [Authorize(Roles = "User")]
    public class StudentController(
        IStudentServices _services,
        IValidator<UpdateStudentRequest> _validatorUpdate,
        IValidator<StandingFilterRequest> _validatorStanding)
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
            var userId = GetCurrentUserId();
            var result = await _services.AssignCareerAsync(userId, careerId);
            return Ok(result);
        }

        [Authorize]
        [HttpGet("Standing")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<StandingItemResponse>>>> GetStanding(
            [FromQuery] StandingFilterRequest request)
        {
            CheckValidator(_validatorStanding, request);
            var result = await _services.GetStandingAsync(request);
            return Ok(result);
        }
    }
}