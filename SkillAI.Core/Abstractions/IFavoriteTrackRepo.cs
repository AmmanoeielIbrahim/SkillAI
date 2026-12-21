namespace SkillAI.Core.Abstractions
{
    public interface IFavoriteTrackRepo
    {
        Task<List<Guid>> GetRandomCareerQuestionsId(int count);
    }
}