using Microsoft.AspNetCore.RateLimiting;
using SkillAI.Shared.Dtos.Projects;

namespace SkillAI.Presentation.Controllers
{
    [Authorize]
    public class ProjectsController(
        IProjectService _service,
        IValidator<ProjectFilterRequest> _validatorFilters,
        IValidator<SubmitProjectRequest> _validatorSubmit) : ApiController
    {
        [HttpGet("{projectId:guid}")]
        public async Task<ActionResult<ApiResponse<ProjectResponse>>> Get(Guid projectId)
        {
            var userId = GetCurrentUserId();
            var result = await _service.Get(userId, projectId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ProjectResponse>>>> GetAll(
            [FromQuery] ProjectFilterRequest request)
        {
            CheckValidator(_validatorFilters, request);
            var userId = GetCurrentUserId();
            var result = await _service.GetAll(userId, request);
            return Ok(result);
        }

        [HttpPost("Submit")]
        [EnableRateLimiting("AiPolicy")]
        public async Task<ActionResult<ApiResponse<ProjectSubmitResponse>>> Submit(SubmitProjectRequest request)
        {
            CheckValidator(_validatorSubmit, request);
            var userId = GetCurrentUserId();
            var result = await _service.Submit(userId, request);
            return Ok(result);
        }
    }
}