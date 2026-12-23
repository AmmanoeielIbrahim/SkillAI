using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.CareerAssessment;
using SkillAI.Shared.Enums;

namespace SkillAI.Services.Implementation
{
    public class CareerAssessmentService(
        IUnitOfWork _unitOfWork,
        ICareerAssessmentRepo _careerAssessmentRepo,
        IPointSettingService _pointSettingService)
        : ICareerAssessmentService
    {
        private const int DefaultQuestionsCount = 15;

        public async Task<ApiResponse<DateTime>> Create(Guid userId)
        {
            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(userId)
                ?? throw new NotFoundException("User profile not found.");

            if (!profile.CareerId.HasValue)
                throw new BadRequestException("Please select a career first.");

            var activeSpecification = new ActiveCareerAssessmentByUserIdSpecification(userId);
            var activeAssessment = await _unitOfWork.GetGenericRepo<Assessment>().GetByIdAsync(activeSpecification);
            if (activeAssessment != null)
                throw new BadRequestException("You already have an active assessment.");

            var lastAssessmentSpecification = new LatestCareerAssessmentByUserIdSpecification(userId);
            var lastAssessment = await _unitOfWork.GetGenericRepo<Assessment>().GetByIdAsync(lastAssessmentSpecification);
            if (lastAssessment != null)
            {
                var time = lastAssessment.StartedAt + TimeSpan.FromDays(10);
                if (time > DateTime.UtcNow)
                    throw new BadRequestException("Cannot Create more than 1 test in 10 days.");
            }

            var questionIds = await _careerAssessmentRepo
                  .GetRandomQuestionIdsByCareerAsync(profile.CareerId.Value, DefaultQuestionsCount);

            if (questionIds.Count == 0)
                throw new BadRequestException("No questions available for your career.");

            var questionsSpec = new QuestionsByIdsSpecification(questionIds);
            var selectedQuestions = await _unitOfWork.GetGenericRepo<Question>().GetAllAsync(questionsSpec);
            var totalScore = selectedQuestions.Sum(q => q.Score);

            Assessment assessment = new()
            {
                Id = Guid.CreateVersion7(),
                UserId = userId,
                StartedAt = DateTime.UtcNow,
                TotalScore = totalScore
            };
            await _unitOfWork.GetGenericRepo<Assessment>().AddAsync(assessment);

            List<AssessmentAnswer> assessmentAnswers = [];
            assessmentAnswers.AddRange(questionIds.Select(e => new AssessmentAnswer()
            {
                Id = Guid.CreateVersion7(),
                AssessmentId = assessment.Id,
                QuestionId = e
            }));

            await _unitOfWork.GetGenericRepo<AssessmentAnswer>().AddRangeAsync(assessmentAnswers);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<DateTime>.Success(assessment.StartedAt.Value);
        }

        public async Task<ApiResponse<CareerAssessmentTestResponse>> Get(Guid userId, Guid assessmentId)
        {
            var assessmentSpec = new CareerAssessmentByIdAndUserIdSpecification(assessmentId, userId);
            var assessment = await _unitOfWork.GetGenericRepo<Assessment>().GetByIdAsync(assessmentSpec, false)
                ?? throw new NotFoundException("Not found assessment.");

            var answersSpec = new AssessmentAnswersWithQuestionSpecification(assessment.Id);
            var assessmentAnswers = await _unitOfWork.GetGenericRepo<AssessmentAnswer>().GetAllAsync(answersSpec);

            List<CareerAssessmentQuestionResponse> questionsDto = [];
            foreach (var item in assessmentAnswers)
            {
                questionsDto.Add(new()
                {
                    Id = item.Question.Id,
                    Content = item.Question.Content,
                    Score = item.Question.Score,
                    UserAnswerId = item.AnswerId,
                    Answers = item.Question.Answers
                        .Select(a => new CareerAssessmentAnswerOptionResponse
                        {
                            Id = a.Id,
                            Content = a.Content
                        }).ToList()
                });
            }

            CareerAssessmentTestResponse result = new()
            {
                AssessmentId = assessment.Id,
                StartedAt = assessment.StartedAt,
                FinishedAt = assessment.FinishedAt,
                TotalScore = assessment.TotalScore,
                MyScore = assessment.MyScore,
                Questions = questionsDto
            };

            return ApiResponse<CareerAssessmentTestResponse>.Success(result);
        }

        public async Task<ApiResponse<PagenatedResult<CareerAssessmentSummaryResponse>>> GetAll(
            Guid userId, CareerAssessmentFilterRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0) request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10) request.PageSize = 10;
            var countSpec = new CareerAssessmentsFilterSpecification(userId, request);
            var totalCount = await _unitOfWork.GetGenericRepo<Assessment>().GetCountAsync(countSpec);

