using SkillAI.Shared.Dtos.FavoriteTrack;

namespace SkillAI.Presentation.Controllers
{
    [Authorize]
    public class FavoriteTrackController(IFavoriteTrackService _service,
        IValidator<FavoriteTrackTestRequest> _validatorTrackTest) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DateTime>>> CreateTest()
        {
            var userId = GetCurrentUserId();
            var result = await _service.Create(userId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<FavoriteTrackTestResponse>>> GetTest()
        {
            var userId = GetCurrentUserId();
            var result = await _service.Get(userId);
            return Ok(result);
        }

        [HttpDelete]
        public async Task<ActionResult<ApiResponse<bool>>> Delete()
        {
            var userId = GetCurrentUserId();
            var result = await _service.Delete(userId);
            return Ok(result);
        }

        [HttpPost("Submit")]
        public async Task<ActionResult<ApiResponse<bool>>> Submit(FavoriteTrackTestRequest request)
        {
            CheckValidator(_validatorTrackTest, request);
            var userId = GetCurrentUserId();
            var result = await _service.SubmitAnswers(userId, request);
            return Ok(result);
        }

        [HttpGet("Recomendtions_Tracks")]
        public async Task<ActionResult<ApiResponse<ReComendtionsTracksResponse>>> GetRecomendtionsTracks()
        {
            var userId = GetCurrentUserId();
            var result = await _service.GetReComendtionsTracks(userId);
            return Ok(result);
        }
    }
}