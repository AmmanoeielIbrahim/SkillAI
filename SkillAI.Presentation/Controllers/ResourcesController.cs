using Microsoft.AspNetCore.Mvc.ModelBinding;
using SkillAI.Shared.Dtos.Resources;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    //[Authorize(Roles = "Admin")]
    public class ResourcesController(
        IResourceService _services,
        IValidator<ResourceRequest> _validator) : ControllerBase
    {
        [HttpGet("skill/{skillId:guid}")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ResourceResponse>>>> GetAllResources(
             Guid skillId,
             string? search = null,
             Difficulty? difficulty = null,
             ResourceType? type = null,
             int? pageNumber = 1,
             int? pageSize = 10)
        {
            if (skillId == Guid.Empty)
                return BadRequest("SkillId is required.");

            var result = await _services.GetAllResourcesAsync(skillId, search, difficulty, type, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> GetResourceById(Guid id)
        {
            var result = await _services.GetResourceByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> CreateResource([FromBody] ResourceRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.CreateResourceAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> UpdateResource(
            Guid id,
            [FromBody] ResourceRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.UpdateResourceAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteResource(Guid id)
        {
            var result = await _services.DeleteResourceAsync(id);
            return Ok(result);
        }
    }
}
