using SkillAI.Shared.Dtos.Student;

namespace SkillAI.Shared.Validators.Student
{
    public class UpdateStudentRequestValidator : AbstractValidator<UpdateStudentRequest>
    {
        public UpdateStudentRequestValidator()
        {
            RuleFor(e => e.DailyMinutes).NotNull().NotEmpty().InclusiveBetween(60, 600);
        }
    }
}