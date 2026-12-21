using SkillAI.Shared.Dtos.Tracks;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.Presentation.Controllers
{
    //[Authorize(Roles = "Admin")]
    public class TracksController(ITrackService _services,
        IValidator<CreateTrackRequest> _createValidator , 
        IValidator<UpdateTrackRequest> _updateValidator) : ApiController
    {
        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<TrackResponse>>>> GetAllTracks(
            [FromQuery] string? search,
            [FromQuery] int? pageNumber = 1,
            [FromQuery] int? pageSize = 10)
        {
            var result = await _services.GetAllTracksAsync(search, pageNumber, pageSize);
            return Ok(result);
        }

        [HttpGet("{id:guid}")]
        public async Task<ActionResult<ApiResponse<TrackResponse>>> GetTrackById(Guid id)
        {
            var result = await _services.GetTrackByIdAsync(id);
            return Ok(result);
        }

        [HttpPost("create")]
        public async Task<ActionResult<ApiResponse<TrackResponse>>> CreateTrack(CreateTrackRequest request)
        {
            CheckValidator(_createValidator, request);
            var result = await _services.CreateTrackAsync(request);
            return CreatedAtAction(nameof(GetTrackById), new { id = result.Data?.Id }, result);
        }

        [HttpPut("update/{id}")]
        public async Task<ActionResult<ApiResponse<TrackResponse>>> UpdateTrack(Guid id, UpdateTrackRequest request)
        {
            CheckValidator(_updateValidator, request);
            var result = await _services.UpdateTrackAsync(id, request);
            return Ok(result);
        }

        [HttpDelete("delete/{id}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteTrack(Guid id)
        {
            var result = await _services.DeleteTrackAsync(id);
            return Ok(result);
        }

    }
}
