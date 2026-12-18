using Riok.Mapperly.Abstractions;
using SkillAI.Core.Models;
using SkillAI.Shared.Dtos.User;

namespace SkillAI.Services.Mappers
{
    [Mapper]
    public partial class UserMappers
    {
        public partial User ToEntity(RegisterRequest request);

        public partial ProfileResponse ToDto(User user);
    }
}