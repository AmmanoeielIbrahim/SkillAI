using SkillAI.Shared.Dtos.CareerAssessment;

namespace SkillAI.Presentation.Controllers
{
    [Authorize]
    public class CareerAssessmentController(
        ICareerAssessmentService _service,
        IValidator<CareerAssessmentSubmitRequest> _validator,
        IValidator<CareerAssessmentFilterRequest> _validatorFilters) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<DateTime>>> CreateTest()
        {
            var userId = GetCurrentUserId();
            var result = await _service.Create(userId);
            return Ok(result);
        }

        [HttpGet("{assessmentId:guid}")]
        public async Task<ActionResult<ApiResponse<CareerAssessmentTestResponse>>> GetTest(Guid assessmentId)
        {
            var userId = GetCurrentUserId();
            var result = await _service.Get(userId, assessmentId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<CareerAssessmentSummaryResponse>>>> GetAll(
            [FromQuery] CareerAssessmentFilterRequest request)
        {
            CheckValidator(_validatorFilters, request);
            var userId = GetCurrentUserId();
            var result = await _service.GetAll(userId, request);
            return Ok(result);
        }

        [HttpPost("Submit")]
        public async Task<ActionResult<ApiResponse<CareerAssessmentResultResponse>>> Submit(
            CareerAssessmentSubmitRequest request)
        {
            CheckValidator(_validator, request);
            var userId = GetCurrentUserId();
            var result = await _service.SubmitAnswers(userId, request);
            return Ok(result);
        }
    }
}