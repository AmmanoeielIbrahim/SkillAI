namespace SkillAI.Persistence.Implementation
{
    public class FavoriteTrackRepo(ApplicationDbContext _dbContext) : IFavoriteTrackRepo
    {
        public async Task<List<Guid>> GetRandomCareerQuestionsId(int count)
            => await _dbContext.CareerQuestions
                .Where(e => e.IsActive)
                .OrderBy(e => Guid.NewGuid())
                .Take(count).Select(e => e.Id).ToListAsync();
    }
}