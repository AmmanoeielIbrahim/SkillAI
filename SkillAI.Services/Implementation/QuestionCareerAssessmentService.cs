using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.Services.Implementation
{
    public class QuestionCareerAssessmentService(IUnitOfWork _unitOfWork) : IQuestionCareerAssessmentService
    {
        public async Task<ApiResponse<bool>> Add(CreateQuestionCareerAssessmentRequest request)
        {
            var skill = await _unitOfWork.GetGenericRepo<Skill>().GetByIdAsync(request.SkillId) ??
                throw new NotFoundException("Not found skill.");

            var question = new Question()
            {
                Id = Guid.CreateVersion7(),
                Content = request.Content,
                ExplanationAnswer = request.ExplanationAnswer,
                IsActive = true,
                Score = request.Score,
                SkillId = request.SkillId
            };
            await _unitOfWork.GetGenericRepo<Question>().AddAsync(question);

            var answers = request.Answers.Select(e => new Answer()
            {
                Id = Guid.CreateVersion7(),
                QuestionId = question.Id,
                Content = e.Content,
                IsCorrect = e.IsCorrect
            }).ToList();

            await _unitOfWork.GetGenericRepo<Answer>().AddRangeAsync(answers);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeleteOrActive(Guid questionId)
        {
            var question = await _unitOfWork.GetGenericRepo<Question>().GetByIdAsync(questionId) ??
                throw new NotFoundException("Not found question.");
            question.IsActive ^= true;
            _unitOfWork.GetGenericRepo<Question>().Update(question);
            await _unitOfWork.SaveChangesAsync();
            string message = question.IsActive ? "Active" : "Delete";
            return ApiResponse<bool>.Success(true, $"This Question is {message}");
        }

        public async Task<ApiResponse<QuestionCareerAssessmentResponse>> Get(Guid questionId)
        {
            var specification = new QuestionByIdSpecification(questionId, true);
            var question = await _unitOfWork.GetGenericRepo<Question>().GetByIdAsync(specification) ??
                throw new NotFoundException("Not found question.");

            var result = MapToResponse(question);
            return ApiResponse<QuestionCareerAssessmentResponse>.Success(result);
        }

        public async Task<ApiResponse<PagenatedResult<QuestionCareerAssessmentResponse>>> GetAll(FiltersQuestionCareerAssessmentRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0) request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10) request.PageSize = 10;

            var countSpec = new QuestionsFilterSpecification(request);
            var totalCount = await _unitOfWork.GetGenericRepo<Question>().GetCountAsync(countSpec);

            var dataSpec = new QuestionsFilterSpecification(request, true);
            var questions = (await _unitOfWork.GetGenericRepo<Question>().GetAllAsync(dataSpec)).ToList();

            var result = questions.Select(MapToResponse).ToList();

            return PagenatedResult<QuestionCareerAssessmentResponse>.Success(request.PageIndex.Value, result.Count, totalCount, result);
        }

        public async Task<ApiResponse<bool>> Update(UpdateQuestionCareerAssessmentRequest request)
        {
            var specification = new QuestionByIdSpecification(request.Id);
            var question = await _unitOfWork.GetGenericRepo<Question>().GetByIdAsync(specification) ??
                throw new NotFoundException("Not found question.");

            if (question.SkillId != request.SkillId)
            {
                _ = await _unitOfWork.GetGenericRepo<Skill>().GetByIdAsync(request.SkillId) ??
                    throw new NotFoundException("Not found skill.");
            }

            question.Content = request.Content;
            question.ExplanationAnswer = request.ExplanationAnswer;
            question.IsActive = request.IsActive;
            question.Score = request.Score;
            question.SkillId = request.SkillId;

            var existingAnswers = question.Answers.ToList();
            var answerRepo = _unitOfWork.GetGenericRepo<Answer>();

            var requestedAnswerIds = request.Answers.Where(a => a.Id.HasValue)
                .Select(a => a.Id!.Value).ToHashSet();

            var answersToRemove = existingAnswers.Where(a => !requestedAnswerIds.Contains(a.Id)).ToList();
            foreach (var removed in answersToRemove)
                answerRepo.Delete(removed);

            List<Answer> newAnswers = [];

            foreach (var ansReq in request.Answers)
            {
                if (ansReq.Id.HasValue)
                {
                    var existingAns = existingAnswers.FirstOrDefault(a => a.Id == ansReq.Id.Value) ??
                        throw new NotFoundException($"Not found answer with id {ansReq.Id.Value}.");

                    existingAns.Content = ansReq.Content;
                    existingAns.IsCorrect = ansReq.IsCorrect;
                }
                else
                {
                    newAnswers.Add(new Answer
                    {
                        Id = Guid.CreateVersion7(),
                        QuestionId = question.Id,
                        Content = ansReq.Content,
                        IsCorrect = ansReq.IsCorrect
                    });
                }
            }

            if (newAnswers.Count > 0)
                await answerRepo.AddRangeAsync(newAnswers);

            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        private static QuestionCareerAssessmentResponse MapToResponse(Question question)
        {
            return new QuestionCareerAssessmentResponse
            {
                Id = question.Id,
                Content = question.Content,
                ExplanationAnswer = question.ExplanationAnswer,
                IsActive = question.IsActive,
                CreatedAt = question.CreatedAt,
                Score = question.Score,
                SkillId = question.SkillId,
                SkillName = question.Skill?.Name ?? string.Empty,
                Answers = question.Answers.Select(e => new AnswerCareerAssessmentResponse
                {
                    Id = e.Id,
                    Content = e.Content,
                    IsCorrect = e.IsCorrect
                }).ToList()
            };
        }
    }
}