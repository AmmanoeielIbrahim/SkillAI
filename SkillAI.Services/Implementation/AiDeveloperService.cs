using Microsoft.Extensions.Options;
using SkillAI.Shared.Dtos.AiDeveloper;
using SkillAI.Shared.Setting;
using System.Net.Http.Json;

namespace SkillAI.Services.Implementation
{
    public class AiDeveloperService(HttpClient _httpClient, IOptions<AiDeveloperSettings> _options)
        : IAiDeveloperService
    {
        private readonly AiDeveloperSettings _settings = _options.Value;

        public async Task<AiGenerateRoadmapResponse> GenerateRoadmapAsync(AiGenerateRoadmapRequest request)
        {
            EnsureConfigured();

            using var response = await _httpClient.PostAsJsonAsync(_settings.GenerateRoadmapEndpoint, request);

            if (!response.IsSuccessStatusCode)
                throw new BadRequestException($"AI Developer API failed while generating roadmap ({(int)response.StatusCode}).");

            var result = await response.Content.ReadFromJsonAsync<AiGenerateRoadmapResponse>()
                ?? throw new BadRequestException("AI Developer API returned an empty roadmap response.");

            if (result.RoadmapTask is null || result.Project is null)
                throw new BadRequestException("AI Developer API response must contain both RoadmapTask and Project.");

            return result;
        }

        public async Task<AiEvaluateProjectResponse> EvaluateProjectAsync(AiEvaluateProjectRequest request)
        {
            EnsureConfigured();

            using var response = await _httpClient.PostAsJsonAsync(_settings.EvaluateProjectEndpoint, request);

            if (!response.IsSuccessStatusCode)
                throw new BadRequestException($"AI Developer API failed while evaluating project ({(int)response.StatusCode}).");

            var result = await response.Content.ReadFromJsonAsync<AiEvaluateProjectResponse>()
                ?? throw new BadRequestException("AI Developer API returned an empty evaluation response.");

            return result;
        }

        public async Task<AiGenerateAssessmentQuestionsResponse> GenerateAssessmentQuestionsAsync(
            AiGenerateAssessmentQuestionsRequest request)
        {
            EnsureConfigured();

            using var response = await _httpClient.PostAsJsonAsync(_settings.GenerateAssessmentQuestionsEndpoint, request);

            if (!response.IsSuccessStatusCode)
                throw new BadRequestException($"AI Developer API failed while generating assessment questions ({(int)response.StatusCode}).");

            var result = await response.Content.ReadFromJsonAsync<AiGenerateAssessmentQuestionsResponse>()
                ?? throw new BadRequestException("AI Developer API returned an empty questions response.");

            return result;
        }

        public async Task<AiGenerateTrackQuestionsResponse> GenerateTrackQuestionsAsync(
            AiGenerateTrackQuestionsRequest request)
        {
            EnsureConfigured();

            using var response = await _httpClient.PostAsJsonAsync(_settings.GenerateTrackQuestionsEndpoint, request);

            if (!response.IsSuccessStatusCode)
                throw new BadRequestException($"AI Developer API failed while generating track recommendation questions ({(int)response.StatusCode}).");

            var result = await response.Content.ReadFromJsonAsync<AiGenerateTrackQuestionsResponse>()
                ?? throw new BadRequestException("AI Developer API returned an empty track questions response.");

            return result;
        }

        private void EnsureConfigured()
        {
            if (string.IsNullOrWhiteSpace(_settings.BaseUrl))
                throw new BadRequestException("AI Developer API is not configured yet. Please set AiDeveloper:BaseUrl in appsettings.");
        }
    }
}