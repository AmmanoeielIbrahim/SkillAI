namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public class CareerAssessmentFilterRequest
    {
        public bool? IsFinished { get; set; }
        public int? MinScore { get; set; }
        public int? MaxScore { get; set; }
        public DateTime? FromDate { get; set; }
        public DateTime? ToDate { get; set; }
        public int? PageIndex { get; set; } = 1;
        public int? PageSize { get; set; } = 10;
    }
}
