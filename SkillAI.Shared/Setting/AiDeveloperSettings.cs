namespace SkillAI.Shared.Setting
{
    public class AiDeveloperSettings
    {
        public string BaseUrl { get; set; } = string.Empty;
        public string GenerateRoadmapEndpoint { get; set; } = "api/roadmap/generate";
        public string EvaluateProjectEndpoint { get; set; } = "api/projects/evaluate";
        public string GenerateAssessmentQuestionsEndpoint { get; set; } = "api/questions/assessment/generate";
        public string GenerateTrackQuestionsEndpoint { get; set; } = "api/questions/track-recommendation/generate";
        public int TimeoutInSeconds { get; set; } = 60;
    }
}
