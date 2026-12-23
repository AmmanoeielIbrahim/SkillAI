namespace SkillAI.Shared.Dtos.CareerAssessment.Questions
{
    public class FiltersQuestionCareerAssessmentRequest
    {
        public string? Search { get; set; }
        public bool? IsActive { get; set; }
        public Guid? SkillId { get; set; }
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
