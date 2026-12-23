using SkillAI.Shared.Enums;

namespace SkillAI.Shared.Dtos.AiDeveloper
{
    public class AiGenerateRoadmapRequest
    {
        public decimal DailyHours { get; set; }
        public UserLevel UserLevel { get; set; }
        public AiCareerDto Career { get; set; } = default!;
        public ICollection<AiCareerSkillDto> CareerSkills { get; set; } = [];
        public ICollection<AiUserSkillDto> UserSkills { get; set; } = [];
    }

    public class AiCareerDto
    {
        public Guid Id { get; set; }
        public string Name { get; set; } = string.Empty;
    }

    public class AiCareerSkillDto
    {
        public Guid SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public UserLevel RequiredLevel { get; set; }
    }

    public class AiUserSkillDto
    {
        public Guid SkillId { get; set; }
        public string SkillName { get; set; } = string.Empty;
        public SkillStatus Status { get; set; }
    }
}
