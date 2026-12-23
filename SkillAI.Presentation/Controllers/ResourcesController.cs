using SkillAI.Shared.Dtos.Resources;
using SkillAI.Shared.Enums;

namespace SkillAI.Presentation.Controllers
{
    public class ResourcesController(IResourceService _services,
        IValidator<ResourceRequest> _validator) : ApiController
    {
        [HttpGet("skill/{skillId:guid}")]
        public async Task<ActionResult<ApiResponse<PagenatedResult<ResourceResponse>>>> GetAllResources(
             Guid skillId, string? search = null, Difficulty? difficulty = null,
             ResourceType? type = null, int? pageNumber = 1, int? pageSize = 10)
        {
            var result = await _services.GetAllResourcesAsync(skillId, search, difficulty, type, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> GetResourceById(Guid id)
        {
            var result = await _services.GetResourceByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> CreateResource([FromBody] ResourceRequest request)
        {
            CheckValidator(_validator, request);
            var result = await _services.CreateResourceAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id:guid}")]
        public async Task<ActionResult<ApiResponse<ResourceResponse>>> UpdateResource(
            Guid id, [FromBody] ResourceRequest request)
        {
            CheckValidator(_validator, request);
            var result = await _services.UpdateResourceAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteResource(Guid id)
        {
            var result = await _services.DeleteResourceAsync(id);
            return Ok(result);
        }
    }
}