using SkillAI.Shared.Dtos.Points;

namespace SkillAI.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class PointSettingsController(
        IPointSettingService _service,
        IValidator<UpdatePointSettingRequest> _validatorUpdate) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<List<PointSettingResponse>>>> GetAll()
        {
            var result = await _service.GetAllAsync();
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<PointSettingResponse>>> GetById(Guid id)
        {
            var result = await _service.GetByIdAsync(id);
            return Ok(result);
        }

        [HttpPut("{id:guid}")]
        public async Task<ActionResult<ApiResponse<PointSettingResponse>>> Update(
            Guid id, UpdatePointSettingRequest request)
        {
            CheckValidator(_validatorUpdate, request);
            var result = await _service.UpdateAsync(id, request);
            return Ok(result);
        }
    }
}