using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QuestionFavoriteTrackController(
        IQuestionFavoriteTrackService _service,
        IValidator<CreateQuestionFavoriteTrackRequest> _validatorCreate,
        IValidator<UpdateQuestionFavoriteTrackRequest> _validatorUpdate,
        IValidator<FiltersQuestionFavoriteTrackRequest> _validatorFilters,
        IValidator<GenerateTrackQuestionsRequest> _validatorGenerate) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<bool>>> Add(CreateQuestionFavoriteTrackRequest request)
        {
            CheckValidator(_validatorCreate, request);
            var result = await _service.Add(request);
            return Ok(result);
        }

        [HttpPost("Generate")]
        public async Task<ActionResult<ApiResponse<GenerateTrackQuestionsResultResponse>>> Generate(
            GenerateTrackQuestionsRequest request)
        {
            CheckValidator(_validatorGenerate, request);
            var result = await _service.GenerateByAi(request);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse<bool>>> Update(UpdateQuestionFavoriteTrackRequest request)
        {
            CheckValidator(_validatorUpdate, request);
            var result = await _service.Update(request);
            return Ok(result);
        }

        [HttpPut("DeleteOrActive/{questionId:guid}")]
        public async Task<ActionResult<ApiResponse<bool>>> DeleteOrActive(Guid questionId)
        {
            var result = await _service.DeleteOrActive(questionId);
            return Ok(result);
        }

        [HttpGet("{questionId:guid}")]
        public async Task<ActionResult<ApiResponse<QuestionFavoriteTrackResponse>>> Get(Guid questionId)
        {
            var result = await _service.Get(questionId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<QuestionFavoriteTrackResponse>>>> GetAll([FromQuery] FiltersQuestionFavoriteTrackRequest request)
        {
            CheckValidator(_validatorFilters, request);
            var result = await _service.GetAll(request);
            return Ok(result);
        }
    }
}