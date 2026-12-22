using SkillAI.Shared.Dtos.Resources;
using SkillAI.Shared.Enums;
using System;
using System.Collections.Generic;
using System.Text;

namespace SkillAI.ServicesAbstraction.Abstractions
{
    public interface IResourceService
    {
        Task<ApiResponse<PagenatedResult<ResourceResponse>>> GetAllResourcesAsync(
            Guid skillId,
            string? search = null,
            Difficulty? difficulty = null,
            ResourceType? type = null,
            int? pageNumber = 1,
            int? pageSize = 10);

        Task<ApiResponse<ResourceResponse>> GetResourceByIdAsync(Guid id);
        Task<ApiResponse<ResourceResponse>> CreateResourceAsync(ResourceRequest request);
        Task<ApiResponse<ResourceResponse>> UpdateResourceAsync(Guid id, ResourceRequest request);
        Task<ApiResponse<bool>> DeleteResourceAsync(Guid id);
    }
}
