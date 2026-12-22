using SkillAI.Shared.Dtos.Skills;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface ISkillService
    {
        Task<ApiResponse<PagenatedResult<SkillResponse>>> GetAllSkillsAsync(
            string? search = null,
            Difficulty? difficulty = null,
            int? pageNumber = 1,
            int? pageSize = 10);

        Task<ApiResponse<SkillResponse>> GetSkillByIdAsync(Guid id);
        Task<ApiResponse<SkillResponse>> CreateSkillAsync(SkillRequest request);
        Task<ApiResponse<SkillResponse>> UpdateSkillAsync(Guid id, SkillRequest request);
        Task<ApiResponse<bool>> DeleteSkillAsync(Guid id);
    }
}
