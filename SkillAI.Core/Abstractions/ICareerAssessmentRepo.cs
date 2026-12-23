namespace SkillAI.Core.Abstractions
{
    public interface ICareerAssessmentRepo
    {
        Task<List<Guid>> GetRandomQuestionIdsByCareerAsync(Guid careerId, int count);
    }
}