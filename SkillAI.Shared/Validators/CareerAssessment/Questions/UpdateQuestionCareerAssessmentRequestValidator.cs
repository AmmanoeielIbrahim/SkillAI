using SkillAI.Shared.Dtos.CareerAssessment.Questions;

namespace SkillAI.Shared.Validators.CareerAssessment.Questions
{
    public class UpdateQuestionCareerAssessmentRequestValidator : AbstractValidator<UpdateQuestionCareerAssessmentRequest>
    {
        public UpdateQuestionCareerAssessmentRequestValidator()
        {
            RuleFor(e => e.Id)
                .NotEmpty().WithMessage("Question Id is required.");

            RuleFor(e => e.Content)
                .NotNull().NotEmpty()
                .MaximumLength(500).WithMessage("Question content must not exceed 500 characters.");

            RuleFor(e => e.ExplanationAnswer)
                .MaximumLength(500).When(e => e.ExplanationAnswer is not null)
                .WithMessage("Explanation answer must not exceed 500 characters.");

            RuleFor(e => e.Score)
                .GreaterThan(0).WithMessage("Score must be greater than 0.")
                .LessThan(10000).WithMessage("Score must be less than 10000.");

            RuleFor(e => e.SkillId)
                .NotEmpty().WithMessage("SkillId is required.");

            RuleFor(e => e.Answers)
                .NotNull().NotEmpty()
                .Must(CheckAnswersCount).WithMessage("Question must have at least 2 answers.")
                .Must(CheckSingleCorrectAnswer).WithMessage("Question must have exactly 1 correct answer.");

            RuleForEach(e => e.Answers).ChildRules(answer =>
            {
                answer.RuleFor(a => a.Content)
                    .NotNull().NotEmpty()
                    .MaximumLength(100).WithMessage("Answer content must not exceed 100 characters.");
            });
        }

        private static bool CheckAnswersCount(ICollection<UpdateAnswerCareerAssessmentRequest> answers)
            => answers != null && answers.Count >= 2;

        private static bool CheckSingleCorrectAnswer(ICollection<UpdateAnswerCareerAssessmentRequest> answers)
            => answers == null || answers.Count(a => a.IsCorrect) == 1;
    }
}
