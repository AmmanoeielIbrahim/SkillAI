namespace SkillAI.Persistence.Implementation
{
    public class CareerAssessmentRepo(ApplicationDbContext _dbContext) : ICareerAssessmentRepo
    {
        public async Task<List<Guid>> GetRandomQuestionIdsByCareerAsync(Guid careerId, int count)
        {
            var skillIds = _dbContext.Set<CareerSkill>()
                .Where(cs => cs.CareerId == careerId)
                .Select(cs => cs.SkillId);

            return await _dbContext.Questions
                .Where(q => q.IsActive && skillIds.Contains(q.SkillId))
                .OrderBy(_ => Guid.NewGuid())
                .Take(count).Select(q => q.Id)
                .ToListAsync();
        }
    }
}