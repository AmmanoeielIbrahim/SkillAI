using SkillAI.Shared.Dtos.Skills;
using System;
using System.Collections.Generic;
using System.Security.Claims;
using System.Text;

namespace SkillAI.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize]
    public class MySkillsController(IMySkillService _services,
    IValidator<AddMySkillsRequest> _addValidator,
    IValidator<UpdateMySkillStatusRequest> _statusValidator) : ControllerBase
    {
        [HttpGet("completed")]
        public async Task<ActionResult<ApiResponse<List<MySkillItemResponse>>>> GetCompletedSkills()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.GetCompletedSkillsAsync(userId);
            return Ok(result);
        }

        [HttpGet("in-progress")]
        public async Task<ActionResult<ApiResponse<List<MySkillItemResponse>>>> GetInProgressSkills()
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.GetInProgressSkillsAsync(userId);
            return Ok(result);
        }
        [HttpPost("add")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> AddSkills(
            [FromBody] AddMySkillsRequest request)
        {
            var validation = await _addValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.AddSkillsAsync(userId, request);
            return Ok(result);
        }

        [HttpPut("{skillId:guid}/status")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> UpdateSkillStatus(
            Guid skillId,
            [FromBody] UpdateMySkillStatusRequest request)
        {
            var validation = await _statusValidator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.UpdateSkillStatusAsync(userId, skillId, request);
            return Ok(result);
        }

        [HttpDelete("remove/{skillId:guid}")]
        public async Task<ActionResult<ApiResponse<MySkillsXpResponse>>> RemoveSkill(Guid skillId)
        {
            var userId = Guid.Parse(User.FindFirstValue(ClaimTypes.NameIdentifier)!);
            var result = await _services.RemoveSkillAsync(userId, skillId);
            return Ok(result);
        }
    }
}
