using Riok.Mapperly.Abstractions;
using SkillAI.Shared.Dtos.Student;

namespace SkillAI.Services.Mappers
{
    [Mapper]
    public partial class ProfileMappers
    {
        [MapProperty(nameof(Profile.Career), nameof(StudentResponse.CareerName), Use = nameof(MapCareerName))]
        [MapProperty(nameof(Profile.Career), nameof(StudentResponse.TrackName), Use = nameof(MapTrackName))]
        public partial StudentResponse ToDto(Profile model);

        private static string? MapCareerName(Career? career) => career?.Name;

        private static string? MapTrackName(Career? career) => career?.Track?.Title;
    }
}