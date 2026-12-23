namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiGenerateTrackQuestionsRequest
    {
        public int QuestionsCount { get; set; } = 5;
        public ICollection<AiTrackItemDto> Tracks { get; set; } = [];
    }

    public class AiTrackItemDto
    {
        public Guid Id { get; set; }
        public string Title { get; set; } = string.Empty;
        public string? Description { get; set; }
    }

    public class AiGenerateTrackQuestionsResponse
    {
        public ICollection<AiGeneratedTrackQuestionDto> Questions { get; set; } = [];
    }

    public class AiGeneratedTrackQuestionDto
    {
        public string Content { get; set; } = string.Empty;
        public ICollection<AiGeneratedTrackOptionDto> Options { get; set; } = [];
    }

    public class AiGeneratedTrackOptionDto
    {
        public string Content { get; set; } = string.Empty;
        public ICollection<AiGeneratedTrackWeightDto> Weights { get; set; } = [];
    }

    public class AiGeneratedTrackWeightDto
    {
        public Guid TrackId { get; set; }
        public int Points { get; set; }
    }
}
