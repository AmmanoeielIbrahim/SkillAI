namespace SkillAI.Shared.Dtos.CareerAssessment
{
    public class CareerAssessmentSubmitRequest
    {
        public IEnumerable<CareerQuestionAndAnswerRequest> QuestionAndAnswer { get; set; } = [];
    }
}