            var dataSpec = new CareerAssessmentsFilterSpecification(userId, request, true);
            var assessments = await _unitOfWork.GetGenericRepo<Assessment>().GetAllAsync(dataSpec);

            var items = assessments.Select(a => new CareerAssessmentSummaryResponse
            {
                AssessmentId = a.Id,
                StartedAt = a.StartedAt,
                FinishedAt = a.FinishedAt,
                TotalScore = a.TotalScore,
                MyScore = a.MyScore,
                IsFinished = a.FinishedAt.HasValue
            }).ToList();

            return PagenatedResult<CareerAssessmentSummaryResponse>.Success(request.PageIndex.Value,
                request.PageSize.Value, totalCount, items);
        }

        public async Task<ApiResponse<CareerAssessmentResultResponse>> SubmitAnswers(
            Guid userId, CareerAssessmentSubmitRequest request)
        {
            var assessmentSpec = new LatestCareerAssessmentByUserIdSpecification(userId);
            var assessment = await _unitOfWork.GetGenericRepo<Assessment>().GetByIdAsync(assessmentSpec)
                ?? throw new NotFoundException("Not found assessment.");

            if (assessment.FinishedAt.HasValue)
                throw new BadRequestException("Assessment has already been submitted.");

            var answersSpec = new AssessmentAnswersWithQuestionSpecification(assessment.Id);
            var assessmentAnswers = await _unitOfWork.GetGenericRepo<AssessmentAnswer>()
                .GetAllAsync(answersSpec, withTracking: true);

            int myScore = 0;
            int totalScore = 0;

            foreach (var item in assessmentAnswers)
            {
                var submitted = request.QuestionAndAnswer.FirstOrDefault(x => x.QuestionId == item.QuestionId)
                    ?? throw new BadRequestException("One or more questions don't have answers.");

                var selectedAnswer = item.Question.Answers.FirstOrDefault(a => a.Id == submitted.AnswerId)
                    ?? throw new BadRequestException("Invalid answer option for one or more questions.");

                item.AnswerId = selectedAnswer.Id;
                totalScore += item.Question.Score;

                if (selectedAnswer.IsCorrect)
                    myScore += item.Question.Score;
            }

            decimal percentage = totalScore > 0 ? Math.Round((decimal)myScore / totalScore * 100m, 2) : 0m;

            var level = CalculateUserLevel(percentage);

            assessment.TotalScore = totalScore;
            assessment.MyScore = myScore;
            assessment.FinishedAt = DateTime.UtcNow;

            var profile = await _unitOfWork.GetGenericRepo<Profile>().GetByIdAsync(userId)
                ?? throw new NotFoundException("User profile not found.");

            var previousLevel = profile.Level;
            profile.Level = level;

            var rules = await _pointSettingService.GetActiveRulesMapAsync();
            var scorePerPercent = PointSettingService.GetRulePointsDecimal(rules, PointRuleKey.AssessmentScorePerPercent);
            var assessmentXp = (int)Math.Round(percentage * scorePerPercent);

            var levelXp = 0;
            if (level != previousLevel)
            {
                var levelRuleKey = PointSettingService.GetLevelRuleKey(level);
                if (levelRuleKey.HasValue)
                    levelXp = PointSettingService.GetRulePointsInt(rules, levelRuleKey.Value);
            }

            var xpEarned = assessmentXp + levelXp;
            profile.XP += xpEarned;

            await _unitOfWork.SaveChangesAsync();

            CareerAssessmentResultResponse result = new()
            {
                TotalScore = totalScore,
                MyScore = myScore,
                Percentage = percentage,
                Level = level,
                XpEarned = xpEarned,
                TotalXp = profile.XP,
                FinishedAt = assessment.FinishedAt.Value
            };

            return ApiResponse<CareerAssessmentResultResponse>.Success(result);
        }

        private static UserLevel CalculateUserLevel(decimal percentage) => percentage switch
        {
            < 10m => UserLevel.Beginner,
            < 20m => UserLevel.Elementary,
            < 30m => UserLevel.PreIntermediate,
            < 40m => UserLevel.Intermediate,
            < 50m => UserLevel.UpperIntermediate,
            < 60m => UserLevel.Advanced,
            < 70m => UserLevel.Proficient,
            < 80m => UserLevel.Expert,
            < 90m => UserLevel.Master,
            _ => UserLevel.GrandMaster
        };
    }
}