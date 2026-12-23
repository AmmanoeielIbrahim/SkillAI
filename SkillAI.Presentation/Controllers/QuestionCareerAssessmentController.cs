using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.Presentation.Controllers
{
    [Authorize(Roles = "Admin")]
    public class QuestionCareerAssessmentController(
        IQuestionCareerAssessmentService _service,
        IValidator<CreateQuestionCareerAssessmentRequest> _validatorCreate,
        IValidator<UpdateQuestionCareerAssessmentRequest> _validatorUpdate,
        IValidator<FiltersQuestionCareerAssessmentRequest> _validatorFilters,
        IValidator<GenerateAssessmentQuestionsRequest> _validatorGenerate) : ApiController
    {
        [HttpPost]
        public async Task<ActionResult<ApiResponse<bool>>> Add(CreateQuestionCareerAssessmentRequest request)
        {
            CheckValidator(_validatorCreate, request);
            var result = await _service.Add(request);
            return Ok(result);
        }

        [HttpPost("Generate")]
        public async Task<ActionResult<ApiResponse<GenerateQuestionsResultResponse>>> Generate(
            GenerateAssessmentQuestionsRequest request)
        {
            CheckValidator(_validatorGenerate, request);
            var result = await _service.GenerateByAi(request);
            return Ok(result);
        }

        [HttpPut]
        public async Task<ActionResult<ApiResponse<bool>>> Update(UpdateQuestionCareerAssessmentRequest request)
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
        public async Task<ActionResult<ApiResponse<QuestionCareerAssessmentResponse>>> Get(Guid questionId)
        {
            var result = await _service.Get(questionId);
            return Ok(result);
        }

        [HttpGet]
        public async Task<ActionResult<ApiResponse<PagenatedResult<QuestionCareerAssessmentResponse>>>> GetAll([FromQuery] FiltersQuestionCareerAssessmentRequest request)
        {
            CheckValidator(_validatorFilters, request);
            var result = await _service.GetAll(request);
            return Ok(result);
        }
    }
}