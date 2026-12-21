using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.FavoriteTrack;
using System.Collections.ObjectModel;

namespace SkillAI.Services.Implementation
{
    public class FavoriteTrackService(IUnitOfWork _unitOfWork, IFavoriteTrackRepo _favoriteTrackRepo) : IFavoriteTrackService
    {
        public async Task<ApiResponse<DateTime>> Create(Guid userId)
        {
            var specification = new GetAssessmentWithUserIdSpecification(userId);
            var Assessment = await _unitOfWork.GetGenericRepo<AssessmentAttempt>().GetByIdAsync(specification);
            if (Assessment != null)
                throw new BadRequestException("You have already assessment.");

            AssessmentAttempt assessmentAttempt = new()
            {
                Id = Guid.CreateVersion7(),
                UserId = userId,
                StartedAt = DateTime.UtcNow,
            };
            await _unitOfWork.GetGenericRepo<AssessmentAttempt>().AddAsync(assessmentAttempt);

            var careerAssessment = await _favoriteTrackRepo.GetRandomCareerQuestionsId(15);
            List<CareerAssessmentAnswer> assessmentAnswers = [];
            foreach (Guid QuestionId in careerAssessment)
            {
                assessmentAnswers.Add(new()
                {
                    Id = Guid.CreateVersion7(),
                    AssessmentAttemptId = assessmentAttempt.Id,
                    CareerQuestionId = QuestionId
                });
            }

            await _unitOfWork.GetGenericRepo<CareerAssessmentAnswer>().AddRangeAsync(assessmentAnswers);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<DateTime>.Success(assessmentAttempt.StartedAt);
        }

        public async Task<ApiResponse<bool>> Delete(Guid userId)
        {
            var specificationTest = new GetAssessmentWithUserIdSpecification(userId);
            var Assessment = await _unitOfWork.GetGenericRepo<AssessmentAttempt>().GetByIdAsync(specificationTest) ??
                throw new NotFoundException("Not found assessment.");

            _unitOfWork.GetGenericRepo<AssessmentAttempt>().Delete(Assessment);
            await _unitOfWork.SaveChangesAsync();

            return ApiResponse<bool>.Success(true);
        }

        private List<FavoriteTrackTestAnswersResponse> Convert(CareerQuestion question)
        {
            List<FavoriteTrackTestAnswersResponse> list = [];
            foreach (var e in question.Options)
                list.Add(new()
                {
                    Content = e.Content,
                    Id = e.Id
                });

            return list;
        }

        public async Task<ApiResponse<FavoriteTrackTestResponse>> Get(Guid userId)
        {
            var specificationTest = new GetAssessmentWithUserIdSpecification(userId);
            var Assessment = await _unitOfWork.GetGenericRepo<AssessmentAttempt>().GetByIdAsync(specificationTest) ??
                throw new NotFoundException("Not found assessment.");

            var specificationCareerAnswers = new AssessmentAnswerCareerSpecification(Assessment.Id);
            var careerAnswers = await _unitOfWork.GetGenericRepo<CareerAssessmentAnswer>().GetAllAsync(specificationCareerAnswers);

            Collection<FavoriteTrackTestQuestionResponse> QustionsDto = [];
            foreach (CareerAssessmentAnswer e in careerAnswers)
            {
                FavoriteTrackTestQuestionResponse temp = new()
                {
                    Content = e.CareerQuestion.Content,
                    Id = e.CareerQuestion.Id,
                    UserAnswerId = e.QuestionOptionId,
                    Answers = Convert(e.CareerQuestion)
                };
                QustionsDto.Add(temp);
            }

            FavoriteTrackTestResponse result = new()
            {
                StartedAt = Assessment.StartedAt,
                Questions = QustionsDto
            };
            return ApiResponse<FavoriteTrackTestResponse>.Success(result);
        }

