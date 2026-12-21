using SkillAI.Core.Abstractions.Specifications;

namespace SkillAI.Services.Specifications
{
    internal class RecommendedTracksByAssessmentIdSpecification : BaseSpecification<RecommendedTrack>
    {
        public RecommendedTracksByAssessmentIdSpecification(Guid assessmentId)
            : base(e => e.AssessmentAttemptId == assessmentId)
        {
            AddIncluding(e => e.Track);
            AddOrderDesc(e => e.TotalPoints);
            AddThenByAsc(e => e.Track.Title);
        }
    }
}
