namespace SkillAI.Core.Models
{
    public class SkillDependency
    {
        public Guid SkillId { get; set; }
        public Guid PrerequisiteSkillId { get; set; }
    }
}