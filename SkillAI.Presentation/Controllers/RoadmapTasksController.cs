using SkillAI.Shared.Dtos.RoadmapTasks;

namespace SkillAI.Presentation.Controllers
{
    [Authorize]
    public class RoadmapTasksController(
        IRoadmapTaskService _service,
        IValidator<RoadmapTaskFilterRequest> _validatorFilters) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<RoadmapTaskResponse>>> Create(CancellationToken cancellationToken)
        {
            var userId = GetCurrentUserId();
            var result = await _service.Create(userId, cancellationToken);
            return Ok(result);
        }

        [HttpGet("{taskId:guid}")]
        public async Task<ActionResult<ApiResponse<RoadmapTaskResponse>>> Get(Guid taskId)
        {
            var userId = GetCurrentUserId();
            var result = await _service.Get(userId, taskId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<RoadmapTaskResponse>>>> GetAll(
            [FromQuery] RoadmapTaskFilterRequest request)
        {
            CheckValidator(_validatorFilters, request);
            var userId = GetCurrentUserId();
            var result = await _service.GetAll(userId, request);
            return Ok(result);
        }
    }
}
