using SkillAI.Shared.Dtos.Careers;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Presentation.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    [Authorize(Roles = "Admin")]
    public class CareersController(
        ICareerService _services,
        IValidator<CareerRequest> _validator) : ControllerBase
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<CareerResponse>>>> GetAllCareers(
            string? search = null,
            Guid? trackId = null,
            int? pageNumber = 1,
            int? pageSize = 10)
        {
            var result = await _services.GetAllCareersAsync(search, trackId, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id}")]
        public async Task<ActionResult<ApiResponse<CareerResponse>>> GetCareerById(Guid id)
        {
            var result = await _services.GetCareerByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<CareerResponse>>> CreateCareer([FromBody] CareerRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.CreateCareerAsync(request);
            return Ok(result);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ApiResponse<CareerResponse>>> UpdateCareer(
            Guid id,
            [FromBody] CareerRequest request)
        {
            var validation = await _validator.ValidateAsync(request);
            if (!validation.IsValid)
                return BadRequest(validation.Errors.Select(e => e.ErrorMessage));

            var result = await _services.UpdateCareerAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteCareer(Guid id)
        {
            var result = await _services.DeleteCareerAsync(id);
            return Ok(result);
        }
    }
}
