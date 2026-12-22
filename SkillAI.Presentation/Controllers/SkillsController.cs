using SkillAI.Shared.Dtos.Skills;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class SkillsController(
        ISkillService _services,
        IValidator<SkillRequest> _validator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<SkillResponse>>>> GetAllSkills(
            string? search = null,
            Difficulty? difficulty = null,
            int? pageNumber = 1,
            int? pageSize = 10)
        {
            var result = await _services.GetAllSkillsAsync(search, difficulty, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<SkillResponse>>> GetSkillById(Guid id)
        {
            var result = await _services.GetSkillByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<SkillResponse>>> CreateSkill([FromBody] SkillRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.CreateSkillAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ApiResponse<SkillResponse>>> UpdateSkill(
            Guid id,
            [FromBody] SkillRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.UpdateSkillAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteSkill(Guid id)
        {
            var result = await _services.DeleteSkillAsync(id);
            return Ok(result);
        }
    }
}
