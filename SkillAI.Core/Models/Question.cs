using SkillAI.Shared.Enums;

namespace SkillAI.Core.Models
{
    public class Question
    {
        public Guid Id { get; set; }
        public string Body { get; set; } = string.Empty;
        public string? ExplanationAnswer { get; set; }
        public string ChoiceA { get; set; } = string.Empty;
        public string ChoiceB { get; set; } = string.Empty;
        public string ChoiceC { get; set; } = string.Empty;
        public string ChoiceD { get; set; } = string.Empty;
        public CorrectChoice CorrectAnswer { get; set; }
        public int Score { get; set; }

        #region Relations

        public Guid SkillId { get; set; }
        public Skill Skill { get; set; } = default!;

        public Guid AssessmentId { get; set; }
        public Assessment Assessment { get; set; } = default!;

        #endregion Relations
    }
}