        public async Task<ApiResponse<bool>> SubmitAnswers(Guid userId, FavoriteTrackTestRequest request)
        {
            var specificationTest = new GetAssessmentWithUserIdSpecification(userId);
            var Assessment = await _unitOfWork.GetGenericRepo<AssessmentAttempt>().GetByIdAsync(specificationTest) ??
                throw new NotFoundException("Not found assessment.");

            if (Assessment.FinishedAt.HasValue)
                throw new BadRequestException("Assessment has already been submitted.");

            var specificationCareerAnswers = new AssessmentAnswerCareerSpecification(Assessment.Id);
            var careerAnswers = await _unitOfWork.GetGenericRepo<CareerAssessmentAnswer>()
                .GetAllAsync(specificationCareerAnswers, withTracking: true);

            List<Guid> selectedOptionIds = [];
            foreach (var e in careerAnswers)
            {
                var temp = request.QuestionAndAnswer.FirstOrDefault(x => x.QuestionsId == e.CareerQuestionId) ??
                    throw new BadRequestException("One or more question dont have answers.");

                if (!e.CareerQuestion.Options.Any(o => o.Id == temp.AnswerId))
                    throw new BadRequestException("Invalid answer option for one or more questions.");

                e.QuestionOptionId = temp.AnswerId;
                selectedOptionIds.Add(temp.AnswerId);
            }

            if (selectedOptionIds.Count > 0)
            {
                var weightsSpecification = new OptionTrackWeightsByOptionIdsSpecification(selectedOptionIds);
                var trackWeights = (await _unitOfWork.GetGenericRepo<OptionTrackWeight>()
                    .GetAllAsync(weightsSpecification)).ToList();

                int totalScore = trackWeights.Sum(w => w.Points);
                var recommendedTracks = trackWeights
                    .GroupBy(w => w.TrackId).Select(g =>
                    {
                        int trackPoints = g.Sum(w => w.Points);
                        return new RecommendedTrack
                        {
                            AssessmentAttemptId = Assessment.Id,
                            TrackId = g.Key,
                            TotalPoints = trackPoints,
                            MatchPercentage = totalScore > 0
                                ? Math.Round((decimal)trackPoints / totalScore * 100m, 2) : 0m
                        };
                    }).OrderByDescending(r => r.TotalPoints).ToList();

                if (recommendedTracks.Count > 0)
                    await _unitOfWork.GetGenericRepo<RecommendedTrack>().AddRangeAsync(recommendedTracks);
            }

            Assessment.FinishedAt = DateTime.UtcNow;
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<ReComendtionsTracksResponse>> GetReComendtionsTracks(Guid userId)
        {
            var specificationTest = new GetAssessmentWithUserIdSpecification(userId);
            var Assessment = await _unitOfWork.GetGenericRepo<AssessmentAttempt>().GetByIdAsync(specificationTest) ??
                throw new NotFoundException("Not found assessment.");

            if (!Assessment.FinishedAt.HasValue)
                throw new BadRequestException("Assessment has not been submitted yet.");

            var tracksSpecification = new RecommendedTracksByAssessmentIdSpecification(Assessment.Id);
            var recommendedTracks = (await _unitOfWork.GetGenericRepo<RecommendedTrack>()
                .GetAllAsync(tracksSpecification)).ToList();

            var tracksDto = recommendedTracks
                .Select(r => new RecommendedTrackItemResponse
                {
                    TrackId = r.TrackId,
                    Title = r.Track.Title,
                    Description = r.Track.Description,
                    TotalPoints = r.TotalPoints,
                    MatchPercentage = r.MatchPercentage
                })
                .ToList();

            ReComendtionsTracksResponse result = new()
            {
                FinishedAt = Assessment.FinishedAt.Value,
                TotalPoints = recommendedTracks.Sum(r => r.TotalPoints),
                Tracks = tracksDto
            };

            return ApiResponse<ReComendtionsTracksResponse>.Success(result);
        }
    }
}