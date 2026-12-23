using SkillAI.Services.Specifications;
using SkillAI.Shared.Dtos.AiDeveloper;
using SkillAI.Shared.Dtos.FavoriteTrack.Questions;

namespace SkillAI.Services.Implementation
{
    public class QuestionFavoriteTrackService(
        IUnitOfWork _unitOfWork,
        IAiDeveloperService _aiDeveloperService) : IQuestionFavoriteTrackService
    {
        public async Task<ApiResponse<bool>> Add(CreateQuestionFavoriteTrackRequest request)
        {
            var question = new CareerQuestion()
            {
                Id = Guid.CreateVersion7(),
                Content = request.Content,
                IsActive = true
            };

            List<QuestionOption> listOptions = [];
            List<OptionTrackWeight> listWeights = [];
            foreach (var e in request.Options)
            {
                var tempQuestion = new QuestionOption()
                {
                    Id = Guid.CreateVersion7(),
                    CareerQuestionId = question.Id,
                    Content = e.Content
                };
                listOptions.Add(tempQuestion);

                listWeights.AddRange(e.Weights.Select(x => new OptionTrackWeight()
                {
                    Points = x.Points,
                    QuestionOptionId = tempQuestion.Id,
                    TrackId = x.TrackId
                }));
            }

            await _unitOfWork.GetGenericRepo<CareerQuestion>().AddAsync(question);
            await _unitOfWork.GetGenericRepo<QuestionOption>().AddRangeAsync(listOptions);
            await _unitOfWork.GetGenericRepo<OptionTrackWeight>().AddRangeAsync(listWeights);
            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<bool>> DeleteOrActive(Guid questionId)
        {
            var question = await _unitOfWork.GetGenericRepo<CareerQuestion>().GetByIdAsync(questionId) ??
                throw new NotFoundException("Not found question.");
            question.IsActive ^= true;
            _unitOfWork.GetGenericRepo<CareerQuestion>().Update(question);
            await _unitOfWork.SaveChangesAsync();
            string message = question.IsActive ? "Active" : "Delete";
            return ApiResponse<bool>.Success(true, $"This Questions is {message}");
        }

        public async Task<ApiResponse<QuestionFavoriteTrackResponse>> Get(Guid questionId)
        {
            var specification = new CareerQuestionByIdSpecification(questionId);
            var question = await _unitOfWork.GetGenericRepo<CareerQuestion>().GetByIdAsync(specification, false) ??
                throw new NotFoundException("Not found question.");

            var optionIds = question.Options.Select(o => o.Id).ToList();
            List<OptionTrackWeight> weights = [];
            if (optionIds.Count > 0)
            {
                var weightsSpec = new OptionTrackWeightsByOptionIdsSpecification(optionIds, withIncluding: true);
                weights = (await _unitOfWork.GetGenericRepo<OptionTrackWeight>().GetAllAsync(weightsSpec)).ToList();
            }

            var result = MapToResponse(question, weights);
            return ApiResponse<QuestionFavoriteTrackResponse>.Success(result);
        }

        public async Task<ApiResponse<PagenatedResult<QuestionFavoriteTrackResponse>>> GetAll(FiltersQuestionFavoriteTrackRequest request)
        {
            if (!request.PageIndex.HasValue || request.PageIndex <= 0)
                request.PageIndex = 1;
            if (!request.PageSize.HasValue || request.PageSize <= 0 || request.PageSize > 10)
                request.PageSize = 10;

            var countSpec = new CareerQuestionsFilterSpecification(request);
            var totalCount = await _unitOfWork.GetGenericRepo<CareerQuestion>().GetCountAsync(countSpec);

            var dataSpec = new CareerQuestionsFilterSpecification(request, true);
            var questions = (await _unitOfWork.GetGenericRepo<CareerQuestion>().GetAllAsync(dataSpec)).ToList();

            var optionIds = questions.SelectMany(q => q.Options).Select(o => o.Id).ToList();
            List<OptionTrackWeight> weights = [];
            if (optionIds.Count > 0)
            {
                var weightsSpec = new OptionTrackWeightsByOptionIdsSpecification(optionIds, true);
                weights = (await _unitOfWork.GetGenericRepo<OptionTrackWeight>().GetAllAsync(weightsSpec)).ToList();
            }

            var result = questions.Select(q => MapToResponse(q, weights)).ToList();

            return PagenatedResult<QuestionFavoriteTrackResponse>.Success(request.PageIndex.Value, result.Count, totalCount, result);
        }

        public async Task<ApiResponse<bool>> Update(UpdateQuestionFavoriteTrackRequest request)
        {
            var specification = new CareerQuestionByIdSpecification(request.Id);
            var question = await _unitOfWork.GetGenericRepo<CareerQuestion>().GetByIdAsync(specification) ??
                throw new NotFoundException("Not found question.");

            question.Content = request.Content;
            question.IsActive = request.IsActive;

            var existingOptions = question.Options.ToList();
            var existingOptionIds = existingOptions.Select(o => o.Id).ToList();
            var existingWeights = existingOptionIds.Count > 0
                ? (await _unitOfWork.GetGenericRepo<OptionTrackWeight>()
                    .GetAllAsync(new OptionTrackWeightsByOptionIdsSpecification(existingOptionIds), withTracking: true)).ToList()
                : [];

            var optionRepo = _unitOfWork.GetGenericRepo<QuestionOption>();
            var weightRepo = _unitOfWork.GetGenericRepo<OptionTrackWeight>();

            var requestedOptionIds = request.Options
                .Where(o => o.Id.HasValue)
                .Select(o => o.Id!.Value)
                .ToHashSet();

            var optionsToRemove = existingOptions.Where(o => !requestedOptionIds.Contains(o.Id)).ToList();
            foreach (var removed in optionsToRemove)
                optionRepo.Delete(removed);

            List<QuestionOption> newOptions = [];
            List<OptionTrackWeight> newWeights = [];

            foreach (var optReq in request.Options)
            {
                if (optReq.Id.HasValue)
                {
                    var existingOpt = existingOptions.FirstOrDefault(o => o.Id == optReq.Id.Value) ??
                        throw new NotFoundException($"Not found option with id {optReq.Id.Value}.");

                    existingOpt.Content = optReq.Content;

                    var currentWeights = existingWeights.Where(w => w.QuestionOptionId == existingOpt.Id).ToList();
                    var requestedTrackIds = optReq.Weights.Select(w => w.TrackId).ToHashSet();

                    foreach (var removedWeight in currentWeights.Where(w => !requestedTrackIds.Contains(w.TrackId)))
                        weightRepo.Delete(removedWeight);

                    foreach (var wReq in optReq.Weights)
                    {
                        var existingWeight = currentWeights.FirstOrDefault(w => w.TrackId == wReq.TrackId);
                        if (existingWeight is not null)
                        {
                            existingWeight.Points = wReq.Points;
                        }
                        else
                        {
                            newWeights.Add(new OptionTrackWeight
                            {
                                QuestionOptionId = existingOpt.Id,
                                TrackId = wReq.TrackId,
                                Points = wReq.Points
                            });
                        }
                    }
                }
                else
                {
                    var createdOption = new QuestionOption
                    {
                        Id = Guid.CreateVersion7(),
                        CareerQuestionId = question.Id,
                        Content = optReq.Content
                    };
                    newOptions.Add(createdOption);

                    newWeights.AddRange(optReq.Weights.Select(w => new OptionTrackWeight
                    {
                        QuestionOptionId = createdOption.Id,
                        TrackId = w.TrackId,
                        Points = w.Points
                    }));
                }
            }

            if (newOptions.Count > 0)
                await optionRepo.AddRangeAsync(newOptions);

            if (newWeights.Count > 0)
                await weightRepo.AddRangeAsync(newWeights);

            await _unitOfWork.SaveChangesAsync();
            return ApiResponse<bool>.Success(true);
        }

        public async Task<ApiResponse<GenerateTrackQuestionsResultResponse>> GenerateByAi(
            GenerateTrackQuestionsRequest request)
        {
            var tracks = (await _unitOfWork.GetGenericRepo<Track>().GetAllAsync()).ToList();
            if (tracks.Count == 0)
                throw new BadRequestException("No tracks available in the system.");

            var aiRequest = new AiGenerateTrackQuestionsRequest
            {
                QuestionsCount = request.QuestionsCount,
                Tracks = tracks.Select(t => new AiTrackItemDto
                {
                    Id = t.Id,
                    Title = t.Title,
                    Description = t.Description
                }).ToList()
            };

            var aiResponse = await _aiDeveloperService.GenerateTrackQuestionsAsync(aiRequest);
            if (aiResponse.Questions is not { Count: > 0 })
                throw new BadRequestException("AI Developer API returned no track recommendation questions.");

            var validTrackIds = tracks.Select(t => t.Id).ToHashSet();
            List<CareerQuestion> newQuestions = [];
            List<QuestionOption> newOptions = [];
            List<OptionTrackWeight> newWeights = [];

            foreach (var q in aiResponse.Questions)
            {
                if (string.IsNullOrWhiteSpace(q.Content) || q.Options.Count < 2)
                    continue;

                var question = new CareerQuestion
                {
                    Id = Guid.CreateVersion7(),
                    Content = q.Content,
                    IsActive = true
                };
                newQuestions.Add(question);

                foreach (var opt in q.Options)
                {
                    if (string.IsNullOrWhiteSpace(opt.Content))
                        continue;

                    var option = new QuestionOption
                    {
                        Id = Guid.CreateVersion7(),
                        CareerQuestionId = question.Id,
                        Content = opt.Content
                    };
                    newOptions.Add(option);

                    newWeights.AddRange(opt.Weights
                        .Where(w => validTrackIds.Contains(w.TrackId))
                        .GroupBy(w => w.TrackId)
                        .Select(g => new OptionTrackWeight
                        {
                            QuestionOptionId = option.Id,
                            TrackId = g.Key,
                            Points = g.First().Points
                        }));
                }
            }

            if (newQuestions.Count == 0)
                throw new BadRequestException("AI Developer API returned no valid track recommendation questions.");

            await _unitOfWork.GetGenericRepo<CareerQuestion>().AddRangeAsync(newQuestions);
            await _unitOfWork.GetGenericRepo<QuestionOption>().AddRangeAsync(newOptions);
            await _unitOfWork.GetGenericRepo<OptionTrackWeight>().AddRangeAsync(newWeights);
            await _unitOfWork.SaveChangesAsync();

            var result = new GenerateTrackQuestionsResultResponse
            {
                CreatedCount = newQuestions.Count,
                QuestionIds = newQuestions.Select(q => q.Id).ToList()
            };

            return ApiResponse<GenerateTrackQuestionsResultResponse>.Success(result);
        }

        private static QuestionFavoriteTrackResponse MapToResponse(CareerQuestion question, List<OptionTrackWeight> weights)
        {
            return new QuestionFavoriteTrackResponse
            {
                Id = question.Id,
                Content = question.Content,
                IsActive = question.IsActive,
                CreatedAt = question.CreatedAt,
                Options = question.Options.Select(o => new OptionFavoriteTrackResponse
                {
                    Id = o.Id,
                    Content = o.Content,
                    Weights = weights.Where(w => w.QuestionOptionId == o.Id)
                        .Select(w => new OptionTrackWeightResponse
                        {
                            TrackId = w.TrackId,
                            TrackTitle = w.Track?.Title ?? string.Empty,
                            Points = w.Points
                        }).ToList()
                }).ToList()
            };
        }
    }
}