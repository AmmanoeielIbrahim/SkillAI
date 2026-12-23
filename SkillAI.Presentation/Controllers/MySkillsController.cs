using SkillAI.Shared.Dtos.Skills;
using System.Security.Claims;

namespace SkillAI.Presentation.Controllers
{
    [Authorize]
    public class MySkillsController(IMySkillService _services,
    IValidator<AddMySkillsRequest> _addValidator,
    IValidator<UpdateMySkillStatusRequest> _statusValidator) : ApiController
    {
        [HttpGet("completed")]
        public async Task<ActionResult<ApiResponse<List<MySkillItemResponse>>>> GetCompletedSkills()
        {
            var userId = GetCurrentUserId();
            var result = await _services.GetCompletedSkillsAsync(userId);
            return Ok(result);
        }

        [HttpGet("in-progress")]
        public async Task<ActionResult<ApiResponse<List<MySkillItemResponse>>>> GetInProgressSkills()
        {
            var userId = GetCurrentUserId();
            var result = await _services.GetInProgressSkillsAsync(userId);
            return Ok(result);
        }

        [HttpPost("add")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> AddSkills(
            [FromBody] AddMySkillsRequest request)
        {
            CheckValidator(_addValidator, request);
            var userId = GetCurrentUserId();
            var result = await _services.AddSkillsAsync(userId, request);
            return Ok(result);
        }

        [HttpPut("{skillId:guid}/status")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> UpdateSkillStatus(
            Guid skillId,
            [FromBody] UpdateMySkillStatusRequest request)
        {
            CheckValidator(_statusValidator, request);
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.UpdateSkillStatusAsync(userId, skillId, request);
            return Ok(result);
        }

        [HttpDelete("remove/{skillId:guid}")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> RemoveSkill(Guid skillId)
        {
            var userId = GetCurrentUserId();
            var result = await _services.RemoveSkillAsync(userId, skillId);
            return Ok(result);
        }
    }
}